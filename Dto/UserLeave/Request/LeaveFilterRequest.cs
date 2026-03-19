namespace lms.Dto.UserLeave.Request
{
    public class LeaveFilterRequest
    {
        public string Status { get; set; }
        public long? LeaveTypeId { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
    }
}
