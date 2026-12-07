using System;

namespace dosCRM.Core.Models
{
    public class Agreement
    {
        public const int MaxDocumentPathLength = 500;

        // Øvre grænse for en timepris. Databasen kan gemme langt mere, men et større tal er næsten sikkert en tastefejl.
        public const decimal MaxHourlyRate = 100_000m;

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

        // Aktiv fra og med startdato til og med slutdato. Uden slutdato er aftalen åben.
        public static AgreementStatus GetStatus(DateOnly validFrom, DateOnly? validTo, DateOnly today)
        {
            if (today < validFrom)
                return AgreementStatus.NotStarted;

            if (validTo.HasValue && today > validTo.Value)
                return AgreementStatus.Expired;

            return AgreementStatus.Active;
        }

        public AgreementStatus GetStatus(DateOnly today) => GetStatus(ValidFrom, ValidTo, today);

        // En aftale er startet fra og med startdatoen. Derefter er vilkårene låst.
        public bool HasStarted(DateOnly today) => today >= ValidFrom;

        public static Agreement CreateNew(
            DateOnly validFrom,
            decimal hourlyRate,
            bool transportBillable,
            string reportingFrequency,
            DateOnly? validTo = null,
            decimal? transportHourlyRate = null,
            string? agreementDocumentPath = null)
        {
            ValidateTerms(validFrom, validTo, hourlyRate, transportBillable, transportHourlyRate, reportingFrequency);

            var cleanPath = CleanDocumentPath(agreementDocumentPath);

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

        // Rettelse af en eksisterende aftale.
        // Før startdatoen kan alt rettes. Fra startdatoen kan kun slutdato og filsti rettes.
        // Når tidsregistrering findes, låses aftalen også ved den første registrering.
        // Alt valideres først, så en fejl ikke efterlader aftalen halvt ændret.
        public void Update(
            DateOnly today,
            DateOnly validFrom,
            DateOnly? validTo,
            decimal hourlyRate,
            bool transportBillable,
            decimal? transportHourlyRate,
            string reportingFrequency,
            string? agreementDocumentPath)
        {
            ValidateTerms(validFrom, validTo, hourlyRate, transportBillable, transportHourlyRate, reportingFrequency);

            var cleanPath = CleanDocumentPath(agreementDocumentPath);

            var termsChanged =
                validFrom != ValidFrom
                || hourlyRate != HourlyRate
                || transportBillable != TransportBillable
                || transportHourlyRate != TransportHourlyRate
                || reportingFrequency != ReportingFrequency;

            if (HasStarted(today) && termsChanged)
                throw new ArgumentException(
                    "Aftalen er startet. Startdato, pris, transport og rapportering kan ikke længere ændres.");

            ValidFrom = validFrom;
            ValidTo = validTo;
            HourlyRate = hourlyRate;
            TransportBillable = transportBillable;
            TransportHourlyRate = transportHourlyRate;
            ReportingFrequency = reportingFrequency;
            AgreementDocumentPath = cleanPath;
        }

        // Samme regler for en ny og en rettet aftale
        private static void ValidateTerms(
            DateOnly validFrom,
            DateOnly? validTo,
            decimal hourlyRate,
            bool transportBillable,
            decimal? transportHourlyRate,
            string reportingFrequency)
        {
            if (validTo.HasValue && validTo.Value < validFrom)
                throw new ArgumentException("Slutdato må ikke ligge før startdato.", nameof(validTo));

            if (hourlyRate < 0)
                throw new ArgumentException("Timeprisen må ikke være negativ.", nameof(hourlyRate));

            if (hourlyRate > MaxHourlyRate)
                throw new ArgumentException($"Timeprisen må højst være {MaxHourlyRate:N0} kr.", nameof(hourlyRate));

            if (transportBillable)
            {
                if (transportHourlyRate is null)
                    throw new ArgumentException("Transporttimepris skal angives, når transport er fakturerbar.", nameof(transportHourlyRate));

                if (transportHourlyRate < 0)
                    throw new ArgumentException("Transporttimeprisen må ikke være negativ.", nameof(transportHourlyRate));

                if (transportHourlyRate > MaxHourlyRate)
                    throw new ArgumentException($"Transporttimeprisen må højst være {MaxHourlyRate:N0} kr.", nameof(transportHourlyRate));
            }
            else if (transportHourlyRate is not null)
            {
                throw new ArgumentException("Transporttimepris kan kun angives, når transport er fakturerbar.", nameof(transportHourlyRate));
            }

            if (reportingFrequency != "Weekly" && reportingFrequency != "Biweekly" && reportingFrequency != "Monthly")
                throw new ArgumentException("Rapporteringsfrekvens skal være Weekly, Biweekly eller Monthly.", nameof(reportingFrequency));
        }

        // Tom sti bliver til null, ellers fjernes blanktegn i enderne. For lang sti afvises.
        private static string? CleanDocumentPath(string? agreementDocumentPath)
        {
            var cleanPath = string.IsNullOrWhiteSpace(agreementDocumentPath) ? null : agreementDocumentPath.Trim();

            if (cleanPath is not null && cleanPath.Length > MaxDocumentPathLength)
                throw new ArgumentException($"Filstien må højst være {MaxDocumentPathLength} tegn.", nameof(agreementDocumentPath));

            return cleanPath;
        }
    }
}