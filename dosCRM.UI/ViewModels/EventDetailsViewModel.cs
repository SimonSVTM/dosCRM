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
    // Siden for én kalenderbegivenhed (UC-B2 og UC-B5): vis, registrér tid, ret og slet
    public class EventDetailsViewModel : ViewModelBase
    {
        private readonly ICalendarEventRepository _calendarEventRepository;
        private readonly ITimeRegistrationRepository _timeRegistrationRepository;

        // Tilbage til kalenderen: ugen med denne dato og en eventuel besked
        private readonly Action<DateOnly?, string?> _showCalendar;
        private readonly Action<int> _openRegisterTime;
        private readonly Action<int> _openEditEvent;
        private readonly Func<string, string, bool> _confirmDelete;

        private CalendarEventRowViewModel? _event;
        public CalendarEventRowViewModel? Event
        {
            get => _event;
            private set => SetField(ref _event, value);
        }

        // Fx "16.11.2026"
        private string _dateText = string.Empty;
        public string DateText
        {
            get => _dateText;
            private set => SetField(ref _dateText, value);
        }

        // Planlagt varighed, fx "2 timer"
        private string _durationText = string.Empty;
        public string DurationText
        {
            get => _durationText;
            private set => SetField(ref _durationText, value);
        }

        public bool HasDescription => !string.IsNullOrWhiteSpace(Event?.Description);

        // De registreringer, der er knyttet til begivenheden, fx "Konsulenttid · 16.11.2026 · 2,25 timer"
        public ObservableCollection<string> Registrations { get; } = new();
        public bool HasRegistrations => Registrations.Count > 0;

        // UC-B2: kun hvis datoen er i dag eller tidligere, og begivenheden ingen registreringer har
        private bool _canRegisterTime;
        public bool CanRegisterTime
        {
            get => _canRegisterTime;
            private set => SetField(ref _canRegisterTime, value);
        }

        // Forklarer, hvorfor Registrér tid ikke kan bruges. Tom, når den kan.
        private string _registerHint = string.Empty;
        public string RegisterHint
        {
            get => _registerHint;
            private set
            {
                if (SetField(ref _registerHint, value))
                    OnPropertyChanged(nameof(HasRegisterHint));
            }
        }

        public bool HasRegisterHint => !string.IsNullOrWhiteSpace(RegisterHint);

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

        public RelayCommand RegisterTimeCommand { get; }
        public RelayCommand EditCommand { get; }
        public RelayCommand DeleteCommand { get; }
        public RelayCommand BackCommand { get; }

        public EventDetailsViewModel(
            ICalendarEventRepository calendarEventRepository,
            ITimeRegistrationRepository timeRegistrationRepository,
            Action<DateOnly?, string?> showCalendar,
            Action<int> openRegisterTime,
            Action<int> openEditEvent,
            Func<string, string, bool>? confirmDelete = null)
        {
            _calendarEventRepository = calendarEventRepository;
            _timeRegistrationRepository = timeRegistrationRepository;
            _showCalendar = showCalendar;
            _openRegisterTime = openRegisterTime;
            _openEditEvent = openEditEvent;
            _confirmDelete = confirmDelete ?? ((_, _) => true);

            RegisterTimeCommand = new RelayCommand(
                () =>
                {
                    if (Event is not null)
                        _openRegisterTime(Event.CalendarEventId);
                },
                () => CanRegisterTime);

            EditCommand = new RelayCommand(() =>
            {
                if (Event is not null)
                    _openEditEvent(Event.CalendarEventId);
            });

            DeleteCommand = new RelayCommand(DeleteEvent);

            BackCommand = new RelayCommand(() => _showCalendar(Event?.Event.EventDate, null));
        }

        // Henter begivenheden og dens registreringer. Findes den ikke, sendes en fejl videre.
        public void LoadEvent(int calendarEventId, string? message = null)
        {
            var overview = _calendarEventRepository.GetById(calendarEventId)
                ?? throw new InvalidOperationException("Kalenderbegivenheden findes ikke længere.");

            var registrations = GetRegistrations(overview);

            var now = DateTime.Now;
            var today = DateOnly.FromDateTime(now);

            Event = new CalendarEventRowViewModel(overview, now);
            DateText = overview.EventDate.ToString("dd.MM.yyyy");
            DurationText = FormatDuration(overview.EndTime - overview.StartTime);
            OnPropertyChanged(nameof(HasDescription));

            Registrations.Clear();
            foreach (var registration in registrations)
                Registrations.Add($"{ServiceText(registration.ServiceType)} · {registration.WorkDate:dd.MM.yyyy} · {registration.DurationHours:0.00} timer");
            OnPropertyChanged(nameof(HasRegistrations));

            CanRegisterTime = overview.EventDate <= today && registrations.Count == 0;
            RegisterHint = CanRegisterTime ? string.Empty : BuildRegisterHint(overview, today, registrations.Count);

            StatusMessage = message ?? string.Empty;
        }

        // UC-B5: bekræftelse først. Har begivenheden registreringer, nævner advarslen dem konkret.
        private void DeleteEvent()
        {
            if (Event is null)
                return;

            try
            {
                // Friske tal fra databasen, så advarslen passer
                var current = _calendarEventRepository.GetById(Event.CalendarEventId);
                if (current is null)
                {
                    _showCalendar(Event.Event.EventDate, "Kalenderbegivenheden er allerede slettet.");
                    return;
                }

                var registrations = GetRegistrations(current);

                var confirmed = _confirmDelete(
                    BuildDeleteMessage(current, registrations),
                    "Bekræft sletning af kalenderbegivenhed");

                if (!confirmed)
                    return;

                _calendarEventRepository.Delete(current.CalendarEventId);
                _showCalendar(current.EventDate, "Kalenderbegivenheden blev slettet.");
            }
            catch (InvalidOperationException ex)
            {
                Debug.WriteLine($"[LOG] {ex.Message}");
                StatusMessage = ex.Message;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[LOG] Fejl ved sletning af kalenderbegivenhed: {ex.Message}");
                StatusMessage = "Kalenderbegivenheden kunne ikke slettes. Prøv igen senere.";
            }
        }

        private List<TimeRegistration> GetRegistrations(CalendarEventOverview overview) =>
            _timeRegistrationRepository
                .GetByAssignment(overview.AssignmentId)
                .Where(r => r.CalendarEventId == overview.CalendarEventId)
                .OrderBy(r => r.ServiceType)
                .ToList();

        private static string BuildDeleteMessage(CalendarEventOverview ev, List<TimeRegistration> registrations)
        {
            var text =
                $"Er du sikker på, at du vil slette denne kalenderbegivenhed?\n\n" +
                $"{ev.CustomerName} · {ev.Title}\n" +
                $"{ev.EventDate:dd.MM.yyyy} · {ev.StartTime:HH.mm}–{ev.EndTime:HH.mm}";

            if (registrations.Count == 0)
                return text;

            var parts = registrations
                .Select(r => $"{ServiceText(r.ServiceType).ToLower()} {r.DurationHours:0.00} timer");

            var count = registrations.Count == 1 ? "1 tidsregistrering" : $"{registrations.Count} tidsregistreringer";
            var pronoun = registrations.Count == 1 ? "Den slettes" : "De slettes";

            text += $"\n\nBegivenheden har {count} ({string.Join(" og ", parts)}). {pronoun} også.";

            // Fakturerede registreringer indgår i et fakturagrundlag. Det skal brugeren vide, før de slettes.
            if (registrations.Any(r => r.IsInvoiced))
                text += "\n\nMindst én af registreringerne er allerede faktureret. Sletningen sker efter fakturering.";

            return text + " Vil du fortsætte?";
        }

        private static string BuildRegisterHint(CalendarEventOverview ev, DateOnly today, int registrationCount)
        {
            if (registrationCount > 0)
                return "Tiden er allerede registreret. Ret eller slet registreringerne under Tidsregistrering.";

            if (ev.EventDate > today)
                return "Tid kan først registreres, når begivenhedens dato er i dag eller tidligere.";

            return string.Empty;
        }

        private static string ServiceText(ServiceType serviceType) =>
            serviceType == ServiceType.Consulting ? "Konsulenttid" : "Transporttid";

        // Fx "2 timer", "1 time" og "1,5 timer"
        private static string FormatDuration(TimeSpan duration)
        {
            var hours = duration.TotalHours;
            return hours == 1 ? "1 time" : $"{hours:0.##} timer";
        }
    }
}