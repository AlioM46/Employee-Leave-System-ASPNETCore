namespace Application.Dtos.LeaveRequests;


public class ManagerStatusUpdateDto
{

    public int ManagerId { get; set; }

    public string Comment { get; set; } = string.Empty;
}