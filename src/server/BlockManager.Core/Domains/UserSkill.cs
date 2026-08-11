namespace BlockManager.Core.Domains
{
    public class UserSkill : DomainBase
    {
        public long Id { get; set; }

        public string UserId { get; set; } = string.Empty;

        public long SkillId { get; set; }

        public User User { get; set; } = null!;

        public Skill Skill { get; set; } = null!;
    }
}