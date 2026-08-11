using BlockManager.Core.Domains;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BlockManager.Infrastructure.Persistence.Configurations
{
    public class BlockedPeriodConfiguration
        : IEntityTypeConfiguration<BlockedPeriod>
    {
        public void Configure(EntityTypeBuilder<BlockedPeriod> builder)
        {
            builder.ToTable("BlockedPeriods");
            // Primary Key
            builder.HasKey(bp => bp.Id);

            // Blocked Date
            builder.Property(bp => bp.BlockedDate)
                .IsRequired();

            // Time Range
            builder.Property(bp => bp.StartTime)
                .IsRequired();

            builder.Property(bp => bp.EndTime)
                .IsRequired();

            // Store enum as int
            builder.Property(bp => bp.Reason)
                .HasConversion<int>()
                .IsRequired();

            // Optional note
            builder.Property(bp => bp.Note)
                .HasMaxLength(500);

            // One User -> Many Blocked Periods
            builder.HasOne(bp => bp.User)
                .WithMany(u => u.BlockedPeriods)
                .HasForeignKey(bp => bp.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            // Speeds up schedule availability checks
            builder.HasIndex(bp => new
            {
                bp.UserId,
                bp.BlockedDate
            });
        }
    }
}