using System;
using System.Globalization;
using dosCRM.Core.Models;

namespace dosCRM.UI.ViewModels
{
    // Færdige danske tekster til aftaler. Bruges af både Kontrakter og kundesiden.
    public static class AgreementTexts
    {
        public static string Status(AgreementStatus status) => status switch
        {
            AgreementStatus.Active => "Aktiv",
            AgreementStatus.NotStarted => "Ikke startet",
            AgreementStatus.Expired => "Udløbet",
            _ => string.Empty
        };

        public static string Period(DateOnly validFrom, DateOnly? validTo)
        {
            var from = validFrom.ToString("dd-MM-yyyy", CultureInfo.InvariantCulture);
            var to = validTo?.ToString("dd-MM-yyyy", CultureInfo.InvariantCulture) ?? "åben";
            return $"{from} til {to}";
        }

        public static string Price(decimal hourlyRate) =>
            $"{hourlyRate.ToString("N2", CultureInfo.CurrentCulture)} kr/t";

        public static string Transport(bool billable, decimal? rate) =>
            billable && rate.HasValue
                ? $"Transport {rate.Value.ToString("N2", CultureInfo.CurrentCulture)} kr/t"
                : "Ingen transport";

        public static string Frequency(string reportingFrequency) => reportingFrequency switch
        {
            "Weekly" => "Ugentlig rapportering",
            "Biweekly" => "Rapportering hver 14. dag",
            "Monthly" => "Månedlig rapportering",
            _ => reportingFrequency
        };
    }
}