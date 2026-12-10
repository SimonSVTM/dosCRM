using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;

namespace dosCRM.UI.ViewModels
{
    // Én dag i kalenderen med dagens begivenheder
    public class CalendarDayViewModel
    {
        public DateOnly Date { get; }

        // Fx "Man 16.11."
        public string Header { get; }

        public bool IsToday { get; }

        public ObservableCollection<CalendarEventRowViewModel> Events { get; } = new();

        public bool HasEvents => Events.Count > 0;

        public CalendarDayViewModel(DateOnly date, bool isToday, IEnumerable<CalendarEventRowViewModel> events)
        {
            Date = date;
            IsToday = isToday;

            var dayName = CultureInfo.CurrentCulture.DateTimeFormat.GetAbbreviatedDayName(date.DayOfWeek);
            Header = $"{char.ToUpper(dayName[0])}{dayName[1..]} {date:dd'.'MM'.'}";

            foreach (var calendarEvent in events)
                Events.Add(calendarEvent);
        }
    }
}