using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Linq;
using dosCRM.Core.Interfaces;
using dosCRM.Core.Models;
using dosCRM.UI.Commands;

namespace dosCRM.UI.ViewModels
{
    public class InvoiceDetailsViewModel : ViewModelBase
    {
        private readonly ITimeRegistrationRepository _timeRegistrationRepository;
        private readonly Action<string?> _showInvoices;

        private InvoiceRowViewModel? _invoice;
        public InvoiceRowViewModel? Invoice
        {
            get => _invoice;
            set => SetField(ref _invoice, value);
        }

        public ObservableCollection<TimeRegistration> Registrations { get; } = new();


        //----------------------Beskeder------------------------
        private string _message = string.Empty;
        public string Message
        {
            get => _message;
            set => SetField(ref _message, value);
        }

        //-----------------------Commands-------------------------
        public RelayCommand BackCommand { get; }

        //---------------------------Constructor---------------------
        public InvoiceDetailsViewModel(ITimeRegistrationRepository timeRegistrationRepository, Action<string?> showInvoices)
        {
            _timeRegistrationRepository = timeRegistrationRepository;
            _showInvoices = showInvoices;

            BackCommand = new RelayCommand(Back);
        }


        //----------------------Load--------------------------------------
        public void Load(InvoiceRowViewModel invoice)
        {
            Invoice = null;
            Registrations.Clear();
            Message = string.Empty;

            if (invoice is null)
            {
                Message = "Der er ikke valgt et fakturagrundlag.";
                return;
            }

            try
            {
                var registrations = _timeRegistrationRepository.GetByInvoice(invoice.Invoice.InvoiceId);

                foreach (var registration in registrations)
                {
                    Registrations.Add(registration);
                }

                Invoice = invoice;

                if (Registrations.Count == 0)
                {
                    Message = "Der blev ikke fundet tidsregistreringer for fakturagrundlaget";
                }
            }

            catch (InvalidOperationException ex)
            {
                Debug.WriteLine($"[LOG] {ex.Message}");
                Registrations.Clear();
                Message = ex.Message;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[LOG] Fejl ved indlæsning af fakturagrundlag: {ex.Message}");
                Registrations.Clear();
                Message = "Registreringerne for fakturagrundlaget kunne ikke indlæses";
            }
        }


        private void Back()
        {
            _showInvoices(null);
        }
    }
}