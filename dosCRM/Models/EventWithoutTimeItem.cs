using System;


namespace dosCRM.Core.Models
{
    // Overblik (UC-C4): en afholdt kalenderbegivenhed uden registreret tid.
    // Kommer fra usp_Overview_EventsWithoutTime.
   public class EventWithoutTimeItem
    {
        public int CalendarEventId { get; set; }
        public int AssignmentId { get; set; }
        public string CustomerName { get; set; } = string.Empty;
        public string AssignmentTitle { get; set; } = string.Empty;
        public DateOnly EventDate { get; set; }
        public TimeOnly StartTime { get; set; }
        public TimeOnly EndTime { get; set; }

    }
}
