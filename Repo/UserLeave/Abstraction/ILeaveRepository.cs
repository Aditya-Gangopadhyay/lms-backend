using lms.Dto.Api.Response;
using lms.Dto.UserLeave.Request;
using lms.Dto.UserLeave.Response;

namespace lms.Repo.UserLeave.Abstraction;

public interface ILeaveRepository
{
    Task<ApiResponse> ApplyLeaveAsync(ApplyLeaveRequest request);
    Task<IEnumerable<LeaveResponseDto>> GetUserLeavesAsync(long userId);

    Task<ApiResponse> UpdateLeaveStatusAsync(UpdateLeaveStatusRequest request);

    Task<IEnumerable<ManagerLeaveResponseDto>> GetAllLeavesAsync(LeaveFilterRequest filter);
}
