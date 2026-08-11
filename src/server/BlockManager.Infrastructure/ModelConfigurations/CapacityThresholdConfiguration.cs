using BlockManager.Core.Domains;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BlockManager.Infrastructure.Persistence.Configurations
{
    public class CapacityThresholdConfiguration
        : IEntityTypeConfiguration<CapacityThreshold>
    {
        public void Configure(
            EntityTypeBuilder<CapacityThreshold> builder)
        {
            builder.ToTable("CapacityThresholds");
            // Primary Key
            builder.HasKey(ct => ct.Id);

            // Store WarningLevel enum as integer
            builder.Property(ct => ct.WarningLevel)
                .HasConversion<int>()
                .IsRequired();

            // Utilization range start
            builder.Property(ct => ct.MinUtilization)
                .HasPrecision(5, 2)
                .IsRequired();

            // Utilization range end
            builder.Property(ct => ct.MaxUtilization)
                .HasPrecision(5, 2)
                .IsRequired();

            // Warning message
            builder.Property(ct => ct.Message)
                .IsRequired()
                .HasMaxLength(500);

            // Prevent duplicate warning levels
            builder.HasIndex(ct => ct.WarningLevel)
                .IsUnique();
        }
    }
}