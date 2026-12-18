using System;


namespace dosCRM.Core.Models
{
    // Fakturagrundlag: de samlede timer for én opgave i én periode, med priser og beløb.
    // Det er ikke selve fakturaen. Konsulenten skriver tallene over i sit regnskabsprogram.
    // Klassen svarer til tabellen Invoice. Beløbet beregnes og gemmes af usp_Invoice_Create.
    public class Invoice
    {
        public int InvoiceId { get; set; }
        public int AssignmentId { get; set; }
        public DateOnly CreatedDate { get; set; }
        public DateOnly PeriodFrom { get; set; }
        public DateOnly PeriodTo { get; set; }
        public decimal ConsultingHours { get; set; }
        public decimal TransportHours { get; set; }
        public decimal HourlyRate { get; set; }
        public decimal? TransportHourlyRate { get; set; }
        public decimal Amount { get; set; }
    }
}
