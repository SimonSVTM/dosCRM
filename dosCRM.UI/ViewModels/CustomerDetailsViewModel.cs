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

        private string _statusMessage = "Kunden er oprettet. Tilføj kontaktpersoner og opret kundens første opgave.";
        public string StatusMessage
        {
            get => _statusMessage;
            set => SetField(ref _statusMessage, value);
        }

        private bool _isStatusError;
        public bool IsStatusError
        {
            get => _isStatusError;
            set => SetField(ref _isStatusError, value);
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

        // Opgaver
        public ObservableCollection<Assignment> Assignments { get; } = new();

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

        // Noter (hører til en opgave)
        public ObservableCollection<AssignmentNote> Notes { get; } = new();

        public bool HasNoNotes => Notes.Count == 0;

        private Assignment? _selectedNoteAssignment;
        public Assignment? SelectedNoteAssignment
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
            IsStatusError = false;
            StatusMessage = initialBannerMessage
                ?? "Kunden er oprettet. Tilføj kontaktpersoner og opret kundens første opgave.";

            ResetContactForm();
            ResetAssignmentForm();

            ContactPersons.Clear();
            foreach (var cp in _contactPersonRepository.GetByCustomer(customer.CustomerId))
                ContactPersons.Add(cp);

            Assignments.Clear();
            foreach (var assignment in _assignmentRepository.GetByCustomer(customer.CustomerId))
                Assignments.Add(assignment);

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
            if (string.IsNullOrWhiteSpace(ContactName))
            {
                ShowError("Kontaktpersonens navn skal udfyldes.");
                return;
            }

            try
            {
                if (_editingContactPerson != null)
                {
                    _editingContactPerson.Name = ContactName.Trim();
                    _editingContactPerson.Phone = string.IsNullOrWhiteSpace(ContactPhone) ? null : ContactPhone.Trim();
                    _editingContactPerson.Email = string.IsNullOrWhiteSpace(ContactEmail) ? null : ContactEmail.Trim();

                    _contactPersonRepository.Update(_editingContactPerson);

                    var updatedName = _editingContactPerson.Name;
                    ResetContactForm();

                    // Genindlæs kontaktpersoner så alle felter i listen opdateres
                    ContactPersons.Clear();
                    foreach (var cp in _contactPersonRepository.GetByCustomer(Customer.CustomerId))
                        ContactPersons.Add(cp);

                    IsStatusError = false;
                    StatusMessage = $"Kontaktpersonen '{updatedName}' blev opdateret.";
                    return;
                }

                var contact = ContactPerson.CreateNew(Customer.CustomerId, ContactName, ContactPhone, ContactEmail);

                _contactPersonRepository.Add(contact);
                ContactPersons.Insert(0, contact);
                ResetContactForm();

                IsStatusError = false;
                StatusMessage = $"Kontaktpersonen '{contact.Name}' blev gemt.";
            }
            catch (ArgumentException ex)
            {
                ShowError(CleanMessage(ex.Message));
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[LOG] Fejl ved gemning/opdatering af kontaktperson: {ex.Message}");
                ShowError("Kontaktpersonen kunne ikke gemmes. Prøv igen senere.");
            }
        }

        private void CreateAssignment()
        {
            if (string.IsNullOrWhiteSpace(AssignmentTitle))
            {
                ShowError("Opgavens titel skal udfyldes.");
                return;
            }

            if (ValidFromDate is null)
            {
                ShowError("Startdato skal vælges.");
                return;
            }

            if (!decimal.TryParse(HourlyRateText, NumberStyles.Number, CultureInfo.CurrentCulture, out var hourlyRate))
            {
                ShowError("Timeprisen skal være et tal.");
                return;
            }

            decimal? transportRate = null;
            if (!string.IsNullOrWhiteSpace(TransportHourlyRateText))
            {
                if (!decimal.TryParse(TransportHourlyRateText, NumberStyles.Number, CultureInfo.CurrentCulture, out var parsed))
                {
                    ShowError("Transporttimeprisen skal være et tal.");
                    return;
                }
                transportRate = parsed;
            }

            try
            {
                var agreement = Agreement.CreateNew(
                    DateOnly.FromDateTime(ValidFromDate.Value),
                    hourlyRate,
                    TransportBillable,
                    ReportingFrequency,
                    ValidToDate.HasValue ? DateOnly.FromDateTime(ValidToDate.Value) : null,
                    TransportBillable ? transportRate : null,
                    AgreementDocumentPath);

                var assignment = new Assignment
                {
                    CustomerId = Customer.CustomerId,
                    Title = AssignmentTitle.Trim(),
                    Description = string.IsNullOrWhiteSpace(AssignmentDescription) ? null : AssignmentDescription.Trim(),
                    IsActive = true
                };

                _assignmentRepository.Add(assignment, agreement);
                Assignments.Insert(0, assignment);
                OnPropertyChanged(nameof(HasNoAssignment));

                ResetAssignmentForm();

                // Den nye opgave er klar til noter
                SelectedNoteAssignment = assignment;

                IsStatusError = false;
                StatusMessage = $"Opgaven '{assignment.Title}' og aftalen blev oprettet.";
            }
            catch (ArgumentException ex)
            {
                ShowError(CleanMessage(ex.Message));
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[LOG] Fejl ved oprettelse af opgave og aftale: {ex.Message}");
                ShowError("Opgaven og aftalen kunne ikke oprettes. Prøv igen senere.");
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

        private void ShowError(string message)
        {
            IsStatusError = true;
            StatusMessage = message;
        }

        private void ShowNoteError(string message)
        {
            IsNoteError = true;
            NoteMessage = message;
        }

        // ArgumentException lægger " (Parameter 'navn')" bag på beskeden. Det skal brugeren ikke se.
        private static string CleanMessage(string message)
        {
            var index = message.IndexOf(" (Parameter", StringComparison.Ordinal);
            return index >= 0 ? message[..index] : message;
        }
    }
}