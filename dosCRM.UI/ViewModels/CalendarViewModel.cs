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
    // Kalenderen (UC-B4): én uge ad gangen, mandag til søndag
    public class CalendarViewModel : ViewModelBase
    {
        // Hvor langt frem "Næste kalenderbegivenhed" kigger
        private const int UpcomingDays = 60;

        private readonly ICalendarEventRepository _calendarEventRepository;
        private readonly Action _openNewEvent;
        private readonly Action _openNewRegistration;
        private readonly Action<int> _openEvent;

        public ObservableCollection<CalendarDayViewModel> Days { get; } = new();

        private DateOnly _weekStart;
        public DateOnly WeekStart
        {
            get => _weekStart;
            private set => SetField(ref _weekStart, value);
        }

        // Fx "16.–22. november 2026 · Uge 47"
        private string _periodText = string.Empty;
        public string PeriodText
        {
            get => _periodText;
            private set => SetField(ref _periodText, value);
        }

        // Fx "Næste kalenderbegivenhed: Nordic Studio · I dag kl. 10.00–11.30". Tom, hvis der ikke er flere planlagte.
        private string _nextEventText = string.Empty;
        public string NextEventText
        {
            get => _nextEventText;
            private set
            {
                if (SetField(ref _nextEventText, value))
                    OnPropertyChanged(nameof(HasNextEvent));
            }
        }

        public bool HasNextEvent => !string.IsNullOrWhiteSpace(NextEventText);

        // Id'et på næste planlagte begivenhed, så "Åbn kalenderbegivenhed" kan åbne den
        private int? _nextEventId;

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

        public RelayCommand PreviousWeekCommand { get; }
        public RelayCommand NextWeekCommand { get; }
        public RelayCommand ThisWeekCommand { get; }
        public RelayCommand NewEventCommand { get; }
        public RelayCommand NewRegistrationCommand { get; }
        public RelayCommand OpenEventCommand { get; }
        public RelayCommand OpenNextEventCommand { get; }

        public CalendarViewModel(
            ICalendarEventRepository calendarEventRepository,
            Action openNewEvent,
            Action openNewRegistration,
            Action<int> openEvent)
        {
            _calendarEventRepository = calendarEventRepository;
            _openNewEvent = openNewEvent;
            _openNewRegistration = openNewRegistration;
            _openEvent = openEvent;

            PreviousWeekCommand = new RelayCommand(() => ShowWeek(WeekStart.AddDays(-7)));
            NextWeekCommand = new RelayCommand(() => ShowWeek(WeekStart.AddDays(7)));
            ThisWeekCommand = new RelayCommand(() => ShowWeek(DateOnly.FromDateTime(DateTime.Today)));
            NewEventCommand = new RelayCommand(_openNewEvent);
            NewRegistrationCommand = new RelayCommand(_openNewRegistration);

            OpenEventCommand = new RelayCommand(parameter =>
            {
                if (parameter is CalendarEventRowViewModel row)
                    _openEvent(row.CalendarEventId);
            });

            OpenNextEventCommand = new RelayCommand(
                () =>
                {
                    if (_nextEventId.HasValue)
                        _openEvent(_nextEventId.Value);
                },
                () => _nextEventId.HasValue);
        }

        // Henter ugen, som dateInWeek ligger i. Uden dato bliver kalenderen på den uge, den sidst viste
        // (første gang: denne uge). Fejler hentningen, bliver den viste uge uændret, og fejlen sendes videre.
        public void LoadWeek(DateOnly? dateInWeek = null, string? message = null)
        {
            var now = DateTime.Now;
            var today = DateOnly.FromDateTime(now);

            var weekStart = StartOfWeek(dateInWeek ?? (WeekStart == default ? today : WeekStart));
            var weekEnd = weekStart.AddDays(6);

            // Alt hentes, før noget på siden ændres
            var weekEvents = _calendarEventRepository.GetByPeriod(weekStart, weekEnd);
            var upcoming = _calendarEventRepository
                .GetByPeriod(today, today.AddDays(UpcomingDays))
                .FirstOrDefault(e => CalendarEvent.GetStatus(e.EventDate, e.EndTime, now) == EventStatus.Planned);

            var rows = weekEvents.Select(e => new CalendarEventRowViewModel(e, now)).ToList();

            Days.Clear();
            for (var i = 0; i < 7; i++)
            {
                var date = weekStart.AddDays(i);
                Days.Add(new CalendarDayViewModel(date, date == today, rows.Where(r => r.Event.EventDate == date)));
            }

            WeekStart = weekStart;
            PeriodText = BuildPeriodText(weekStart, weekEnd);

            _nextEventId = upcoming?.CalendarEventId;
            NextEventText = upcoming is null ? string.Empty : BuildNextEventText(upcoming, today);

            StatusMessage = message ?? string.Empty;
            IsStatusError = false;
        }

        // Bladring: fejler hentningen, bliver man på den viste uge og får en rød besked
        private void ShowWeek(DateOnly dateInWeek)
        {
            try
            {
                LoadWeek(dateInWeek);
            }
            catch (InvalidOperationException ex)
            {
                Debug.WriteLine($"[LOG] {ex.Message}");
                ShowError(ex.Message);
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[LOG] Fejl ved hentning af kalenderen: {ex.Message}");
                ShowError("Kalenderen kunne ikke hentes. Prøv igen senere.");
            }
        }

        private void ShowError(string message)
        {
            StatusMessage = message;
            IsStatusError = true;
        }

        // Ugen starter om mandag
        private static DateOnly StartOfWeek(DateOnly date)
        {
            var daysSinceMonday = ((int)date.DayOfWeek + 6) % 7;
            return date.AddDays(-daysSinceMonday);
        }

        private static string BuildPeriodText(DateOnly start, DateOnly end)
        {
            var weekNumber = ISOWeek.GetWeekOfYear(start.ToDateTime(TimeOnly.MinValue));

            var period = start.Month == end.Month
                ? $"{start.Day}.–{end:d. MMMM yyyy}"
                : $"{start:d. MMM}–{end:d. MMM yyyy}";

            return $"{period} · Uge {weekNumber}";
        }

        private static string BuildNextEventText(CalendarEventOverview next, DateOnly today)
        {
            var day = next.EventDate == today
                ? "I dag"
                : next.EventDate == today.AddDays(1)
                    ? "I morgen"
                    : next.EventDate.ToString("dd.MM.yyyy");

            return $"Næste kalenderbegivenhed: {next.CustomerName} · {day} kl. {next.StartTime:HH.mm}–{next.EndTime:HH.mm}";
        }
    }
}