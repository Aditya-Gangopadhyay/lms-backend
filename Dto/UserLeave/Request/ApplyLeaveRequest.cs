namespace lms.Dto.UserLeave.Request;

public class ApplyLeaveRequest
{
    public long UserId { get; set; }
    public long LeaveTypeId { get; set; }
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public string Reason { get; set; }
}