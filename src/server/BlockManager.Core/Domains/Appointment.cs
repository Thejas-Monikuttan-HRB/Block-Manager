using BlockManager.Core.Enums;

namespace BlockManager.Core.Domains
{
    public class Appointment : DomainBase
    {
        public long Id { get; set; }

        public string UserId { get; set; } = string.Empty;

        public long SkillId { get; set; }

        public long MeetingTypeId { get; set; }

        public string CustomerName { get; set; } = string.Empty;

        public string CustomerEmail { get; set; } = string.Empty;

        public string CustomerPhone { get; set; } = string.Empty;

        public int NumberOfAttendees { get; set; } = 1;

        public DateTime AppointmentDate { get; set; }

        public TimeSpan StartTime { get; set; }

        public TimeSpan EndTime { get; set; }

        public MeetingMode MeetingMode { get; set; }

        public AppointmentStatus AppointmentStatus { get; set; } = AppointmentStatus.Scheduled;

        public string? CancellationReason { get; set; }

        public DateTime BookedAt { get; set; } = DateTime.UtcNow;

        public DateTime? CancelledAt { get; set; }

        public DateTime? CompletedAt { get; set; }

        public User User { get; set; } = null!;

        public Skill Skill { get; set; } = null!;

        public MeetingType MeetingType { get; set; } = null!;
    }
}