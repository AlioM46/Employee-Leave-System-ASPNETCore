namespace Infrastructure.Data;

using Domain.Entities;
using Microsoft.EntityFrameworkCore;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Employee> Employees { get; set; }
    public DbSet<LeaveRequest> LeaveRequests { get; set; }
    public DbSet<LeaveActionHistory> LeaveActionHistories { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Employee>()
            .HasOne(employee => employee.Manager)
            .WithMany(employee => employee.Subordinates)
            .HasForeignKey(employee => employee.ManagerId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<LeaveRequest>()
            .HasOne(leaveRequest => leaveRequest.Employee)
            .WithMany(employee => employee.LeaveRequests)
            .HasForeignKey(leaveRequest => leaveRequest.EmployeeId);

        modelBuilder.Entity<LeaveActionHistory>()
            .HasOne(history => history.LeaveRequest)
            .WithMany(leaveRequest => leaveRequest.LeaveActionHistories)
            .HasForeignKey(history => history.LeaveRequestId);
    }
}