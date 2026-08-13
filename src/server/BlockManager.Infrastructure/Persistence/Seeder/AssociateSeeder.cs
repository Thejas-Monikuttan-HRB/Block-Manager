using BlockManager.Core.Constants;
using BlockManager.Core.Domains;
using Bogus;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.Globalization;
using System.Text;

namespace BlockManager.Infrastructure.Persistence.Seeders;

public static class AssociateSeeder
{
    private const int RequiredAssociateCount = 50;

    // Development-only password
    private const string AssociatePassword = "Associate@12345";

    // Fake company domain
    private const string CompanyDomain = "taxnova.com";

    public static async Task SeedAsync(
        ApplicationDbContext context,
        UserManager<User> userManager)
    {
        /*
         * Get associates that have already been assigned
         * the Associate Identity role.
         */
        var existingAssociates =
            await userManager.GetUsersInRoleAsync(
                RoleNames.Associate);

        var associatesToCreate =
            RequiredAssociateCount - existingAssociates.Count;

        /*
         * This makes the seeder safe to run repeatedly.
         *
         * If 50 associates already exist, nothing is generated.
         * If only 45 exist, only 5 new associates are generated.
         */
        if (associatesToCreate <= 0)
        {
            return;
        }

        /*
         * Only IDs from the five seeded offices are loaded.
         * Bogus can select only from this list.
         */
        var officeIds = await context.Offices
            .AsNoTracking()
            .Select(office => office.Id)
            .ToListAsync();

        if (officeIds.Count == 0)
        {
            throw new InvalidOperationException(
                "No offices were found. Ensure OfficeSeeder runs " +
                "before AssociateSeeder.");
        }

        /*
         * Optional deterministic seed.
         *
         * Using the same seed makes development data more predictable.
         * The database checks still prevent email duplication.
         */
        Randomizer.Seed = new Random(20260811);

        var associateFaker = new Faker<User>("en_IND")
            .RuleFor(
                user => user.FullName,
                faker => faker.Name.FullName())

            .RuleFor(
                user => user.OfficeId,
                faker => faker.PickRandom(officeIds))

            .RuleFor(
                user => user.IsActive,
                _ => true)

            .RuleFor(
                user => user.CreatedAt,
                _ => DateTime.UtcNow)

            .RuleFor(
                user => user.UpdatedAt,
                _ => null)

            .RuleFor(
                user => user.DeletedAt,
                _ => null)

            .RuleFor(
                user => user.EmailConfirmed,
                _ => true)

            .RuleFor(
                user => user.PhoneNumberConfirmed,
                _ => true)

            .RuleFor(
                user => user.PhoneNumber,
                faker => GenerateIndianPhoneNumber(faker));

        /*
         * Generate and create each user one at a time.
         *
         * UserManager must be used because User inherits
         * from IdentityUser. UserManager generates the password
         * hash, normalized email, normalized username,
         * security stamp, and other Identity values.
         */
        for (var index = 0; index < associatesToCreate; index++)
        {
            var associate = associateFaker.Generate();

            /*
             * Build an email from the generated full name.
             *
             * Example:
             * FullName: Rahul Nair
             * Email: rahul.nair@taxnova.com
             */
            var email = await CreateUniqueEmailAsync(
                associate.FullName,
                userManager);

            associate.Email = email;
            associate.UserName = email;

            var createResult = await userManager.CreateAsync(
                associate,
                AssociatePassword);

            EnsureSucceeded(
                createResult,
                $"creating associate '{email}'");

            var roleResult = await userManager.AddToRoleAsync(
                associate,
                RoleNames.Associate);

            EnsureSucceeded(
                roleResult,
                $"assigning Associate role to '{email}'");
        }
    }

    private static async Task<string> CreateUniqueEmailAsync(
        string fullName,
        UserManager<User> userManager)
    {
        var emailName = ConvertNameToEmailPart(fullName);

        var email = $"{emailName}@{CompanyDomain}";

        var number = 2;

        /*
         * Bogus can generate two employees with the same name.
         *
         * Example:
         * rahul.nair@taxnova.com
         * rahul.nair2@taxnova.com
         * rahul.nair3@taxnova.com
         */
        while (await userManager.FindByEmailAsync(email) is not null)
        {
            email = $"{emailName}{number}@{CompanyDomain}";
            number++;
        }

        return email;
    }

    private static string ConvertNameToEmailPart(
        string fullName)
    {
        /*
         * Normalize removes accents from characters.
         * Spaces and punctuation become dots.
         *
         * Example:
         * "Rahul  Kumar" becomes "rahul.kumar"
         */
        var normalizedName = fullName
            .Normalize(NormalizationForm.FormD);

        var builder = new StringBuilder();

        foreach (var character in normalizedName)
        {
            var unicodeCategory =
                CharUnicodeInfo.GetUnicodeCategory(character);

            if (unicodeCategory ==
                UnicodeCategory.NonSpacingMark)
            {
                continue;
            }

            if (char.IsLetterOrDigit(character))
            {
                builder.Append(
                    char.ToLowerInvariant(character));
            }
            else if (builder.Length > 0 &&
                     builder[^1] != '.')
            {
                builder.Append('.');
            }
        }

        return builder
            .ToString()
            .Trim('.');
    }

    private static string GenerateIndianPhoneNumber(
        Faker faker)
    {
        /*
         * Generates a synthetic ten-digit mobile-style number.
         * First digit is selected from 6, 7, 8, or 9.
         */
        var firstDigit = faker.PickRandom(
            '6',
            '7',
            '8',
            '9');

        var remainingDigits =
            faker.Random.ReplaceNumbers("#########");

        return $"{firstDigit}{remainingDigits}";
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
            result.Errors.Select(
                error => error.Description));

        throw new InvalidOperationException(
            $"An error occurred while {operation}. " +
            $"Errors: {errors}");
    }
}
