using System;

namespace dosCRM.Core.Models
{
    public class TimeRegistration
    {
        // Samme grænse som kolonnen Description i databasen
        public const int MaxDescriptionLength = 500;

        // Længste tid, der kan registreres på én gang. Et større tal er næsten sikkert en tastefejl.
        public const int MaxHours = 24;

        public int TimeRegistrationId { get; set; }
        public int AssignmentId { get; set; }
        public int? CalendarEventId { get; set; }
        public int? InvoiceId { get; set; }
        public DateOnly WorkDate { get; set; }
        public ServiceType ServiceType { get; set; }
        public decimal DurationHours { get; set; }
        public string? Description { get; set; }


        // Faktureret = registreringen indgår i et fakturagrundlag. Regnes ud og gemmes ikke.
        public bool IsInvoiced
        {
            get { return InvoiceId != null; }
        }
        public TimeRegistration() { }

        // Opretter en ny registrering. calendarEventId er tom, når tiden registreres uden kalenderbegivenhed.
        public static TimeRegistration CreateNew(
            int assignmentId,
            DateOnly workDate,
            ServiceType serviceType,
            int hours,
            int minutes,
            DateOnly today,
            DateOnly validFrom,
            DateOnly? validTo,
            string? description,
            int? calendarEventId = null)
        {
            if (assignmentId <= 0)
                throw new ArgumentException("Vælg en opgave, før du registrerer tid.", nameof(assignmentId));

            var duration = ValidateAndCalculate(workDate, hours, minutes, today, validFrom, validTo);

            var cleanDescription = CleanDescription(description);

            return new TimeRegistration
            {
                AssignmentId = assignmentId,
                CalendarEventId = calendarEventId,
                WorkDate = workDate,
                ServiceType = serviceType,
                DurationHours = duration,
                Description = cleanDescription
            };
        }

        // Rettelse af en eksisterende registrering: dato, ydelsestype, varighed og beskrivelse.
        // Opgaven og koblingen til begivenheden ændres ikke. Samme regler som ved oprettelse.
        // Alt valideres først, så en fejl ikke efterlader registreringen halvt ændret.
        public void Update(
            DateOnly workDate,
            ServiceType serviceType,
            int hours,
            int minutes,
            DateOnly today,
            DateOnly validFrom,
            DateOnly? validTo,
            string? description)
        {
            var duration = ValidateAndCalculate(workDate, hours, minutes, today, validFrom, validTo);

            var cleanDescription = CleanDescription(description);

            WorkDate = workDate;
            ServiceType = serviceType;
            DurationHours = duration;
            Description = cleanDescription;
        }

        // Timer og minutter bliver til timer med to decimaler, rundet op til nærmeste kvarter.
        // Eksempel: 1 t 10 min giver 1,25 timer, og 0 t 37 min giver 0,75 timer.
        public static decimal ToQuarterHours(int hours, int minutes)
        {
            if (hours < 0 || hours > MaxHours)
                throw new ArgumentException($"Timer skal være mellem 0 og {MaxHours}.", nameof(hours));

            if (minutes < 0 || minutes > 59)
                throw new ArgumentException("Minutter skal være mellem 0 og 59.", nameof(minutes));

            var totalMinutes = hours * 60 + minutes;
            var quarters = (totalMinutes + 14) / 15;

            return quarters * 0.25m;
        }

        // Samme regler for en ny og en rettet registrering
        private static decimal ValidateAndCalculate(
            DateOnly workDate,
            int hours,
            int minutes,
            DateOnly today,
            DateOnly validFrom,
            DateOnly? validTo)
        {
            var duration = ToQuarterHours(hours, minutes);

            if (duration <= 0)
                throw new ArgumentException("Varigheden skal være over nul.", nameof(minutes));

            if (duration > MaxHours)
                throw new ArgumentException($"Varigheden må højst være {MaxHours} timer.", nameof(hours));

            if (workDate > today)
                throw new ArgumentException("Datoen må ikke ligge i fremtiden.", nameof(workDate));

            PeriodRules.EnsureWithinPeriod(workDate, validFrom, validTo);

            return duration;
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