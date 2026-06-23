namespace Api.Controllers;

using Microsoft.AspNetCore.Mvc;
using Application.Interfaces.Services;
using Application.Dtos.Employees;


[Route("api/[controller]")]
[ApiController]
public class EmployeesController(IEmployeeService _employeeService) : ControllerBase
{

    [HttpPost]
    public async Task<IActionResult> CreateEmployee([FromBody] CreateEmployeeRequestDto dto)
    {
        var employee = await _employeeService.CreateEmployeeAsync(dto);
        return Ok(employee);
    }


    [HttpGet("{id}")]
    public async Task<IActionResult> GetEmployeeById(int id)
    {
        var employee = await _employeeService.GetEmployeeByIdAsync(id);
        if (employee == null)
        {
            return NotFound();
        }
        return Ok(employee);
    }


    [HttpGet]
    public async Task<IActionResult> GetEmployees()
    {
        var employees = await _employeeService.GetEmployeesAsync();
        return Ok(employees);
    }

    [HttpGet("{managerId}/subordinates")] 
    public async Task<IActionResult> GetManagerWithSubordinates(int managerId) 
    {
        var subordinates = await _employeeService.GetManagerWithSubordinatesAsync(managerId); 
        return Ok(subordinates); 
    }

}

