using System.Collections.Generic;
using dosCRM.Core.Models;

namespace dosCRM.Core.Interfaces
{
    public interface ICalendarEventRepository
    {
        // Begivenheder i en periode (begge datoer med), til kalenderen
        List<CalendarEventOverview> GetByPeriod(DateOnly fromDate, DateOnly toDate);

        // Én begivenhed, eller null hvis den ikke findes
        CalendarEventOverview? GetById(int calendarEventId);

        // Gemmer begivenheden og sætter dens CalendarEventId
        void Add(CalendarEvent calendarEvent);

        // Retter dato, tid og notat. Opgaven ændres ikke.
        void Update(CalendarEvent calendarEvent);

        // Sletter begivenheden og dens tidsregistreringer
        void Delete(int calendarEventId);
    }
}