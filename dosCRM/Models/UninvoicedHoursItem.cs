using System;


namespace dosCRM.Core.Models
{
    // Overblik (UC-C4): ufaktureret tid pr. opgave, delt op i konsulenttid og transporttid.
    // Kommer fra usp_Overview_UninvoicedHours.
    public class UninvoicedHoursItem
    {
        public int AssignmentId { get; set; }
        public string CustomerName { get; set; } = string.Empty;
        public string AssignmentTitle { get; set; } = string.Empty;
        public decimal ConsultingHours { get; set; }
        public decimal TransportHours { get; set; }
    }
}
