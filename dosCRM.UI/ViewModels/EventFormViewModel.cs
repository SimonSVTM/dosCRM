using System;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using dosCRM.Core.Interfaces;
using dosCRM.Core.Models;
using dosCRM.UI.Commands;

namespace dosCRM.UI.ViewModels
{
    // Formularen til at oprette (UC-B1) og rette (UC-B5) en kalenderbegivenhed
    public class EventFormViewModel : ViewModelBase
    {
        private static readonly string[] TimeFormats = { "H:mm", "HH:mm", "H.mm", "HH.mm" };

        private readonly ICustomerRepository _customerRepository;
        private readonly IAssignmentRepository _assignmentRepository;
        private readonly ICalendarEventRepository _calendarEventRepository;

        // Tilbage til kalenderen: ugen med denne dato og en eventuel besked
        private readonly Action<DateOnly?, string?> _showCalendar;

        // Til begivenhedens side med en eventuel besked
        private readonly Action<int, string?> _openEventDetails;

        // Det, formularen skal bruge til at kontrollere datoen: opgaven og dens aftaleperiode
        private int _calendarEventId;
        private bool _hasPeriod;
        private DateOnly _validFrom;
        private DateOnly? _validTo;

        // Rettelse eller oprettelse
        private bool _isEditMode;
        public bool IsEditMode
        {
            get => _isEditMode;
            private set
            {
                if (SetField(ref _isEditMode, value))
                {
                    OnPropertyChanged(nameof(IsCreateMode));
                    OnPropertyChanged(nameof(PageTitle));
                    OnPropertyChanged(nameof(SaveButtonText));
                }
            }
        }

        public bool IsCreateMode => !IsEditMode;
        public string PageTitle => IsEditMode ? "Ret kalenderbegivenhed" : "Opret kalenderbegivenhed";
        public string SaveButtonText => IsEditMode ? "Gem ændringer" : "Opret kalenderbegivenhed";

        // Ved oprettelse: kunde og opgave vælges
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
                    SetPeriod(value?.Agreement);
                    OnInputChanged();
                }
            }
        }

        // Ved rettelse: kunde og opgave vises, men kan ikke ændres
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

        // Fx "Aftalens periode: 01.01.2026–31.12.2026". Tom, indtil opgaven er kendt.
        private string _periodHint = string.Empty;
        public string PeriodHint
        {
            get => _periodHint;
            private set => SetField(ref _periodHint, value);
        }

        private DateTime? _eventDate;
        public DateTime? EventDate
        {
            get => _eventDate;
            set
            {
                if (SetField(ref _eventDate, value))
                    OnInputChanged();
            }
        }

        // Tid skrives som tt:mm eller tt.mm, fx 09:00
        private string _startTimeText = string.Empty;
        public string StartTimeText
        {
            get => _startTimeText;
            set
            {
                if (SetField(ref _startTimeText, value))
                    OnInputChanged();
            }
        }

        private string _endTimeText = string.Empty;
        public string EndTimeText
        {
            get => _endTimeText;
            set
            {
                if (SetField(ref _endTimeText, value))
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

        // Oversigten ved siden af formularen. Tomme tekster, så længe indtastningen ikke er gyldig.
        private string _summaryDateText = string.Empty;
        public string SummaryDateText
        {
            get => _summaryDateText;
            private set => SetField(ref _summaryDateText, value);
        }

        private string _summaryTimeText = string.Empty;
        public string SummaryTimeText
        {
            get => _summaryTimeText;
            private set => SetField(ref _summaryTimeText, value);
        }

        private string _plannedDurationText = string.Empty;
        public string PlannedDurationText
        {
            get => _plannedDurationText;
            private set => SetField(ref _plannedDurationText, value);
        }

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

        // Gem er kun aktiv, når opgave, dato, starttid og sluttid er udfyldt
        public bool CanSave =>
            (IsEditMode || SelectedAssignment is not null)
            && EventDate.HasValue
            && !string.IsNullOrWhiteSpace(StartTimeText)
            && !string.IsNullOrWhiteSpace(EndTimeText);

        public RelayCommand SaveCommand { get; }
        public RelayCommand CancelCommand { get; }

        public EventFormViewModel(
            ICustomerRepository customerRepository,
            IAssignmentRepository assignmentRepository,
            ICalendarEventRepository calendarEventRepository,
            Action<DateOnly?, string?> showCalendar,
            Action<int, string?> openEventDetails)
        {
            _customerRepository = customerRepository;
            _assignmentRepository = assignmentRepository;
            _calendarEventRepository = calendarEventRepository;
            _showCalendar = showCalendar;
            _openEventDetails = openEventDetails;

            SaveCommand = new RelayCommand(Save, () => CanSave);
            CancelCommand = new RelayCommand(Cancel);
        }

        // Tom formular til en ny begivenhed. Datoen er forudfyldt (som standard i dag).
        public void LoadForCreate(DateOnly? date = null)
        {
            var customers = _customerRepository.GetAll();

            IsEditMode = false;
            _calendarEventId = 0;
            _hasPeriod = false;

            Customers.Clear();
            foreach (var customer in customers)
                Customers.Add(customer);

            SelectedCustomer = null;
            Assignments.Clear();
            SelectedAssignment = null;

            CustomerDisplay = string.Empty;
            AssignmentDisplay = string.Empty;
            PeriodHint = string.Empty;

            EventDate = (date ?? DateOnly.FromDateTime(DateTime.Today)).ToDateTime(TimeOnly.MinValue);
            StartTimeText = string.Empty;
            EndTimeText = string.Empty;
            Description = string.Empty;
            ErrorMessage = string.Empty;
        }

        // Formularen udfyldt med en eksisterende begivenhed. Findes den ikke, sendes en fejl videre.
        public void LoadForEdit(int calendarEventId)
        {
            var overview = _calendarEventRepository.GetById(calendarEventId)
                ?? throw new InvalidOperationException("Kalenderbegivenheden findes ikke længere.");

            // Aftaleperioden hentes fra opgaven, så datoen kan kontrolleres
            var assignment = _assignmentRepository.GetOverview()
                .FirstOrDefault(a => a.AssignmentId == overview.AssignmentId)
                ?? throw new InvalidOperationException("Opgaven findes ikke længere.");

            IsEditMode = true;
            _calendarEventId = overview.CalendarEventId;

            _hasPeriod = true;
            _validFrom = assignment.ValidFrom;
            _validTo = assignment.ValidTo;
            PeriodHint = BuildPeriodHint(_validFrom, _validTo);

            CustomerDisplay = overview.CustomerName;
            AssignmentDisplay = overview.Title;

            EventDate = overview.EventDate.ToDateTime(TimeOnly.MinValue);
            StartTimeText = overview.StartTime.ToString("HH:mm");
            EndTimeText = overview.EndTime.ToString("HH:mm");
            Description = overview.Description ?? string.Empty;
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

        private void SetPeriod(Agreement? agreement)
        {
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
            if (IsEditMode)
                _openEventDetails(_calendarEventId, null);
            else
                _showCalendar(null, null);
        }

        private void Save()
        {
            try
            {
                if (!IsEditMode && SelectedAssignment is null)
                {
                    ErrorMessage = "Vælg en opgave.";
                    return;
                }

                if (!_hasPeriod)
                {
                    ErrorMessage = "Opgaven har ingen aftale, så der kan ikke oprettes en begivenhed.";
                    return;
                }

                if (!EventDate.HasValue)
                {
                    ErrorMessage = "Vælg en dato.";
                    return;
                }

                if (!TryParseTime(StartTimeText, out var startTime))
                {
                    ErrorMessage = "Starttid skal skrives som tt:mm, fx 09:00.";
                    return;
                }

                if (!TryParseTime(EndTimeText, out var endTime))
                {
                    ErrorMessage = "Sluttid skal skrives som tt:mm, fx 11:00.";
                    return;
                }

                var date = DateOnly.FromDateTime(EventDate.Value);

                if (IsEditMode)
                    SaveChanges(date, startTime, endTime);
                else
                    SaveNew(date, startTime, endTime);
            }
            catch (ArgumentException ex)
            {
                // Reglerne i modellen: sluttid efter starttid, dato i aftalens periode, notat højst 500 tegn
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
                Debug.WriteLine($"[LOG] Fejl ved gemning af kalenderbegivenhed: {ex.Message}");
                ErrorMessage = "Kalenderbegivenheden kunne ikke gemmes. Prøv igen senere.";
            }
        }

        private void SaveNew(DateOnly date, TimeOnly startTime, TimeOnly endTime)
        {
            var calendarEvent = CalendarEvent.CreateNew(
                SelectedAssignment!.AssignmentId,
                date,
                startTime,
                endTime,
                Description,
                _validFrom,
                _validTo);

            _calendarEventRepository.Add(calendarEvent);

            _showCalendar(calendarEvent.EventDate, "Kalenderbegivenheden blev oprettet.");
        }

        private void SaveChanges(DateOnly date, TimeOnly startTime, TimeOnly endTime)
        {
            // Er begivenheden slettet, siden formularen blev åbnet, oplyses det
            var current = _calendarEventRepository.GetById(_calendarEventId);
            if (current is null)
            {
                _showCalendar(null, "Kalenderbegivenheden findes ikke længere.");
                return;
            }

            var calendarEvent = new CalendarEvent
            {
                CalendarEventId = current.CalendarEventId,
                AssignmentId = current.AssignmentId,
                EventDate = current.EventDate,
                StartTime = current.StartTime,
                EndTime = current.EndTime,
                Description = current.Description
            };

            calendarEvent.Update(date, startTime, endTime, Description, _validFrom, _validTo);

            _calendarEventRepository.Update(calendarEvent);

            _openEventDetails(calendarEvent.CalendarEventId, "Ændringerne er gemt.");
        }

        // Hver ændring af en indtastning fjerner en gammel fejl og opdaterer oversigten
        private void OnInputChanged()
        {
            ErrorMessage = string.Empty;
            OnPropertyChanged(nameof(CanSave));
            UpdateSummary();
        }

        private void UpdateSummary()
        {
            SummaryDateText = string.Empty;
            SummaryTimeText = string.Empty;
            PlannedDurationText = string.Empty;

            if (EventDate.HasValue)
            {
                var text = EventDate.Value.ToString("dddd 'den' d. MMMM yyyy");
                SummaryDateText = $"{char.ToUpper(text[0])}{text[1..]}";
            }

            if (TryParseTime(StartTimeText, out var start)
                && TryParseTime(EndTimeText, out var end)
                && end > start)
            {
                SummaryTimeText = $"{start:HH.mm}–{end:HH.mm}";
                PlannedDurationText = $"Planlagt varighed · {FormatDuration(end - start)}";
            }
        }

        private static bool TryParseTime(string? text, out TimeOnly time) =>
            TimeOnly.TryParseExact(text?.Trim(), TimeFormats, CultureInfo.InvariantCulture, DateTimeStyles.None, out time);

        private static string BuildPeriodHint(DateOnly validFrom, DateOnly? validTo) =>
            validTo.HasValue
                ? $"Aftalens periode: {validFrom:dd.MM.yyyy}–{validTo.Value:dd.MM.yyyy}"
                : $"Aftalens periode: fra {validFrom:dd.MM.yyyy}";

        // Fx "2 timer", "1 time" og "1,5 timer"
        private static string FormatDuration(TimeSpan duration)
        {
            var hours = duration.TotalHours;
            return hours == 1 ? "1 time" : $"{hours:0.##} timer";
        }
    }
}