using System;

namespace dosCRM.Core.Models
{
    // En kalenderbegivenhed sammen med kundens navn, opgavens titel og antal registreringer.
    // Bruges til kalenderen. Antallet viser, om tiden er registreret.
    public class CalendarEventOverview
    {
        public int CalendarEventId { get; set; }
        public int AssignmentId { get; set; }
        public string CustomerName { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public DateOnly EventDate { get; set; }
        public TimeOnly StartTime { get; set; }
        public TimeOnly EndTime { get; set; }
        public string? Description { get; set; }
        public int RegistrationCount { get; set; }
    }
}