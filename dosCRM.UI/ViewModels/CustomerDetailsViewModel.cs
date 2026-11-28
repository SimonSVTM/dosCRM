using System;
using System.Collections.ObjectModel;
using System.Diagnostics;
using dosCRM.Core.Interfaces;
using dosCRM.Core.Models;
using dosCRM.UI.Commands;

namespace dosCRM.UI.ViewModels
{
    public class CustomerDetailsViewModel : ViewModelBase
    {
        private readonly IContactPersonRepository _contactPersonRepository;
        private readonly IProjectRepository _projectRepository;

        private Customer _customer = new();
        public Customer Customer
        {
            get => _customer;
            set => SetField(ref _customer, value);
        }

        private string _statusMessage = "Kunden er oprettet. Tilføj kontaktpersoner og opret kundens første projekt.";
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

        private string _contactJobTitle = string.Empty;
        public string ContactJobTitle
        {
            get => _contactJobTitle;
            set => SetField(ref _contactJobTitle, value);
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

        // Projekter
        public ObservableCollection<Project> Projects { get; } = new();
        public ObservableCollection<string> ProjectStatuses { get; } = new() { "Aktiv", "Afsluttet", "Annulleret" };

        public bool HasNoProjects => Projects.Count == 0;

        private string _projectTitle = string.Empty;
        public string ProjectTitle
        {
            get => _projectTitle;
            set => SetField(ref _projectTitle, value);
        }

        private string _projectDescription = string.Empty;
        public string ProjectDescription
        {
            get => _projectDescription;
            set => SetField(ref _projectDescription, value);
        }

        private string _projectStatus = "Aktiv";
        public string ProjectStatus
        {
            get => _projectStatus;
            set => SetField(ref _projectStatus, value);
        }

        public RelayCommand SaveContactPersonCommand { get; }
        public RelayCommand BeginEditContactCommand { get; }
        public RelayCommand CancelEditContactCommand { get; }
        public RelayCommand CreateProjectCommand { get; }

        private readonly Action<Customer>? _openEditCustomer;

        public RelayCommand EditCustomerCommand { get; }

        public CustomerDetailsViewModel(
            IContactPersonRepository contactPersonRepository,
            IProjectRepository projectRepository)
            : this(contactPersonRepository, projectRepository, null)
        {
        }

        public CustomerDetailsViewModel(
            IContactPersonRepository contactPersonRepository,
            IProjectRepository projectRepository,
            Action<Customer>? openEditCustomer)
        {
            _contactPersonRepository = contactPersonRepository;
            _projectRepository = projectRepository;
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
            CreateProjectCommand = new RelayCommand(CreateProject);
        }

        public void LoadCustomer(Customer customer, string? initialBannerMessage = null)
        {
            Customer = customer;
            IsStatusError = false;
            StatusMessage = initialBannerMessage
                ?? "Kunden er oprettet. Tilføj kontaktpersoner og opret kundens første projekt.";

            ResetContactForm();

            ContactPersons.Clear();
            foreach (var cp in _contactPersonRepository.GetByCustomer(customer.CustomerId))
                ContactPersons.Add(cp);

            Projects.Clear();
            foreach (var proj in _projectRepository.GetByCustomer(customer.CustomerId))
                Projects.Add(proj);

            OnPropertyChanged(nameof(HasNoProjects));
        }

        private void BeginEditContact(ContactPerson contact)
        {
            _editingContactPerson = contact;
            ContactName = contact.Name;
            ContactJobTitle = contact.JobTitle ?? string.Empty;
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
            ContactJobTitle = string.Empty;
            ContactEmail = string.Empty;
            ContactPhone = string.Empty;

            OnPropertyChanged(nameof(IsEditingContact));
            OnPropertyChanged(nameof(ContactFormHeading));
            OnPropertyChanged(nameof(ContactSubmitButtonText));
        }

        private void SaveContactPerson()
        {
            if (string.IsNullOrWhiteSpace(ContactName))
            {
                IsStatusError = true;
                StatusMessage = "Kontaktpersonens navn skal udfyldes.";
                return;
            }

            try
            {
                if (_editingContactPerson != null)
                {
                    _editingContactPerson.Name = ContactName.Trim();
                    _editingContactPerson.JobTitle = string.IsNullOrWhiteSpace(ContactJobTitle) ? null : ContactJobTitle.Trim();
                    _editingContactPerson.Email = string.IsNullOrWhiteSpace(ContactEmail) ? null : ContactEmail.Trim();
                    _editingContactPerson.Phone = string.IsNullOrWhiteSpace(ContactPhone) ? null : ContactPhone.Trim();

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

                var contact = new ContactPerson
                {
                    CustomerId = Customer.CustomerId,
                    Name = ContactName.Trim(),
                    JobTitle = string.IsNullOrWhiteSpace(ContactJobTitle) ? null : ContactJobTitle.Trim(),
                    Email = string.IsNullOrWhiteSpace(ContactEmail) ? null : ContactEmail.Trim(),
                    Phone = string.IsNullOrWhiteSpace(ContactPhone) ? null : ContactPhone.Trim()
                };

                _contactPersonRepository.Add(contact);
                ContactPersons.Insert(0, contact);
                ResetContactForm();

                IsStatusError = false;
                StatusMessage = $"Kontaktpersonen '{contact.Name}' blev gemt.";
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[LOG] Fejl ved gemning/opdatering af kontaktperson: {ex.Message}");
                IsStatusError = true;
                StatusMessage = "Kontaktpersonen kunne ikke gemmes. Prøv igen senere.";
            }
        }

        private void CreateProject()
        {
            if (string.IsNullOrWhiteSpace(ProjectTitle))
            {
                IsStatusError = true;
                StatusMessage = "Projekttitel skal udfyldes.";
                return;
            }

            try
            {
                var project = new Project
                {
                    CustomerId = Customer.CustomerId,
                    Title = ProjectTitle.Trim(),
                    Description = string.IsNullOrWhiteSpace(ProjectDescription) ? null : ProjectDescription.Trim(),
                    Status = ProjectStatus
                };

                _projectRepository.Add(project);
                Projects.Insert(0, project);
                OnPropertyChanged(nameof(HasNoProjects));

                ProjectTitle = string.Empty;
                ProjectDescription = string.Empty;
                ProjectStatus = "Aktiv";

                IsStatusError = false;
                StatusMessage = $"Projektet '{project.Title}' blev oprettet.";
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[LOG] Fejl ved oprettelse af projekt: {ex.Message}");
                IsStatusError = true;
                StatusMessage = "Projektet kunne ikke oprettes. Prøv igen senere.";
            }
        }


    }
}