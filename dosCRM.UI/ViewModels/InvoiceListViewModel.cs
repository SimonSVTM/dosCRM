using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Linq;
using dosCRM.Core.Interfaces;
using dosCRM.Core.Models;
using dosCRM.UI.Commands;

namespace dosCRM.UI.ViewModels
{
    public class InvoiceListViewModel : ViewModelBase
    {
        //---------------------Repositories og navigation-------------------
        private readonly IInvoiceRepository _invoiceRepository;

        private readonly Action _openNewInvoice;

        private readonly Action<int> _openInvoice;


        //---------------------Fakturagrundlag--------------------------

        public ObservableCollection<InvoiceRowViewModel> Invoices { get; } = new();

        private InvoiceRowViewModel? _selectedInvoice;
        public InvoiceRowViewModel? SelectedInvoice
        {
            get => _selectedInvoice;
            set
            {
                if (SetField(ref _selectedInvoice, value))
                {
                    OpenCommand.RaiseCanExecuteChanged();
                }
            }
        }

        //----------------------Beskeder------------------------
        private string _message = string.Empty;
        public string Message
        {
            get => _message;
            set => SetField(ref _message, value);
        }


        //--------------Commands-----------------------
        public RelayCommand NewInvoiceCommand { get; }
        public RelayCommand OpenCommand { get; }


        //-----------------------Constructor-------------------------
        public InvoiceListViewModel(IInvoiceRepository invoiceRepository, Action openNewInvoice, Action<int> openInvoice)
        {
            _invoiceRepository = invoiceRepository;
            _openNewInvoice = openNewInvoice;
            _openInvoice = openInvoice;

            NewInvoiceCommand = new RelayCommand(OpenNewInvoice);
            OpenCommand = new RelayCommand(OpenInvoice, CanOpenInvoice);
        }

        //-------------------Load-----------------------
        public void Load(string? message = null)
        {
            try
            {
                Message = message ?? string.Empty;

                SelectedInvoice = null;
                Invoices.Clear();

                var invoices = _invoiceRepository.GetAll();

                foreach (var invoice in invoices)
                {
                    Invoices.Add(new InvoiceRowViewModel(invoice));
                }

                if (Invoices.Count == 0 && string.IsNullOrWhiteSpace(Message))
                {
                    Message = "Der findes ingen fakturagrundlag.";
                }
            }
            catch (InvalidOperationException ex)
            {
                Debug.WriteLine($"[LOG] {ex.Message}");
                Message = ex.Message;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[LOG] Fejl ved indlæsning af fakturagrundlag: {ex.Message}");
                Message = "Fakturagrundlagene kunne ikke indlæses";
            }
        }

        //----------------Åbne formular til oprettelse af fakturagrundlag-------------------
        private void OpenNewInvoice()
        {
            _openNewInvoice();
        }

        //---------------------Åbne fakturagrundlag-----------------------
        private bool CanOpenInvoice()
        {
            return SelectedInvoice is not null;
        }

        private void OpenInvoice()
        {
            if (SelectedInvoice is null)
            {
                Message = "Vælg et fakturagrundlag.";
                return;
            }

            _openInvoice(SelectedInvoice.Invoice.InvoiceId);
        }

    }
}
