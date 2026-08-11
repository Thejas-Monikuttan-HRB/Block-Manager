using BlockManager.Core.Enums;

namespace BlockManager.Core.Domains
{
    public class MeetingType : DomainBase
    {
        public long Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public string? Description { get; set; }

        public int DefaultDurationMinutes { get; set; }

        public MeetingMode DefaultMeetingMode { get; set; }

        public bool IsActive { get; set; } = true;

        public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
    }
}