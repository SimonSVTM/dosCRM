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
                    "Datoen ligger uden for opgavens aftaleperiode.", nameof(date));

            if (validTo.HasValue && date > validTo.Value)
                throw new ArgumentException(
                    "Datoen ligger uden for opgavens aftaleperiode.", nameof(date));
        }
    }
}