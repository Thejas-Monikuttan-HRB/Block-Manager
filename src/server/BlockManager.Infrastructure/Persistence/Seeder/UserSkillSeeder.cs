using Bogus;
using BlockManager.Core.Constants;
using BlockManager.Core.Domains;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace BlockManager.Infrastructure.Persistence.Seeders;

public static class UserSkillSeeder
{
    // Associates must have at least 2 skills.
    private const int MinimumAssociateSkills = 2;

    // Leaders must have at least 4 skills.
    private const int MinimumLeaderSkills = 4;

    // Both Leaders and Associates can have up to 9 skills.
    private const int MaximumSkillsPerUser = 9;

    public static async Task SeedAsync(
        ApplicationDbContext context,
        UserManager<User> userManager)
    {
        /*
         * Retrieve only users assigned to the Leader
         * and Associate Identity roles.
         *
         * Admin is not included, so Admin receives no skills.
         */
        var leaders = await userManager.GetUsersInRoleAsync(
            RoleNames.Leader);

        var associates = await userManager.GetUsersInRoleAsync(
            RoleNames.Associate);

        if (leaders.Count == 0 && associates.Count == 0)
        {
            throw new InvalidOperationException(
                "No Leaders or Associates were found. " +
                "Ensure RoleSeeder, UserSeeder, and AssociateSeeder " +
                "run before UserSkillSeeder.");
        }

        /*
         * Retrieve actual Skill IDs from the Skills table.
         *
         * We never hardcode SkillId values because SQL Server
         * controls the generated IDs.
         */
        var skillIds = await context.Skills
            .AsNoTracking()
            .Select(skill => skill.Id)
            .ToListAsync();

        /*
         * Leaders require at least 4 skills.
         * Therefore, at least 4 skills must exist.
         */
        if (skillIds.Count < MinimumLeaderSkills)
        {
            throw new InvalidOperationException(
                $"At least {MinimumLeaderSkills} skills are required, " +
                $"but only {skillIds.Count} skills were found.");
        }

        /*
         * Load all existing UserSkill mappings from the database.
         *
         * The private UserSkillMapping record gives us a strongly
         * typed representation instead of using dynamic.
         */
        var existingMappings = await context.UserSkills
            .AsNoTracking()
            .Select(userSkill => new UserSkillMapping(
                userSkill.UserId,
                userSkill.SkillId))
            .ToListAsync();

        /*
         * Group mappings by UserId.
         *
         * This makes it easy and efficient to find all skills
         * already assigned to a particular user.
         */
        var assignedSkillsByUser = existingMappings
            .GroupBy(mapping => mapping.UserId)
            .ToDictionary(
                group => group.Key,
                group => group
                    .Select(mapping => mapping.SkillId)
                    .ToHashSet());

        /*
         * Store every existing UserId + SkillId pair.
         *
         * This provides another layer of duplicate protection,
         * in addition to the unique database index.
         */
        var existingCombinations = existingMappings
            .Select(mapping => (
                mapping.UserId,
                mapping.SkillId))
            .ToHashSet();

        /*
         * A fixed random seed makes the generated test data
         * more predictable during development.
         */
        Randomizer.Seed = new Random(20260812);

        var faker = new Faker();

        var userSkillsToInsert = new List<UserSkill>();

        /*
         * Leaders receive between 4 and 9 skills.
         *
         * Leaders already having 4 or more skills are skipped.
         */
        foreach (var leader in leaders)
        {
            AddSkillsForUser(
                user: leader,
                minimumSkillCount: MinimumLeaderSkills,
                maximumSkillCount: MaximumSkillsPerUser,
                allSkillIds: skillIds,
                assignedSkillsByUser: assignedSkillsByUser,
                existingCombinations: existingCombinations,
                userSkillsToInsert: userSkillsToInsert,
                faker: faker);
        }

        /*
         * Associates receive between 2 and 9 skills.
         *
         * Associates already having 2 or more skills are skipped.
         */
        foreach (var associate in associates)
        {
            AddSkillsForUser(
                user: associate,
                minimumSkillCount: MinimumAssociateSkills,
                maximumSkillCount: MaximumSkillsPerUser,
                allSkillIds: skillIds,
                assignedSkillsByUser: assignedSkillsByUser,
                existingCombinations: existingCombinations,
                userSkillsToInsert: userSkillsToInsert,
                faker: faker);
        }

        /*
         * If all Leaders and Associates already satisfy their
         * minimum skill requirements, nothing needs to be saved.
         */
        if (userSkillsToInsert.Count == 0)
        {
            return;
        }

        await context.UserSkills.AddRangeAsync(
            userSkillsToInsert);

        await context.SaveChangesAsync();
    }

    private static void AddSkillsForUser(
        User user,
        int minimumSkillCount,
        int maximumSkillCount,
        IReadOnlyCollection<long> allSkillIds,
        IDictionary<string, HashSet<long>> assignedSkillsByUser,
        HashSet<(string UserId, long SkillId)> existingCombinations,
        ICollection<UserSkill> userSkillsToInsert,
        Faker faker)
    {
        /*
         * Get the skills already assigned to this user.
         *
         * If the user has no mappings, create an empty set.
         */
        if (!assignedSkillsByUser.TryGetValue(
                user.Id,
                out var assignedSkillIds))
        {
            assignedSkillIds = new HashSet<long>();

            assignedSkillsByUser[user.Id] =
                assignedSkillIds;
        }

        /*
         * This is the important restart protection.
         *
         * Leader:
         * Has 4 or more skills → skip forever.
         *
         * Associate:
         * Has 2 or more skills → skip forever.
         *
         * The seeder will not assign additional skills just because
         * the application starts again.
         */
        if (assignedSkillIds.Count >= minimumSkillCount)
        {
            return;
        }

        /*
         * The generated maximum cannot be greater than the number
         * of skills available in the Skills table.
         *
         * You currently have 10 skills, so the maximum remains 9.
         */
        var effectiveMaximumSkillCount = Math.Min(
            maximumSkillCount,
            allSkillIds.Count);

        /*
         * Generate the final target count only when the user is
         * currently below the required minimum.
         *
         * Leader target:    4 to 9
         * Associate target: 2 to 9
         */
        var targetSkillCount = faker.Random.Int(
            minimumSkillCount,
            effectiveMaximumSkillCount);

        /*
         * Example:
         *
         * Associate currently has 1 skill.
         * Generated target is 5.
         * Skills to add = 4.
         */
        var numberOfSkillsToAdd =
            targetSkillCount - assignedSkillIds.Count;

        /*
         * Remove skills already assigned to the user.
         */
        var availableSkillIds = allSkillIds
            .Where(skillId =>
                !assignedSkillIds.Contains(skillId))
            .ToList();

        if (availableSkillIds.Count == 0)
        {
            return;
        }

        /*
         * Make sure we never request more items than the number
         * available in the collection.
         */
        var safeNumberOfSkillsToAdd = Math.Min(
            numberOfSkillsToAdd,
            availableSkillIds.Count);

        /*
         * Bogus selects unique skill IDs from the available list.
         */
        var selectedSkillIds = faker.Random.ListItems(
            availableSkillIds,
            safeNumberOfSkillsToAdd);

        foreach (var skillId in selectedSkillIds)
        {
            var combination = (
                UserId: user.Id,
                SkillId: skillId);

            /*
             * HashSet.Add returns false if the same UserId and
             * SkillId combination already exists.
             */
            if (!existingCombinations.Add(combination))
            {
                continue;
            }

            userSkillsToInsert.Add(
                new UserSkill
                {
                    UserId = user.Id,
                    SkillId = skillId,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = null,
                    DeletedAt = null
                });

            /*
             * Update the in-memory skills for this user so that
             * later processing in the same run remains accurate.
             */
            assignedSkillIds.Add(skillId);
        }
    }

    /*
     * Strongly typed internal model used only by the seeder.
     *
     * This is cleaner and safer than IEnumerable<dynamic>.
     */
    private sealed record UserSkillMapping(
        string UserId,
        long SkillId);
}