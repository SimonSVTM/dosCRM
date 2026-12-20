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
    // Et valg i listen over ydelsestyper
    public class ServiceTypeOption
    {
        public ServiceType Value { get; }
        public string Text { get; }

        public ServiceTypeOption(ServiceType value, string text)
        {
            Value = value;
            Text = text;
        }
    }

    // Redigering af én tidsregistrering (UC-B7)
    public class EditTimeRegistrationViewModel : ViewModelBase
    {
        private readonly IAssignmentRepository _assignmentRepository;
        private readonly ITimeRegistrationRepository _timeRegistrationRepository;

        // Tilbage til listen over tidsregistreringer med en eventuel besked
        private readonly Action<string?> _showRegistrations;

        // Registreringen, der redigeres, og aftalens periode (bruges til kontrol af datoen)
        private TimeRegistration? _registration;
        private DateOnly _validFrom;
        private DateOnly? _validTo;

        // Den afrundede varighed, som vises som resultat. Null, hvis indtastningen er ugyldig.
        private decimal? _duration;

        public ObservableCollection<ServiceTypeOption> ServiceTypes { get; } = new()
        {
            new ServiceTypeOption(ServiceType.Consulting, "Konsulenttid"),
            new ServiceTypeOption(ServiceType.Transport, "Transporttid")
        };

        // Kunde og opgave vises, men kan ikke ændres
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

        // Fx "Aftalens periode: 01.01.2026–31.12.2026"
        private string _periodHint = string.Empty;
        public string PeriodHint
        {
            get => _periodHint;
            private set => SetField(ref _periodHint, value);
        }

        // "Fra kalenderbegivenhed" eller tom
        private string _linkText = string.Empty;
        public string LinkText
        {
            get => _linkText;
            private set
            {
                if (SetField(ref _linkText, value))
                    OnPropertyChanged(nameof(IsLinkedToEvent));
            }
        }

        public bool IsLinkedToEvent => !string.IsNullOrWhiteSpace(LinkText);

        // En faktureret registrering må stadig rettes, men brugeren skal vide, at den allerede indgår i et fakturagrundlag
        private bool _isInvoiced;
        public bool IsInvoiced
        {
            get => _isInvoiced;
            private set => SetField(ref _isInvoiced, value);
        }

        public string InvoicedText => "Denne registrering er allerede faktureret. Rettelsen sker efter fakturering.";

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

        private ServiceTypeOption? _selectedServiceType;
        public ServiceTypeOption? SelectedServiceType
        {
            get => _selectedServiceType;
            set
            {
                if (SetField(ref _selectedServiceType, value))
                    OnInputChanged();
            }
        }

        // Timer og minutter skrives hver for sig. Tomt felt tæller som 0.
        private string _hoursText = "0";
        public string HoursText
        {
            get => _hoursText;
            set
            {
                if (SetField(ref _hoursText, value))
                    OnInputChanged();
            }
        }

        private string _minutesText = "0";
        public string MinutesText
        {
            get => _minutesText;
            set
            {
                if (SetField(ref _minutesText, value))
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

        // Fx "1 t 10 min → 1,25 timer"
        private string _resultText = string.Empty;
        public string ResultText
        {
            get => _resultText;
            private set => SetField(ref _resultText, value);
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

        // Gem er kun aktiv, når dato og ydelsestype er valgt, og varigheden er over nul
        public bool CanSave =>
            _registration is not null
            && WorkDate.HasValue
            && SelectedServiceType is not null
            && (_duration ?? 0) > 0;

        public RelayCommand SaveCommand { get; }
        public RelayCommand CancelCommand { get; }

        public EditTimeRegistrationViewModel(
            IAssignmentRepository assignmentRepository,
            ITimeRegistrationRepository timeRegistrationRepository,
            Action<string?> showRegistrations)
        {
            _assignmentRepository = assignmentRepository;
            _timeRegistrationRepository = timeRegistrationRepository;
            _showRegistrations = showRegistrations;

            SaveCommand = new RelayCommand(Save, () => CanSave);
            CancelCommand = new RelayCommand(() => _showRegistrations(null));
        }

        // Henter registreringen og udfylder formularen. Findes den ikke længere, sendes en fejl videre.
        public void Load(int assignmentId, int timeRegistrationId)
        {
            var assignment = _assignmentRepository.GetOverview()
                .FirstOrDefault(a => a.AssignmentId == assignmentId)
                ?? throw new InvalidOperationException("Opgaven findes ikke længere.");

            var registration = _timeRegistrationRepository.GetByAssignment(assignmentId)
                .FirstOrDefault(r => r.TimeRegistrationId == timeRegistrationId)
                ?? throw new InvalidOperationException("Tidsregistreringen findes ikke længere.");

            _registration = registration;
            _validFrom = assignment.ValidFrom;
            _validTo = assignment.ValidTo;

            CustomerDisplay = assignment.CustomerName;
            AssignmentDisplay = assignment.Title;
            PeriodHint = _validTo.HasValue
                ? $"Aftalens periode: {_validFrom:dd.MM.yyyy}–{_validTo.Value:dd.MM.yyyy}"
                : $"Aftalens periode: fra {_validFrom:dd.MM.yyyy}";
            LinkText = registration.CalendarEventId.HasValue ? "Fra kalenderbegivenhed" : string.Empty;
            IsInvoiced = registration.IsInvoiced;

            // Den gemte varighed (i timer) deles op i hele timer og minutter
            var totalMinutes = (int)Math.Round(registration.DurationHours * 60m);

            _workDate = registration.WorkDate.ToDateTime(TimeOnly.MinValue);
            _selectedServiceType = ServiceTypes.First(s => s.Value == registration.ServiceType);
            _hoursText = (totalMinutes / 60).ToString();
            _minutesText = (totalMinutes % 60).ToString();
            _description = registration.Description ?? string.Empty;

            OnPropertyChanged(nameof(WorkDate));
            OnPropertyChanged(nameof(SelectedServiceType));
            OnPropertyChanged(nameof(HoursText));
            OnPropertyChanged(nameof(MinutesText));
            OnPropertyChanged(nameof(Description));

            OnInputChanged();
        }

        private void Save()
        {
            if (_registration is null)
                return;

            try
            {
                if (!WorkDate.HasValue)
                {
                    ErrorMessage = "Vælg en dato.";
                    return;
                }

                if (SelectedServiceType is null)
                {
                    ErrorMessage = "Vælg en ydelsestype.";
                    return;
                }

                if (!TryParseWhole(HoursText, out var hours) || !TryParseWhole(MinutesText, out var minutes))
                {
                    ErrorMessage = "Timer og minutter skal være hele tal.";
                    return;
                }

                var date = DateOnly.FromDateTime(WorkDate.Value);
                var today = DateOnly.FromDateTime(DateTime.Today);

                // Modellen kontrollerer varighed, dato og beskrivelse og afrunder til kvarter
                _registration.Update(
                    date, SelectedServiceType.Value, hours, minutes,
                    today, _validFrom, _validTo, Description);

                _timeRegistrationRepository.Update(_registration);

                _showRegistrations("Ændringerne er gemt.");
            }
            catch (ArgumentException ex)
            {
                // Reglerne i modellen: varighed, dato i aftalens periode og ikke i fremtiden, beskrivelse højst 500 tegn
                ErrorMessage = ex.Message;
            }
            catch (InvalidOperationException ex)
            {
                // Beskeden kommer fra repository og er skrevet til brugeren (fx at registreringen er slettet)
                Debug.WriteLine($"[LOG] {ex.Message}");
                ErrorMessage = ex.Message;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[LOG] Fejl ved ændring af tidsregistrering: {ex.Message}");
                ErrorMessage = "Ændringerne kunne ikke gemmes. Prøv igen senere.";
            }
        }

        // Hver ændring af en indtastning fjerner en gammel fejl og opdaterer resultatet
        private void OnInputChanged()
        {
            ErrorMessage = string.Empty;
            UpdateResult();
            OnPropertyChanged(nameof(CanSave));
        }

        private void UpdateResult()
        {
            if (!TryParseWhole(HoursText, out var hours) || !TryParseWhole(MinutesText, out var minutes))
            {
                _duration = null;
                ResultText = "Timer og minutter skal være hele tal.";
                return;
            }

            try
            {
                _duration = TimeRegistration.ToQuarterHours(hours, minutes);
                ResultText = _duration == 0
                    ? "Varigheden skal være over nul."
                    : $"{hours} t {minutes} min → {_duration:0.00} timer";
            }
            catch (ArgumentException ex)
            {
                _duration = null;
                ResultText = ex.Message;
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
    }
}