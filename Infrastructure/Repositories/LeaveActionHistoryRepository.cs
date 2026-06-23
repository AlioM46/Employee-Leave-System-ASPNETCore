using Application.Interfaces;
using Domain.Entities;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
namespace Infrastructure.Repositories;




public class LeaveActionHistoryRepository(AppDbContext _context) : ILeaveActionHistoryRepository
{
    public async Task<LeaveActionHistory> AddAsync(LeaveActionHistory leaveActionHistory)
    {
        var result = await _context.LeaveActionHistories.AddAsync(leaveActionHistory);
        return result.Entity;
    }

    public async Task<IEnumerable<LeaveActionHistory>> GetByLeaveRequestIdAsync(int leaveRequestId)
    {
        return await _context.LeaveActionHistories.Where((lah) => lah.LeaveRequestId == leaveRequestId).AsNoTracking().ToListAsync();
    }

    public async Task<bool> SaveChangesAsync()
    {
        return await _context.SaveChangesAsync() > 0;
    }
}