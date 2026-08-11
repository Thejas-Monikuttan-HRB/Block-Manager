using BlockManager.Core.Domains;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BlockManager.Infrastructure.Persistence.Configurations
{
    public class AppointmentConfiguration
        : IEntityTypeConfiguration<Appointment>
    {
        public void Configure(EntityTypeBuilder<Appointment> builder)
        {
            builder.ToTable("Appointments");

            // Primary Key
            builder.HasKey(a => a.Id);

            // Customer Details
            builder.Property(a => a.CustomerName)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(a => a.CustomerEmail)
                .IsRequired()
                .HasMaxLength(255);

            builder.Property(a => a.CustomerPhone)
                .IsRequired()
                .HasMaxLength(20);

            // Number of attendees
            builder.Property(a => a.NumberOfAttendees)
                .IsRequired();

            // Appointment Date
            builder.Property(a => a.AppointmentDate)
                .IsRequired();

            // Time Range
            builder.Property(a => a.StartTime)
                .IsRequired();

            builder.Property(a => a.EndTime)
                .IsRequired();

            // Store enums as integers
            builder.Property(a => a.MeetingMode)
                .HasConversion<int>()
                .IsRequired();

            builder.Property(a => a.AppointmentStatus)
                .HasConversion<int>()
                .IsRequired();

            // Optional fields
            builder.Property(a => a.CancellationReason)
                .HasMaxLength(500);

            builder.Property(a => a.BookedAt)
                .IsRequired();

            builder.Property(a => a.CancelledAt)
                .IsRequired(false);

            builder.Property(a => a.CompletedAt)
                .IsRequired(false);

            // Appointment -> User (Many to One)
            builder.HasOne(a => a.User)
                .WithMany(u => u.Appointments)
                .HasForeignKey(a => a.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            // Appointment -> Skill (Many to One)
            builder.HasOne(a => a.Skill)
                .WithMany(s => s.Appointments)
                .HasForeignKey(a => a.SkillId)
                .OnDelete(DeleteBehavior.Restrict);

            // Appointment -> MeetingType (Many to One)
            builder.HasOne(a => a.MeetingType)
                .WithMany(mt => mt.Appointments)
                .HasForeignKey(a => a.MeetingTypeId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}