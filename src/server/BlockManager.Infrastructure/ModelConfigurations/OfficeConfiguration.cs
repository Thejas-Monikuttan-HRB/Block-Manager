using BlockManager.Core.Domains;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BlockManager.Infrastructure.Persistence.Configurations
{
    public class OfficeConfiguration : IEntityTypeConfiguration<Office>
    {
        public void Configure(EntityTypeBuilder<Office> builder)
        {
            builder.ToTable("Offices");
            // Primary Key
            builder.HasKey(o => o.Id);

            // Office Name
            builder.Property(o => o.OfficeName)
                .IsRequired()
                .HasMaxLength(100);

            // City
            builder.Property(o => o.City)
                .IsRequired()
                .HasMaxLength(100);

            // Office Address
            builder.Property(o => o.Address)
                .IsRequired()
                .HasMaxLength(250);

            // Active / Inactive Office
            builder.Property(o => o.IsActive)
                .IsRequired();

            // Prevent duplicate office names
            builder.HasIndex(o => o.OfficeName)
                .IsUnique();
        }
    }
}
