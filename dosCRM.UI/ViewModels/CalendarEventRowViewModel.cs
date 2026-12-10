using System;
using dosCRM.Core.Models;

namespace dosCRM.UI.ViewModels
{
    // Én kalenderbegivenhed, som den vises i kalenderen (UC-B4)
    public class CalendarEventRowViewModel
    {
        public CalendarEventOverview Event { get; }

        public int CalendarEventId => Event.CalendarEventId;
        public string CustomerName => Event.CustomerName;
        public string Title => Event.Title;
        public string? Description => Event.Description;
        public int RegistrationCount => Event.RegistrationCount;

        // Fx "09.00–11.00"
        public string TimeText { get; }

        // Status regnes ud af tidspunktet (Planlagt eller Afholdt)
        public EventStatus Status { get; }
        public bool IsHeld => Status == EventStatus.Held;
        public string StatusText => IsHeld ? "Afholdt" : "Planlagt";

        // En afholdt begivenhed uden registreringer mangler at få registreret tid
        public bool NeedsRegistration => IsHeld && RegistrationCount == 0;

        public string RegistrationText { get; }

        public CalendarEventRowViewModel(CalendarEventOverview overview, DateTime now)
        {
            Event = overview;
            Status = CalendarEvent.GetStatus(overview.EventDate, overview.EndTime, now);
            TimeText = $"{overview.StartTime:HH.mm}–{overview.EndTime:HH.mm}";

            RegistrationText = RegistrationCount switch
            {
                0 => IsHeld ? "Tid ikke registreret" : string.Empty,
                1 => "1 tidsregistrering",
                _ => $"{RegistrationCount} tidsregistreringer"
            };
        }
    }
}