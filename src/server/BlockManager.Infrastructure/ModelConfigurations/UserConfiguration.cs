using BlockManager.Core.Domains;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace BlockManager.Infrastructure.ModelConfigurations
{
    public class UserConfiguration : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {
            builder.ToTable("Users");
            // Custom property configuration
            builder.Property(u => u.FullName)
            .IsRequired()
            .HasMaxLength(150);

            // User active/inactive status
            builder.Property(u => u.IsActive)
            .IsRequired();

            // Audit fields
            builder.Property(u => u.CreatedAt)
            .IsRequired();

            builder.Property(u => u.UpdatedAt)
            .IsRequired(false);

            builder.Property(u => u.DeletedAt)
            .IsRequired(false);

            // One Office -> Many Users
            // A User belongs to one Office
            // An Office can contain many Users
            builder.HasOne(u => u.Office)
            .WithMany(o => o.Users)
            .HasForeignKey(u => u.OfficeId)
            .OnDelete(DeleteBehavior.Restrict);

            // Optional index for faster searching by name
            builder.HasIndex(u => u.FullName);
        }


    }
}
