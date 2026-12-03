namespace dosCRM.Core.Models
{
    public class Agreement
    {
        public int AgreementId { get; set; }
        public int AssignmentId { get; set; }
        public DateOnly ValidFrom { get; set; }
        public DateOnly? ValidTo { get; set; }
        public decimal HourlyRate { get; set; }
        public bool TransportBillable { get; set; }
        public decimal? TransportHourlyRate { get; set; }
        public string ReportingFrequency { get; set; } = "Weekly";
        public string? AgreementDocumentPath { get; set; }
    }
}