using System;


namespace dosCRM.Core.Models
{
    // Overblik (UC-C4): en aftale, der udløber snart.
    // Kommer fra usp_Overview_ExpiringAgreements.
    public class ExpiringAgreementItem
    {
        public int AgreementId { get; set; }
        public int AssignmentId { get; set; }
        public string CustomerName { get; set; } = string.Empty;
        public string AssignmentTitle { get; set; } = string.Empty;
        public DateOnly ValidTo { get; set; }
    }
}
