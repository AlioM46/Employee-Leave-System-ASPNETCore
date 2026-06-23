

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Domain.Entities;


public class LeaveRequestConfiguration : IEntityTypeConfiguration<LeaveRequest>
{
    // Here we handle the Database constraints & relationships for the LeaveRequest entity
    // e.g. -> Relations, MaxLength, IsRequired? , HasIndex, PrimaryKey. etc...
    public void Configure(EntityTypeBuilder<LeaveRequest> builder)
    {


        // public ICollection<LeaveActionHistory> LeaveActionHistories { get; set; } = new List<LeaveActionHistory>();


        builder.HasKey((b) => b.Id);

        builder.Property(lr => lr.Reason)
            .IsRequired()
            .HasMaxLength(500);


        builder.HasOne(lr => lr.Employee)
        .WithMany((emp) => emp.LeaveRequests)
        .HasForeignKey((lr) => lr.EmployeeId)
        .OnDelete(DeleteBehavior.Cascade);

        builder.Property((lr) => lr.Status).HasConversion<string>().HasMaxLength(40).IsRequired();
        // convert the Enum to string, not numbers
        // e.g -> enum.Approved will be stored as "Approved" in the database, not 1 or 2 etc...


        // its enough to write it in one place:
        // in 1-M relationship, its recommended to write the relationship in one place:
        // where?: in the table that have the ForeignKey with in our case is LeaveActionHistory table, so we write it in the LeaveActionHistoryConfiguration class, not here in LeaveRequestConfiguration class
        // builder.HasMany((lr) => lr.LeaveActionHistories).WithOne((lah) => lah.LeaveRequest).HasForeignKey((lah) => lah.LeaveRequestId);

        // what about 1-1 Relations? where to write the relation?
        // e.g -> if we have Employee & BankAccount, the BankAccount will not be exist until the Employee is created, 
        // so we write the relation in the BankAccountConfiguration class, not in the EmployeeConfiguration class
        // because the BankAccount table has the ForeignKey to the Employee table, so we write it in the BankAccountConfiguration class, not in the EmployeeConfiguration class


        // M-M Relations:
        // its write it anywhere, it doesn't matter
        // HasMany.WithMany() is enough to create the M-M relationship, and EF will create the join table automatically, but if you want to customize the join table, you can use the following code:



    }
}