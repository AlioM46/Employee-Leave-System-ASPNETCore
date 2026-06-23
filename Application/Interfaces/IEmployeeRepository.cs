using Domain.Entities;
namespace Application.Interfaces
{
    public interface IEmployeeRepository
    {
        Task<Employee?> AddAsync(Employee employee);
        Task<Employee?> GetByIdAsync(int id);
        Task<IEnumerable<Employee>> GetAllAsync();
        Task<Employee?> GetManagerWithSubordinatesAsync(int managerId);
        Task<Employee?> GetWithLeaveRequestsAsync(int id);
        Task<bool> SaveChangesAsync();
    }
}
