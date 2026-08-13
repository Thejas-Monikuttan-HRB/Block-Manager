using System.Globalization;
using System.Text;
using Bogus;
using BlockManager.Core.Constants;
using BlockManager.Core.Domains;
using BlockManager.Core.Enums;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace BlockManager.Infrastructure.Persistence.Seeders;

public static class AppointmentSeeder
{
    private static readonly DateTime StartDate =
        new(2026, 8, 12);

    private static readonly DateTime EndDate =
        new(2026, 8, 21);

    private static readonly TimeSpan SlotInterval =
        TimeSpan.FromMinutes(30);

    private const int MinimumAppointmentsPerDay = 0;
    private const int MaximumAppointmentsPerDay = 5;

    private const int MaximumAttendees = 300;

    private const int MaximumSlotAttempts = 40;

    private static readonly string[] CancellationReasons =
    {
        "Customer requested cancellation.",
        "Required tax documents were unavailable.",
        "Customer requested a different appointment date.",
        "Customer was unable to attend.",
        "Duplicate appointment request.",
        "The requested tax service was no longer required.",
        "Customer provided incomplete filing information."
    };

    public static async Task SeedAsync(
        ApplicationDbContext context,
        UserManager<User> userManager)
    {
        /*
         * Freeze the dataset after the first successful run.
         *
         * If appointments already exist in the configured date range,
         * the seeder does not generate any additional appointments.
         */
        var appointmentsAlreadyExist =
            await context.Appointments.AnyAsync(
                appointment =>
                    appointment.AppointmentDate >= StartDate &&
                    appointment.AppointmentDate <= EndDate);

        if (appointmentsAlreadyExist)
        {
            return;
        }

        /*
         * Only Associates receive appointments.
         */
        var associates =
            await userManager.GetUsersInRoleAsync(
                RoleNames.Associate);

        if (associates.Count == 0)
        {
            throw new InvalidOperationException(
                "No Associates were found. Run AssociateSeeder first.");
        }

        /*
         * Every MeetingType must already contain a valid SkillId.
         */
        var meetingTypes =
            await context.MeetingTypes
                .AsNoTracking()
                .Where(meetingType =>
                    meetingType.IsActive)
                .ToListAsync();

        if (meetingTypes.Count == 0)
        {
            throw new InvalidOperationException(
                "No active MeetingTypes were found.");
        }

        /*
         * Load UserSkill mappings.
         *
         * These mappings determine which MeetingTypes each
         * associate is qualified to handle.
         */
        var userSkillMappings =
            await context.UserSkills
                .AsNoTracking()
                .Select(userSkill =>
                    new UserSkillData(
                        userSkill.UserId,
                        userSkill.SkillId))
                .ToListAsync();

        var skillIdsByUser =
            userSkillMappings
                .GroupBy(mapping =>
                    mapping.UserId)
                .ToDictionary(
                    group => group.Key,
                    group => group
                        .Select(mapping =>
                            mapping.SkillId)
                        .ToHashSet());

        /*
         * Load active recurring availability.
         */
        var availabilities =
            await context.AssociateAvailabilities
                .AsNoTracking()
                .Where(availability =>
                    availability.IsActive)
                .Select(availability =>
                    new AvailabilityData(
                        availability.UserId,
                        availability.DayOfWeek,
                        availability.StartTime,
                        availability.EndTime))
                .ToListAsync();

        var availabilityByUserAndDay =
            availabilities.ToDictionary(
                availability => (
                    availability.UserId,
                    availability.DayOfWeek));

        /*
         * Load lunch, leave, training, meeting, personal,
         * and other blocked periods.
         */
        var blockedPeriods =
            await context.BlockedPeriods
                .AsNoTracking()
                .Where(blockedPeriod =>
                    blockedPeriod.BlockedDate >= StartDate &&
                    blockedPeriod.BlockedDate <= EndDate)
                .Select(blockedPeriod =>
                    new BlockedPeriodData(
                        blockedPeriod.UserId,
                        blockedPeriod.BlockedDate.Date,
                        blockedPeriod.StartTime,
                        blockedPeriod.EndTime))
                .ToListAsync();

        var blockedPeriodsByUserAndDate =
            blockedPeriods
                .GroupBy(blockedPeriod => (
                    blockedPeriod.UserId,
                    blockedPeriod.BlockedDate))
                .ToDictionary(
                    group => group.Key,
                    group => group.ToList());

        /*
         * Fixed Bogus seed makes initial data predictable
         * for teammates using an empty database.
         */
        Randomizer.Seed =
            new Random(20260812);

        var faker = new Faker("en");

        var appointmentsToInsert =
            new List<Appointment>();

        /*
         * Stores appointments generated during this run.
         *
         * This is necessary because the appointments are not saved
         * until all generation is complete.
         */
        var generatedAppointmentsByUserAndDate =
            new Dictionary<
                (string UserId, DateTime Date),
                List<TimePeriod>>();

        var customerSequence = 1;

        foreach (var associate in associates)
        {
            /*
             * Skip associates without assigned skills.
             */
            if (!skillIdsByUser.TryGetValue(
                    associate.Id,
                    out var associateSkillIds))
            {
                continue;
            }

            /*
             * Select only MeetingTypes whose required SkillId
             * belongs to this associate.
             *
             * No name matching is used.
             */
            var eligibleMeetingTypes =
                meetingTypes
                    .Where(meetingType =>
                        associateSkillIds.Contains(
                            meetingType.SkillId))
                    .ToList();

            if (eligibleMeetingTypes.Count == 0)
            {
                continue;
            }

            for (var date = StartDate.Date;
                 date <= EndDate.Date;
                 date = date.AddDays(1))
            {
                /*
                 * Sunday has no availability.
                 */
                if (date.DayOfWeek == DayOfWeek.Sunday)
                {
                    continue;
                }

                var availabilityKey = (
                    associate.Id,
                    date.DayOfWeek);

                if (!availabilityByUserAndDay.TryGetValue(
                        availabilityKey,
                        out var availability))
                {
                    continue;
                }

                var dayKey = (
                    UserId: associate.Id,
                    Date: date);

                var blockedPeriodsForDay =
                    blockedPeriodsByUserAndDate.GetValueOrDefault(
                        dayKey,
                        new List<BlockedPeriodData>());

                /*
                 * If one blocked period covers the complete
                 * availability, the associate is on full-day leave.
                 */
                var completeDayIsBlocked =
                    blockedPeriodsForDay.Any(
                        blockedPeriod =>
                            blockedPeriod.StartTime
                                <= availability.StartTime &&
                            blockedPeriod.EndTime
                                >= availability.EndTime);

                if (completeDayIsBlocked)
                {
                    continue;
                }

                if (!generatedAppointmentsByUserAndDate.TryGetValue(
                        dayKey,
                        out var generatedAppointments))
                {
                    generatedAppointments =
                        new List<TimePeriod>();

                    generatedAppointmentsByUserAndDate[dayKey] =
                        generatedAppointments;
                }

                /*
                 * Allow some empty or lighter days.
                 */
                var desiredAppointmentCount =
                    faker.Random.Int(
                        MinimumAppointmentsPerDay,
                        MaximumAppointmentsPerDay);

                for (var appointmentIndex = 0;
                     appointmentIndex < desiredAppointmentCount;
                     appointmentIndex++)
                {
                    var appointment =
                        TryCreateAppointment(
                            associate,
                            date,
                            availability,
                            blockedPeriodsForDay,
                            generatedAppointments,
                            eligibleMeetingTypes,
                            faker,
                            customerSequence);

                    /*
                     * No further valid slot was available.
                     */
                    if (appointment is null)
                    {
                        break;
                    }

                    appointmentsToInsert.Add(
                        appointment);

                    generatedAppointments.Add(
                        new TimePeriod(
                            appointment.StartTime,
                            appointment.EndTime));

                    customerSequence++;
                }
            }
        }

        if (appointmentsToInsert.Count == 0)
        {
            throw new InvalidOperationException(
                "No appointments could be generated. Check " +
                "MeetingType.SkillId, UserSkills, availability, " +
                "and blocked-period data.");
        }

        await context.Appointments.AddRangeAsync(
            appointmentsToInsert);

        await context.SaveChangesAsync();
    }

    private static Appointment? TryCreateAppointment(
        User associate,
        DateTime appointmentDate,
        AvailabilityData availability,
        IReadOnlyCollection<BlockedPeriodData> blockedPeriods,
        IReadOnlyCollection<TimePeriod> generatedAppointments,
        IReadOnlyCollection<MeetingType> eligibleMeetingTypes,
        Faker faker,
        int customerSequence)
    {
        for (var attempt = 0;
             attempt < MaximumSlotAttempts;
             attempt++)
        {
            MeetingType meetingType =
                faker.PickRandom<MeetingType>(eligibleMeetingTypes);

            var attendeeCount =
                GenerateAttendeeCount(
                    faker);

            var durationMinutes =
                CalculateDurationMinutes(
                    meetingType.DefaultDurationMinutes,
                    attendeeCount);

            var duration =
                TimeSpan.FromMinutes(
                    durationMinutes);

            var possibleStartTimes =
                GeneratePossibleStartTimes(
                    availability.StartTime,
                    availability.EndTime,
                    duration);

            if (possibleStartTimes.Count == 0)
            {
                continue;
            }

            var startTime =
                faker.PickRandom(
                    possibleStartTimes);

            var endTime =
                startTime.Add(
                    duration);

            /*
             * Prevent overlap with lunch, leave, training,
             * team meetings, personal breaks, and other blocks.
             */
            var overlapsBlockedPeriod =
                blockedPeriods.Any(
                    blockedPeriod =>
                        PeriodsOverlap(
                            startTime,
                            endTime,
                            blockedPeriod.StartTime,
                            blockedPeriod.EndTime));

            if (overlapsBlockedPeriod)
            {
                continue;
            }

            /*
             * Prevent overlap with another appointment
             * for the same associate and date.
             */
            var overlapsAppointment =
                generatedAppointments.Any(
                    appointment =>
                        PeriodsOverlap(
                            startTime,
                            endTime,
                            appointment.StartTime,
                            appointment.EndTime));

            if (overlapsAppointment)
            {
                continue;
            }

            var customerName =
                faker.Name.FullName();

            var customerEmail =
                CreateCustomerEmail(
                    customerName,
                    customerSequence);

            var customerPhone =
                GenerateIndianPhoneNumber(
                    faker);

            var appointmentStartDateTime =
                appointmentDate.Date.Add(
                    startTime);

            var appointmentEndDateTime =
                appointmentDate.Date.Add(
                    endTime);

            var bookedAt =
                GenerateBookedAt(
                    appointmentStartDateTime,
                    faker);

            var status =
                GenerateStatus(
                    appointmentStartDateTime,
                    faker);

            string? cancellationReason = null;
            DateTime? cancelledAt = null;
            DateTime? completedAt = null;

            if (status ==
                AppointmentStatus.Cancelled)
            {
                cancellationReason =
                    faker.PickRandom(
                        CancellationReasons);

                cancelledAt =
                    GenerateCancelledAt(
                        bookedAt,
                        appointmentStartDateTime,
                        faker);
            }
            else if (status ==
                     AppointmentStatus.Completed)
            {
                completedAt =
                    appointmentEndDateTime;
            }

            return new Appointment
            {
                UserId = associate.Id,

                MeetingTypeId =
                    meetingType.Id,

                CustomerName =
                    customerName,

                CustomerEmail =
                    customerEmail,

                CustomerPhone =
                    customerPhone,

                NumberOfAttendees =
                    attendeeCount,

                AppointmentDate =
                    appointmentDate.Date,

                StartTime =
                    startTime,

                EndTime =
                    endTime,

                /*
                 * Use the default mode supplied by MeetingType.
                 */
                MeetingMode =
                    meetingType.DefaultMeetingMode,

                AppointmentStatus =
                    status,

                CancellationReason =
                    cancellationReason,

                BookedAt =
                    bookedAt,

                CancelledAt =
                    cancelledAt,

                CompletedAt =
                    completedAt,

                CreatedAt =
                    bookedAt,

                UpdatedAt =
                    cancelledAt ?? completedAt,

                DeletedAt =
                    null
            };
        }

        return null;
    }

    private static int GenerateAttendeeCount(
        Faker faker)
    {
        /*
         * Weighted distribution:
         *
         * 55% → 1 to 10
         * 25% → 11 to 50
         * 15% → 51 to 199
         *  5% → 200 to 300
         */
        var selection =
            faker.Random.Int(1, 100);

        if (selection <= 55)
        {
            return faker.Random.Int(
                1,
                10);
        }

        if (selection <= 80)
        {
            return faker.Random.Int(
                11,
                50);
        }

        if (selection <= 95)
        {
            return faker.Random.Int(
                51,
                199);
        }

        return faker.Random.Int(
            200,
            MaximumAttendees);
    }

    private static int CalculateDurationMinutes(
        int defaultDurationMinutes,
        int attendeeCount)
    {
        decimal multiplier =
            attendeeCount switch
            {
                >= 200 and <= 300 => 1.75m,

                >= 51 and <= 199 => 1.50m,

                >= 11 and <= 50 => 1.25m,

                _ => 1.00m
            };

        var calculatedDuration =
            defaultDurationMinutes *
            multiplier;

        /*
         * Round upward to the next 30-minute boundary.
         *
         * 60 × 1.25 = 75 → 90 minutes
         * 60 × 1.50 = 90 → 90 minutes
         * 60 × 1.75 = 105 → 120 minutes
         */
        return (int)(
            Math.Ceiling(
                calculatedDuration / 30m)
            * 30m);
    }

    private static List<TimeSpan>
        GeneratePossibleStartTimes(
            TimeSpan availabilityStart,
            TimeSpan availabilityEnd,
            TimeSpan duration)
    {
        var startTimes =
            new List<TimeSpan>();

        var currentStart =
            availabilityStart;

        while (currentStart.Add(duration)
               <= availabilityEnd)
        {
            startTimes.Add(
                currentStart);

            currentStart =
                currentStart.Add(
                    SlotInterval);
        }

        return startTimes;
    }

    private static AppointmentStatus GenerateStatus(
        DateTime appointmentStart,
        Faker faker)
    {
        var isPast =
            appointmentStart <= DateTime.Now;

        var selection =
            faker.Random.Int(1, 100);

        if (isPast)
        {
            return selection switch
            {
                <= 65 =>
                    AppointmentStatus.Completed,

                <= 80 =>
                    AppointmentStatus.Cancelled,

                <= 90 =>
                    AppointmentStatus.NoShow,

                _ =>
                    AppointmentStatus.Scheduled
            };
        }

        /*
         * Future appointments cannot yet be Completed or NoShow.
         */
        return selection <= 15
            ? AppointmentStatus.Cancelled
            : AppointmentStatus.Scheduled;
    }

    private static DateTime GenerateBookedAt(
        DateTime appointmentStart,
        Faker faker)
    {
        var daysBefore =
            faker.Random.Int(
                1,
                21);

        var bookingDate =
            appointmentStart.Date.AddDays(
                -daysBefore);

        var bookingMinutes =
            faker.Random.Int(
                9 * 60,
                17 * 60);

        var bookedAt =
            bookingDate.AddMinutes(
                bookingMinutes);

        return bookedAt < appointmentStart
            ? bookedAt
            : appointmentStart.AddHours(-1);
    }

    private static DateTime GenerateCancelledAt(
        DateTime bookedAt,
        DateTime appointmentStart,
        Faker faker)
    {
        var availableMinutes =
            (int)(
                appointmentStart -
                bookedAt).TotalMinutes;

        if (availableMinutes <= 1)
        {
            return bookedAt;
        }

        var minutesAfterBooking =
            faker.Random.Int(
                1,
                availableMinutes - 1);

        return bookedAt.AddMinutes(
            minutesAfterBooking);
    }

    private static string CreateCustomerEmail(
        string customerName,
        int customerSequence)
    {
        var emailPart =
            ConvertNameToEmailPart(
                customerName);

        /*
         * example.test clearly identifies the customer as
         * synthetic and does not conflict with TaxNova employees.
         */
        return
            $"{emailPart}.{customerSequence}@example.test";
    }

    private static string ConvertNameToEmailPart(
        string fullName)
    {
        var normalizedName =
            fullName.Normalize(
                NormalizationForm.FormD);

        var builder =
            new StringBuilder();

        foreach (var character in normalizedName)
        {
            var category =
                CharUnicodeInfo.GetUnicodeCategory(
                    character);

            if (category ==
                UnicodeCategory.NonSpacingMark)
            {
                continue;
            }

            if (char.IsLetterOrDigit(character))
            {
                builder.Append(
                    char.ToLowerInvariant(
                        character));
            }
            else if (
                builder.Length > 0 &&
                builder[^1] != '.')
            {
                builder.Append('.');
            }
        }

        var result =
            builder
                .ToString()
                .Trim('.');

        return string.IsNullOrWhiteSpace(result)
            ? "customer"
            : result;
    }

    private static string GenerateIndianPhoneNumber(
        Faker faker)
    {
        var firstDigit =
            faker.PickRandom(
                '6',
                '7',
                '8',
                '9');

        var remainingDigits =
            faker.Random.ReplaceNumbers(
                "#########");

        return
            $"{firstDigit}{remainingDigits}";
    }

    private static bool PeriodsOverlap(
        TimeSpan firstStart,
        TimeSpan firstEnd,
        TimeSpan secondStart,
        TimeSpan secondEnd)
    {
        /*
         * Adjacent periods are allowed:
         *
         * 10:00-11:00 and 11:00-12:00 do not overlap.
         */
        return firstStart < secondEnd &&
               secondStart < firstEnd;
    }

    private sealed record UserSkillData(
        string UserId,
        long SkillId);

    private sealed record AvailabilityData(
        string UserId,
        DayOfWeek DayOfWeek,
        TimeSpan StartTime,
        TimeSpan EndTime);

    private sealed record BlockedPeriodData(
        string UserId,
        DateTime BlockedDate,
        TimeSpan StartTime,
        TimeSpan EndTime);

    private sealed record TimePeriod(
        TimeSpan StartTime,
        TimeSpan EndTime);
}