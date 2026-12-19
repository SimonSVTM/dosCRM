using System;

namespace dosCRM.Core.Models
{
    public class CalendarEvent
    {
        // Samme grænse som kolonnen Description i databasen
        public const int MaxDescriptionLength = 500;

        public int CalendarEventId { get; set; }
        public int AssignmentId { get; set; }
        public DateOnly EventDate { get; set; }
        public TimeOnly StartTime { get; set; }
        public TimeOnly EndTime { get; set; }
        public string? Description { get; set; }

        public CalendarEvent() { }

        // Opretter en ny begivenhed. Datoen skal ligge inden for opgavens aftaleperiode.
        public static CalendarEvent CreateNew(
            int assignmentId,
            DateOnly eventDate,
            TimeOnly startTime,
            TimeOnly endTime,
            string? description,
            DateOnly validFrom,
            DateOnly? validTo)
        {
            if (assignmentId <= 0)
                throw new ArgumentException("Vælg en opgave, før du opretter en kalenderbegivenhed.", nameof(assignmentId));

            ValidateTimes(eventDate, startTime, endTime, validFrom, validTo);

            var cleanDescription = CleanDescription(description);

            return new CalendarEvent
            {
                AssignmentId = assignmentId,
                EventDate = eventDate,
                StartTime = startTime,
                EndTime = endTime,
                Description = cleanDescription
            };
        }

        // Rettelse af en eksisterende begivenhed. Samme regler som ved oprettelse.
        // Alt valideres først, så en fejl ikke efterlader begivenheden halvt ændret.
        public void Update(
            DateOnly eventDate,
            TimeOnly startTime,
            TimeOnly endTime,
            string? description,
            DateOnly validFrom,
            DateOnly? validTo)
        {
            ValidateTimes(eventDate, startTime, endTime, validFrom, validTo);

            var cleanDescription = CleanDescription(description);

            EventDate = eventDate;
            StartTime = startTime;
            EndTime = endTime;
            Description = cleanDescription;
        }

        // Planlagt varighed er forskellen mellem sluttid og starttid
        public TimeSpan PlannedDuration() => EndTime - StartTime;

        // En begivenhed er afholdt, når sluttidspunktet er passeret. Ellers er den planlagt.
        // Den statiske udgave bruges også af oversigten, som kun har dato og sluttid.
        public static EventStatus GetStatus(DateOnly eventDate, TimeOnly endTime, DateTime now) =>
            eventDate.ToDateTime(endTime) <= now ? EventStatus.Held : EventStatus.Planned;

        public EventStatus GetStatus(DateTime now) => GetStatus(EventDate, EndTime, now);

        public bool HasEnded(DateTime now) => GetStatus(now) == EventStatus.Held;

        // Samme regler for en ny og en rettet begivenhed
        private static void ValidateTimes(
            DateOnly eventDate,
            TimeOnly startTime,
            TimeOnly endTime,
            DateOnly validFrom,
            DateOnly? validTo)
        {
            if (endTime <= startTime)
                throw new ArgumentException("Sluttid skal ligge efter starttid.", nameof(endTime));

            PeriodRules.EnsureWithinPeriod(eventDate, validFrom, validTo);
        }

        // Tom beskrivelse bliver til null, ellers fjernes blanktegn i enderne. For lang tekst afvises.
        private static string? CleanDescription(string? description)
        {
            var clean = string.IsNullOrWhiteSpace(description) ? null : description.Trim();

            if (clean is not null && clean.Length > MaxDescriptionLength)
                throw new ArgumentException($"Beskrivelsen må højst være {MaxDescriptionLength} tegn.", nameof(description));

            return clean;
        }
    }
}