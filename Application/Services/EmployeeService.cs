using Application.Dtos.Employees;
using Application.Interfaces;
using Application.Interfaces.Services;
using Domain.Entities;

namespace Application.Services;



public class EmployeeService(IEmployeeRepository _employeeRepository) : IEmployeeService
{
    public async Task<EmployeeResponseDto> CreateEmployeeAsync(CreateEmployeeRequestDto dto)
    {

        if (dto.ManagerId <= 0) {
            dto.ManagerId = null;
        }
        var employee = new Employee
        {
            Name = dto.Name,
            Email = dto.Email,
            Department = dto.Department,
            ManagerId = dto.ManagerId
        };

      await  _employeeRepository.AddAsync(employee);
      await  _employeeRepository.SaveChangesAsync();

        var responseDto = new EmployeeResponseDto
        {
            Id = employee.Id,
            Name = employee.Name,
            Email = employee.Email,
            Department = employee.Department,
            ManagerId = employee.ManagerId
        };

        return responseDto;

    }

    public async Task<EmployeeResponseDto> GetEmployeeByIdAsync(int id)
    {

        var employee = await _employeeRepository.GetByIdAsync(id);
        
        

        if (employee == null)
        {
            // Or throw Custom Exception later.
            throw new InvalidOperationException("Employee not found");
        }

        var responseDto = new EmployeeResponseDto
        {
            Id = employee.Id,
            Name = employee.Name,
            Email = employee.Email,
            Department = employee.Department,
            ManagerId = employee.ManagerId
        };

        return responseDto;
    }

    public async Task<EmployeeResponseDto?> GetWithLeaveRequestsAsync(int id)
    {
        var employee = await _employeeRepository.GetWithLeaveRequestsAsync(id);
        if (employee == null)
        {
            return null;
        }

        return new EmployeeResponseDto
        {
            Id = employee.Id,
            Name = employee.Name,
            Email = employee.Email,
            Department = employee.Department,
            ManagerId = employee.ManagerId
        };
    }

    public async Task<IEnumerable<EmployeeResponseDto>> GetEmployeesAsync()
    {

        List<EmployeeResponseDto> employees = (await _employeeRepository.GetAllAsync())
        .Select((emp) => new EmployeeResponseDto
        {
            Id = emp.Id,
            Name = emp.Name,
            Email = emp.Email,
            Department = emp.Department,
            ManagerId = emp.ManagerId
        }).ToList();

        return employees;
    }

    public async Task<List<EmployeeResponseDto>> GetManagerWithSubordinatesAsync(int ManagerId)
{
    var manager = await _employeeRepository.GetManagerWithSubordinatesAsync(ManagerId);
    if (manager == null)
    {
        return new List<EmployeeResponseDto>(); // Or throw Not Found
    }

    return manager.Subordinates.Select(emp => new EmployeeResponseDto
    {
        Id = emp.Id,
        Name = emp.Name,
        Email = emp.Email,
        Department = emp.Department,
        ManagerId = emp.ManagerId
    }).ToList();
}

}