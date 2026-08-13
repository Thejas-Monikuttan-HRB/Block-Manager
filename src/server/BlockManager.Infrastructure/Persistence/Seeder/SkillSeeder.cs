using BlockManager.Core.Domains;

using Microsoft.EntityFrameworkCore;

namespace BlockManager.Infrastructure.Persistence.Seeders;


public static class SkillSeeder
{
    public static async Task SeedAsync(ApplicationDbContext context)
    {
        var createdAt = DateTime.UtcNow;

        var skills = new List<Skill>
        {
            new()
            {
                SkillName = "Individual Income Tax Filing",
                Description = "Preparation and filing of income tax returns for individual taxpayers.",
                CreatedAt = createdAt
            },

            new()
            {
                SkillName = "Business Income Tax Filing",
                Description = "Preparation and filing of tax returns for businesses and organizations.",
                CreatedAt = createdAt
            },

            new()
            {
                SkillName = "Registration and Filing",
                Description = "Assistance with GST registration, return preparation, and filing.",
                CreatedAt = createdAt
            },

            new()
            {
                SkillName = "Tax Deducted at Source",
                Description = "Support for TDS calculation, return filing, and related compliance.",
                CreatedAt = createdAt
            },

            new()
            {
                SkillName = "Advance Tax Planning",
                Description = "Guidance on advance tax estimation, planning, and payment requirements.",
                CreatedAt = createdAt
            },

            new()
            {
                SkillName = "Capital Gains Tax Filing",
                Description = "Tax filing support for gains from shares, property, and other capital assets.",
                CreatedAt = createdAt
            },

            new()
            {
                SkillName = "Tax Audit Assistance",
                Description = "Preparation and assistance for tax audits and supporting documentation.",
                CreatedAt = createdAt
            },

            new()
            {
                SkillName = "Payroll Tax Compliance",
                Description = "Support for payroll-related tax calculations, deductions, and compliance.",
                CreatedAt = createdAt
            },

            new()
            {
                SkillName = "Tax Notice Consultation",
                Description = "Review and consultation for income tax notices and compliance queries.",
                CreatedAt = createdAt
            },

            new()
            {
                SkillName = "Tax Documentation Review",
                Description = "Review of financial statements, deductions, declarations, and tax documents before filing.",
                CreatedAt = createdAt
            }
        };

        // Get the names of skills that already exist in the database
        var existingSkillNames = await context.Skills
            .Select(skill => skill.SkillName)
            .ToListAsync();

        // Insert only skills that are not already present
        var skillsToInsert = skills
            .Where(skill => !existingSkillNames.Contains(skill.SkillName))
            .ToList();

        if (skillsToInsert.Count == 0)
        {
            return;
        }

        await context.Skills.AddRangeAsync(skillsToInsert);

        await context.SaveChangesAsync();
    }
}

