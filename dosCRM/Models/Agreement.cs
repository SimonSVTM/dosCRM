using System;

namespace dosCRM.Core.Models
{
    public class Agreement
    {
        public const int MaxDocumentPathLength = 500;

        public int AgreementId { get; set; }
        public int AssignmentId { get; set; }
        public DateOnly ValidFrom { get; set; }
        public DateOnly? ValidTo { get; set; }
        public decimal HourlyRate { get; set; }
        public bool TransportBillable { get; set; }
        public decimal? TransportHourlyRate { get; set; }
        public string ReportingFrequency { get; set; } = "Weekly";
        public string? AgreementDocumentPath { get; set; }

        public Agreement() { }

        public static Agreement CreateNew(
            DateOnly validFrom,
            decimal hourlyRate,
            bool transportBillable,
            string reportingFrequency,
            DateOnly? validTo = null,
            decimal? transportHourlyRate = null,
            string? agreementDocumentPath = null)
        {
            if (validTo.HasValue && validTo.Value < validFrom)
                throw new ArgumentException("Slutdato må ikke ligge før startdato.", nameof(validTo));

            if (hourlyRate < 0)
                throw new ArgumentException("Timeprisen må ikke være negativ.", nameof(hourlyRate));

            if (transportBillable)
            {
                if (transportHourlyRate is null)
                    throw new ArgumentException("Transporttimepris skal angives, når transport er fakturerbar.", nameof(transportHourlyRate));

                if (transportHourlyRate < 0)
                    throw new ArgumentException("Transporttimeprisen må ikke være negativ.", nameof(transportHourlyRate));
            }
            else if (transportHourlyRate is not null)
            {
                throw new ArgumentException("Transporttimepris kan kun angives, når transport er fakturerbar.", nameof(transportHourlyRate));
            }

            if (reportingFrequency != "Weekly" && reportingFrequency != "Biweekly" && reportingFrequency != "Monthly")
                throw new ArgumentException("Rapporteringsfrekvens skal være Weekly, Biweekly eller Monthly.", nameof(reportingFrequency));

            var cleanPath = string.IsNullOrWhiteSpace(agreementDocumentPath) ? null : agreementDocumentPath.Trim();
            if (cleanPath is not null && cleanPath.Length > MaxDocumentPathLength)
                throw new ArgumentException($"Filstien må højst være {MaxDocumentPathLength} tegn.", nameof(agreementDocumentPath));

            return new Agreement
            {
                ValidFrom = validFrom,
                ValidTo = validTo,
                HourlyRate = hourlyRate,
                TransportBillable = transportBillable,
                TransportHourlyRate = transportHourlyRate,
                ReportingFrequency = reportingFrequency,
                AgreementDocumentPath = cleanPath
            };
        }
    }
}