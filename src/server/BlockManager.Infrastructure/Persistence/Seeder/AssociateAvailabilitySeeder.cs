using BlockManager.Core.Constants;
using BlockManager.Core.Domains;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace BlockManager.Infrastructure.Persistence.Seeders;


public static class AssociateAvailabilitySeeder
{
    private static readonly DayOfWeek[] WorkingDays =
    {
        DayOfWeek.Monday,
        DayOfWeek.Tuesday,
        DayOfWeek.Wednesday,
        DayOfWeek.Thursday,
        DayOfWeek.Friday,
        DayOfWeek.Saturday
    };

    private static readonly TimeSpan StartTime =
        new(9, 0, 0);

    private static readonly TimeSpan EndTime =
        new(18, 0, 0);

    public static async Task SeedAsync(
        ApplicationDbContext context,
        UserManager<User> userManager)
    {
        var associates =
            await userManager.GetUsersInRoleAsync(
                RoleNames.Associate);

        if (associates.Count == 0)
        {
            throw new InvalidOperationException(
                "No associates found. Run AssociateSeeder first.");
        }

        var existingAvailabilities =
            await context.AssociateAvailabilities
                .AsNoTracking()
                .Select(a => new
                {
                    a.UserId,
                    a.DayOfWeek
                })
                .ToListAsync();

        var existingAvailabilitySet =
            existingAvailabilities
                .Select(a => (a.UserId, a.DayOfWeek))
                .ToHashSet();

        var availabilitiesToInsert =
            new List<AssociateAvailability>();

        foreach (var associate in associates)
        {
            foreach (var day in WorkingDays)
            {
                var key = (associate.Id, day);

                if (existingAvailabilitySet.Contains(key))
                {
                    continue;
                }

                availabilitiesToInsert.Add(
                    new AssociateAvailability
                    {
                        UserId = associate.Id,

                        DayOfWeek = day,

                        StartTime = StartTime,

                        EndTime = EndTime,

                        IsActive = true,

                        CreatedAt = DateTime.UtcNow
                    });
            }
        }

        if (availabilitiesToInsert.Count == 0)
        {
            return;
        }

        await context.AssociateAvailabilities
            .AddRangeAsync(availabilitiesToInsert);

        await context.SaveChangesAsync();
    }
}