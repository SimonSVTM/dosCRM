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

        private readonly Action<string?> _showInvoices;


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
        private DateOnly _periodFrom;
        public DateOnly PeriodFrom
        {
            get => _periodFrom;
            set
            {
                if (SetField(ref _periodFrom, value))
                    OnInputChanged();
            }
        }

        private DateOnly _periodTo;
        public DateOnly PeriodTo
        {
            get => _periodTo;
            set
            {
                if (SetField(ref _periodTo, value))
                    OnInputChanged();
            }
        }

        //-------------------------Tidsregistreringer-------------------------
        //Ufakturerede tidsregistreringer
        public ObservableCollection<TimeRegistration> Registrations { get; } = new();

        //Opsummering af registreringer
        private UninvoicedSummary _summary = new();
        public UninvoicedSummary Summary
        {
            get => _summary;
            set => SetField(ref _summary, value);
        }

        //Angiver om der er registreringer som kan faktureres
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


        //-------------------------Besked-------------------------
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
        public RelayCommand ShowRegistrationsCommand { get; }
        public RelayCommand CreateCommand { get; }
        public RelayCommand CancelCommand { get; }


        //-------------------------Konstruktør-------------------------
        public CreateInvoiceViewModel(
            ITimeRegistrationRepository timeRegistrationRepository,
            IAssignmentRepository assignmentRepository,
            IInvoiceRepository invoiceRepository,
            Action<string?> showInvoices)
        {
            _timeRegistrationRepository = timeRegistrationRepository;
            _assignmentRepository = assignmentRepository;
            _invoiceRepository = invoiceRepository;
            _showInvoices = showInvoices;

            SetDefaultPeriod();

            ShowRegistrationsCommand = new RelayCommand(ShowRegistrations, CanShowRegistrations);
            CreateCommand = new RelayCommand(Create, CanCreate);
            CancelCommand = new RelayCommand(Cancel);
        }

        //-------------------------Load-------------------------
        //Indlæser opgaver, der kan vælges til fakturering
        public void Load()
        {
            try
            {
                Assignments.Clear();
                SelectedAssignment = null;

                //Perioden nulstilles, hver gang siden åbnes
                SetDefaultPeriod();
                Message = string.Empty;

                var assignments = _assignmentRepository.GetOverview();

                foreach (var assignment in assignments)
                {
                    Assignments.Add(assignment);
                }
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
        private bool CanShowRegistrations()
        {
            return SelectedAssignment is not null
                && PeriodFrom <= PeriodTo;
        }

        private void ShowRegistrations()
        {
            ClearRegistrations();
            Message = string.Empty;

            if (SelectedAssignment is null)
            {
                Message = "Vælg en opgave og en gyldig periode";
                return;
            }

            try
            {
                //Kontrollerer at perioden er gyldig
                InvoicePeriod.EnsureValid(PeriodFrom, PeriodTo);

                //henter registreringer der IKKE er faktureret
                var registrations = _timeRegistrationRepository.GetUninvoiced(
                    SelectedAssignment.AssignmentId,
                    PeriodFrom,
                    PeriodTo);

                //Tilføjer registreringerne til visningen
                foreach (var registration in registrations)
                {
                    Registrations.Add(registration);
                }

                //Beregner samlet antal registreringer og timer
                Summary = UninvoicedSummary.From(Registrations);

                HasLoadedRegistrations = true;

                OnPropertyChanged(nameof(HasRegistrations));
                CreateCommand.RaiseCanExecuteChanged();

                //Antal registreringer i perioden, der allerede er faktureret og derfor udeladt
                var invoicedCount = _timeRegistrationRepository.CountInvoiced(
                    SelectedAssignment.AssignmentId,
                    PeriodFrom,
                    PeriodTo);

                if (HasRegistrations)
                {
                    Message = "Fakturagrundlaget er klar til oprettelse";

                    if (invoicedCount > 0)
                    {
                        Message += $". {invoicedCount} allerede fakturerede registreringer er udeladt";
                    }
                }
                else
                {
                    Message = "Ingen ufakturerede registreringer i perioden";

                    if (invoicedCount > 0)
                    {
                        Message += $". {invoicedCount} registreringer er allerede faktureret";
                    }
                }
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
                && PeriodFrom <= PeriodTo;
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

                //Kontrollerer faktureringsperioden
                InvoicePeriod.EnsureValid(PeriodFrom, PeriodTo);

                //opretter fakturagrundlaget
                _invoiceRepository.Create(
                    SelectedAssignment.AssignmentId,
                    PeriodFrom,
                    PeriodTo,
                    Summary);

                //fjerner tidligere indlæste registreringer
                ClearRegistrations();

                _showInvoices("Fakturagrundlaget er oprettet.");
            }

            catch (ArgumentException ex)
            {
                Message = ex.Message;
            }
            catch (InvalidOperationException ex)
            {
                Debug.WriteLine($"[LOG] {ex.Message}");

                //Registreringerne kan være ændret, så oversigten hentes igen, og fejlen vises bagefter
                var errorMessage = ex.Message;
                ShowRegistrations();
                Message = errorMessage;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[LOG] Fejl ved oprettelse af fakturagrundlag: {ex.Message}");
                ClearRegistrations();
                Message = "Fakturagrundlaget kunne ikke oprettes";
            }

        }


        //-------------------------Hjælpemetoder-------------------------
        private void ClearRegistrations()
        {
            Registrations.Clear();
            Summary = new UninvoicedSummary();
            HasLoadedRegistrations = false;

            OnPropertyChanged(nameof(HasRegistrations));

            CreateCommand.RaiseCanExecuteChanged();
        }

        private void OnInputChanged()
        {
            Message = PeriodFrom > PeriodTo
                ? "Fra-datoen må ikke ligge efter til-datoen."
                : string.Empty;

            ClearRegistrations();
            ShowRegistrationsCommand.RaiseCanExecuteChanged();
        }

        //Standard faktureringsperiode er den seneste måned
        private void SetDefaultPeriod()
        {
            var today = DateOnly.FromDateTime(DateTime.Today);

            _periodFrom = InvoicePeriod.DefaultFrom(today);
            _periodTo = InvoicePeriod.DefaultTo(today);

            OnPropertyChanged(nameof(PeriodFrom));
            OnPropertyChanged(nameof(PeriodTo));
        }

        private void Cancel()
        {
            _showInvoices(null);
        }
    }
}