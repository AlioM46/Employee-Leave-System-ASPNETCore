

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Domain.Entities;


public class LeaveRequestHistoryConfiguration : IEntityTypeConfiguration<LeaveActionHistory>
{
    // Here we handle the Database constraints & relationships for the LeaveRequest entity
    // e.g. -> Relations, MaxLength, IsRequired? , HasIndex, PrimaryKey. etc...
    public void Configure(EntityTypeBuilder<LeaveActionHistory> builder)
    {


        // public ICollection<LeaveActionHistory> LeaveActionHistories { get; set; } = new List<LeaveActionHistory>();


        builder.HasKey((b) => b.Id);

        builder.HasOne((lah) => lah.LeaveRequest)
                    .WithMany((lr) => lr.LeaveActionHistories)
                    .HasForeignKey((lah) => lah.LeaveRequestId)
                    .OnDelete(DeleteBehavior.Cascade);
        builder.Property((lah) => lah.Action)
                    .IsRequired()
                    .HasMaxLength(100);


        builder.Property((lah) => lah.Comment)
                    .HasMaxLength(500);



    }
}