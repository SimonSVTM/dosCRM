using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Linq;
using dosCRM.Core.Interfaces;
using dosCRM.Core.Models;
using dosCRM.UI.Commands;

namespace dosCRM.UI.ViewModels
{
    // Én række i listen over tidsregistreringer
    public class TimeRegistrationRowViewModel
    {
        public TimeRegistration Registration { get; }
        public string CustomerName { get; }
        public string AssignmentTitle { get; }

        public TimeRegistrationRowViewModel(TimeRegistration registration, string customerName, string assignmentTitle)
        {
            Registration = registration;
            CustomerName = customerName;
            AssignmentTitle = assignmentTitle;
        }

        public int TimeRegistrationId => Registration.TimeRegistrationId;
        public int AssignmentId => Registration.AssignmentId;
        public DateOnly WorkDate => Registration.WorkDate;

        public string DateText => Registration.WorkDate.ToString("dd.MM.yyyy");

        public string ServiceTypeText =>
            Registration.ServiceType == ServiceType.Consulting ? "Konsulenttid" : "Transporttid";

        public string DurationText => $"{Registration.DurationHours:0.00} timer";

        public string Description => Registration.Description ?? string.Empty;
        public bool HasDescription => !string.IsNullOrWhiteSpace(Registration.Description);

        // Viser, om registreringen hører til en kalenderbegivenhed
        public bool IsLinkedToEvent => Registration.CalendarEventId.HasValue;

        // Viser, om registreringen allerede er med i et fakturagrundlag
        public bool IsInvoiced => Registration.IsInvoiced;
        public string LinkText => IsLinkedToEvent ? "Fra kalenderbegivenhed" : string.Empty;
    }

    // Listen over tidsregistreringer (UC-B6) med sletning (UC-B8)
    public class TimeRegistrationListViewModel : ViewModelBase
    {
        private readonly IAssignmentRepository _assignmentRepository;
        private readonly ITimeRegistrationRepository _timeRegistrationRepository;

        // Åbner formularen til en ny tidsregistrering
        private readonly Action _openNewRegistration;

        // Åbner redigering af en registrering: opgavens id og registreringens id
        private readonly Action<int, int> _openEdit;

        // Spørger brugeren, før der slettes (besked, titel) og returnerer true ved "Ja"
        private readonly Func<string, string, bool> _confirmDelete;

        // Alle registreringer fra databasen. Filtrene arbejder på disse.
        private List<TimeRegistrationRowViewModel> _allRows = new();

        public ObservableCollection<TimeRegistrationRowViewModel> Registrations { get; } = new();

        // Opgaverne, man kan filtrere på
        public ObservableCollection<AssignmentOverview> Assignments { get; } = new();

        // Ingen valgt opgave betyder alle opgaver
        private AssignmentOverview? _selectedAssignment;
        public AssignmentOverview? SelectedAssignment
        {
            get => _selectedAssignment;
            set
            {
                if (SetField(ref _selectedAssignment, value))
                    ApplyFilter();
            }
        }

        private DateTime? _fromDate;
        public DateTime? FromDate
        {
            get => _fromDate;
            set
            {
                if (SetField(ref _fromDate, value))
                    ApplyFilter();
            }
        }

        private DateTime? _toDate;
        public DateTime? ToDate
        {
            get => _toDate;
            set
            {
                if (SetField(ref _toDate, value))
                    ApplyFilter();
            }
        }

        private TimeRegistrationRowViewModel? _selectedRegistration;
        public TimeRegistrationRowViewModel? SelectedRegistration
        {
            get => _selectedRegistration;
            set => SetField(ref _selectedRegistration, value);
        }

        // Fx "3 registreringer · 5,50 timer"
        private string _summaryText = string.Empty;
        public string SummaryText
        {
            get => _summaryText;
            private set => SetField(ref _summaryText, value);
        }

        // Vises, når listen er tom
        private string _emptyText = string.Empty;
        public string EmptyText
        {
            get => _emptyText;
            private set
            {
                if (SetField(ref _emptyText, value))
                    OnPropertyChanged(nameof(IsEmpty));
            }
        }

        public bool IsEmpty => !string.IsNullOrWhiteSpace(EmptyText);

        private string _statusMessage = string.Empty;
        public string StatusMessage
        {
            get => _statusMessage;
            private set
            {
                if (SetField(ref _statusMessage, value))
                    OnPropertyChanged(nameof(HasStatusMessage));
            }
        }

        public bool HasStatusMessage => !string.IsNullOrWhiteSpace(StatusMessage);

        // Rød besked (fejl) eller grøn besked (bekræftelse)
        private bool _isStatusError;
        public bool IsStatusError
        {
            get => _isStatusError;
            private set => SetField(ref _isStatusError, value);
        }

        public RelayCommand NewRegistrationCommand { get; }
        public RelayCommand EditCommand { get; }
        public RelayCommand DeleteCommand { get; }
        public RelayCommand ClearFilterCommand { get; }

        public TimeRegistrationListViewModel(
            IAssignmentRepository assignmentRepository,
            ITimeRegistrationRepository timeRegistrationRepository,
            Action openNewRegistration,
            Action<int, int> openEdit,
            Func<string, string, bool>? confirmDelete = null)
        {
            _assignmentRepository = assignmentRepository;
            _timeRegistrationRepository = timeRegistrationRepository;
            _openNewRegistration = openNewRegistration;
            _openEdit = openEdit;
            _confirmDelete = confirmDelete ?? ((_, _) => true);

            NewRegistrationCommand = new RelayCommand(_openNewRegistration);

            // Rediger og slet virker på den række, der er valgt, eller på rækken fra knappen
            EditCommand = new RelayCommand(
                parameter =>
                {
                    var row = parameter as TimeRegistrationRowViewModel ?? SelectedRegistration;
                    if (row is not null)
                        _openEdit(row.AssignmentId, row.TimeRegistrationId);
                },
                parameter => parameter is TimeRegistrationRowViewModel || SelectedRegistration is not null);

            DeleteCommand = new RelayCommand(
                parameter => Delete(parameter as TimeRegistrationRowViewModel ?? SelectedRegistration),
                parameter => parameter is TimeRegistrationRowViewModel || SelectedRegistration is not null);

            ClearFilterCommand = new RelayCommand(ClearFilter);
        }

        // Henter alle registreringer. Fejler hentningen, er siden uændret, og fejlen sendes videre.
        public void Load(string? message = null)
        {
            // Alt hentes, før noget på siden ændres
            var overviews = _assignmentRepository.GetOverview();
            var rows = new List<TimeRegistrationRowViewModel>();

            foreach (var overview in overviews)
            {
                foreach (var registration in _timeRegistrationRepository.GetByAssignment(overview.AssignmentId))
                    rows.Add(new TimeRegistrationRowViewModel(registration, overview.CustomerName, overview.Title));
            }

            // Nyeste dato først. Samme dato: nyeste registrering først.
            _allRows = rows
                .OrderByDescending(r => r.WorkDate)
                .ThenByDescending(r => r.TimeRegistrationId)
                .ToList();

            // Den valgte opgave huskes, hvis den stadig findes
            var selectedId = SelectedAssignment?.AssignmentId;

            Assignments.Clear();
            foreach (var overview in overviews.OrderBy(o => o.CustomerName).ThenBy(o => o.Title))
                Assignments.Add(overview);

            _selectedAssignment = Assignments.FirstOrDefault(a => a.AssignmentId == selectedId);
            OnPropertyChanged(nameof(SelectedAssignment));

            StatusMessage = message ?? string.Empty;
            IsStatusError = false;

            ApplyFilter();
        }

        private void ClearFilter()
        {
            _selectedAssignment = null;
            _fromDate = null;
            _toDate = null;

            OnPropertyChanged(nameof(SelectedAssignment));
            OnPropertyChanged(nameof(FromDate));
            OnPropertyChanged(nameof(ToDate));

            ApplyFilter();
        }

        // Viser de registreringer, der passer til opgave og periode
        private void ApplyFilter()
        {
            IEnumerable<TimeRegistrationRowViewModel> filtered = _allRows;

            if (SelectedAssignment is not null)
                filtered = filtered.Where(r => r.AssignmentId == SelectedAssignment.AssignmentId);

            if (FromDate.HasValue)
            {
                var from = DateOnly.FromDateTime(FromDate.Value);
                filtered = filtered.Where(r => r.WorkDate >= from);
            }

            if (ToDate.HasValue)
            {
                var to = DateOnly.FromDateTime(ToDate.Value);
                filtered = filtered.Where(r => r.WorkDate <= to);
            }

            var result = filtered.ToList();

            Registrations.Clear();
            foreach (var row in result)
                Registrations.Add(row);

            SelectedRegistration = null;

            var total = result.Sum(r => r.Registration.DurationHours);
            SummaryText = $"{result.Count} registreringer · {total:0.00} timer";

            if (result.Count > 0)
                EmptyText = string.Empty;
            else if (_allRows.Count == 0)
                EmptyText = "Der er ikke registreret tid endnu.";
            else
                EmptyText = "Ingen registreringer passer til filteret.";
        }

        // UC-B8: slet efter bekræftelse
        private void Delete(TimeRegistrationRowViewModel? row)
        {
            if (row is null)
                return;

            var question =
                $"Vil du slette registreringen?\n\n" +
                $"{row.CustomerName} · {row.AssignmentTitle}\n" +
                $"{row.DateText} · {row.ServiceTypeText} · {row.DurationText}";

            // En faktureret registrering indgår i et fakturagrundlag. Det skal brugeren vide, før den slettes.
            if (row.IsInvoiced)
                question += "\n\nDenne registrering er allerede faktureret. Sletningen sker efter fakturering. Er du sikker?";

            if (!_confirmDelete(question, "Bekræft sletning af tidsregistrering"))
                return;

            try
            {
                _timeRegistrationRepository.Delete(row.TimeRegistrationId);
                Load("Tidsregistreringen blev slettet.");
            }
            catch (InvalidOperationException ex)
            {
                // Fx at registreringen allerede er slettet. Listen hentes igen, så den er opdateret.
                Debug.WriteLine($"[LOG] {ex.Message}");
                Reload(ex.Message);
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[LOG] Fejl ved sletning af tidsregistrering: {ex.Message}");
                StatusMessage = "Tidsregistreringen kunne ikke slettes. Prøv igen senere.";
                IsStatusError = true;
            }
        }

        // Henter listen igen og viser en rød besked
        private void Reload(string errorMessage)
        {
            try
            {
                Load();
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[LOG] Kunne ikke hente listen igen: {ex.Message}");
            }

            StatusMessage = errorMessage;
            IsStatusError = true;
        }
    }
}