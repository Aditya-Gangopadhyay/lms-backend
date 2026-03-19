
using lms.Dto.UserLeave.Request;
using lms.Service.Abstraction;
using Microsoft.AspNetCore.Mvc;

namespace lms.Controllers;

[Route("api/[controller]")]
[ApiController]
public class UserLeaveController(ILeaveService _service) : ControllerBase
{
    [HttpPost("apply")]
    public async Task<IActionResult> ApplyLeave([FromBody] ApplyLeaveRequest request)
    {
        var response = await _service.ApplyLeaveAsync(request);
        if (response.Success)
        {
            return Ok(response);
        }
        return BadRequest(response);
    }

    [HttpGet("user/{userId}")]
    public async Task<IActionResult> GetUserLeaves(long userId)
    {
        var result = await _service.GetUserLeavesAsync(userId);

        return Ok(result);
    }

    [HttpPut("update-status")]
    public async Task<IActionResult> UpdateLeaveStatus(UpdateLeaveStatusRequest request)
    {
        var result = await _service.UpdateLeaveStatusAsync(request);

        if (!result.Success)
            return BadRequest(result);

        return Ok(result);
    }

    [HttpPost("all")]
    public async Task<IActionResult> GetAllLeaves([FromBody] LeaveFilterRequest filter)
    {
        var result = await _service.GetAllLeavesAsync(filter);
        return Ok(result);
    }
}
