using System;
using System.Collections.Generic;
using dosCRM.Core.Models;

namespace dosCRM.Core.Interfaces
{
    // Adgang til fakturagrundlag i databasen (UC-C2 og UC-C3).
    public interface IInvoiceRepository
    {
        // Alle fakturagrundlag med kundenavn og opgavetitel, nyeste først (usp_Invoice_GetAll)
        List<InvoiceOverview> GetAll();

        // Opretter fakturagrundlaget og kobler registreringerne til det i én transaktion (usp_Invoice_Create).
        // summary er de tal, konsulenten så. Databasen afviser, hvis registreringerne er ændret i mellemtiden.
        // Returnerer det nye InvoiceId.
        int Create(int assignmentId, DateOnly periodFrom, DateOnly periodTo, UninvoicedSummary summary);
    }
}
