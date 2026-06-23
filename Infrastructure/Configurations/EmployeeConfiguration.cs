

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Domain.Entities;


public class EmployeeConfiguration : IEntityTypeConfiguration<Employee>
{
    // Here we handle the Database constraints & relationships for the Employee entity
    // e.g. -> Relations, MaxLength, IsRequired? , HasIndex, PrimaryKey. etc...
    public void Configure(EntityTypeBuilder<Employee> builder)
    {


        builder.HasKey((b) => b.Id);

        builder.Property(e => e.Department)
                               .IsRequired()
                               .HasMaxLength(100);

        builder.Property(e => e.Department)
.IsRequired()
.HasMaxLength(100);
        builder.HasOne(employee => employee.Manager)
            .WithMany(employee => employee.Subordinates)
            .HasForeignKey(employee => employee.ManagerId)
            .OnDelete(DeleteBehavior.Restrict);

    }
}