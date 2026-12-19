using System;


namespace dosCRM.Core.Models
{
    // Faste værdier til Overblik (UC-C4). De sendes som parametre til procedurerne.
    // Static, fordi den kun har faste tal og ingen data, der ændrer sig.
    public static class OverviewSettings
    {
        // Aftaler, der udløber inden for så mange dage, vises under "Aftaler udløber snart".
        public const int ExpiringAgreementDays = 30;

        // Kunder, hvis sidste aftale sluttede for så mange år siden, vises under personoplysninger.
        // Fristen er valgt af gruppen (se ordlisten).
        public const int PersonalDataRetentionYears = 5;
    }
}
