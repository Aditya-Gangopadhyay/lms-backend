using lms.Dto.Api.Response;
using lms.Dto.UserLeave.Request;
using lms.Dto.UserLeave.Response;
using lms.Repo.UserLeave.Abstraction;

namespace lms.Service.Abstraction;

public interface ILeaveService
{
    Task<ApiResponse> ApplyLeaveAsync(ApplyLeaveRequest request);
    Task<IEnumerable<LeaveResponseDto>> GetUserLeavesAsync(long userId);

    Task <ApiResponse> UpdateLeaveStatusAsync(UpdateLeaveStatusRequest updateLeaveStatus);

    Task<IEnumerable<ManagerLeaveResponseDto>> GetAllLeavesAsync(LeaveFilterRequest leaveFilterRequest);
}