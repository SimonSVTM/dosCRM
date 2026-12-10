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
        private readonly Action<Customer>? _openEditCustomer;
        private readonly Func<string, string, bool> _confirmDelete;
        private readonly Action<Customer>? _deleteCustomer;

        private Customer _customer = new();
        public Customer Customer
        {
            get => _customer;
            set => SetField(ref _customer, value);
        }

        // Banneren øverst på siden. Viser også, at noget er gemt eller slettet.
        private string _statusMessage = "Her kan du tilføje kontaktpersoner og oprette kundens opgaver.";
        public string StatusMessage
        {
            get => _statusMessage;
            set => SetField(ref _statusMessage, value);
        }

        // ---------------- Kontaktpersoner ----------------
        public ObservableCollection<ContactPerson> ContactPersons { get; } = new();

        private bool _isContactDialogOpen;
        public bool IsContactDialogOpen
        {
            get => _isContactDialogOpen;
            set => SetField(ref _isContactDialogOpen, value);
        }

        private ContactPerson? _editingContactPerson;
        public bool IsEditingContact => _editingContactPerson != null;
        public string ContactFormHeading => IsEditingContact ? "Rediger kontaktperson" : "Tilføj kontaktperson";
        public string ContactSubmitButtonText => IsEditingContact ? "Opdater kontaktperson" : "Gem kontaktperson";

        public bool HasNoContacts => ContactPersons.Count == 0;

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

        // ---------------- Opgaver og aftaler ----------------
        public ObservableCollection<AssignmentRowViewModel> Assignments { get; } = new();

        public bool HasNoAssignment => Assignments.Count == 0;

        private bool _isAssignmentDialogOpen;
        public bool IsAssignmentDialogOpen
        {
            get => _isAssignmentDialogOpen;
            set => SetField(ref _isAssignmentDialogOpen, value);
        }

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

        // ---------------- Rediger aftale ----------------
        private bool _isEditAgreementDialogOpen;
        public bool IsEditAgreementDialogOpen
        {
            get => _isEditAgreementDialogOpen;
            set => SetField(ref _isEditAgreementDialogOpen, value);
        }

        private AssignmentRowViewModel? _editAgreementRow;
        public AssignmentRowViewModel? EditAgreementRow
        {
            get => _editAgreementRow;
            private set => SetField(ref _editAgreementRow, value);
        }

        private bool _isEditTermsLocked;
        public bool IsEditTermsLocked
        {
            get => _isEditTermsLocked;
            private set
            {
                if (SetField(ref _isEditTermsLocked, value))
                {
                    OnPropertyChanged(nameof(CanEditTerms));
                    OnPropertyChanged(nameof(CanEditTransportRate));
                }
            }
        }

        public bool CanEditTerms => !IsEditTermsLocked;
        public bool CanEditTransportRate => CanEditTerms && EditTransportBillable;

        private DateTime? _editValidFromDate;
        public DateTime? EditValidFromDate
        {
            get => _editValidFromDate;
            set => SetField(ref _editValidFromDate, value);
        }

        private DateTime? _editValidToDate;
        public DateTime? EditValidToDate
        {
            get => _editValidToDate;
            set => SetField(ref _editValidToDate, value);
        }

        private string _editHourlyRateText = string.Empty;
        public string EditHourlyRateText
        {
            get => _editHourlyRateText;
            set => SetField(ref _editHourlyRateText, value);
        }

        private bool _editTransportBillable;
        public bool EditTransportBillable
        {
            get => _editTransportBillable;
            set
            {
                if (SetField(ref _editTransportBillable, value))
                    OnPropertyChanged(nameof(CanEditTransportRate));
            }
        }

        private string _editTransportHourlyRateText = string.Empty;
        public string EditTransportHourlyRateText
        {
            get => _editTransportHourlyRateText;
            set => SetField(ref _editTransportHourlyRateText, value);
        }

        private string _editReportingFrequency = "Weekly";
        public string EditReportingFrequency
        {
            get => _editReportingFrequency;
            set => SetField(ref _editReportingFrequency, value);
        }

        private string _editDocumentPath = string.Empty;
        public string EditDocumentPath
        {
            get => _editDocumentPath;
            set => SetField(ref _editDocumentPath, value);
        }

        private string _editAgreementMessage = string.Empty;
        public string EditAgreementMessage
        {
            get => _editAgreementMessage;
            set
            {
                if (SetField(ref _editAgreementMessage, value))
                    OnPropertyChanged(nameof(HasEditAgreementMessage));
            }
        }

        public bool HasEditAgreementMessage => !string.IsNullOrWhiteSpace(EditAgreementMessage);

        private bool _isEditAgreementError;
        public bool IsEditAgreementError
        {
            get => _isEditAgreementError;
            set => SetField(ref _isEditAgreementError, value);
        }

        // ---------------- Noter (hører til en opgave) ----------------
        public ObservableCollection<AssignmentNote> Notes { get; } = new();

        public bool HasNoNotes => Notes.Count == 0;

        private bool _isNotesDialogOpen;
        public bool IsNotesDialogOpen
        {
            get => _isNotesDialogOpen;
            set => SetField(ref _isNotesDialogOpen, value);
        }

        private AssignmentRowViewModel? _notesAssignment;
        public AssignmentRowViewModel? NotesAssignment
        {
            get => _notesAssignment;
            private set => SetField(ref _notesAssignment, value);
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

        // ---------------- Kommandoer ----------------
        public RelayCommand EditCustomerCommand { get; }
        public RelayCommand DeleteCustomerCommand { get; }

        public RelayCommand OpenAddContactCommand { get; }
        public RelayCommand SaveContactPersonCommand { get; }
        public RelayCommand BeginEditContactCommand { get; }
        public RelayCommand DeleteContactPersonCommand { get; }
        public RelayCommand CancelContactCommand { get; }

        public RelayCommand OpenCreateAssignmentCommand { get; }
        public RelayCommand CreateAssignmentCommand { get; }
        public RelayCommand DeleteAssignmentCommand { get; }
        public RelayCommand CancelAssignmentCommand { get; }

        public RelayCommand OpenEditAgreementCommand { get; }
        public RelayCommand SaveAgreementCommand { get; }
        public RelayCommand CancelEditAgreementCommand { get; }
        public RelayCommand ClearEndDateCommand { get; }

        public RelayCommand OpenNotesCommand { get; }
        public RelayCommand AddNoteCommand { get; }
        public RelayCommand CloseNotesCommand { get; }

        public CustomerDetailsViewModel(
            IContactPersonRepository contactPersonRepository,
            IAssignmentRepository assignmentRepository,
            IAssignmentNoteRepository noteRepository)
            : this(contactPersonRepository, assignmentRepository, noteRepository, null, null, null)
        {
        }

        public CustomerDetailsViewModel(
            IContactPersonRepository contactPersonRepository,
            IAssignmentRepository assignmentRepository,
            IAssignmentNoteRepository noteRepository,
            Action<Customer>? openEditCustomer,
            Func<string, string, bool>? confirmDelete = null,
            Action<Customer>? deleteCustomer = null)
        {
            _contactPersonRepository = contactPersonRepository;
            _assignmentRepository = assignmentRepository;
            _noteRepository = noteRepository;
            _openEditCustomer = openEditCustomer;
            _confirmDelete = confirmDelete ?? ((_, _) => true);
            _deleteCustomer = deleteCustomer;

            EditCustomerCommand = new RelayCommand(
                () => _openEditCustomer?.Invoke(Customer),
                () => _openEditCustomer != null);

            DeleteCustomerCommand = new RelayCommand(
                () => _deleteCustomer?.Invoke(Customer),
                () => _deleteCustomer != null && Customer.CustomerId > 0);

            OpenAddContactCommand = new RelayCommand(OpenAddContact);
            SaveContactPersonCommand = new RelayCommand(
                SaveContactPerson,
                () => !string.IsNullOrWhiteSpace(ContactName));
            BeginEditContactCommand = new RelayCommand(parameter =>
            {
                if (parameter is ContactPerson contact)
                    BeginEditContact(contact);
            });
            DeleteContactPersonCommand = new RelayCommand(parameter =>
            {
                if (parameter is ContactPerson contact)
                    DeleteContactPerson(contact);
            });
            CancelContactCommand = new RelayCommand(CloseContactDialog);

            OpenCreateAssignmentCommand = new RelayCommand(OpenCreateAssignment);
            CreateAssignmentCommand = new RelayCommand(
                CreateAssignment,
                () => !string.IsNullOrWhiteSpace(AssignmentTitle)
                      && ValidFromDate.HasValue
                      && !string.IsNullOrWhiteSpace(HourlyRateText));
            DeleteAssignmentCommand = new RelayCommand(parameter =>
            {
                if (parameter is AssignmentRowViewModel row)
                    DeleteAssignment(row);
            });
            CancelAssignmentCommand = new RelayCommand(CloseAssignmentDialog);

            OpenEditAgreementCommand = new RelayCommand(parameter =>
            {
                if (parameter is AssignmentRowViewModel row)
                    OpenEditAgreement(row);
            });
            SaveAgreementCommand = new RelayCommand(
                SaveAgreement,
                () => EditValidFromDate.HasValue && !string.IsNullOrWhiteSpace(EditHourlyRateText));
            CancelEditAgreementCommand = new RelayCommand(CloseEditAgreementDialog);
            ClearEndDateCommand = new RelayCommand(() => EditValidToDate = null);

            OpenNotesCommand = new RelayCommand(parameter =>
            {
                if (parameter is AssignmentRowViewModel row)
                    OpenNotes(row);
            });
            AddNoteCommand = new RelayCommand(AddNote, () => !string.IsNullOrWhiteSpace(NoteText));
            CloseNotesCommand = new RelayCommand(CloseNotesDialog);
        }

        public void LoadCustomer(Customer customer, string? initialBannerMessage = null)
        {
            Customer = customer;
            DeleteCustomerCommand.RaiseCanExecuteChanged();
            StatusMessage = initialBannerMessage
                ?? "Her kan du tilføje kontaktpersoner og oprette kundens opgaver.";

            CloseContactDialog();
            CloseAssignmentDialog();
            CloseEditAgreementDialog();
            CloseNotesDialog();

            ContactPersons.Clear();
            foreach (var cp in _contactPersonRepository.GetByCustomer(customer.CustomerId))
                ContactPersons.Add(cp);
            OnPropertyChanged(nameof(HasNoContacts));

            Assignments.Clear();
            foreach (var assignment in _assignmentRepository.GetByCustomer(customer.CustomerId))
                Assignments.Add(new AssignmentRowViewModel(assignment));
            OnPropertyChanged(nameof(HasNoAssignment));
        }

        // ---------------- Kontaktperson-dialog og slet ----------------
        private void OpenAddContact()
        {
            ResetContactForm();
            ContactMessage = string.Empty;
            IsContactError = false;
            IsContactDialogOpen = true;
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

            IsContactDialogOpen = true;
        }

        private void DeleteContactPerson(ContactPerson contact)
        {
            var confirmed = _confirmDelete(
                $"Er du sikker på, at du vil slette kontaktpersonen '{contact.Name}'?",
                "Bekræft sletning af kontaktperson");

            if (!confirmed)
                return;

            try
            {
                _contactPersonRepository.Delete(contact.ContactPersonId, Customer.CustomerId);
                ContactPersons.Remove(contact);
                OnPropertyChanged(nameof(HasNoContacts));
                StatusMessage = $"Kontaktpersonen '{contact.Name}' blev slettet.";
            }
            catch (InvalidOperationException ex)
            {
                Debug.WriteLine($"[LOG] {ex.Message}");
                StatusMessage = ex.Message;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[LOG] Fejl ved sletning af kontaktperson: {ex.Message}");
                StatusMessage = "Kontaktpersonen kunne ikke slettes. Prøv igen senere.";
            }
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

        private void CloseContactDialog()
        {
            ResetContactForm();
            ContactMessage = string.Empty;
            IsContactError = false;
            IsContactDialogOpen = false;
        }

        private void FinishContactDialog(string successMessage)
        {
            CloseContactDialog();
            StatusMessage = successMessage;
        }

        private void SaveContactPerson()
        {
            try
            {
                var validated = ContactPerson.CreateNew(Customer.CustomerId, ContactName, ContactPhone, ContactEmail);

                if (_editingContactPerson != null)
                {
                    validated.ContactPersonId = _editingContactPerson.ContactPersonId;
                    _contactPersonRepository.Update(validated);

                    ContactPersons.Clear();
                    foreach (var cp in _contactPersonRepository.GetByCustomer(Customer.CustomerId))
                        ContactPersons.Add(cp);
                    OnPropertyChanged(nameof(HasNoContacts));

                    FinishContactDialog($"Kontaktpersonen '{validated.Name}' blev opdateret.");
                    return;
                }

                _contactPersonRepository.Add(validated);
                ContactPersons.Insert(0, validated);
                OnPropertyChanged(nameof(HasNoContacts));

                FinishContactDialog($"Kontaktpersonen '{validated.Name}' blev gemt.");
            }
            catch (ArgumentException ex)
            {
                ShowContactError(CleanMessage(ex.Message));
            }
            catch (InvalidOperationException ex)
            {
                Debug.WriteLine($"[LOG] {ex.Message}");
                ShowContactError(ex.Message);
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[LOG] Fejl ved gemning/opdatering af kontaktperson: {ex.Message}");
                ShowContactError("Kontaktpersonen kunne ikke gemmes. Prøv igen senere.");
            }
        }

        // ---------------- Opgave-og-aftale-dialog og slet ----------------
        private void OpenCreateAssignment()
        {
            ResetAssignmentForm();
            AssignmentMessage = string.Empty;
            IsAssignmentError = false;
            IsAssignmentDialogOpen = true;
        }

        private void DeleteAssignment(AssignmentRowViewModel row)
        {
            var confirmed = _confirmDelete(
                $"Er du sikker på, at du vil slette opgaven '{row.Title}' samt dens aftale og noter? Opgaven kan kun slettes, før aftalen er startet.",
                "Bekræft sletning af opgave");

            if (!confirmed)
                return;

            try
            {
                _assignmentRepository.Delete(row.AssignmentId);
                Assignments.Remove(row);
                OnPropertyChanged(nameof(HasNoAssignment));

                if (NotesAssignment?.AssignmentId == row.AssignmentId)
                    CloseNotesDialog();

                if (EditAgreementRow?.AssignmentId == row.AssignmentId)
                    CloseEditAgreementDialog();

                StatusMessage = $"Opgaven '{row.Title}' blev slettet.";
            }
            catch (InvalidOperationException ex)
            {
                Debug.WriteLine($"[LOG] {ex.Message}");
                StatusMessage = ex.Message;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[LOG] Fejl ved sletning af opgave: {ex.Message}");
                StatusMessage = "Opgaven kunne ikke slettes. Prøv igen senere.";
            }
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

        private void CloseAssignmentDialog()
        {
            ResetAssignmentForm();
            AssignmentMessage = string.Empty;
            IsAssignmentError = false;
            IsAssignmentDialogOpen = false;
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

                Assignments.Insert(0, new AssignmentRowViewModel(assignment, agreement));
                OnPropertyChanged(nameof(HasNoAssignment));

                CloseAssignmentDialog();
                StatusMessage = $"Opgaven '{assignment.Title}' og aftalen blev oprettet.";
            }
            catch (ArgumentException ex)
            {
                ShowAssignmentError(CleanMessage(ex.Message));
            }
            catch (InvalidOperationException ex)
            {
                Debug.WriteLine($"[LOG] {ex.Message}");
                ShowAssignmentError(ex.Message);
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[LOG] Fejl ved oprettelse af opgave og aftale: {ex.Message}");
                ShowAssignmentError("Opgaven og aftalen kunne ikke oprettes. Prøv igen senere.");
            }
        }

        // ---------------- Rediger-aftale-dialog ----------------
        private void OpenEditAgreement(AssignmentRowViewModel row)
        {
            var agreement = row.Agreement;
            if (agreement is null)
                return;

            EditAgreementRow = row;

            EditValidFromDate = agreement.ValidFrom.ToDateTime(TimeOnly.MinValue);
            EditValidToDate = agreement.ValidTo?.ToDateTime(TimeOnly.MinValue);
            EditHourlyRateText = agreement.HourlyRate.ToString("0.00", CultureInfo.CurrentCulture);
            EditTransportBillable = agreement.TransportBillable;
            EditTransportHourlyRateText = agreement.TransportHourlyRate?.ToString("0.00", CultureInfo.CurrentCulture) ?? string.Empty;
            EditReportingFrequency = agreement.ReportingFrequency;
            EditDocumentPath = agreement.AgreementDocumentPath ?? string.Empty;

            IsEditTermsLocked = agreement.HasStarted(DateOnly.FromDateTime(DateTime.Today));

            EditAgreementMessage = string.Empty;
            IsEditAgreementError = false;
            IsEditAgreementDialogOpen = true;
        }

        private void CloseEditAgreementDialog()
        {
            IsEditAgreementDialogOpen = false;
            EditAgreementRow = null;
            IsEditTermsLocked = false;
            EditValidFromDate = null;
            EditValidToDate = null;
            EditHourlyRateText = string.Empty;
            EditTransportBillable = false;
            EditTransportHourlyRateText = string.Empty;
            EditReportingFrequency = "Weekly";
            EditDocumentPath = string.Empty;
            EditAgreementMessage = string.Empty;
            IsEditAgreementError = false;
        }

        private void SaveAgreement()
        {
            var row = EditAgreementRow;
            if (row?.Agreement is null)
            {
                ShowEditAgreementError("Der er ikke valgt nogen aftale.");
                return;
            }

            try
            {
                if (EditValidFromDate is null)
                {
                    ShowEditAgreementError("Startdato skal vælges.");
                    return;
                }

                if (!TryParseAmount(EditHourlyRateText, out var hourlyRate))
                {
                    ShowEditAgreementError("Timeprisen skal være et tal, fx 850 eller 850,50.");
                    return;
                }

                decimal? transportRate = null;
                if (!string.IsNullOrWhiteSpace(EditTransportHourlyRateText))
                {
                    if (!TryParseAmount(EditTransportHourlyRateText, out var parsed))
                    {
                        ShowEditAgreementError("Transporttimeprisen skal være et tal, fx 350 eller 350,50.");
                        return;
                    }
                    transportRate = parsed;
                }

                var current = row.Agreement;
                var updated = new Agreement
                {
                    AgreementId = current.AgreementId,
                    AssignmentId = current.AssignmentId,
                    ValidFrom = current.ValidFrom,
                    ValidTo = current.ValidTo,
                    HourlyRate = current.HourlyRate,
                    TransportBillable = current.TransportBillable,
                    TransportHourlyRate = current.TransportHourlyRate,
                    ReportingFrequency = current.ReportingFrequency,
                    AgreementDocumentPath = current.AgreementDocumentPath
                };

                updated.Update(
                    DateOnly.FromDateTime(DateTime.Today),
                    DateOnly.FromDateTime(EditValidFromDate.Value),
                    EditValidToDate.HasValue ? DateOnly.FromDateTime(EditValidToDate.Value) : null,
                    hourlyRate,
                    EditTransportBillable,
                    EditTransportBillable ? transportRate : null,
                    EditReportingFrequency,
                    EditDocumentPath);

                _assignmentRepository.UpdateAgreement(updated);

                row.Assignment.Agreement = updated;
                var index = Assignments.IndexOf(row);
                if (index >= 0)
                    Assignments[index] = new AssignmentRowViewModel(row.Assignment, updated);

                var title = row.Title;
                CloseEditAgreementDialog();
                StatusMessage = $"Aftalen på '{title}' blev rettet.";
            }
            catch (ArgumentException ex)
            {
                ShowEditAgreementError(CleanMessage(ex.Message));
            }
            catch (InvalidOperationException ex)
            {
                Debug.WriteLine($"[LOG] {ex.Message}");
                ShowEditAgreementError(ex.Message);
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[LOG] Fejl ved rettelse af aftale: {ex.Message}");
                ShowEditAgreementError("Aftalen kunne ikke rettes. Prøv igen senere.");
            }
        }

        // ---------------- Note-dialog ----------------
        private void OpenNotes(AssignmentRowViewModel row)
        {
            NotesAssignment = row;
            NoteText = string.Empty;
            NoteMessage = string.Empty;
            IsNoteError = false;

            LoadNotes();
            IsNotesDialogOpen = true;
        }

        private void CloseNotesDialog()
        {
            IsNotesDialogOpen = false;
            NotesAssignment = null;
            Notes.Clear();
            NoteText = string.Empty;
            NoteMessage = string.Empty;
            IsNoteError = false;
            OnPropertyChanged(nameof(HasNoNotes));
        }

        private void LoadNotes()
        {
            Notes.Clear();

            if (NotesAssignment is not null)
            {
                try
                {
                    foreach (var note in _noteRepository.GetByAssignment(NotesAssignment.AssignmentId))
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
            if (NotesAssignment is null)
            {
                ShowNoteError("Der er ikke valgt nogen opgave.");
                return;
            }

            try
            {
                var note = AssignmentNote.CreateNew(NotesAssignment.AssignmentId, NoteText);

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
                Debug.WriteLine($"[LOG] {ex.Message}");
                ShowNoteError(ex.Message);
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[LOG] Fejl ved gemning af note: {ex.Message}");
                ShowNoteError("Noten kunne ikke gemmes. Prøv igen senere.");
            }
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

        private void ShowEditAgreementError(string message)
        {
            IsEditAgreementError = true;
            EditAgreementMessage = message;
        }

        private void ShowNoteError(string message)
        {
            IsNoteError = true;
            NoteMessage = message;
        }

        private static bool TryParseAmount(string? text, out decimal value) =>
            decimal.TryParse(
                text?.Trim(),
                NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign,
                CultureInfo.CurrentCulture,
                out value);

        private static string CleanMessage(string message)
        {
            var index = message.IndexOf(" (Parameter", StringComparison.Ordinal);
            return index >= 0 ? message[..index] : message;
        }
    }
}