using BlockManager.Core.Enums;

namespace BlockManager.Core.Domains
{
    public class Report : DomainBase
    {
        public long Id { get; set; }

        public string ReportName { get; set; } = string.Empty;

        public string UserId { get; set; } = string.Empty;

        public long? OfficeId { get; set; }

        public DateTime FromDate { get; set; }

        public DateTime ToDate { get; set; }

        public ReportType ReportType { get; set; }

        public string FilePath { get; set; } = string.Empty;

        public DateTime GeneratedAt { get; set; } = DateTime.UtcNow;

        public User User { get; set; } = null!;

        public Office? Office { get; set; }
    }
}