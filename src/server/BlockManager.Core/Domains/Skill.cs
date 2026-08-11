namespace BlockManager.Core.Domains
{
    public class Skill : DomainBase
    {
        public long Id { get; set; }

        public string SkillName { get; set; } = string.Empty;

        public string? Description { get; set; }

        public ICollection<UserSkill> UserSkills { get; set; } = new List<UserSkill>();

        public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
    }
}