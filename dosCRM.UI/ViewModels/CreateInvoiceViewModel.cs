using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Linq;
using dosCRM.Core.Interfaces;
using dosCRM.Core.Models;
using dosCRM.UI.Commands;


namespace dosCRM.UI.ViewModels
{
    // Bruges til at oprette et fakturagrundlag for en valgt opgave. Viser ufakturerede tidsregistreringer for opgaven, som kan vælges til fakturering.
    public class CreateInvoiceViewModel : ViewModelBase
    {
        //-------------------------Repositories og services-------------------------
        private readonly ITimeRegistrationRepository _timeRegistrationRepository;
        private readonly IAssignmentRepository _assignmentRepository;
        private readonly IInvoiceRepository _invoiceRepository;


        //-------------------------Opgaver-------------------------
        //Opgaver der kan vælges til fakturering
        public ObservableCollection<AssignmentOverview> Assignments { get; } = new();

        // Den valgte opgave
        private AssignmentOverview? _selectedAssignment;

        public AssignmentOverview? SelectedAssignment
        {
            get => _selectedAssignment;
            set
            {
                if (SetField(ref _selectedAssignment, value))
                    OnInputChanged();
            }
        }

        //-------------------------Faktureringsperiode-------------------------
        private DateOnly _fromDate;
        public DateOnly FromDate
        {
            get => _fromDate;
            set
            {
                if (SetField(ref _fromDate, value))
                    OnInputChanged();
            }
        }

        private DateOnly _toDate;
        public DateOnly ToDate
        {
            get => _toDate;
            set
            {
                if (SetField(ref _toDate, value))
                    OnInputChanged();
            }
        }

        //-------------------------Tidsregistreringer-------------------------
        public ObservableCollection<TimeRegistration> Registrations { get; } = new();

        public bool HasRegistrations => Registrations.Count > 0;


        //-------------------------Samlede timer-------------------------
        private decimal _consultingHours;
        public decimal ConsultingHours
        {
            get => _consultingHours;
            set => SetField(ref _consultingHours, value);
        }

        private decimal _transportHours;
        public decimal TransportHours
        {
            get => _transportHours;
            set => SetField(ref _transportHours, value);
        }


        //-------------------------Priser og beløb-------------------------
        private decimal _hourlyRate;
        public decimal HourlyRate
        {
            get => _hourlyRate;
            set => SetField(ref _hourlyRate, value);
        }

        private decimal? _transportHourlyRate;
        public decimal? TransportHourlyRate
        {
            get => _transportHourlyRate;
            set => SetField(ref _transportHourlyRate, value);
        }

        //Samlet beløb for konsulenttimer
        public decimal ConsultingAmount => ConsultingHours * HourlyRate;

        //Samlet beløb for fakturerbaretransporttimer
        public decimal TransportAmount => 
            SelectedAssignment?.TransportBillable == true
                ? TransportHours * (TransportHourlyRate ?? 0)
                : 0;

        //Samlet beløb for fakturagrundlaget
        public decimal TotalAmount => ConsultingAmount + TransportAmount;


        //-------------------------Beskeder-------------------------
        private string _message = string.Empty;
        public string Message
        {
            get => _message;
            set => SetField(ref _message, value);
        }

        //-------------------------Status-------------------------
        private bool _hasLoadedRegistrations;
        public bool HasLoadedRegistrations
        {
            get => _hasLoadedRegistrations;
            set => SetField(ref _hasLoadedRegistrations, value);
        }

        //-------------------------Kommandoer-------------------------
        public RelayCommand ShowCommand { get; }
        public RelayCommand CreateCommand { get; }


        //-------------------------Konstruktør-------------------------
        public CreateInvoiceViewModel(
            ITimeRegistrationRepository timeRegistrationRepository,
            IAssignmentRepository assignmentRepository,
            IInvoiceRepository invoiceRepository)
        {
            _timeRegistrationRepository = timeRegistrationRepository;
            _assignmentRepository = assignmentRepository;
            _invoiceRepository = invoiceRepository;

            //Standard faktureringsperiode er fra første dag i indeværende måned til dags dato
            var today = DateOnly.FromDateTime(DateTime.Today);

            _fromDate = new DateOnly(today.Year, today.Month, 1);
            _toDate = today;


            ShowCommand = new RelayCommand(Show, CanShow);
            CreateCommand = new RelayCommand(Create, CanCreate);
        }

        //-------------------------Load-------------------------
        //Indlæser opgaver, der kan vælges til fakturering
        public void Load()
        {
            try
            {
                Message = string.Empty;
                Assignments.Clear();
                SelectedAssignment = null;

                var assignments = _assignmentRepository.GetOverview();

                foreach (var assignment in assignments)
                Assignments.Add(assignment);
            }

            catch (InvalidOperationException ex)
            {
                Debug.WriteLine($"[LOG] {ex.Message}");
                Message = ex.Message;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[LOG] Fejl ved indlæsning af opgaver: {ex.Message}");
                Message = "Opgaverne kunne ikke indlæses";
            }
        }

        //-------------------------Metoder til visning af fakturagrundlag-------------------------
        private bool CanShow()
        {
            return SelectedAssignment is not null
                && FromDate <= ToDate;
        }

        private void Show()
        {
            if (!CanShow() || SelectedAssignment is null)
            {
                Message = "Vælg en opgave og en gyldig periode";
                return;
            }
            
            ClearRegistrations();

            try
            {
                Message = string.Empty;
                var registrations = _timeRegistrationRepository.GetUninvoiced(
                    SelectedAssignment.AssignmentId,
                    FromDate,
                    ToDate);

                foreach (var registration in registrations)
                {
                    Registrations.Add(registration);
                }

                HourlyRate = SelectedAssignment.HourlyRate;

                TransportHourlyRate = SelectedAssignment.TransportBillable
                    ? SelectedAssignment.TransportHourlyRate
                    : null;

                CalculateTotals();

                HasLoadedRegistrations = true;

                OnPropertyChanged(nameof(HasRegistrations));

                CreateCommand.RaiseCanExecuteChanged();
                if (HasRegistrations)
                    Message = "Fakturagrundlaget er klar til oprettelse";
                else
                    Message = "Der findes ingen ufakturerede tidsregistreringer for perioden";
            }

            catch (InvalidOperationException ex)
            {
                Debug.WriteLine($"[LOG] {ex.Message}");
                Message = ex.Message;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[LOG] Fejl ved indlæsning af tidsregistreringer: {ex.Message}");
                Message = "Tidsregistreringer kunne ikke indlæses";
            }
        }

        //---------------Beregning af timer--------------------------------------
        private void CalculateTotals()
        {
            ConsultingHours = Registrations
                .Where(r => r.ServiceType == ServiceType.Consulting)
                .Sum(r => r.DurationHours);

            TransportHours = Registrations
                .Where(r => r.ServiceType == ServiceType.Transport)
                .Sum(r => r.DurationHours);

            OnPropertyChanged(nameof(ConsultingAmount));
            OnPropertyChanged(nameof(TransportAmount));
            OnPropertyChanged(nameof(TotalAmount));
        }

        //-------------------------Opret fakturagrundlag-------------------------
        private bool CanCreate()
        {
            return
                SelectedAssignment is not null
                && HasLoadedRegistrations
                && HasRegistrations
                && FromDate <= ToDate
                && HourlyRate >= 0
                && (!SelectedAssignment.TransportBillable
                || TransportHours == 0
                || TransportHourlyRate.HasValue
                && TransportHourlyRate >= 0);
        }

        private void Create()
        {
            if (!CanCreate() || SelectedAssignment is null)
            {
                Message = "Der er ikke et gyldigt fakturagrundlag at oprette";
                    return;
            }

            try
            {
                Message = string.Empty;

                var summary = UninvoicedSummary.From(Registrations.ToList());

                int InvoiceId = _invoiceRepository.Create(
                    SelectedAssignment.AssignmentId,
                    FromDate,
                    ToDate,
                    summary);

                ClearRegistrations();

                Message = $"Fakturagrundlag nr. {InvoiceId} blev oprettet.";
            }

            catch (ArgumentException ex)
            {
                Message = ex.Message;
            }
            catch (InvalidOperationException ex)
            {
                Debug.WriteLine($"[LOG] {ex.Message}");
                Message = ex.Message;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[LOG] Fejl ved oprettelse af fakturagrundlag: {ex.Message}");
                Message = "Fakturagrundlaget kunne ikke oprettes";
            }

        }


        //-------------------------Hjælpemetoder-------------------------
        private void ClearRegistrations()
        {
            Registrations.Clear();
            HasLoadedRegistrations = false;

            ConsultingHours = 0;
            TransportHours = 0;

            HourlyRate = 0;
            TransportHourlyRate = null;

            OnPropertyChanged(nameof(HasRegistrations));
            OnPropertyChanged(nameof(ConsultingAmount));
            OnPropertyChanged(nameof(TransportAmount));
            OnPropertyChanged(nameof(TotalAmount));

            CreateCommand.RaiseCanExecuteChanged();
        }

        private void OnInputChanged()
        {
            Message = string.Empty;
            ClearRegistrations();
            ShowCommand.RaiseCanExecuteChanged();
        }

    }
}
