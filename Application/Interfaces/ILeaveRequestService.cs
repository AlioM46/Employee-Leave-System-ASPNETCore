using System.Collections.Generic;
using System.Threading.Tasks;
using Application.Dtos.LeaveRequests;
using Domain.Enums;

namespace Application.Interfaces.Services;

public interface ILeaveRequestService
{
    Task<LeaveRequestResponseDto> CreateAsync(CreateLeaveRequestDto dto);
    Task<LeaveRequestResponseDto?> GetByIdAsync(int id);
    Task<IEnumerable<LeaveRequestResponseDto>> GetAllAsync(LeaveRequestQueryDto query);
    Task<LeaveRequestResponseDto> UpdateAsync(int Id, LeaveRequestUpdateDto dto, int userId);
    Task<bool> DeleteAsync(int id);

    // Change the status for the leave request based on the manager's decision
    Task<bool> ProcessManagerUpdateAsync(int id, ManagerStatusUpdateDto dto, LeaveRequestStatus newStatus);
    Task<bool> CancelLeaveRequestAsync(int id, int employeeId);
}