using System;
using System.Collections.Generic;

namespace dosCRM.Core.Models
{
    // Opsummering af de ufakturerede registreringer, før fakturagrundlaget oprettes (UC-C2).
    // Tallene vises på skærmen og sendes med til usp_Invoice_Create,
    // som tjekker, at registreringerne ikke er ændret i mellemtiden.
    public class UninvoicedSummary
    {
        public int Count { get; set; }
        public decimal ConsultingHours { get; set; }
        public decimal TransportHours { get; set; }

        // Tæller registreringerne og lægger varigheden sammen pr. ydelsestype.
        public static UninvoicedSummary From(IEnumerable<TimeRegistration> registrations)
        {
            var summary = new UninvoicedSummary();

            foreach (var registration in registrations)
            {
                summary.Count++;

                if (registration.ServiceType == ServiceType.Consulting)
                    summary.ConsultingHours += registration.DurationHours;
                else
                    summary.TransportHours += registration.DurationHours;
            }

            return summary;
        }
    }
}

