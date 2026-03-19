
using Dapper;
using lms.Dto.Api.Response;
using lms.Dto.UserLeave.Request;
using lms.Dto.UserLeave.Response;
using lms.Repo.UserLeave.Abstraction;
using System.Data;

namespace lms.Repo.UserLeave.Implementation;
public class LeaveRepository : ILeaveRepository
{
    private readonly IDbConnection _db;

    public LeaveRepository(IDbConnection db)
    {
        _db = db;
    }

    public async Task<ApiResponse> ApplyLeaveAsync(ApplyLeaveRequest request)
    {
        if (_db.State == ConnectionState.Closed)
        {
            _db.Open();
        }

        using (var transaction = _db.BeginTransaction())
        {
            try
            {
                // 1. Prevent backdated leave
                if (request.StartDate.Value.Date < DateTime.UtcNow.Date)
                {
                    return new ApiResponse { Success = false, Message = "Backdated leave is not allowed" };
                }

                if (request.EndDate < request.StartDate)
                {
                    return new ApiResponse { Success = false, Message = "End date cannot be before start date" };
                }

                // 2. Check overlapping leave
                var overlapQuery = @"
                SELECT COUNT(1)
                FROM dbo.user_leave
                WHERE user_id = @UserId
                  AND is_delete = 0
                  AND (
                        (@StartDate BETWEEN start_date AND end_date)
                        OR (@EndDate BETWEEN start_date AND end_date)
                        OR (start_date BETWEEN @StartDate AND @EndDate)
                      )
            ";

                var overlapCount = await _db.ExecuteScalarAsync<int>(overlapQuery, request, transaction);

                if (overlapCount > 0)
                {
                    return new ApiResponse { Success = false, Message = "Leave overlaps with existing leave" };
                }

                // 3. Calculate number of days
                var totalDays = (request.EndDate.Value.Date - request.StartDate.Value.Date).Days + 1;

                // 4. Check if balance exists
                var balanceQuery = @"
                SELECT balance
                FROM user_leave_balance
                WHERE user_id = @UserId AND leave_type_id = @LeaveTypeId
            ";

                var balance = await _db.ExecuteScalarAsync<long?>(balanceQuery, request, transaction);

                // 5. Insert default balance if not exists
                if (balance == null)
                {
                    long defaultBalance = request.LeaveTypeId switch
                    {
                        1 => 12, // Sick
                        2 => 12, // Casual
                        3 => 20, // Earned
                        _ => 0
                    };

                    var insertBalanceQuery = @"
                    INSERT INTO user_leave_balance (user_id, leave_type_id, balance)
                    VALUES (@UserId, @LeaveTypeId, @Balance)
                ";

                    await _db.ExecuteAsync(insertBalanceQuery, new
                    {
                        request.UserId,
                        request.LeaveTypeId,
                        Balance = defaultBalance
                    }, transaction);

                    balance = defaultBalance;
                }

                // 6. Check sufficient balance
                if (balance < totalDays)
                {
                    return new ApiResponse
                    {
                        Success = false,
                        Message = $"Insufficient leave balance. Available: {balance}, Required: {totalDays}"
                    };
                }

                // 7. Get Pending Status Id
                var statusId = await _db.ExecuteScalarAsync<long>(
                    "SELECT leave_status_id FROM leave_status WHERE status = 'Pending'",
                    transaction: transaction
                );

                // 8. Insert Leave
                var insertLeaveQuery = @"
                INSERT INTO user_leave
                (user_id, leave_type_id, start_date, end_date, reason, leave_status_id)
                VALUES
                (@UserId, @LeaveTypeId, @StartDate, @EndDate, @Reason, @StatusId)
            ";

                await _db.ExecuteAsync(insertLeaveQuery, new
                {
                    request.UserId,
                    request.LeaveTypeId,
                    request.StartDate,
                    request.EndDate,
                    request.Reason,
                    StatusId = statusId
                }, transaction);

                // 9. Deduct balance
                var updateBalanceQuery = @"
                UPDATE user_leave_balance
                SET balance = balance - @Days
                WHERE user_id = @UserId AND leave_type_id = @LeaveTypeId
            ";

                await _db.ExecuteAsync(updateBalanceQuery, new
                {
                    Days = totalDays,
                    request.UserId,
                    request.LeaveTypeId
                }, transaction);

                // 10. Commit
                transaction.Commit();

                return new ApiResponse
                {
                    Success = true,
                    Message = "Leave applied successfully"
                };
            }
            catch (Exception ex)
            {
                transaction.Rollback();

                return new ApiResponse
                {
                    Success = false,
                    Message = "Error occurred: " + ex.Message
                };
            }
        }
    }

    public async Task<IEnumerable<LeaveResponseDto>> GetUserLeavesAsync(long userId)
    {
        var query = @"
        SELECT 
            ul.user_leave_id AS UserLeaveId,
            lt.type AS LeaveType,
            ul.start_date AS StartDate,
            ul.end_date AS EndDate,
            ls.status AS Status,
            ul.reason AS Reason,
            ul.comment AS Comment
        FROM user_leave ul
        INNER JOIN leave_type lt ON ul.leave_type_id = lt.leave_type_id
        INNER JOIN leave_status ls ON ul.leave_status_id = ls.leave_status_id
        WHERE ul.user_id = @UserId
          AND ul.is_delete = 0
        ORDER BY ul.start_date DESC
    ";

        return await _db.QueryAsync<LeaveResponseDto>(query, new { UserId = userId });
    }

    public async Task<ApiResponse> UpdateLeaveStatusAsync(UpdateLeaveStatusRequest request)
    {
        if (_db.State == ConnectionState.Closed)
        {
            _db.Open();
        }

        using (var transaction = _db.BeginTransaction())
        {
            try
            {
                // 1. Get Leave Details
                var leave = await _db.QueryFirstOrDefaultAsync<dynamic>(@"
                SELECT user_id, leave_type_id, start_date, end_date, leave_status_id
                FROM user_leave
                WHERE user_leave_id = @UserLeaveId AND is_delete = 0
            ", new { request.UserLeaveId }, transaction);

                if (leave == null)
                    return new ApiResponse { Success = false, Message = "Leave not found" };

                // 2. Prevent re-processing
                var currentStatus = await _db.ExecuteScalarAsync<string>(@"
                SELECT status FROM leave_status WHERE leave_status_id = @Id
            ", new { Id = leave.leave_status_id }, transaction);

                if (currentStatus != "Pending")
                    return new ApiResponse { Success = false, Message = "Leave already processed" };

                // 3. Get new status ID
                var newStatusId = await _db.ExecuteScalarAsync<long>(@"
                SELECT leave_status_id FROM leave_status WHERE status = @Status
            ", new { request.Status }, transaction);

                // 4. Update leave status + comment
                await _db.ExecuteAsync(@"
                UPDATE user_leave
                SET leave_status_id = @StatusId,
                    comment = @Comment
                WHERE user_leave_id = @UserLeaveId
            ", new
                {
                    StatusId = newStatusId,
                    request.Comment,
                    request.UserLeaveId
                }, transaction);

                // 5. Refund balance if rejected
                if (request.Status == "Rejected")
                {
                    int days = (leave.end_date - leave.start_date).Days + 1;

                    await _db.ExecuteAsync(@"
                    UPDATE user_leave_balance
                    SET balance = balance + @Days
                    WHERE user_id = @UserId AND leave_type_id = @LeaveTypeId
                ", new
                    {
                        Days = days,
                        UserId = leave.user_id,
                        LeaveTypeId = leave.leave_type_id
                    }, transaction);
                }

                transaction.Commit();

                return new ApiResponse
                {
                    Success = true,
                    Message = $"Leave {request.Status} successfully"
                };
            }
            catch (Exception ex)
            {
                transaction.Rollback();
                return new ApiResponse { Success = false, Message = ex.Message };
            }
        }
    }

    public async Task<IEnumerable<ManagerLeaveResponseDto>> GetAllLeavesAsync(LeaveFilterRequest filter)
    {

        var query = @"
        SELECT 
            ul.user_leave_id AS UserLeaveId,
            u.user_name AS UserName,
            lt.type AS LeaveType,
            ul.start_date AS StartDate,
            ul.end_date AS EndDate,
            ls.status AS Status,
            ul.reason AS Reason,
            ul.comment AS Comment
        FROM user_leave ul
        INNER JOIN dbo.[user] u ON ul.user_id = u.user_id
        INNER JOIN leave_type lt ON ul.leave_type_id = lt.leave_type_id
        INNER JOIN leave_status ls ON ul.leave_status_id = ls.leave_status_id
        WHERE ul.is_delete = 0
    ";

        var parameters = new DynamicParameters();

        if (!string.IsNullOrEmpty(filter.Status))
        {
            query += " AND ls.status = @Status";
            parameters.Add("Status", filter.Status);
        }

        if (filter.LeaveTypeId.HasValue)
        {
            query += " AND ul.leave_type_id = @LeaveTypeId";
            parameters.Add("LeaveTypeId", filter.LeaveTypeId);
        }

        if (filter.StartDate.HasValue && filter.EndDate.HasValue)
        {
            query += " AND ul.start_date >= @StartDate AND ul.end_date <= @EndDate";
            parameters.Add("StartDate", filter.StartDate);
            parameters.Add("EndDate", filter.EndDate);
        }

        query += " ORDER BY ul.start_date DESC";

        return await _db.QueryAsync<ManagerLeaveResponseDto>(query, parameters);
    }
}