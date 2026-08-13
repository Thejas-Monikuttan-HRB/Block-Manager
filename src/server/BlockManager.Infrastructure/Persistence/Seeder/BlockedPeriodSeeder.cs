using BlockManager.Core.Constants;
using BlockManager.Core.Domains;
using BlockManager.Core.Enums;
using Bogus;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace BlockManager.Infrastructure.Persistence.Seeders;



public static class BlockedPeriodSeeder
{
    // Fixed date range for stable synthetic dashboard data.
    private static readonly DateTime StartDate =
        new(2026, 8, 12);

    private static readonly DateTime EndDate =
        new(2026, 8, 21);

    private static readonly TimeSpan WorkStart =
        new(9, 0, 0);

    private static readonly TimeSpan WorkEnd =
        new(18, 0, 0);

    private static readonly TimeSpan LunchDuration =
        TimeSpan.FromHours(1);

    private static readonly TimeSpan AdditionalBreakDuration =
        TimeSpan.FromMinutes(30);

    private const int MinimumAdditionalBreaks = 1;

    private const int MaximumAdditionalBreaks = 3;

    private const int MaximumFullDayLeavesPerDate = 3;

    private const int MaximumHalfDayLeavesPerDate = 5;

    /*
     * Lunch must begin at exactly one of these times.
     *
     * Latest lunch:
     * 14:00 to 15:00
     */
    private static readonly TimeSpan[] LunchStartTimes =
    {
        new(12, 0, 0),
        new(12, 30, 0),
        new(13, 0, 0),
        new(13, 30, 0),
        new(14, 0, 0)
    };

    private static readonly BlockedReason[] AdditionalBreakReasons =
    {
        BlockedReason.Training,
        BlockedReason.TeamMeeting,
        BlockedReason.Personal,
        BlockedReason.Other
    };

    public static async Task SeedAsync(
        ApplicationDbContext context,
        UserManager<User> userManager)
    {
        /*
         * Retrieve Associates only.
         *
         * Admin and Leaders are excluded.
         */
        var associates =
            await userManager.GetUsersInRoleAsync(
                RoleNames.Associate);

        if (associates.Count == 0)
        {
            throw new InvalidOperationException(
                "No Associates were found. Ensure AssociateSeeder " +
                "runs before BlockedPeriodSeeder.");
        }

        /*
         * Find dates that already contain blocked-period data.
         *
         * Once a date has been seeded, the entire date is skipped.
         * This prevents leave and break counts from increasing
         * whenever the API is restarted.
         */
        var alreadySeededDates =
            await context.BlockedPeriods
                .AsNoTracking()
                .Where(blockedPeriod =>
                    blockedPeriod.BlockedDate >= StartDate &&
                    blockedPeriod.BlockedDate <= EndDate)
                .Select(blockedPeriod =>
                    blockedPeriod.BlockedDate.Date)
                .Distinct()
                .ToListAsync();

        var alreadySeededDateSet =
            alreadySeededDates.ToHashSet();

        /*
         * Fixed Bogus seed makes the first generated dataset
         * predictable for every teammate using an empty database.
         */
        Randomizer.Seed = new Random(20260812);

        var faker = new Faker();

        var blockedPeriodsToInsert =
            new List<BlockedPeriod>();

        for (var date = StartDate.Date;
             date <= EndDate.Date;
             date = date.AddDays(1))
        {
            /*
             * Associates have no Sunday availability.
             */
            if (date.DayOfWeek == DayOfWeek.Sunday)
            {
                continue;
            }

            /*
             * Important restart protection:
             *
             * If this date already contains blocked periods,
             * do not generate any additional records for the date.
             */
            if (alreadySeededDateSet.Contains(date))
            {
                continue;
            }

            var periodsForDate =
                CreateBlockedPeriodsForDate(
                    associates,
                    date,
                    faker);

            blockedPeriodsToInsert.AddRange(
                periodsForDate);

            alreadySeededDateSet.Add(date);
        }

        if (blockedPeriodsToInsert.Count == 0)
        {
            return;
        }

        /*
         * Save all newly generated dates together.
         */
        await context.BlockedPeriods.AddRangeAsync(
            blockedPeriodsToInsert);

        await context.SaveChangesAsync();
    }

    private static List<BlockedPeriod>
        CreateBlockedPeriodsForDate(
            IList<User> associates,
            DateTime blockedDate,
            Faker faker)
    {
        var periods =
            new List<BlockedPeriod>();

        /*
         * Randomly determine how many associates are on leave.
         *
         * Full day: 0 to 3
         * Half day: 0 to 5
         */
        var fullDayLeaveCount =
            faker.Random.Int(
                0,
                Math.Min(
                    MaximumFullDayLeavesPerDate,
                    associates.Count));

        /*
         * Randomly select distinct full-day leave associates.
         */
        var fullDayLeaveAssociates =
            faker.Random.ListItems(
                    associates.ToList(),
                    fullDayLeaveCount)
                .ToList();

        var fullDayLeaveUserIds =
            fullDayLeaveAssociates
                .Select(user => user.Id)
                .ToHashSet();

        /*
         * A person on full-day leave cannot also be selected
         * for half-day leave.
         */
        var halfDayCandidates =
            associates
                .Where(user =>
                    !fullDayLeaveUserIds.Contains(user.Id))
                .ToList();

        var halfDayLeaveCount =
            faker.Random.Int(
                0,
                Math.Min(
                    MaximumHalfDayLeavesPerDate,
                    halfDayCandidates.Count));

        var halfDayLeaveAssociates =
            faker.Random.ListItems(
                    halfDayCandidates,
                    halfDayLeaveCount)
                .ToList();

        var halfDayLeaveUserIds =
            halfDayLeaveAssociates
                .Select(user => user.Id)
                .ToHashSet();

        /*
         * Create full-day leave records.
         *
         * Full-day leave blocks the complete availability:
         * 09:00 to 18:00.
         *
         * No lunch or additional breaks are created for these users.
         */
        foreach (var associate in fullDayLeaveAssociates)
        {
            periods.Add(
                CreateBlockedPeriod(
                    userId: associate.Id,
                    blockedDate: blockedDate,
                    startTime: WorkStart,
                    endTime: WorkEnd,
                    reason: BlockedReason.Leave,
                    note: "Full-day leave."));
        }

        /*
         * Process every associate who is not on full-day leave.
         */
        foreach (var associate in associates)
        {
            if (fullDayLeaveUserIds.Contains(
                    associate.Id))
            {
                continue;
            }

            TimePeriod? halfDayLeave = null;

            /*
             * Half-day leave is either:
             *
             * Morning:   09:00 to 13:30
             * Afternoon: 13:30 to 18:00
             *
             * The working day is 9 hours, so each half is 4.5 hours.
             */
            if (halfDayLeaveUserIds.Contains(
                    associate.Id))
            {
                var isMorningLeave =
                    faker.Random.Bool();

                halfDayLeave = isMorningLeave
                    ? new TimePeriod(
                        WorkStart,
                        new TimeSpan(13, 30, 0))
                    : new TimePeriod(
                        new TimeSpan(13, 30, 0),
                        WorkEnd);

                periods.Add(
                    CreateBlockedPeriod(
                        userId: associate.Id,
                        blockedDate: blockedDate,
                        startTime: halfDayLeave.StartTime,
                        endTime: halfDayLeave.EndTime,
                        reason: BlockedReason.Leave,
                        note: isMorningLeave
                            ? "Morning half-day leave."
                            : "Afternoon half-day leave."));
            }

            /*
             * Create exactly one lunch for the portion of the day
             * during which the associate is working.
             */
            var lunchPeriod =
                CreateLunchPeriod(
                    halfDayLeave,
                    faker);

            periods.Add(
                CreateBlockedPeriod(
                    userId: associate.Id,
                    blockedDate: blockedDate,
                    startTime: lunchPeriod.StartTime,
                    endTime: lunchPeriod.EndTime,
                    reason: BlockedReason.LunchBreak,
                    note: "Scheduled one-hour lunch break."));

            /*
             * Create between 1 and 3 additional 30-minute periods.
             *
             * These do not overlap lunch or half-day leave.
             */
            var additionalBreaks =
                CreateAdditionalBreaks(
                    userId: associate.Id,
                    blockedDate: blockedDate,
                    lunchPeriod: lunchPeriod,
                    halfDayLeave: halfDayLeave,
                    faker: faker);

            periods.AddRange(
                additionalBreaks);
        }

        return periods;
    }

    private static TimePeriod CreateLunchPeriod(
        TimePeriod? halfDayLeave,
        Faker faker)
    {
        /*
         * Filter lunch times so lunch cannot overlap
         * a half-day leave.
         */
        var validLunchStartTimes =
            LunchStartTimes
                .Where(lunchStartTime =>
                {
                    var lunchEndTime =
                        lunchStartTime.Add(
                            LunchDuration);

                    if (halfDayLeave is null)
                    {
                        return true;
                    }

                    return !PeriodsOverlap(
                        lunchStartTime,
                        lunchEndTime,
                        halfDayLeave.StartTime,
                        halfDayLeave.EndTime);
                })
                .ToList();

        if (validLunchStartTimes.Count == 0)
        {
            throw new InvalidOperationException(
                "No valid lunch time was available for the " +
                "generated half-day leave.");
        }

        var selectedLunchStart =
            faker.PickRandom(
                validLunchStartTimes);

        return new TimePeriod(
            selectedLunchStart,
            selectedLunchStart.Add(
                LunchDuration));
    }

    private static List<BlockedPeriod>
        CreateAdditionalBreaks(
            string userId,
            DateTime blockedDate,
            TimePeriod lunchPeriod,
            TimePeriod? halfDayLeave,
            Faker faker)
    {
        var blockedPeriods =
            new List<BlockedPeriod>();

        /*
         * Generate all 30-minute boundaries between
         * 09:00 and 18:00.
         *
         * Examples:
         * 09:00 to 09:30
         * 09:30 to 10:00
         * ...
         * 17:30 to 18:00
         */
        var availableStartTimes =
            GenerateThirtyMinuteStartTimes()
                .Where(startTime =>
                {
                    var endTime =
                        startTime.Add(
                            AdditionalBreakDuration);

                    /*
                     * The additional break cannot overlap lunch.
                     */
                    if (PeriodsOverlap(
                            startTime,
                            endTime,
                            lunchPeriod.StartTime,
                            lunchPeriod.EndTime))
                    {
                        return false;
                    }

                    /*
                     * The additional break cannot overlap
                     * half-day leave.
                     */
                    if (halfDayLeave is not null &&
                        PeriodsOverlap(
                            startTime,
                            endTime,
                            halfDayLeave.StartTime,
                            halfDayLeave.EndTime))
                    {
                        return false;
                    }

                    return true;
                })
                .ToList();

        var breakCount =
            faker.Random.Int(
                MinimumAdditionalBreaks,
                MaximumAdditionalBreaks);

        var safeBreakCount =
            Math.Min(
                breakCount,
                availableStartTimes.Count);

        /*
         * ListItems chooses distinct slots, so the additional
         * breaks cannot overlap one another.
         */
        var selectedStartTimes =
            faker.Random.ListItems(
                availableStartTimes,
                safeBreakCount);

        foreach (var startTime in selectedStartTimes)
        {
            var reason =
                faker.PickRandom(
                    AdditionalBreakReasons);

            blockedPeriods.Add(
                CreateBlockedPeriod(
                    userId: userId,
                    blockedDate: blockedDate,
                    startTime: startTime,
                    endTime: startTime.Add(
                        AdditionalBreakDuration),
                    reason: reason,
                    note: CreateNote(reason)));
        }

        return blockedPeriods;
    }

    private static List<TimeSpan>
        GenerateThirtyMinuteStartTimes()
    {
        var startTimes =
            new List<TimeSpan>();

        var currentStartTime =
            WorkStart;

        while (currentStartTime.Add(
                   AdditionalBreakDuration)
               <= WorkEnd)
        {
            startTimes.Add(
                currentStartTime);

            currentStartTime =
                currentStartTime.Add(
                    AdditionalBreakDuration);
        }

        return startTimes;
    }

    private static BlockedPeriod CreateBlockedPeriod(
        string userId,
        DateTime blockedDate,
        TimeSpan startTime,
        TimeSpan endTime,
        BlockedReason reason,
        string note)
    {
        return new BlockedPeriod
        {
            UserId = userId,

            BlockedDate = blockedDate.Date,

            StartTime = startTime,

            EndTime = endTime,

            Reason = reason,

            Note = note,

            CreatedAt = DateTime.UtcNow,

            UpdatedAt = null,

            DeletedAt = null
        };
    }

    private static bool PeriodsOverlap(
        TimeSpan firstStart,
        TimeSpan firstEnd,
        TimeSpan secondStart,
        TimeSpan secondEnd)
    {
        /*
         * Adjacent periods are allowed.
         *
         * Example:
         * 12:00-13:00 and 13:00-13:30 do not overlap.
         */
        return firstStart < secondEnd &&
               secondStart < firstEnd;
    }

    private static string CreateNote(
        BlockedReason reason)
    {
        return reason switch
        {
            BlockedReason.Training =>
                "Internal tax process training.",

            BlockedReason.TeamMeeting =>
                "Scheduled internal team meeting.",

            BlockedReason.Personal =>
                "Personal break.",

            BlockedReason.Other =>
                "Administrative or internal activity.",

            _ =>
                "Scheduled blocked period."
        };
    }

    /*
     * Small internal value type for representing a time range.
     */
    private sealed record TimePeriod(
        TimeSpan StartTime,
        TimeSpan EndTime);
}