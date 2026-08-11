using BlockManager.Core.Enums;

namespace BlockManager.Core.Domains
{
    public class BlockedPeriod : DomainBase
    {
        public long Id { get; set; }

        public string UserId { get; set; } = string.Empty;

        public DateTime BlockedDate { get; set; }

        public TimeSpan StartTime { get; set; }

        public TimeSpan EndTime { get; set; }

        public BlockedReason Reason { get; set; }

        public string? Note { get; set; }

        public User User { get; set; } = null!;
    }
}
