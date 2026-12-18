using System.Collections.Generic;
using dosCRM.Core.Models;

namespace dosCRM.Core.Interfaces
{
    public interface ITimeRegistrationRepository
    {
        // Registreringerne på en opgave, nyeste først
        List<TimeRegistration> GetByAssignment(int assignmentId);

        // Gemmer registreringen og sætter dens TimeRegistrationId
        void Add(TimeRegistration registration);

        // Retter dato, ydelsestype, varighed og beskrivelse. Opgave og begivenhed ændres ikke.
        void Update(TimeRegistration registration);

        void Delete(int timeRegistrationId);

        // Epic C: registreringer på opgaven i perioden, som endnu ikke er faktureret (usp_TimeRegistration_GetUninvoiced)
        List<TimeRegistration> GetUninvoiced(int assignmentId, DateOnly fromDate, DateOnly toDate);

        // Epic C: registreringerne i et fakturagrundlag (usp_TimeRegistration_GetByInvoice)
        List<TimeRegistration> GetByInvoice(int invoiceId);

        // Epic C: antal registreringer i perioden, der allerede er faktureret (usp_TimeRegistration_CountInvoiced)
        int CountInvoiced(int assignmentId, DateOnly fromDate, DateOnly toDate);
    }
}