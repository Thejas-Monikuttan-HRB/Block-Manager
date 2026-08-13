using BlockManager.Core.Constants;
using BlockManager.Core.Domains;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace BlockManager.Infrastructure.Persistence.Seeders;

public static class UserSeeder
{
    private const string AdminPassword = "Admin@12345";
    private const string LeaderPassword = "Leader@12345";

    public static async Task SeedAsync(
        ApplicationDbContext context,
        UserManager<User> userManager)
    {
        await SeedAdminAsync(userManager);

        await SeedLeadersAsync(context, userManager);
    }

    private static async Task SeedAdminAsync(
        UserManager<User> userManager)
    {
        const string adminEmail = "admin@taxnova.com";

        var admin = await userManager.FindByEmailAsync(adminEmail);

        if (admin is null)
        {
            admin = new User
            {
                FullName = "System Administrator",

                UserName = adminEmail,
                Email = adminEmail,
                EmailConfirmed = true,

                // Admin can access the overall system,
                // so the admin is not assigned to one office.
                OfficeId = null,

                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            var createResult = await userManager.CreateAsync(
                admin,
                AdminPassword);

            EnsureSucceeded(
                createResult,
                $"creating admin '{adminEmail}'");
        }

        // Add the role if it is missing.
        if (!await userManager.IsInRoleAsync(
                admin,
                RoleNames.Admin))
        {
            var roleResult = await userManager.AddToRoleAsync(
                admin,
                RoleNames.Admin);

            EnsureSucceeded(
                roleResult,
                $"assigning Admin role to '{adminEmail}'");
        }
    }

    private static async Task SeedLeadersAsync(
        ApplicationDbContext context,
        UserManager<User> userManager)
    {
        /*
         * Read the IDs generated for the seeded offices.
         *
         * We should not write OfficeId = 1, OfficeId = 2, etc.
         * because database-generated IDs are not guaranteed.
         */
        var officeIdsByName = await context.Offices
            .AsNoTracking()
            .ToDictionaryAsync(
                office => office.OfficeName,
                office => office.Id);

        var leaders = new[]
        {
            // Chennai Tax Advisory Center

            new LeaderSeedData(
                FullName: "Ananya Iyer",
                Email: "ananya.iyer@taxnova.com",
                PhoneNumber: "9000001001",
                OfficeName: "Chennai Tax Advisory Center"),

            new LeaderSeedData(
                FullName: "Karthik Raman",
                Email: "karthik.raman@taxnova.com",
                PhoneNumber: "9000001002",
                OfficeName: "Chennai Tax Advisory Center"),

            // Chennai Corporate Tax Hub

            new LeaderSeedData(
                FullName: "Meera Krishnan",
                Email: "meera.krishnan@taxnova.com",
                PhoneNumber: "9000001003",
                OfficeName: "Chennai Corporate Tax Hub"),

            new LeaderSeedData(
                FullName: "Arjun Narayanan",
                Email: "arjun.narayanan@taxnova.com",
                PhoneNumber: "9000001004",
                OfficeName: "Chennai Corporate Tax Hub"),

            // Bengaluru Tax Compliance Center

            new LeaderSeedData(
                FullName: "Kavya Rao",
                Email: "kavya.rao@taxnova.com",
                PhoneNumber: "9000001005",
                OfficeName: "Bengaluru Tax Compliance Center"),

            new LeaderSeedData(
                FullName: "Rohan Shetty",
                Email: "rohan.shetty@taxnova.com",
                PhoneNumber: "9000001006",
                OfficeName: "Bengaluru Tax Compliance Center"),

            // Bengaluru GST Services Office

            new LeaderSeedData(
                FullName: "Nandini Prakash",
                Email: "nandini.prakash@taxnova.com",
                PhoneNumber: "9000001007",
                OfficeName: "Bengaluru GST Services Office"),

            new LeaderSeedData(
                FullName: "Vikram Kulkarni",
                Email: "vikram.kulkarni@taxnova.com",
                PhoneNumber: "9000001008",
                OfficeName: "Bengaluru GST Services Office"),

            // Hyderabad Tax Filing Support Center

            new LeaderSeedData(
                FullName: "Sneha Reddy",
                Email: "sneha.reddy@taxnova.com",
                PhoneNumber: "9000001009",
                OfficeName: "Hyderabad Tax Filing Support Center"),

            new LeaderSeedData(
                FullName: "Aditya Varma",
                Email: "aditya.varma@taxnova.com",
                PhoneNumber: "9000001010",
                OfficeName: "Hyderabad Tax Filing Support Center")
        };

        foreach (var leaderData in leaders)
        {
            if (!officeIdsByName.TryGetValue(
                    leaderData.OfficeName,
                    out var officeId))
            {
                throw new InvalidOperationException(
                    $"Office '{leaderData.OfficeName}' was not found. " +
                    "Ensure OfficeSeeder runs before UserSeeder.");
            }

            var leader = await userManager.FindByEmailAsync(
                leaderData.Email);

            if (leader is null)
            {
                leader = new User
                {
                    FullName = leaderData.FullName,

                    UserName = leaderData.Email,
                    Email = leaderData.Email,
                    EmailConfirmed = true,

                    PhoneNumber = leaderData.PhoneNumber,
                    PhoneNumberConfirmed = true,

                    OfficeId = officeId,

                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                };

                var createResult = await userManager.CreateAsync(
                    leader,
                    LeaderPassword);

                EnsureSucceeded(
                    createResult,
                    $"creating leader '{leaderData.Email}'");
            }
            else
            {
                /*
                 * Keep the leader's office assignment synchronized
                 * with the fixed seed definition.
                 */
                var requiresUpdate =
                    leader.OfficeId != officeId ||
                    leader.FullName != leaderData.FullName ||
                    leader.PhoneNumber != leaderData.PhoneNumber;

                if (requiresUpdate)
                {
                    leader.FullName = leaderData.FullName;
                    leader.PhoneNumber = leaderData.PhoneNumber;
                    leader.OfficeId = officeId;
                    leader.IsActive = true;
                    leader.UpdatedAt = DateTime.UtcNow;

                    var updateResult =
                        await userManager.UpdateAsync(leader);

                    EnsureSucceeded(
                        updateResult,
                        $"updating leader '{leaderData.Email}'");
                }
            }

            if (!await userManager.IsInRoleAsync(
                    leader,
                    RoleNames.Leader))
            {
                var roleResult =
                    await userManager.AddToRoleAsync(
                        leader,
                        RoleNames.Leader);

                EnsureSucceeded(
                    roleResult,
                    $"assigning Leader role to '{leaderData.Email}'");
            }
        }
    }

    private static void EnsureSucceeded(
        IdentityResult result,
        string operation)
    {
        if (result.Succeeded)
        {
            return;
        }

        var errors = string.Join(
            ", ",
            result.Errors.Select(error => error.Description));

        throw new InvalidOperationException(
            $"An error occurred while {operation}. Errors: {errors}");
    }

    private sealed record LeaderSeedData(
        string FullName,
        string Email,
        string PhoneNumber,
        string OfficeName);
}
