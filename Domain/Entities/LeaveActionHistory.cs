

using Domain.Entities;

namespace Domain.Entities;

public class LeaveActionHistory
{
	public int Id { get; set; }

	public int LeaveRequestId { get; set; }
	public LeaveRequest LeaveRequest { get; set; } = null!;
	public string Action { get; set; } = string.Empty;
	public string? Comment { get; set; }
	public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

	// this is not navigation property, it is just a foreign key to the Employee entity
	public int CreatedBy { get; set; }



}