using System;

namespace dosCRM.Core.Models
{
    // Overblik (UC-C4): en opgave, der endnu ikke har en aftale.
    // Kommer fra usp_Overview_AssignmentsWithoutAgreement.
    public class AssignmentWithoutAgreementItem
    {
        public int AssignmentId { get; set; }
        public string CustomerName { get; set; } = string.Empty;
        public string AssignmentTitle { get; set; } = string.Empty;
    }
}
