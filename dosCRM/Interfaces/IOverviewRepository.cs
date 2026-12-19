using System;
using System.Collections.Generic;
using dosCRM.Core.Models;

namespace dosCRM.Core.Interfaces
{
    // Adgang til Overblik i databasen (UC-C4). Én metode pr. gruppe på skærmen. Overblikket ændrer ingen data.
    public interface IOverviewRepository
    {
        // Afholdte kalenderbegivenheder uden registreret tid (usp_Overview_EventsWithoutTime)
        List<EventWithoutTimeItem> GetEventsWithoutTime();

        // Aftaler, der udløber inden for days dage (usp_Overview_ExpiringAgreements)
        List<ExpiringAgreementItem> GetExpiringAgreements(int days);

        // Opgaver uden aftale (usp_Overview_AssignmentsWithoutAgreement)
        List<AssignmentWithoutAgreementItem> GetAssignmentsWithoutAgreement();

        // Ufaktureret tid pr. opgave (usp_Overview_UninvoicedHours)
        List<UninvoicedHoursItem> GetUninvoicedHours();

        // Kunder med kontaktpersoner, hvis sidste aftale sluttede for mere end years år siden (usp_Overview_PersonalData)
        List<PersonalDataItem> GetPersonalData(int years);
    }
}
