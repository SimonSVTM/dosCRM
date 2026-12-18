using System;
using System.Collections.Generic;
using dosCRM.Core.Models;

namespace dosCRM.Core.Interfaces
{
    // Adgang til timerrapporten i databasen (UC-C1).
    public interface ITimeReportRepository
    {
        // Alle registreringer på opgaven i perioden, også de fakturerede, sorteret efter dato (usp_TimeReport_Get)
        List<TimeReportLine> GetReport(int assignmentId, DateOnly fromDate, DateOnly toDate);
    }
}
