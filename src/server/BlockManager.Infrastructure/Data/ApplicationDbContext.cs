using BlockManager.Core.Domains;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options): IdentityDbContext<User>(options)
{
    public DbSet<Office> Offices { get; set; }

    public DbSet<Skill> Skills { get; set; }

    public DbSet<UserSkill> UserSkills { get; set; }

    public DbSet<AssociateAvailability> AssociateAvailabilities { get; set; }

    public DbSet<BlockedPeriod> BlockedPeriods { get; set; }

    public DbSet<Appointment> Appointments { get; set; }

    public DbSet<MeetingType> MeetingTypes { get; set; }

    public DbSet<Report> Reports { get; set; }

    public DbSet<CapacityThreshold> CapacityThresholds { get; set; }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.ApplyConfigurationsFromAssembly(
            typeof(ApplicationDbContext).Assembly);
    }
}