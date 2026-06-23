using Application.Interfaces;
using Domain.Entities;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Infrastructure.Repositories;

public class EmployeeRepository : IEmployeeRepository
{
    private readonly AppDbContext _context;

    public EmployeeRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Employee?> AddAsync(Employee employee)
    {
        var result = await _context.Employees.AddAsync(employee);
        return result.Entity;
    }

    public async Task<Employee?> GetByIdAsync(int id)
    {
        return await _context.Employees.FindAsync(id);
    }

    public async Task<IEnumerable<Employee>> GetAllAsync()
    {
        return await _context.Employees.AsNoTracking().ToListAsync();
    }

    public async Task<bool> SaveChangesAsync()
    {
        return await _context.SaveChangesAsync() > 0;
    }

    public async Task<Employee?> GetWithLeaveRequestsAsync(int id)
    {
        return await _context.Employees
            .Include(e => e.LeaveRequests)
            .FirstOrDefaultAsync(e => e.Id == id);
    }
    public async Task<Employee?> GetManagerWithSubordinatesAsync(int managerId)
{
    return await _context.Employees
        .Include(e => e.Subordinates) // Join/load the list of subordinates
        .FirstOrDefaultAsync(e => e.Id == managerId);
}
}