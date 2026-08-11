using BlockManager.Core.Enums;

namespace BlockManager.Core.Domains
{
    public class CapacityThreshold : DomainBase
    {
        public long Id { get; set; }

        public WarningLevel WarningLevel { get; set; }

        public decimal MinUtilization { get; set; }

        public decimal MaxUtilization { get; set; }

        public string Message { get; set; } = string.Empty;
    }
}