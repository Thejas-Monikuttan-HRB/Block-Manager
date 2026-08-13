using BlockManager.Core.Constants;
using Microsoft.AspNetCore.Identity;

namespace BlockManager.Infrastructure.Persistence.Seeders;

public static class RoleSeeder
{
    public static async Task SeedAsync(
        RoleManager<IdentityRole> roleManager)
    {
        var roleNames = new[]
        {
            RoleNames.Admin,
            RoleNames.Leader,
            RoleNames.Associate
        };

        foreach (var roleName in roleNames)
        {
            if (await roleManager.RoleExistsAsync(roleName))
            {
                continue;
            }

            var result = await roleManager.CreateAsync(
                new IdentityRole(roleName));

            EnsureSucceeded(
                result,
                $"creating role '{roleName}'");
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
}