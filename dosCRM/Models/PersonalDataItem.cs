using System;


namespace dosCRM.Core.Models
{
    // Overblik (UC-C4): en kunde, hvis sidste aftale sluttede for mere end 5 år siden,
    // og som stadig har kontaktpersoner. Personoplysningerne skal slettes (GDPR).
    // Kommer fra usp_Overview_PersonalData.
    public class PersonalDataItem
    {
        public int CustomerId { get; set; }
        public string CustomerName { get; set; } = string.Empty;
        public DateOnly LastAgreementEnd { get; set; }
        public int ContactPersonCount { get; set; }
    }
}
