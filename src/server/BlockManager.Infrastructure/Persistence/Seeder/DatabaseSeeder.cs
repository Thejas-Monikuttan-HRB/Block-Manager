

using BlockManager.Core.Domains;
using Microsoft.AspNetCore.Identity;


namespace BlockManager.Infrastructure.Persistence.Seeders;



public static class DatabaseSeeder
{
    public static async Task SeedAsync(
        ApplicationDbContext context,
        UserManager<User> userManager,
        RoleManager<IdentityRole> roleManager)
    {
        // Master data seeders
        await OfficeSeeder.SeedAsync(context);
        await SkillSeeder.SeedAsync(context);
        await MeetingTypeSeeder.SeedAsync(context);

        await RoleSeeder.SeedAsync(roleManager);

        await UserSeeder.SeedAsync(context, userManager);

        await AssociateSeeder.SeedAsync(context, userManager);

        // Bogus-generated UserSkill mappings
        await UserSkillSeeder.SeedAsync(context,userManager);

        await AssociateAvailabilitySeeder.SeedAsync(context,userManager);

        await BlockedPeriodSeeder.SeedAsync(context, userManager);

        await AssociateSeeder.SeedAsync(context,userManager);

        await AppointmentSeeder.SeedAsync(context,userManager);


        // await CapacityThresholdSeeder.SeedAsync(context);

        // Bogus-based dependent data must come after master data:
        // await UserSeeder.SeedAsync(context);
        // await UserSkillSeeder.SeedAsync(context);
        // 
        // await BlockedPeriodSeeder.SeedAsync(context);
        // await AppointmentSeeder.SeedAsync(context);
        // await ReportSeeder.SeedAsync(context);
    }
}