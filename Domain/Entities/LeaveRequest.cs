using Domain.Enums;
using Domain.Entities;

namespace Domain.Entities
{
    public class LeaveRequest
    {

        public int Id { get; set; }
        public int EmployeeId { get; set; }
        public Employee Employee { get; set; } = null!;
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string Reason { get; set; } = string.Empty;
        public LeaveRequestStatus Status { get; set; } // e.g., Pending, Approved, Rejected
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime ReviewedAt { get; set; } = DateTime.UtcNow;

        public ICollection<LeaveActionHistory> LeaveActionHistories { get; set; } = new List<LeaveActionHistory>();
    }
}