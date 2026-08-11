namespace BlockManager.Core.Domains
{
    public class Office : DomainBase
    {
        public long Id { get; set; }

        public string OfficeName { get; set; } = string.Empty;

        public string City { get; set; } = string.Empty;

        public string Address { get; set; } = string.Empty;

        public bool IsActive { get; set; } = true;

        public ICollection<User> Users { get; set; } = new List<User>();

        public ICollection<Report> Reports { get; set; } = new List<Report>();
    }
}