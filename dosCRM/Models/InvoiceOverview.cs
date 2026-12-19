using System;


namespace dosCRM.Core.Models
{
    // Et fakturagrundlag sammen med kundens navn og opgavens titel.
    // Bruges til listen Tidligere fakturagrundlag (UC-C3) og kommer fra usp_Invoice_GetAll.
    public class InvoiceOverview
    {
        public int InvoiceId { get; set; }
        public int AssignmentId { get; set; }
        public string CustomerName { get; set; } = string.Empty;
        public string AssignmentTitle { get; set; } = string.Empty;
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
