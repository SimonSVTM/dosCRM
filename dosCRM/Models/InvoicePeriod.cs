using System;


namespace dosCRM.Core.Models
{
    // Regler for fakturagrundlagets periode (UC-C2).
    // Systemet foreslår den seneste hele kalendermåned, men konsulenten kan vælge en anden periode.
    // Klassen er static, fordi den kun har regler og ingen data.
    public static class InvoicePeriod
    {
        // Første dag i sidste måned. Eksempel: 17.12.2026 giver 01.11.2026.
        public static DateOnly DefaultFrom(DateOnly today)
        {
            var firstDayThisMonth = new DateOnly(today.Year, today.Month, 1);
            return firstDayThisMonth.AddMonths(-1);
        }

        // Sidste dag i sidste måned. Eksempel: 17.12.2026 giver 30.11.2026.
        public static DateOnly DefaultTo(DateOnly today)
        {
            var firstDayThisMonth = new DateOnly(today.Year, today.Month, 1);
            return firstDayThisMonth.AddDays(-1);
        }

        // Fra-datoen må ikke ligge efter til-datoen. Samme dag er tilladt.
        public static void EnsureValid(DateOnly fromDate, DateOnly toDate)
        {
            if (fromDate > toDate)
                throw new ArgumentException("Fra-datoen må ikke ligge efter til-datoen.", nameof(fromDate));
        }
    }

}

