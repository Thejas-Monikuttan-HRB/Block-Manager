using BlockManager.Core.Domains;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BlockManager.Infrastructure.Persistence.Configurations
{
    public class MeetingTypeConfiguration : IEntityTypeConfiguration<MeetingType>
    {
        public void Configure(EntityTypeBuilder<MeetingType> builder)
        {
            builder.ToTable("MeetingTypes");
            // Primary Key
            builder.HasKey(mt => mt.Id);

            // Meeting Type Name
            builder.Property(mt => mt.Name)
                .IsRequired()
                .HasMaxLength(100);

            // Optional Description
            builder.Property(mt => mt.Description)
                .HasMaxLength(500);

            // Duration in minutes
            builder.Property(mt => mt.DefaultDurationMinutes)
                .IsRequired();

            // Store enum as int in database
            builder.Property(mt => mt.DefaultMeetingMode)
                .HasConversion<int>()
                .IsRequired();

            // Active / Inactive Meeting Type
            builder.Property(mt => mt.IsActive)
                .IsRequired();

            // Prevent duplicates
            builder.HasIndex(mt => mt.Name)
                .IsUnique();

            builder.HasOne(mt => mt.Skill)
                .WithMany(s => s.MeetingTypes)
                .HasForeignKey(mt => mt.SkillId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}