using BlockManager.Core.Domains;
using BlockManager.Core.Enums;
using Microsoft.EntityFrameworkCore;

namespace BlockManager.Infrastructure.Persistence.Seeders;


public static class CapacityThresholdSeeder
{
    public static async Task SeedAsync(
        ApplicationDbContext context)
    {
        if (await context.CapacityThresholds.AnyAsync())
        {
            return;
        }

        var createdAt = DateTime.UtcNow;

        var thresholds = new List<CapacityThreshold>
        {
            new()
            {
                WarningLevel = WarningLevel.VeryLow,
                MinUtilization = 0,
                MaxUtilization = 20,
                Message =
                    "Capacity utilization is very low. Significant unused capacity is available.",
                CreatedAt = createdAt
            },

            new()
            {
                WarningLevel = WarningLevel.Low,
                MinUtilization = 21,
                MaxUtilization = 40,
                Message =
                    "Capacity utilization is low. Additional appointments can be accommodated.",
                CreatedAt = createdAt
            },

            new()
            {
                WarningLevel = WarningLevel.Medium,
                MinUtilization = 41,
                MaxUtilization = 70,
                Message =
                    "Capacity utilization is within the expected operating range.",
                CreatedAt = createdAt
            },

            new()
            {
                WarningLevel = WarningLevel.High,
                MinUtilization = 71,
                MaxUtilization = 90,
                Message =
                    "Capacity utilization is high. Available capacity is becoming limited.",
                CreatedAt = createdAt
            },

            new()
            {
                WarningLevel = WarningLevel.Critical,
                MinUtilization = 91,
                MaxUtilization = 100,
                Message =
                    "Capacity is nearing maximum utilization. Consider workload redistribution or additional staffing.",
                CreatedAt = createdAt
            }
        };

        await context.CapacityThresholds.AddRangeAsync(
            thresholds);

        await context.SaveChangesAsync();
    }
}