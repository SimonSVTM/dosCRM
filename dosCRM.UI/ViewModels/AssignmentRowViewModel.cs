using System;
using System.Globalization;
using dosCRM.Core.Models;

namespace dosCRM.UI.ViewModels
{
    // Én opgave på kundesiden: færdige tekster, så viewet kun skal vise dem
    public class AssignmentRowViewModel
    {
        // Bruges, når aftalen skal rettes
        public Assignment Assignment { get; }
        public Agreement? Agreement { get; }

        public int AssignmentId { get; }
        public string Title { get; }
        public string? Description { get; }
        public bool HasDescription => !string.IsNullOrWhiteSpace(Description);

        public string StatusText { get; }
        public string StartText { get; }
        public string PeriodText { get; }
        public string PriceText { get; }
        public string TransportText { get; }
        public string FrequencyText { get; }

        public AssignmentRowViewModel(Assignment assignment, Agreement? agreement = null)
        {
            Assignment = assignment;
            AssignmentId = assignment.AssignmentId;
            Title = assignment.Title;
            Description = assignment.Description;

            var a = agreement ?? assignment.Agreement;
            Agreement = a;

            if (a is null)
            {
                StatusText = "Ingen aftale";
                StartText = string.Empty;
                PeriodText = string.Empty;
                PriceText = string.Empty;
                TransportText = string.Empty;
                FrequencyText = string.Empty;
                return;
            }

            var today = DateOnly.FromDateTime(DateTime.Today);
            StatusText = AgreementTexts.Status(a.GetStatus(today));
            StartText = "Start " + a.ValidFrom.ToString("dd-MM-yyyy", CultureInfo.InvariantCulture);
            PeriodText = AgreementTexts.Period(a.ValidFrom, a.ValidTo);
            PriceText = AgreementTexts.Price(a.HourlyRate);
            TransportText = AgreementTexts.Transport(a.TransportBillable, a.TransportHourlyRate);
            FrequencyText = AgreementTexts.Frequency(a.ReportingFrequency);
        }
    }
}