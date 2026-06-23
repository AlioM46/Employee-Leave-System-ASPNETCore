
using Domain.Entities;
using Application.Dtos.LeaveRequests;

namespace Application.Interfaces
{
    public interface ILeaveRequestRepository
    {
        Task<LeaveRequest> AddAsync(LeaveRequest leaveRequest);
        Task<LeaveRequest?> GetByIdAsync(int id);
        Task<IEnumerable<LeaveRequest>> GetAllAsync(LeaveRequestQueryDto query);
        Task UpdateAsync(LeaveRequest leaveRequest);
        Task DeleteAsync(LeaveRequest leaveRequest);

        Task<bool> SaveChangesAsync();
        public Task<LeaveRequest?> GetByIdWithEmployeeAsync(int id);


    }
}