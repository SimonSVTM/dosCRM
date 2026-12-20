using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using dosCRM.Core.Models;

namespace dosCRM.UI.ViewModels
{
    public class InvoiceRowViewModel : ViewModelBase
    {
        public InvoiceOverview Invoice { get; }


        public string CustomerName { get; }
        public string AssignmentTitle { get; }
        public string PeriodText { get; }
        public string HoursText { get; }
        public string AmountText { get; }


        public InvoiceRowViewModel(InvoiceOverview overview)
        {
            Invoice = overview ?? throw new ArgumentNullException(nameof(overview));

            var culture = CultureInfo.GetCultureInfo("da-DK");

            CustomerName = overview.CustomerName;
            AssignmentTitle = overview.AssignmentTitle;

            PeriodText = $"{overview.PeriodFrom:dd.MM.yyyy} - {overview.PeriodTo:dd.MM.yyyy}";

            // Konsulenttimer og transporttimer vises hver for sig
            HoursText =
                $"{overview.ConsultingHours.ToString("0.##", culture)} konsulenttimer · " +
                $"{overview.TransportHours.ToString("0.##", culture)} transporttimer";

            AmountText = $"{overview.Amount.ToString("N2", culture)} kr.";
        }

    }
}