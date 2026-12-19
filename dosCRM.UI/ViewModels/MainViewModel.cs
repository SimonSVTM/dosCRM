using dosCRM.Core.Interfaces;
using dosCRM.Core.Models;
using dosCRM.Core.Repositories;
using dosCRM.UI.Commands;
using System;
using System.Diagnostics;
using System.Linq;
using System.Windows;

namespace dosCRM.UI.ViewModels
{
    public class MainViewModel : ViewModelBase
    {
        // Menupunkterne i venstre side
        private enum MenuSection
        {
            Overview,
            Customers,
            Contracts,
            Calendar,
            Registrations,
            Invoicing,
            TimeReport
        }

        private readonly ICustomerRepository _customerRepository;
        private readonly IInvoiceRepository _invoiceRepository;
        private readonly CustomerListViewModel _customerListViewModel;
        private readonly CustomerDetailsViewModel _customerDetailsViewModel;
        private readonly CreateCustomerViewModel _createCustomerViewModel;
        private readonly EditCustomerViewModel _editCustomerViewModel;
        private readonly ContractListViewModel _contractListViewModel;

        // Epic B: kalender og tidsregistrering
        private readonly CalendarViewModel _calendarViewModel;
        private readonly EventDetailsViewModel _eventDetailsViewModel;
        private readonly EventFormViewModel _eventFormViewModel;
        private readonly RegisterTimeViewModel _registerTimeViewModel;
        private readonly TimeRegistrationListViewModel _timeRegistrationListViewModel;
        private readonly EditTimeRegistrationViewModel _editTimeRegistrationViewModel;

        // Epic C: overblik, fakturering og timerrapport
        private readonly OverviewViewModel _overviewViewModel;
        private readonly InvoiceListViewModel _invoiceListViewModel;
        private readonly CreateInvoiceViewModel _createInvoiceViewModel;
        private readonly InvoiceDetailsViewModel _invoiceDetailsViewModel;
        private readonly TimeReportViewModel _timeReportViewModel;

        private object _currentView = null!;
        public object CurrentView
        {
            get => _currentView;
            set => SetField(ref _currentView, value);
        }

        private string _breadcrumbText = "Kunder";
        public string BreadcrumbText
        {
            get => _breadcrumbText;
            set => SetField(ref _breadcrumbText, value);
        }

        // Rød besked øverst, hvis en side ikke kunne åbnes (fx databasen svarer ikke)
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

        // Styrer, hvilken menuknap der er markeret
        private MenuSection _activeSection = MenuSection.Customers;

        public bool IsOverviewActive => _activeSection == MenuSection.Overview;
        public bool IsCustomersActive => _activeSection == MenuSection.Customers;
        public bool IsContractsActive => _activeSection == MenuSection.Contracts;
        public bool IsCalendarActive => _activeSection == MenuSection.Calendar;
        public bool IsRegistrationsActive => _activeSection == MenuSection.Registrations;
        public bool IsInvoicingActive => _activeSection == MenuSection.Invoicing;
        public bool IsTimeReportActive => _activeSection == MenuSection.TimeReport;

        public string CurrentDateText { get; } = DateTime.Now.ToString("dddd 'den' d. MMMM yyyy");

        public RelayCommand OverviewViewCommand { get; }
        public RelayCommand CustomersViewCommand { get; }
        public RelayCommand ContractsViewCommand { get; }
        public RelayCommand CalendarViewCommand { get; }
        public RelayCommand RegistrationsViewCommand { get; }
        public RelayCommand InvoicingViewCommand { get; }
        public RelayCommand TimeReportViewCommand { get; }

        public MainViewModel(
            ICustomerRepository customerRepository,
            IContactPersonRepository contactPersonRepository,
            IAssignmentRepository assignmentRepository,
            IAssignmentNoteRepository noteRepository,
            ICalendarEventRepository calendarEventRepository,
            ITimeRegistrationRepository timeRegistrationRepository,
            IOverviewRepository overviewRepository,
            IInvoiceRepository invoiceRepository,
            ITimeReportRepository timeReportRepository,
            TimeReportCsvWriter timeReportCsvWriter)
        {
            _customerRepository = customerRepository;
            _invoiceRepository = invoiceRepository;

            _customerListViewModel = new CustomerListViewModel(
                customerRepository,
                OpenCustomerDetails,
                OpenCreateCustomer,
                ConfirmDelete);
            _createCustomerViewModel = new CreateCustomerViewModel(
                customerRepository,
                OpenCustomerDetails,
                OpenCustomerList);
            _editCustomerViewModel = new EditCustomerViewModel(customerRepository, OpenCustomerDetails);
            _customerDetailsViewModel = new CustomerDetailsViewModel(
                contactPersonRepository,
                assignmentRepository,
                noteRepository,
                OpenEditCustomer,
                ConfirmDelete,
                DeleteCustomer);
            _contractListViewModel = new ContractListViewModel(
                assignmentRepository,
                OpenCustomerById,
                OpenAgreementEditor,
                ConfirmDelete);

            _calendarViewModel = new CalendarViewModel(
                calendarEventRepository,
                OpenNewEvent,
                OpenRegisterTimeFromCalendar,
                OpenEventDetailsById);
            _eventDetailsViewModel = new EventDetailsViewModel(
                calendarEventRepository,
                timeRegistrationRepository,
                OpenCalendar,
                OpenRegisterTimeFromEvent,
                OpenEditEvent,
                ConfirmDelete);
            _eventFormViewModel = new EventFormViewModel(
                customerRepository,
                assignmentRepository,
                calendarEventRepository,
                OpenCalendar,
                OpenEventDetails);
            _registerTimeViewModel = new RegisterTimeViewModel(
                customerRepository,
                assignmentRepository,
                calendarEventRepository,
                timeRegistrationRepository,
                OpenCalendar,
                OpenRegistrationList);
            _timeRegistrationListViewModel = new TimeRegistrationListViewModel(
                assignmentRepository,
                timeRegistrationRepository,
                OpenRegisterTimeFromList,
                OpenEditRegistration,
                ConfirmDelete);
            _editTimeRegistrationViewModel = new EditTimeRegistrationViewModel(
                assignmentRepository,
                timeRegistrationRepository,
                OpenRegistrationList);

            _overviewViewModel = new OverviewViewModel(
                overviewRepository,
                OpenEventDetailsById,
                OpenContractList,
                OpenCreateInvoice,
                OpenCustomerById);

            _invoiceListViewModel = new InvoiceListViewModel(
                invoiceRepository,
                OpenCreateInvoice,
                OpenInvoiceDetails);
            _createInvoiceViewModel = new CreateInvoiceViewModel(
                timeRegistrationRepository,
                assignmentRepository,
                invoiceRepository,
                OpenInvoiceList);
            _invoiceDetailsViewModel = new InvoiceDetailsViewModel(
                timeRegistrationRepository,
                OpenInvoiceList);
            _timeReportViewModel = new TimeReportViewModel(
                timeReportRepository,
                assignmentRepository,
                timeReportCsvWriter);

            OverviewViewCommand = new RelayCommand(OpenOverview);
            CustomersViewCommand = new RelayCommand(OpenCustomerList);
            ContractsViewCommand = new RelayCommand(OpenContractList);
            CalendarViewCommand = new RelayCommand(() => OpenCalendar(null, null));
            RegistrationsViewCommand = new RelayCommand(() => OpenRegistrationList(null));
            InvoicingViewCommand = new RelayCommand(() => OpenInvoiceList(null));
            TimeReportViewCommand = new RelayCommand(OpenTimeReport);

            // Selv om databasen ikke svarer, skal vinduet åbne og vise en fejl
            CurrentView = _customerListViewModel;
            OpenCustomerList();
        }

        private void DeleteCustomer(Customer customer)
        {
            var confirmed = ConfirmDelete(
                $"Er du sikker på, at du vil slette kunden '{customer.Name}'? Kontaktpersonerne slettes også. En kunde med opgaver kan ikke slettes.",
                "Bekræft sletning af kunde");

            if (!confirmed)
                return;

            Navigate(() =>
            {
                _customerRepository.Delete(customer.CustomerId);
                OpenCustomerList();
            });
        }

        // Alle sideskift går gennem her. Fejler hentningen, bliver man på siden og får en besked.
        private void Navigate(Action openPage)
        {
            try
            {
                ErrorMessage = string.Empty;
                openPage();
            }
            catch (InvalidOperationException ex)
            {
                // Beskeden kommer fra repository og er skrevet til brugeren
                Debug.WriteLine($"[LOG] {ex.Message}");
                ErrorMessage = ex.Message;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[LOG] Fejl ved sideskift: {ex.Message}");
                ErrorMessage = "Siden kunne ikke åbnes. Prøv igen senere.";
            }
        }

        // Markerer menuknappen og fortæller viewet, at markeringen er ændret
        private void SetSection(MenuSection section)
        {
            _activeSection = section;

            OnPropertyChanged(nameof(IsOverviewActive));
            OnPropertyChanged(nameof(IsCustomersActive));
            OnPropertyChanged(nameof(IsContractsActive));
            OnPropertyChanged(nameof(IsCalendarActive));
            OnPropertyChanged(nameof(IsRegistrationsActive));
            OnPropertyChanged(nameof(IsInvoicingActive));
            OnPropertyChanged(nameof(IsTimeReportActive));
        }

        // ---------- Epic A: kunder og aftaler ----------

        private void OpenCustomerList() => Navigate(() =>
        {
            _customerListViewModel.LoadCustomers();
            SetSection(MenuSection.Customers);
            BreadcrumbText = "Kunder";
            CurrentView = _customerListViewModel;
        });

        private void OpenContractList() => Navigate(() =>
        {
            _contractListViewModel.LoadContracts();
            SetSection(MenuSection.Contracts);
            BreadcrumbText = "Aftaler";
            CurrentView = _contractListViewModel;
        });

        private void OpenCustomerById(int customerId) => Navigate(() =>
        {
            var customer = _customerRepository.GetAll().FirstOrDefault(c => c.CustomerId == customerId);
            if (customer is not null)
                OpenCustomerDetails(customer);
        });

        // Fra Aftaler: åbn kunden og vis redigeringsvinduet for den valgte aftale
        private void OpenAgreementEditor(int customerId, int assignmentId) => Navigate(() =>
        {
            var customer = _customerRepository.GetAll().FirstOrDefault(c => c.CustomerId == customerId);
            if (customer is null)
                return;

            OpenCustomerDetails(customer);

            var row = _customerDetailsViewModel.Assignments.FirstOrDefault(a => a.AssignmentId == assignmentId);
            if (row is not null)
                _customerDetailsViewModel.OpenEditAgreementCommand.Execute(row);
        });

        private void OpenCreateCustomer() => Navigate(() =>
        {
            _createCustomerViewModel.LoadCustomers();
            SetSection(MenuSection.Customers);
            BreadcrumbText = "Kunder  /  Opret kunde";
            CurrentView = _createCustomerViewModel;
        });

        private void OpenCustomerDetails(Customer customer)
            => OpenCustomerDetails(customer, null);

        private void OpenCustomerDetails(Customer customer, string? bannerMessage) => Navigate(() =>
        {
            _customerDetailsViewModel.LoadCustomer(customer, bannerMessage);
            SetSection(MenuSection.Customers);
            BreadcrumbText = $"Kunder  /  {customer.Name}";
            CurrentView = _customerDetailsViewModel;
        });

        private void OpenEditCustomer(Customer customer) => Navigate(() =>
        {
            _editCustomerViewModel.LoadCustomer(customer);
            SetSection(MenuSection.Customers);
            BreadcrumbText = $"Kunder  /  {customer.Name}  /  Rediger kunde";
            CurrentView = _editCustomerViewModel;
        });

        // ---------- Epic B: kalender ----------

        // Kalenderen på ugen med datoen (uden dato: den uge, der sidst blev vist)
        private void OpenCalendar(DateOnly? dateInWeek, string? message) => Navigate(() =>
        {
            _calendarViewModel.LoadWeek(dateInWeek, message);
            SetSection(MenuSection.Calendar);
            BreadcrumbText = "Kalender";
            CurrentView = _calendarViewModel;
        });

        private void OpenEventDetailsById(int calendarEventId) => OpenEventDetails(calendarEventId, null);

        private void OpenEventDetails(int calendarEventId, string? message) => Navigate(() =>
        {
            _eventDetailsViewModel.LoadEvent(calendarEventId, message);
            SetSection(MenuSection.Calendar);
            BreadcrumbText = "Kalender  /  Kalenderbegivenhed";
            CurrentView = _eventDetailsViewModel;
        });

        private void OpenNewEvent() => Navigate(() =>
        {
            _eventFormViewModel.LoadForCreate();
            SetSection(MenuSection.Calendar);
            BreadcrumbText = "Kalender  /  Ny kalenderbegivenhed";
            CurrentView = _eventFormViewModel;
        });

        private void OpenEditEvent(int calendarEventId) => Navigate(() =>
        {
            _eventFormViewModel.LoadForEdit(calendarEventId);
            SetSection(MenuSection.Calendar);
            BreadcrumbText = "Kalender  /  Kalenderbegivenhed  /  Rediger";
            CurrentView = _eventFormViewModel;
        });

        // ---------- Epic B: tidsregistrering ----------

        // UC-B2: registrér tid ud fra en kalenderbegivenhed
        private void OpenRegisterTimeFromEvent(int calendarEventId) => Navigate(() =>
        {
            _registerTimeViewModel.LoadForEvent(calendarEventId);
            SetSection(MenuSection.Calendar);
            BreadcrumbText = "Kalender  /  Kalenderbegivenhed  /  Registrér tid";
            CurrentView = _registerTimeViewModel;
        });

        // UC-B3 fra kalenderen
        private void OpenRegisterTimeFromCalendar() => Navigate(() =>
        {
            _registerTimeViewModel.LoadWithoutEvent(true);
            SetSection(MenuSection.Calendar);
            BreadcrumbText = "Kalender  /  Registrér tid";
            CurrentView = _registerTimeViewModel;
        });

        // UC-B3 fra listen over tidsregistreringer
        private void OpenRegisterTimeFromList() => Navigate(() =>
        {
            _registerTimeViewModel.LoadWithoutEvent(false);
            SetSection(MenuSection.Registrations);
            BreadcrumbText = "Tidsregistrering  /  Ny tidsregistrering";
            CurrentView = _registerTimeViewModel;
        });

        // UC-B6: listen over tidsregistreringer
        private void OpenRegistrationList(string? message) => Navigate(() =>
        {
            _timeRegistrationListViewModel.Load(message);
            SetSection(MenuSection.Registrations);
            BreadcrumbText = "Tidsregistrering";
            CurrentView = _timeRegistrationListViewModel;
        });

        // UC-B7: redigér en tidsregistrering
        private void OpenEditRegistration(int assignmentId, int timeRegistrationId) => Navigate(() =>
        {
            _editTimeRegistrationViewModel.Load(assignmentId, timeRegistrationId);
            SetSection(MenuSection.Registrations);
            BreadcrumbText = "Tidsregistrering  /  Rediger tidsregistrering";
            CurrentView = _editTimeRegistrationViewModel;
        });

        // ---------- Epic C: overblik, fakturering og timerrapport ----------

        private void OpenOverview() => Navigate(() =>
        {
            _overviewViewModel.Load();
            SetSection(MenuSection.Overview);
            BreadcrumbText = "Overblik";
            CurrentView = _overviewViewModel;
        });

        // UC-C3: listen over fakturagrundlag. Beskeden vises fx efter oprettelse.
        private void OpenInvoiceList(string? message) => Navigate(() =>
        {
            _invoiceListViewModel.Load(message);
            SetSection(MenuSection.Invoicing);
            BreadcrumbText = "Fakturering";
            CurrentView = _invoiceListViewModel;
        });

        // UC-C2: opret fakturagrundlag
        private void OpenCreateInvoice() => Navigate(() =>
        {
            _createInvoiceViewModel.Load();
            SetSection(MenuSection.Invoicing);
            BreadcrumbText = "Fakturering  /  Opret fakturagrundlag";
            CurrentView = _createInvoiceViewModel;
        });

        // UC-C3: de registreringer, et fakturagrundlag omfatter
        private void OpenInvoiceDetails(int invoiceId) => Navigate(() =>
        {
            var invoice = _invoiceRepository.GetAll().FirstOrDefault(i => i.InvoiceId == invoiceId);
            if (invoice is null)
                return;

            _invoiceDetailsViewModel.Load(new InvoiceRowViewModel(invoice));
            SetSection(MenuSection.Invoicing);
            BreadcrumbText = "Fakturering  /  Fakturagrundlag";
            CurrentView = _invoiceDetailsViewModel;
        });

        // UC-C1: timerrapport
        private void OpenTimeReport() => Navigate(() =>
        {
            _timeReportViewModel.Load();
            SetSection(MenuSection.TimeReport);
            BreadcrumbText = "Timerrapport";
            CurrentView = _timeReportViewModel;
        });

        private static bool ConfirmDelete(string message, string title) =>
            MessageBox.Show(
                message,
                title,
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning) == MessageBoxResult.Yes;
    }
}