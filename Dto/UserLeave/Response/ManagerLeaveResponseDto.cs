namespace lms.Dto.UserLeave.Response;

public class ManagerLeaveResponseDto
{
    public long UserLeaveId { get; set; }
    public string UserName { get; set; }
    public string LeaveType { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public string Status { get; set; }
    public string Reason { get; set; }
    public string Comment { get; set; }
}
