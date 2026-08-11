using BlockManager.Core.Domains;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BlockManager.Infrastructure.Persistence.Configurations
{
    public class AssociateAvailabilityConfiguration
        : IEntityTypeConfiguration<AssociateAvailability>
    {
        public void Configure(
            EntityTypeBuilder<AssociateAvailability> builder)
        {
            builder.ToTable("AssociateAvailablilities");

            // Primary Key
            builder.HasKey(a => a.Id);

            // Store DayOfWeek enum as int
            builder.Property(a => a.DayOfWeek)
                .HasConversion<int>()
                .IsRequired();

            // Availability Start Time
            builder.Property(a => a.StartTime)
                .IsRequired();

            // Availability End Time
            builder.Property(a => a.EndTime)
                .IsRequired();

            // Active / Inactive
            builder.Property(a => a.IsActive)
                .IsRequired();

            // One User -> Many Availability Records
            builder.HasOne(a => a.User)
                .WithMany(u => u.AssociateAvailabilities)
                .HasForeignKey(a => a.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            // Prevent duplicate entries for same day
            builder.HasIndex(a => new
            {
                a.UserId,
                a.DayOfWeek
            })
            .IsUnique();
        }
    }
}