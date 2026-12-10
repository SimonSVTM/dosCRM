using System;

namespace dosCRM.Core.Models
{
    // Fælles regel for kalenderbegivenheder og tidsregistreringer:
    // datoen skal ligge inden for aftalens periode (fra og med startdato, til og med slutdato).
    // Uden slutdato er aftalen åben.
    public static class PeriodRules
    {
        public static void EnsureWithinPeriod(DateOnly date, DateOnly validFrom, DateOnly? validTo)
        {
            if (date < validFrom)
                throw new ArgumentException(
                    $"Datoen ligger før aftalens startdato ({validFrom:dd.MM.yyyy}).", nameof(date));

            if (validTo.HasValue && date > validTo.Value)
                throw new ArgumentException(
                    $"Datoen ligger efter aftalens slutdato ({validTo.Value:dd.MM.yyyy}).", nameof(date));
        }
    }
}