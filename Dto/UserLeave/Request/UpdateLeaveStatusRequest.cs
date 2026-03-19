namespace lms.Dto.UserLeave.Request
{
    public class UpdateLeaveStatusRequest
    {
        public long UserLeaveId { get; set; }
        public string Status { get; set; } // Approved / Rejected
        public string Comment { get; set; }
    }
}
