using BlockManager.Core.Domains;

using Microsoft.EntityFrameworkCore;

namespace BlockManager.Infrastructure.Persistence.Seeders;

public static class OfficeSeeder
{
    public static async Task SeedAsync(ApplicationDbContext context)
    {
        // Prevent inserting the same offices every time the application starts
        if (await context.Offices.AnyAsync())
        {
            return;
        }

        // Use the same creation time for all initial office records
        var createdAt = DateTime.UtcNow;

        var offices = new List<Office>
        {
            new()
            {
                OfficeName = "Chennai Tax Advisory Center",
                City = "Chennai",
                Address = "DLF IT Park, Mount Poonamallee Road, Nandambakkam, Chennai, Tamil Nadu - 600089, Opposite Chennai Trade Centre",
                IsActive = true,
                CreatedAt = createdAt
            },

            new()
            {
                OfficeName = "Chennai Corporate Tax Hub",
                City = "Chennai",
                Address = "Olympia Technology Park, SIDCO Industrial Estate, Guindy, Chennai, Tamil Nadu - 600032, Near Kathipara Junction",
                IsActive = true,
                CreatedAt = createdAt
            },

            new()
            {
                OfficeName = "Bengaluru Tax Compliance Center",
                City = "Bengaluru",
                Address = "Manyata Embassy Business Park, Nagawara, Outer Ring Road, Bengaluru, Karnataka - 560045, Near Elements Mall",
                IsActive = true,
                CreatedAt = createdAt
            },

            new()
            {
                OfficeName = "Bengaluru GST Services Office",
                City = "Bengaluru",
                Address = "Prestige Tech Park, Marathahalli-Sarjapur Ring Road, Kadubeesanahalli, Bengaluru, Karnataka - 560103, Near Intel Campus",
                IsActive = true,
                CreatedAt = createdAt
            },

            new()
            {
                OfficeName = "Hyderabad Tax Filing Support Center",
                City = "Hyderabad",
                Address = "Salarpuria Sattva Knowledge City, Madhapur, HITEC City, Hyderabad, Telangana - 500081, Near IKEA Hyderabad",
                IsActive = true,
                CreatedAt = createdAt
            }
        };

        await context.Offices.AddRangeAsync(offices);

        await context.SaveChangesAsync();
    }
}
