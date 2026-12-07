using System;

namespace dosCRM.Core.Models
{
    // En opgave sammen med dens aftale og kundens navn. Bruges til oversigten Kontrakter.
    public class AssignmentOverview
    {
        public int AssignmentId { get; set; }
        public int CustomerId { get; set; }
        public string CustomerName { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public bool IsActive { get; set; }
        public DateOnly ValidFrom { get; set; }
        public DateOnly? ValidTo { get; set; }
        public decimal HourlyRate { get; set; }
        public bool TransportBillable { get; set; }
        public decimal? TransportHourlyRate { get; set; }
        public string ReportingFrequency { get; set; } = string.Empty;
    }
}