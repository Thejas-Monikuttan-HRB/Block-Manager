using BlockManager.Core.Domains;
using BlockManager.Core.Enums;
using Microsoft.EntityFrameworkCore;

namespace BlockManager.Infrastructure.Persistence.Seeders;

public static class MeetingTypeSeeder
{
    public static async Task SeedAsync(
        ApplicationDbContext context)
    {
        /*
         * SkillSeeder must run before MeetingTypeSeeder.
         *
         * We retrieve the real database IDs instead of assuming
         * that Skill IDs are 1, 2, 3, and so on.
         */
        var skillsByName = await context.Skills
            .AsNoTracking()
            .ToDictionaryAsync(
                skill => skill.SkillName,
                skill => skill.Id);

        ValidateRequiredSkills(skillsByName);

        var createdAt = DateTime.UtcNow;

        var meetingTypes = new List<MeetingType>
        {
            // =====================================================
            // Skill: Individual Income Tax Filing
            // =====================================================

            new()
            {
                SkillId =
                    skillsByName["Individual Income Tax Filing"],

                Name =
                    "Individual Tax Filing Consultation",

                Description =
                    "An initial consultation for individual taxpayers to review income sources, filing requirements, available deductions, exemptions, declarations, and the supporting information needed to prepare an income tax return.",

                DefaultDurationMinutes = 45,

                DefaultMeetingMode = MeetingMode.Online,

                IsActive = true,

                CreatedAt = createdAt
            },

            new()
            {
                SkillId =
                    skillsByName["Individual Income Tax Filing"],

                Name =
                    "Individual Tax Return Preparation Session",

                Description =
                    "A detailed working session for preparing an individual income tax return after reviewing income statements, deduction evidence, investment declarations, exemption details, and other required filing information.",

                DefaultDurationMinutes = 60,

                DefaultMeetingMode = MeetingMode.Online,

                IsActive = true,

                CreatedAt = createdAt
            },

            // =====================================================
            // Skill: Business Income Tax Filing
            // =====================================================

            new()
            {
                SkillId =
                    skillsByName["Business Income Tax Filing"],

                Name =
                    "Business Tax Filing Consultation",

                Description =
                    "A consultation for businesses to review taxable income, operating expenses, financial records, business structure, deductions, compliance obligations, and information required for filing a business tax return.",

                DefaultDurationMinutes = 60,

                DefaultMeetingMode = MeetingMode.Offline,

                IsActive = true,

                CreatedAt = createdAt
            },

            new()
            {
                SkillId =
                    skillsByName["Business Income Tax Filing"],

                Name =
                    "Business Tax Return Review Meeting",

                Description =
                    "A comprehensive review of a prepared business tax return, including financial statements, declared income, allowable expenses, deductions, supporting schedules, and filing-readiness checks.",

                DefaultDurationMinutes = 90,

                DefaultMeetingMode = MeetingMode.Offline,

                IsActive = true,

                CreatedAt = createdAt
            },

            // =====================================================
            // Skill: Registration and Filing
            // =====================================================

            new()
            {
                SkillId =
                    skillsByName["Registration and Filing"],

                Name =
                    "GST Registration Consultation",

                Description =
                    "A consultation to determine GST registration requirements, review business and identity documents, explain registration responsibilities, and prepare the information required for a GST registration application.",

                DefaultDurationMinutes = 45,

                DefaultMeetingMode = MeetingMode.Online,

                IsActive = true,

                CreatedAt = createdAt
            },

            new()
            {
                SkillId =
                    skillsByName["Registration and Filing"],

                Name =
                    "GST Return Filing Session",

                Description =
                    "A working session to review sales and purchase records, tax liability, input tax credit documents, outward and inward supplies, and supporting information required for preparing a GST return.",

                DefaultDurationMinutes = 60,

                DefaultMeetingMode = MeetingMode.Online,

                IsActive = true,

                CreatedAt = createdAt
            },

            // =====================================================
            // Skill: Tax Deducted at Source
            // =====================================================

            new()
            {
                SkillId =
                    skillsByName["Tax Deducted at Source"],

                Name =
                    "TDS Compliance Consultation",

                Description =
                    "A consultation covering TDS applicability, deduction obligations, deduction rates, payment requirements, filing schedules, supporting records, and common compliance concerns.",

                DefaultDurationMinutes = 45,

                DefaultMeetingMode = MeetingMode.Online,

                IsActive = true,

                CreatedAt = createdAt
            },

            new()
            {
                SkillId =
                    skillsByName["Tax Deducted at Source"],

                Name =
                    "TDS Return Filing Review",

                Description =
                    "A detailed review of TDS calculations, deduction records, challan information, payment details, reporting data, and supporting documents before submitting a TDS return.",

                DefaultDurationMinutes = 60,

                DefaultMeetingMode = MeetingMode.Online,

                IsActive = true,

                CreatedAt = createdAt
            },

            // =====================================================
            // Skill: Advance Tax Planning
            // =====================================================

            new()
            {
                SkillId =
                    skillsByName["Advance Tax Planning"],

                Name =
                    "Advance Tax Planning Consultation",

                Description =
                    "A planning consultation to estimate taxable income, review expected deductions, calculate projected tax liability, and determine advance tax payment obligations for the relevant financial period.",

                DefaultDurationMinutes = 45,

                DefaultMeetingMode = MeetingMode.Online,

                IsActive = true,

                CreatedAt = createdAt
            },

            new()
            {
                SkillId =
                    skillsByName["Advance Tax Planning"],

                Name =
                    "Quarterly Tax Projection Review",

                Description =
                    "A periodic review of actual and projected income, deductions, previous advance tax payments, remaining tax liability, and adjustments required for upcoming payment instalments.",

                DefaultDurationMinutes = 60,

                DefaultMeetingMode = MeetingMode.Online,

                IsActive = true,

                CreatedAt = createdAt
            },

            // =====================================================
            // Skill: Capital Gains Tax Filing
            // =====================================================

            new()
            {
                SkillId =
                    skillsByName["Capital Gains Tax Filing"],

                Name =
                    "Capital Gains Tax Assessment",

                Description =
                    "An assessment of taxable gains arising from property, shares, mutual funds, or other capital assets, including acquisition details, transaction values, holding periods, expenses, and available exemptions.",

                DefaultDurationMinutes = 60,

                DefaultMeetingMode = MeetingMode.Offline,

                IsActive = true,

                CreatedAt = createdAt
            },

            new()
            {
                SkillId =
                    skillsByName["Capital Gains Tax Filing"],

                Name =
                    "Property and Investment Gains Review",

                Description =
                    "A detailed review of property-sale records and investment transactions to determine short-term or long-term capital gains, eligible costs, indexation considerations, and filing documentation.",

                DefaultDurationMinutes = 75,

                DefaultMeetingMode = MeetingMode.Offline,

                IsActive = true,

                CreatedAt = createdAt
            },

            // =====================================================
            // Skill: Tax Audit Assistance
            // =====================================================

            new()
            {
                SkillId =
                    skillsByName["Tax Audit Assistance"],

                Name =
                    "Tax Audit Preparation Meeting",

                Description =
                    "An in-depth preparation meeting to review financial statements, books of accounts, transaction records, reconciliations, compliance requirements, and evidence required for a tax audit.",

                DefaultDurationMinutes = 90,

                DefaultMeetingMode = MeetingMode.Offline,

                IsActive = true,

                CreatedAt = createdAt
            },

            new()
            {
                SkillId =
                    skillsByName["Tax Audit Assistance"],

                Name =
                    "Tax Audit Documentation Review",

                Description =
                    "A focused review of audit schedules, financial documents, transaction evidence, reconciliations, declarations, and supporting records to identify missing or inconsistent audit information.",

                DefaultDurationMinutes = 90,

                DefaultMeetingMode = MeetingMode.Offline,

                IsActive = true,

                CreatedAt = createdAt
            },

            // =====================================================
            // Skill: Payroll Tax Compliance
            // =====================================================

            new()
            {
                SkillId =
                    skillsByName["Payroll Tax Compliance"],

                Name =
                    "Payroll Tax Compliance Consultation",

                Description =
                    "A consultation covering payroll-related tax obligations, employee deductions, employer responsibilities, reporting requirements, payment schedules, and payroll compliance concerns.",

                DefaultDurationMinutes = 60,

                DefaultMeetingMode = MeetingMode.Online,

                IsActive = true,

                CreatedAt = createdAt
            },

            new()
            {
                SkillId =
                    skillsByName["Payroll Tax Compliance"],

                Name =
                    "Employee Tax Deduction Review",

                Description =
                    "A detailed review of employee tax deductions, payroll calculations, declarations, supporting payroll reports, employer contributions, and identified deduction discrepancies.",

                DefaultDurationMinutes = 60,

                DefaultMeetingMode = MeetingMode.Online,

                IsActive = true,

                CreatedAt = createdAt
            },

            // =====================================================
            // Skill: Tax Notice Consultation
            // =====================================================

            new()
            {
                SkillId =
                    skillsByName["Tax Notice Consultation"],

                Name =
                    "Tax Notice Assessment Consultation",

                Description =
                    "A consultation to examine a received tax notice, understand the matters raised, review relevant filing history, and identify the supporting documents and information required for a response.",

                DefaultDurationMinutes = 60,

                DefaultMeetingMode = MeetingMode.Offline,

                IsActive = true,

                CreatedAt = createdAt
            },

            new()
            {
                SkillId =
                    skillsByName["Tax Notice Consultation"],

                Name =
                    "Tax Notice Response Planning Meeting",

                Description =
                    "A planning meeting to organize evidence, review response requirements, identify unresolved filing issues, and prepare an appropriate course of action for responding to a tax notice.",

                DefaultDurationMinutes = 75,

                DefaultMeetingMode = MeetingMode.Offline,

                IsActive = true,

                CreatedAt = createdAt
            },

            // =====================================================
            // Skill: Tax Documentation Review
            // =====================================================

            new()
            {
                SkillId =
                    skillsByName["Tax Documentation Review"],

                Name =
                    "Pre-Filing Tax Document Review",

                Description =
                    "A document verification session covering income statements, declarations, deduction evidence, investment records, financial statements, and other supporting documents before tax filing.",

                DefaultDurationMinutes = 30,

                DefaultMeetingMode = MeetingMode.Online,

                IsActive = true,

                CreatedAt = createdAt
            },

            new()
            {
                SkillId =
                    skillsByName["Tax Documentation Review"],

                Name =
                    "Tax Document Completeness Check",

                Description =
                    "A structured completeness check to identify missing, inconsistent, expired, or unclear tax documents and confirm that the available records are ready for the filing process.",

                DefaultDurationMinutes = 45,

                DefaultMeetingMode = MeetingMode.Online,

                IsActive = true,

                CreatedAt = createdAt
            }
        };

        /*
         * Retrieve meeting types already stored in the database.
         *
         * This keeps the seeder safe to run multiple times.
         */
        var existingMeetingTypes = await context.MeetingTypes
            .ToDictionaryAsync(
                meetingType => meetingType.Name,
                meetingType => meetingType);

        var meetingTypesToInsert =
            new List<MeetingType>();

        foreach (var meetingType in meetingTypes)
        {
            if (!existingMeetingTypes.TryGetValue(
                    meetingType.Name,
                    out var existingMeetingType))
            {
                meetingTypesToInsert.Add(meetingType);

                continue;
            }

            /*
             * Synchronize the required skill and controlled properties
             * if an existing meeting type is found.
             *
             * This is useful when meeting types already existed before
             * the SkillId relationship was introduced.
             */
            existingMeetingType.SkillId =
                meetingType.SkillId;

            existingMeetingType.Description =
                meetingType.Description;

            existingMeetingType.DefaultDurationMinutes =
                meetingType.DefaultDurationMinutes;

            existingMeetingType.DefaultMeetingMode =
                meetingType.DefaultMeetingMode;

            existingMeetingType.IsActive =
                meetingType.IsActive;

            existingMeetingType.UpdatedAt =
                DateTime.UtcNow;
        }

        if (meetingTypesToInsert.Count > 0)
        {
            await context.MeetingTypes.AddRangeAsync(
                meetingTypesToInsert);
        }

        await context.SaveChangesAsync();
    }

    private static void ValidateRequiredSkills(
        IReadOnlyDictionary<string, long> skillsByName)
    {
        var requiredSkillNames = new[]
        {
            "Individual Income Tax Filing",
            "Business Income Tax Filing",
            "Registration and Filing",
            "Tax Deducted at Source",
            "Advance Tax Planning",
            "Capital Gains Tax Filing",
            "Tax Audit Assistance",
            "Payroll Tax Compliance",
            "Tax Notice Consultation",
            "Tax Documentation Review"
        };

        var missingSkillNames = requiredSkillNames
            .Where(skillName =>
                !skillsByName.ContainsKey(skillName))
            .ToList();

        if (missingSkillNames.Count == 0)
        {
            return;
        }

        throw new InvalidOperationException(
            "MeetingTypeSeeder could not find these required skills: " +
            string.Join(", ", missingSkillNames) +
            ". Ensure SkillSeeder runs before MeetingTypeSeeder.");
    }
}