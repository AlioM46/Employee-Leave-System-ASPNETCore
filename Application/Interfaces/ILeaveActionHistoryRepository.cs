namespace Application.Interfaces;

using Domain.Entities;

public interface ILeaveActionHistoryRepository
{
    Task<LeaveActionHistory> AddAsync(LeaveActionHistory leaveActionHistory);
    Task<bool> SaveChangesAsync();

    Task<IEnumerable<LeaveActionHistory>> GetByLeaveRequestIdAsync(int leaveRequestId);
}