using System.Collections.Generic;
using System.Threading.Tasks;
using Application.Dtos.Employees;

namespace Application.Interfaces.Services;

public interface IEmployeeService
{
    Task<EmployeeResponseDto> CreateEmployeeAsync(CreateEmployeeRequestDto dto);
    Task<EmployeeResponseDto> GetEmployeeByIdAsync(int id);
    Task<IEnumerable<EmployeeResponseDto>> GetEmployeesAsync();
    Task<EmployeeResponseDto?> GetWithLeaveRequestsAsync(int id);
    Task<List<EmployeeResponseDto>> GetManagerWithSubordinatesAsync(int ManagerId);
}