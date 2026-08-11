using Microsoft.AspNetCore.Identity;

namespace BlockManager.Core.Domains
{
    public class User : IdentityUser
    {
        public string FullName { get; set; } = string.Empty;

        public long? OfficeId { get; set; }

        public bool IsActive { get; set; } = true;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime? UpdatedAt { get; set; }

        public DateTime? DeletedAt { get; set; }

        public Office? Office { get; set; }

        public ICollection<UserSkill> UserSkills { get; set; } = new List<UserSkill>();

        public ICollection<AssociateAvailability> AssociateAvailabilities { get; set; } = new List<AssociateAvailability>();

        public ICollection<BlockedPeriod> BlockedPeriods { get; set; } = new List<BlockedPeriod>();

        public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();

        public ICollection<Report> Reports { get; set; } = new List<Report>();
    }
}
