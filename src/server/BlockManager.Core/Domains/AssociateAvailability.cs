namespace BlockManager.Core.Domains
{
    public class AssociateAvailability : DomainBase
    {
        public long Id { get; set; }

        public string UserId { get; set; } = string.Empty;

        public DayOfWeek DayOfWeek { get; set; }

        public TimeSpan StartTime { get; set; }

        public TimeSpan EndTime { get; set; }

        public bool IsActive { get; set; } = true;

        public User User { get; set; } = null!;
    }
}
