using lms.Dto.Api.Response;
using lms.Dto.UserLeave.Request;
using lms.Dto.UserLeave.Response;
using lms.Repo.UserLeave.Abstraction;
using lms.Service.Abstraction;

namespace lms.Service.Implementation;

public class LeaveService : ILeaveService
{
    private readonly ILeaveRepository _repo;

    public LeaveService(ILeaveRepository repo)
    {
        _repo = repo;
    }

    public async Task<ApiResponse> ApplyLeaveAsync(ApplyLeaveRequest request)
    {
        return await _repo.ApplyLeaveAsync(request);
    }

    public async Task<IEnumerable<LeaveResponseDto>> GetUserLeavesAsync(long userId)
    {
        return await _repo.GetUserLeavesAsync(userId);
    }

    public async Task<ApiResponse> UpdateLeaveStatusAsync(UpdateLeaveStatusRequest updateLeaveStatus)
    {
        return await _repo.UpdateLeaveStatusAsync(updateLeaveStatus);
    }

    public async Task<IEnumerable<ManagerLeaveResponseDto>> GetAllLeavesAsync(LeaveFilterRequest leaveFilterRequest)
    {
        return await _repo.GetAllLeavesAsync(leaveFilterRequest);
    }
}