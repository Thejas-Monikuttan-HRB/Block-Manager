using BlockManager.Core.Domains;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BlockManager.Infrastructure.Persistence.Configurations
{
    public class SkillConfiguration : IEntityTypeConfiguration<Skill>
    {
        public void Configure(EntityTypeBuilder<Skill> builder)
        {
            builder.ToTable("Skills");
            // Primary Key
            builder.HasKey(s => s.Id);

            // Skill Name (Required)
            builder.Property(s => s.SkillName)
                .IsRequired()
                .HasMaxLength(100);

            // Optional Description
            builder.Property(s => s.Description)
                .HasMaxLength(500);

            // Prevent duplicate skills
            // e.g. Angular, Angular
            builder.HasIndex(s => s.SkillName)
                .IsUnique();
        }
    }
}