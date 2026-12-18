using System;


namespace dosCRM.Core.Models
{
    // Én linje i timerrapporten (UC-C1). Kommer fra usp_TimeReport_Get.
    // Rapporten gemmes ikke i databasen, men dannes ud fra tidsregistreringerne.
    public class TimeReportLine
    {
        public string CustomerName { get; set; } = string.Empty;
        public int AssignmentId { get; set; }
        public string AssignmentTitle { get; set; } = string.Empty;
        public int TimeRegistrationId { get; set; }
        public DateOnly RegistrationDate { get; set; }
        public string ServiceType { get; set; } = string.Empty;
        public decimal DurationHours { get; set; }
        public string? Description { get; set; }
        public int? InvoiceId { get; set; }
    }
}
