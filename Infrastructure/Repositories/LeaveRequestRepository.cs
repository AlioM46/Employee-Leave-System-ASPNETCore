using Application.Interfaces;
using Infrastructure.Data;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Application.Dtos.LeaveRequests;

namespace Infrastructure.Repositories;

public class LeaveRequestRepository(AppDbContext _context) : ILeaveRequestRepository
{
    public async Task<LeaveRequest> AddAsync(LeaveRequest leaveRequest)
    {
        var result = await _context.LeaveRequests.AddAsync(leaveRequest);

        return result.Entity;
    }

    public async Task DeleteAsync(LeaveRequest leaveRequest)
    {
        _context.LeaveRequests.Remove(leaveRequest);
        await Task.CompletedTask;

    }

    public async Task<IEnumerable<LeaveRequest>> GetAllAsync(LeaveRequestQueryDto query)
    {

        var dbQuery = _context.LeaveRequests.AsNoTracking().AsQueryable();


        // /Filters 
        if (query.EmployeeId.HasValue)
        {
            dbQuery = dbQuery.Where(x => x.EmployeeId == query.EmployeeId.Value);
        }

        if (query.ManagerId.HasValue)
        {
            dbQuery = dbQuery.Where(x => x.Employee.ManagerId == query.ManagerId.Value);
        }

        if (query.StartDate.HasValue)
        {
            dbQuery = dbQuery.Where(x => x.StartDate >= query.StartDate.Value);
        }

        if (query.EndDate.HasValue)
        {
            dbQuery = dbQuery.Where(x => x.EndDate <= query.EndDate.Value);
        }

        if (!string.IsNullOrEmpty(query.Status))
        {
            dbQuery = dbQuery.Where((lr) => lr.Status.ToString() == query.Status);
        }

 
            switch (query.SortBy)
            {
                case "startdate":
                    dbQuery = query.IsDescending ? dbQuery.OrderByDescending((lr) => lr.StartDate) : dbQuery.OrderBy(lr => lr.StartDate);
                    break;
                case "enddate":
                    dbQuery = query.IsDescending ? dbQuery.OrderByDescending((lr) => lr.EndDate) : dbQuery.OrderBy(lr => lr.EndDate);
                    break;
                case "createdat":
                    dbQuery = query.IsDescending ? dbQuery.OrderByDescending((lr) => lr.CreatedAt) : dbQuery.OrderBy(lr => lr.CreatedAt);
                    break;
                default:
                    dbQuery = query.IsDescending ? dbQuery.OrderByDescending(lr => lr.Id) : dbQuery.OrderBy(lr => lr.Id);
                    break;
            }

        // Pagination


        // e.g -> current Page = 3 => each page has 10 items => skip 20 items and take 10 items
        // (3-1) = 2 * 10 = 20 (skip this amount of items) and take 10 items
        var SkipAmount = (query.PageNumber - 1) * query.PageSize;
        dbQuery = dbQuery.Skip(SkipAmount).Take(query.PageSize);



        return await dbQuery.ToListAsync();
    }

    public async Task<LeaveRequest?> GetByIdAsync(int id)
    {
        return await _context.LeaveRequests.FindAsync(id);
    }

    public async Task UpdateAsync(LeaveRequest leaveRequest)
    {
        _context.LeaveRequests.Update(leaveRequest);
        await Task.CompletedTask;
    }

    public async Task<bool> SaveChangesAsync()
    {
        return await _context.SaveChangesAsync() > 0;
    }


    public async Task<LeaveRequest?> GetByIdWithEmployeeAsync(int id)
    {
        return await _context.LeaveRequests
            .Include(lr => lr.Employee)
            .FirstOrDefaultAsync(lr => lr.Id == id);
    }


}