using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using dosCRM.Core.Interfaces;
using dosCRM.Core.Models;
using dosCRM.UI.Commands;

namespace dosCRM.UI.ViewModels
{
    // Formularen til at registrere tid: ud fra en kalenderbegivenhed (UC-B2) eller uden (UC-B3)
    public class RegisterTimeViewModel : ViewModelBase
    {
        private readonly ICustomerRepository _customerRepository;
        private readonly IAssignmentRepository _assignmentRepository;
        private readonly ICalendarEventRepository _calendarEventRepository;
        private readonly ITimeRegistrationRepository _timeRegistrationRepository;

        // Tilbage til kalenderen: ugen med denne dato og en eventuel besked
        private readonly Action<DateOnly?, string?> _showCalendar;

        // Til listen over tidsregistreringer med en eventuel besked
        private readonly Action<string?> _showRegistrations;

        // Det, formularen skal bruge til at oprette registreringerne
        private int _calendarEventId;
        private DateOnly _eventDate;
        private int _assignmentId;
        private bool _hasPeriod;
        private DateOnly _validFrom;
        private DateOnly? _validTo;

        // Uden begivenhed: kom man fra kalenderen eller fra listen?
        private bool _cameFromCalendar;

        // De afrundede tider, som oversigten viser. Null, hvis indtastningen er ugyldig.
        private decimal? _consultingDuration;
        private decimal? _transportDuration;

        private bool _isFromEvent;
        public bool IsFromEvent
        {
            get => _isFromEvent;
            private set
            {
                if (SetField(ref _isFromEvent, value))
                {
                    OnPropertyChanged(nameof(IsWithoutEvent));
                    OnPropertyChanged(nameof(PageTitle));
                }
            }
        }

        public bool IsWithoutEvent => !IsFromEvent;
        public string PageTitle => IsFromEvent ? "Registrér tid fra kalenderbegivenhed" : "Ny tidsregistrering";

        // Ud fra en begivenhed: kunde og opgave vises, men kan ikke ændres
        private string _customerDisplay = string.Empty;
        public string CustomerDisplay
        {
            get => _customerDisplay;
            private set => SetField(ref _customerDisplay, value);
        }

        private string _assignmentDisplay = string.Empty;
        public string AssignmentDisplay
        {
            get => _assignmentDisplay;
            private set => SetField(ref _assignmentDisplay, value);
        }

        // Fx "Planlagt 09.00–11.00 · Foreslået konsulenttid: 2 timer og 00 minutter"
        private string _plannedText = string.Empty;
        public string PlannedText
        {
            get => _plannedText;
            private set => SetField(ref _plannedText, value);
        }

        // Uden begivenhed: kunde og opgave vælges
        public ObservableCollection<Customer> Customers { get; } = new();
        public ObservableCollection<Assignment> Assignments { get; } = new();

        private Customer? _selectedCustomer;
        public Customer? SelectedCustomer
        {
            get => _selectedCustomer;
            set
            {
                if (SetField(ref _selectedCustomer, value))
                    LoadAssignments();
            }
        }

        private Assignment? _selectedAssignment;
        public Assignment? SelectedAssignment
        {
            get => _selectedAssignment;
            set
            {
                if (SetField(ref _selectedAssignment, value))
                {
                    SetPeriod(value?.AssignmentId ?? 0, value?.Agreement);
                    OnInputChanged();
                }
            }
        }

        // Fx "Aftalens periode: 01.01.2026–31.12.2026". Tom, indtil opgaven er kendt.
        private string _periodHint = string.Empty;
        public string PeriodHint
        {
            get => _periodHint;
            private set => SetField(ref _periodHint, value);
        }

        private DateTime? _workDate;
        public DateTime? WorkDate
        {
            get => _workDate;
            set
            {
                if (SetField(ref _workDate, value))
                    OnInputChanged();
            }
        }

        // Timer og minutter skrives hver for sig. Tomt felt tæller som 0.
        private string _consultingHoursText = "0";
        public string ConsultingHoursText
        {
            get => _consultingHoursText;
            set
            {
                if (SetField(ref _consultingHoursText, value))
                    OnInputChanged();
            }
        }

        private string _consultingMinutesText = "0";
        public string ConsultingMinutesText
        {
            get => _consultingMinutesText;
            set
            {
                if (SetField(ref _consultingMinutesText, value))
                    OnInputChanged();
            }
        }

        private string _transportHoursText = "0";
        public string TransportHoursText
        {
            get => _transportHoursText;
            set
            {
                if (SetField(ref _transportHoursText, value))
                    OnInputChanged();
            }
        }

        private string _transportMinutesText = "0";
        public string TransportMinutesText
        {
            get => _transportMinutesText;
            set
            {
                if (SetField(ref _transportMinutesText, value))
                    OnInputChanged();
            }
        }

        private string _description = string.Empty;
        public string Description
        {
            get => _description;
            set
            {
                if (SetField(ref _description, value))
                    OnInputChanged();
            }
        }

        // Hver tid afrundet op til nærmeste kvarter, fx "Konsulenttid: 1 t 10 min → 1,25 timer"
        private string _consultingResultText = string.Empty;
        public string ConsultingResultText
        {
            get => _consultingResultText;
            private set => SetField(ref _consultingResultText, value);
        }

        private string _transportResultText = string.Empty;
        public string TransportResultText
        {
            get => _transportResultText;
            private set => SetField(ref _transportResultText, value);
        }

        // Registreringsoversigten ved siden af formularen
        public string SummaryCustomerText =>
            IsFromEvent ? CustomerDisplay : SelectedCustomer?.Name ?? string.Empty;

        public string SummaryAssignmentText =>
            IsFromEvent ? AssignmentDisplay : SelectedAssignment?.Title ?? string.Empty;

        public string SummaryConsultingText => FormatHours(_consultingDuration);
        public string SummaryTransportText => FormatHours(_transportDuration);
        public string SummaryTotalText => FormatHours((_consultingDuration ?? 0) + (_transportDuration ?? 0));

        private string _errorMessage = string.Empty;
        public string ErrorMessage
        {
            get => _errorMessage;
            private set
            {
                if (SetField(ref _errorMessage, value))
                    OnPropertyChanged(nameof(HasErrorMessage));
            }
        }

        public bool HasErrorMessage => !string.IsNullOrWhiteSpace(ErrorMessage);

        // Gem er kun aktiv, når opgave og dato er udfyldt, og mindst én tid er over nul (F12)
        public bool CanSave =>
            (IsFromEvent || SelectedAssignment is not null)
            && WorkDate.HasValue
            && ((_consultingDuration ?? 0) > 0 || (_transportDuration ?? 0) > 0);

        public RelayCommand SaveCommand { get; }
        public RelayCommand CancelCommand { get; }

        public RegisterTimeViewModel(
            ICustomerRepository customerRepository,
            IAssignmentRepository assignmentRepository,
            ICalendarEventRepository calendarEventRepository,
            ITimeRegistrationRepository timeRegistrationRepository,
            Action<DateOnly?, string?> showCalendar,
            Action<string?> showRegistrations)
        {
            _customerRepository = customerRepository;
            _assignmentRepository = assignmentRepository;
            _calendarEventRepository = calendarEventRepository;
            _timeRegistrationRepository = timeRegistrationRepository;
            _showCalendar = showCalendar;
            _showRegistrations = showRegistrations;

            SaveCommand = new RelayCommand(Save, () => CanSave);
            CancelCommand = new RelayCommand(Cancel);
        }

        // UC-B2: formularen udfyldt ud fra begivenheden. Kan den ikke bruges, sendes en fejl videre.
        public void LoadForEvent(int calendarEventId)
        {
            var overview = _calendarEventRepository.GetById(calendarEventId)
                ?? throw new InvalidOperationException("Kalenderbegivenheden findes ikke længere.");

            if (overview.RegistrationCount > 0)
                throw new InvalidOperationException("Tiden er allerede registreret ud fra kalenderbegivenheden.");

            if (overview.EventDate > DateOnly.FromDateTime(DateTime.Today))
                throw new InvalidOperationException(
                    "Tid kan først registreres, når begivenhedens dato er i dag eller tidligere.");

            // Aftaleperioden hentes fra opgaven, så datoen kan kontrolleres
            var assignment = _assignmentRepository.GetOverview()
                .FirstOrDefault(a => a.AssignmentId == overview.AssignmentId)
                ?? throw new InvalidOperationException("Opgaven findes ikke længere.");

            IsFromEvent = true;
            _calendarEventId = overview.CalendarEventId;
            _eventDate = overview.EventDate;

            _assignmentId = overview.AssignmentId;
            _hasPeriod = true;
            _validFrom = assignment.ValidFrom;
            _validTo = assignment.ValidTo;
            PeriodHint = BuildPeriodHint(_validFrom, _validTo);

            Customers.Clear();
            Assignments.Clear();
            SelectedCustomer = null;
            SelectedAssignment = null;

            CustomerDisplay = overview.CustomerName;
            AssignmentDisplay = overview.Title;

            // Begivenhedens planlagte tid foreslås som konsulenttid. Transporttid står på nul.
            var planned = overview.EndTime - overview.StartTime;
            var plannedHours = (int)planned.TotalHours;

            PlannedText =
                $"Planlagt {overview.StartTime:HH.mm}–{overview.EndTime:HH.mm} · " +
                $"Foreslået konsulenttid: {plannedHours} timer og {planned.Minutes:00} minutter";

            WorkDate = overview.EventDate.ToDateTime(TimeOnly.MinValue);
            ConsultingHoursText = plannedHours.ToString();
            ConsultingMinutesText = planned.Minutes.ToString();
            TransportHoursText = "0";
            TransportMinutesText = "0";
            Description = overview.Description ?? string.Empty;
            ErrorMessage = string.Empty;
        }

        // UC-B3: tom formular. Kunde og opgave vælges, og datoen er i dag.
        public void LoadWithoutEvent(bool cameFromCalendar)
        {
            var customers = _customerRepository.GetAll();

            IsFromEvent = false;
            _cameFromCalendar = cameFromCalendar;
            _calendarEventId = 0;
            _assignmentId = 0;
            _hasPeriod = false;

            Customers.Clear();
            foreach (var customer in customers)
                Customers.Add(customer);

            SelectedCustomer = null;
            Assignments.Clear();
            SelectedAssignment = null;

            CustomerDisplay = string.Empty;
            AssignmentDisplay = string.Empty;
            PlannedText = string.Empty;
            PeriodHint = string.Empty;

            WorkDate = DateTime.Today;
            ConsultingHoursText = "0";
            ConsultingMinutesText = "0";
            TransportHoursText = "0";
            TransportMinutesText = "0";
            Description = string.Empty;
            ErrorMessage = string.Empty;
        }

        private void LoadAssignments()
        {
            Assignments.Clear();
            SelectedAssignment = null;

            if (SelectedCustomer is null)
                return;

            try
            {
                foreach (var assignment in _assignmentRepository.GetByCustomer(SelectedCustomer.CustomerId))
                    Assignments.Add(assignment);
            }
            catch (InvalidOperationException ex)
            {
                Debug.WriteLine($"[LOG] {ex.Message}");
                ErrorMessage = ex.Message;
            }
        }

        private void SetPeriod(int assignmentId, Agreement? agreement)
        {
            _assignmentId = assignmentId;

            if (agreement is null)
            {
                _hasPeriod = false;
                PeriodHint = string.Empty;
                return;
            }

            _hasPeriod = true;
            _validFrom = agreement.ValidFrom;
            _validTo = agreement.ValidTo;
            PeriodHint = BuildPeriodHint(_validFrom, _validTo);
        }

        private void Cancel()
        {
            if (IsFromEvent || _cameFromCalendar)
                _showCalendar(IsFromEvent ? _eventDate : null, null);
            else
                _showRegistrations(null);
        }

        private void Save()
        {
            try
            {
                if (!IsFromEvent && SelectedAssignment is null)
                {
                    ErrorMessage = "Vælg en opgave.";
                    return;
                }

                if (!_hasPeriod)
                {
                    ErrorMessage = "Opgaven har ingen aftale, så der kan ikke registreres tid.";
                    return;
                }

                if (!WorkDate.HasValue)
                {
                    ErrorMessage = "Vælg en dato.";
                    return;
                }

                if (!TryParseWhole(ConsultingHoursText, out var consultingHours)
                    || !TryParseWhole(ConsultingMinutesText, out var consultingMinutes)
                    || !TryParseWhole(TransportHoursText, out var transportHours)
                    || !TryParseWhole(TransportMinutesText, out var transportMinutes))
                {
                    ErrorMessage = "Timer og minutter skal være hele tal.";
                    return;
                }

                var date = DateOnly.FromDateTime(WorkDate.Value);
                var today = DateOnly.FromDateTime(DateTime.Today);
                int? eventId = IsFromEvent ? _calendarEventId : null;

                // Alle registreringer oprettes i modellen først. Er noget forkert, er intet gemt endnu.
                // En tid, der står på 0 timer og 0 minutter, giver ingen registrering.
                // Alt andet (også en negativ tid) sendes til modellen, som afviser det ugyldige.
                var registrations = new List<TimeRegistration>();

                if (consultingHours != 0 || consultingMinutes != 0) // RETTET
                {
                    registrations.Add(TimeRegistration.CreateNew(
                        _assignmentId, date, ServiceType.Consulting, consultingHours, consultingMinutes,
                        today, _validFrom, _validTo, Description, eventId));
                }

                if (transportHours != 0 || transportMinutes != 0) // RETTET
                {
                    registrations.Add(TimeRegistration.CreateNew(
                        _assignmentId, date, ServiceType.Transport, transportHours, transportMinutes,
                        today, _validFrom, _validTo, Description, eventId));
                }

                if (registrations.Count == 0)
                {
                    ErrorMessage = "Mindst én af tiderne skal være over nul.";
                    return;
                }

                // UC-B2 6a: er begivenheden slettet eller fået registreringer, siden formularen blev åbnet?
                if (IsFromEvent && !EventStillAvailable())
                    return;

                SaveAll(registrations);

                const string message = "Tiden blev registreret.";

                if (IsFromEvent)
                    _showCalendar(_eventDate, message);
                else if (_cameFromCalendar)
                    _showCalendar(date, message);
                else
                    _showRegistrations(message);
            }
            catch (ArgumentException ex)
            {
                // Reglerne i modellen: varighed, dato i aftalens periode og ikke i fremtiden, beskrivelse højst 500 tegn
                ErrorMessage = ex.Message;
            }
            catch (InvalidOperationException ex)
            {
                // Beskeden kommer fra repository og er skrevet til brugeren
                Debug.WriteLine($"[LOG] {ex.Message}");
                ErrorMessage = ex.Message;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[LOG] Fejl ved registrering af tid: {ex.Message}");
                ErrorMessage = "Tiden kunne ikke registreres. Prøv igen senere.";
            }
        }

        // Registreringerne gemmes sammen eller slet ikke. Fejler en af dem, slettes de, der allerede er gemt.
        private void SaveAll(List<TimeRegistration> registrations)
        {
            var saved = new List<TimeRegistration>();

            try
            {
                foreach (var registration in registrations)
                {
                    _timeRegistrationRepository.Add(registration);
                    saved.Add(registration);
                }
            }
            catch
            {
                foreach (var registration in saved)
                {
                    try
                    {
                        _timeRegistrationRepository.Delete(registration.TimeRegistrationId);
                    }
                    catch (Exception ex)
                    {
                        Debug.WriteLine($"[LOG] Kunne ikke fortryde registrering {registration.TimeRegistrationId}: {ex.Message}");
                    }
                }

                throw;
            }
        }

        // Returnerer false, hvis der ikke skal gemmes (beskeden er sat eller kalenderen vises)
        private bool EventStillAvailable()
        {
            var current = _calendarEventRepository.GetById(_calendarEventId);

            if (current is null)
            {
                _showCalendar(_eventDate, "Kalenderbegivenheden findes ikke længere. Intet er registreret.");
                return false;
            }

            if (current.RegistrationCount > 0)
            {
                ErrorMessage = "Begivenheden har allerede registreret tid. Intet er registreret.";
                return false;
            }

            return true;
        }

        // Hver ændring af en indtastning fjerner en gammel fejl og opdaterer oversigten
        private void OnInputChanged()
        {
            ErrorMessage = string.Empty;
            UpdateSummary();
            OnPropertyChanged(nameof(CanSave));
            OnPropertyChanged(nameof(SummaryCustomerText));
            OnPropertyChanged(nameof(SummaryAssignmentText));
        }

        private void UpdateSummary()
        {
            (_consultingDuration, var consultingText) = Calculate(
                ConsultingHoursText, ConsultingMinutesText, "Konsulenttid", "Ingen konsulenttid registreres");

            (_transportDuration, var transportText) = Calculate(
                TransportHoursText, TransportMinutesText, "Transporttid", "Ingen transport registreres");

            ConsultingResultText = consultingText;
            TransportResultText = transportText;

            OnPropertyChanged(nameof(SummaryConsultingText));
            OnPropertyChanged(nameof(SummaryTransportText));
            OnPropertyChanged(nameof(SummaryTotalText));
        }

        // Regner timer og minutter om til afrundede timer. Ugyldig indtastning giver null og en forklaring.
        private static (decimal? Duration, string Text) Calculate(
            string hoursText, string minutesText, string name, string noneText)
        {
            if (!TryParseWhole(hoursText, out var hours) || !TryParseWhole(minutesText, out var minutes))
                return (null, "Timer og minutter skal være hele tal.");

            try
            {
                var duration = TimeRegistration.ToQuarterHours(hours, minutes);

                return duration == 0
                    ? (0m, noneText)
                    : (duration, $"{name}: {hours} t {minutes} min → {duration:0.00} timer");
            }
            catch (ArgumentException ex)
            {
                return (null, ex.Message);
            }
        }

        // Tomt felt tæller som 0
        private static bool TryParseWhole(string? text, out int value)
        {
            if (string.IsNullOrWhiteSpace(text))
            {
                value = 0;
                return true;
            }

            return int.TryParse(text.Trim(), NumberStyles.Integer, CultureInfo.CurrentCulture, out value);
        }

        private static string FormatHours(decimal? hours) => $"{hours ?? 0:0.00} timer";

        private static string BuildPeriodHint(DateOnly validFrom, DateOnly? validTo) =>
            validTo.HasValue
                ? $"Aftalens periode: {validFrom:dd.MM.yyyy}–{validTo.Value:dd.MM.yyyy}"
                : $"Aftalens periode: fra {validFrom:dd.MM.yyyy}";
    }
}