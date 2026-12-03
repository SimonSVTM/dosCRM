using dosCRM.Core.Interfaces;
using dosCRM.Core.Models;
using dosCRM.UI.Commands;
using System;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Globalization;
using System.Linq;

namespace dosCRM.UI.ViewModels
{
    public class CustomerDetailsViewModel : ViewModelBase
    {
        private readonly IContactPersonRepository _contactPersonRepository;
        private readonly IAssignmentRepository _assignmentRepository;
        private readonly IAssignmentNoteRepository _noteRepository;

        private Customer _customer = new();
        public Customer Customer
        {
            get => _customer;
            set => SetField(ref _customer, value);
        }

        // Banneren øverst på siden. Fejl vises ved det kort, de hører til.
        private string _statusMessage = "Her kan du tilføje kontaktpersoner og oprette kundens opgaver.";
        public string StatusMessage
        {
            get => _statusMessage;
            set => SetField(ref _statusMessage, value);
        }

        // Kontaktpersoner
        public ObservableCollection<ContactPerson> ContactPersons { get; } = new();

        private ContactPerson? _editingContactPerson;
        public bool IsEditingContact => _editingContactPerson != null;
        public string ContactFormHeading => IsEditingContact ? "Rediger kontaktperson" : "Tilføj kontaktperson";
        public string ContactSubmitButtonText => IsEditingContact ? "Opdater kontaktperson" : "Gem kontaktperson";

        private string _contactName = string.Empty;
        public string ContactName
        {
            get => _contactName;
            set => SetField(ref _contactName, value);
        }

        private string _contactEmail = string.Empty;
        public string ContactEmail
        {
            get => _contactEmail;
            set => SetField(ref _contactEmail, value);
        }

        private string _contactPhone = string.Empty;
        public string ContactPhone
        {
            get => _contactPhone;
            set => SetField(ref _contactPhone, value);
        }

        private string _contactMessage = string.Empty;
        public string ContactMessage
        {
            get => _contactMessage;
            set
            {
                if (SetField(ref _contactMessage, value))
                    OnPropertyChanged(nameof(HasContactMessage));
            }
        }

        public bool HasContactMessage => !string.IsNullOrWhiteSpace(ContactMessage);

        private bool _isContactError;
        public bool IsContactError
        {
            get => _isContactError;
            set => SetField(ref _isContactError, value);
        }

        // Opgaver (med aftalens tekster)
        public ObservableCollection<AssignmentRowViewModel> Assignments { get; } = new();

        public bool HasNoAssignment => Assignments.Count == 0;

        private string _assignmentTitle = string.Empty;
        public string AssignmentTitle
        {
            get => _assignmentTitle;
            set => SetField(ref _assignmentTitle, value);
        }

        private string _assignmentDescription = string.Empty;
        public string AssignmentDescription
        {
            get => _assignmentDescription;
            set => SetField(ref _assignmentDescription, value);
        }

        // Aftale (oprettes sammen med opgaven)
        public record FrequencyOption(string Value, string Display);

        public ObservableCollection<FrequencyOption> FrequencyOptions { get; } = new()
        {
            new FrequencyOption("Weekly", "Ugentlig"),
            new FrequencyOption("Biweekly", "Hver 14. dag"),
            new FrequencyOption("Monthly", "Månedlig")
        };

        private DateTime? _validFromDate;
        public DateTime? ValidFromDate
        {
            get => _validFromDate;
            set => SetField(ref _validFromDate, value);
        }

        private DateTime? _validToDate;
        public DateTime? ValidToDate
        {
            get => _validToDate;
            set => SetField(ref _validToDate, value);
        }

        private string _hourlyRateText = string.Empty;
        public string HourlyRateText
        {
            get => _hourlyRateText;
            set => SetField(ref _hourlyRateText, value);
        }

        private bool _transportBillable;
        public bool TransportBillable
        {
            get => _transportBillable;
            set => SetField(ref _transportBillable, value);
        }

        private string _transportHourlyRateText = string.Empty;
        public string TransportHourlyRateText
        {
            get => _transportHourlyRateText;
            set => SetField(ref _transportHourlyRateText, value);
        }

        private string _reportingFrequency = "Weekly";
        public string ReportingFrequency
        {
            get => _reportingFrequency;
            set => SetField(ref _reportingFrequency, value);
        }

        private string _agreementDocumentPath = string.Empty;
        public string AgreementDocumentPath
        {
            get => _agreementDocumentPath;
            set => SetField(ref _agreementDocumentPath, value);
        }

        private string _assignmentMessage = string.Empty;
        public string AssignmentMessage
        {
            get => _assignmentMessage;
            set
            {
                if (SetField(ref _assignmentMessage, value))
                    OnPropertyChanged(nameof(HasAssignmentMessage));
            }
        }

        public bool HasAssignmentMessage => !string.IsNullOrWhiteSpace(AssignmentMessage);

        private bool _isAssignmentError;
        public bool IsAssignmentError
        {
            get => _isAssignmentError;
            set => SetField(ref _isAssignmentError, value);
        }

        // Noter (hører til en opgave)
        public ObservableCollection<AssignmentNote> Notes { get; } = new();

        public bool HasNoNotes => Notes.Count == 0;

        private AssignmentRowViewModel? _selectedNoteAssignment;
        public AssignmentRowViewModel? SelectedNoteAssignment
        {
            get => _selectedNoteAssignment;
            set
            {
                if (SetField(ref _selectedNoteAssignment, value))
                {
                    NoteMessage = string.Empty;
                    IsNoteError = false;
                    LoadNotes();
                }
            }
        }

        private string _noteText = string.Empty;
        public string NoteText
        {
            get => _noteText;
            set => SetField(ref _noteText, value);
        }

        private string _noteMessage = string.Empty;
        public string NoteMessage
        {
            get => _noteMessage;
            set
            {
                if (SetField(ref _noteMessage, value))
                    OnPropertyChanged(nameof(HasNoteMessage));
            }
        }

        public bool HasNoteMessage => !string.IsNullOrWhiteSpace(NoteMessage);

        private bool _isNoteError;
        public bool IsNoteError
        {
            get => _isNoteError;
            set => SetField(ref _isNoteError, value);
        }

        public RelayCommand SaveContactPersonCommand { get; }
        public RelayCommand BeginEditContactCommand { get; }
        public RelayCommand CancelEditContactCommand { get; }
        public RelayCommand CreateAssignmentCommand { get; }
        public RelayCommand AddNoteCommand { get; }

        private readonly Action<Customer>? _openEditCustomer;

        public RelayCommand EditCustomerCommand { get; }

        public CustomerDetailsViewModel(
            IContactPersonRepository contactPersonRepository,
            IAssignmentRepository assignmentRepository,
            IAssignmentNoteRepository noteRepository)
            : this(contactPersonRepository, assignmentRepository, noteRepository, null)
        {
        }

        public CustomerDetailsViewModel(
            IContactPersonRepository contactPersonRepository,
            IAssignmentRepository assignmentRepository,
            IAssignmentNoteRepository noteRepository,
            Action<Customer>? openEditCustomer)
        {
            _contactPersonRepository = contactPersonRepository;
            _assignmentRepository = assignmentRepository;
            _noteRepository = noteRepository;
            _openEditCustomer = openEditCustomer;

            EditCustomerCommand = new RelayCommand(
                () => _openEditCustomer?.Invoke(Customer),
                () => _openEditCustomer != null);

            SaveContactPersonCommand = new RelayCommand(SaveContactPerson);
            BeginEditContactCommand = new RelayCommand(parameter =>
            {
                if (parameter is ContactPerson contact)
                    BeginEditContact(contact);
            });
            CancelEditContactCommand = new RelayCommand(ResetContactForm);
            CreateAssignmentCommand = new RelayCommand(CreateAssignment);
            AddNoteCommand = new RelayCommand(AddNote);
        }

        public void LoadCustomer(Customer customer, string? initialBannerMessage = null)
        {
            Customer = customer;
            StatusMessage = initialBannerMessage
                ?? "Her kan du tilføje kontaktpersoner og oprette kundens opgaver.";

            ResetContactForm();
            ContactMessage = string.Empty;
            IsContactError = false;

            ResetAssignmentForm();
            AssignmentMessage = string.Empty;
            IsAssignmentError = false;

            ContactPersons.Clear();
            foreach (var cp in _contactPersonRepository.GetByCustomer(customer.CustomerId))
                ContactPersons.Add(cp);

            Assignments.Clear();
            foreach (var assignment in _assignmentRepository.GetByCustomer(customer.CustomerId))
                Assignments.Add(new AssignmentRowViewModel(assignment));

            OnPropertyChanged(nameof(HasNoAssignment));

            // Noter: start med den nyeste opgave valgt
            Notes.Clear();
            NoteText = string.Empty;
            NoteMessage = string.Empty;
            IsNoteError = false;
            SelectedNoteAssignment = Assignments.FirstOrDefault();
            OnPropertyChanged(nameof(HasNoNotes));
        }

        private void BeginEditContact(ContactPerson contact)
        {
            _editingContactPerson = contact;
            ContactName = contact.Name;
            ContactEmail = contact.Email ?? string.Empty;
            ContactPhone = contact.Phone ?? string.Empty;
            ContactMessage = string.Empty;
            IsContactError = false;

            OnPropertyChanged(nameof(IsEditingContact));
            OnPropertyChanged(nameof(ContactFormHeading));
            OnPropertyChanged(nameof(ContactSubmitButtonText));
        }

        private void ResetContactForm()
        {
            _editingContactPerson = null;
            ContactName = string.Empty;
            ContactEmail = string.Empty;
            ContactPhone = string.Empty;

            OnPropertyChanged(nameof(IsEditingContact));
            OnPropertyChanged(nameof(ContactFormHeading));
            OnPropertyChanged(nameof(ContactSubmitButtonText));
        }

        private void ResetAssignmentForm()
        {
            AssignmentTitle = string.Empty;
            AssignmentDescription = string.Empty;
            ValidFromDate = null;
            ValidToDate = null;
            HourlyRateText = string.Empty;
            TransportBillable = false;
            TransportHourlyRateText = string.Empty;
            ReportingFrequency = "Weekly";
            AgreementDocumentPath = string.Empty;
        }

        private void SaveContactPerson()
        {
            try
            {
                // Valider først, så en fejl ikke ændrer noget i listen
                var validated = ContactPerson.CreateNew(Customer.CustomerId, ContactName, ContactPhone, ContactEmail);

                if (_editingContactPerson != null)
                {
                    validated.ContactPersonId = _editingContactPerson.ContactPersonId;
                    _contactPersonRepository.Update(validated);

                    ResetContactForm();

                    // Genindlæs kontaktpersoner så alle felter i listen opdateres
                    ContactPersons.Clear();
                    foreach (var cp in _contactPersonRepository.GetByCustomer(Customer.CustomerId))
                        ContactPersons.Add(cp);

                    ShowContactSuccess($"Kontaktpersonen '{validated.Name}' blev opdateret.");
                    return;
                }

                _contactPersonRepository.Add(validated);
                ContactPersons.Insert(0, validated);
                ResetContactForm();

                ShowContactSuccess($"Kontaktpersonen '{validated.Name}' blev gemt.");
            }
            catch (ArgumentException ex)
            {
                ShowContactError(CleanMessage(ex.Message));
            }
            catch (InvalidOperationException ex)
            {
                // Beskeden kommer fra repository og er skrevet til brugeren
                Debug.WriteLine($"[LOG] {ex.Message}");
                ShowContactError(ex.Message);
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[LOG] Fejl ved gemning/opdatering af kontaktperson: {ex.Message}");
                ShowContactError("Kontaktpersonen kunne ikke gemmes. Prøv igen senere.");
            }
        }

        private void CreateAssignment()
        {
            try
            {
                var assignment = Assignment.CreateNew(Customer.CustomerId, AssignmentTitle, AssignmentDescription);

                if (ValidFromDate is null)
                {
                    ShowAssignmentError("Startdato skal vælges.");
                    return;
                }

                if (!TryParseAmount(HourlyRateText, out var hourlyRate))
                {
                    ShowAssignmentError("Timeprisen skal være et tal, fx 850 eller 850,50.");
                    return;
                }

                decimal? transportRate = null;
                if (!string.IsNullOrWhiteSpace(TransportHourlyRateText))
                {
                    if (!TryParseAmount(TransportHourlyRateText, out var parsed))
                    {
                        ShowAssignmentError("Transporttimeprisen skal være et tal, fx 350 eller 350,50.");
                        return;
                    }
                    transportRate = parsed;
                }

                var agreement = Agreement.CreateNew(
                    DateOnly.FromDateTime(ValidFromDate.Value),
                    hourlyRate,
                    TransportBillable,
                    ReportingFrequency,
                    ValidToDate.HasValue ? DateOnly.FromDateTime(ValidToDate.Value) : null,
                    TransportBillable ? transportRate : null,
                    AgreementDocumentPath);

                _assignmentRepository.Add(assignment, agreement);

                var row = new AssignmentRowViewModel(assignment, agreement);
                Assignments.Insert(0, row);
                OnPropertyChanged(nameof(HasNoAssignment));

                ResetAssignmentForm();

                // Den nye opgave er klar til noter
                SelectedNoteAssignment = row;

                IsAssignmentError = false;
                AssignmentMessage = $"Opgaven '{assignment.Title}' og aftalen blev oprettet.";
            }
            catch (ArgumentException ex)
            {
                ShowAssignmentError(CleanMessage(ex.Message));
            }
            catch (InvalidOperationException ex)
            {
                // Beskeden kommer fra repository og er skrevet til brugeren
                Debug.WriteLine($"[LOG] {ex.Message}");
                ShowAssignmentError(ex.Message);
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[LOG] Fejl ved oprettelse af opgave og aftale: {ex.Message}");
                ShowAssignmentError("Opgaven og aftalen kunne ikke oprettes. Prøv igen senere.");
            }
        }

        private void LoadNotes()
        {
            Notes.Clear();

            if (SelectedNoteAssignment is not null)
            {
                try
                {
                    foreach (var note in _noteRepository.GetByAssignment(SelectedNoteAssignment.AssignmentId))
                        Notes.Add(note);
                }
                catch (Exception ex)
                {
                    Debug.WriteLine($"[LOG] Fejl ved hentning af noter: {ex.Message}");
                    ShowNoteError("Noterne kunne ikke hentes. Prøv igen senere.");
                }
            }

            OnPropertyChanged(nameof(HasNoNotes));
        }

        private void AddNote()
        {
            if (SelectedNoteAssignment is null)
            {
                ShowNoteError("Vælg en opgave, før du skriver en note.");
                return;
            }

            try
            {
                var note = AssignmentNote.CreateNew(SelectedNoteAssignment.AssignmentId, NoteText);

                _noteRepository.Add(note);
                Notes.Insert(0, note);
                OnPropertyChanged(nameof(HasNoNotes));

                NoteText = string.Empty;
                IsNoteError = false;
                NoteMessage = "Noten blev gemt.";
            }
            catch (ArgumentException ex)
            {
                ShowNoteError(CleanMessage(ex.Message));
            }
            catch (InvalidOperationException ex)
            {
                // Beskeden kommer fra repository og er skrevet til brugeren
                Debug.WriteLine($"[LOG] {ex.Message}");
                ShowNoteError(ex.Message);
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[LOG] Fejl ved gemning af note: {ex.Message}");
                ShowNoteError("Noten kunne ikke gemmes. Prøv igen senere.");
            }
        }

        private void ShowContactSuccess(string message)
        {
            IsContactError = false;
            ContactMessage = message;
        }

        private void ShowContactError(string message)
        {
            IsContactError = true;
            ContactMessage = message;
        }

        private void ShowAssignmentError(string message)
        {
            IsAssignmentError = true;
            AssignmentMessage = message;
        }

        private void ShowNoteError(string message)
        {
            IsNoteError = true;
            NoteMessage = message;
        }

        // Et beløb må kun have decimalkomma og evt. minus. Tusindtalsseparator er ikke tilladt,
        // ellers bliver "800.50" læst som 80050 på dansk.
        private static bool TryParseAmount(string? text, out decimal value) =>
            decimal.TryParse(
                text?.Trim(),
                NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign,
                CultureInfo.CurrentCulture,
                out value);

        // ArgumentException lægger " (Parameter 'navn')" bag på beskeden. Det skal brugeren ikke se.
        private static string CleanMessage(string message)
        {
            var index = message.IndexOf(" (Parameter", StringComparison.Ordinal);
            return index >= 0 ? message[..index] : message;
        }
    }
}