using dosCRM.Core.Interfaces;
using dosCRM.Core.Models;
using dosCRM.UI.Commands;
using System;
using System.Diagnostics;
using System.Linq;
using System.Windows;

namespace dosCRM.UI.ViewModels
{
    public class MainViewModel : ViewModelBase
    {
        private readonly ICustomerRepository _customerRepository;
        private readonly CustomerListViewModel _customerListViewModel;
        private readonly CustomerDetailsViewModel _customerDetailsViewModel;
        private readonly CreateCustomerViewModel _createCustomerViewModel;
        private readonly EditCustomerViewModel _editCustomerViewModel;
        private readonly ContractListViewModel _contractListViewModel;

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
        private bool _isContractsActive;
        public bool IsContractsActive
        {
            get => _isContractsActive;
            private set
            {
                if (SetField(ref _isContractsActive, value))
                    OnPropertyChanged(nameof(IsCustomersActive));
            }
        }

        public bool IsCustomersActive => !IsContractsActive;

        public string CurrentDateText { get; } = DateTime.Now.ToString("dddd 'den' d. MMMM yyyy");

        public RelayCommand CustomersViewCommand { get; }
        public RelayCommand ContractsViewCommand { get; }

        public MainViewModel(
            ICustomerRepository customerRepository,
            IContactPersonRepository contactPersonRepository,
            IAssignmentRepository assignmentRepository,
            IAssignmentNoteRepository noteRepository)
        {
            _customerRepository = customerRepository;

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

            CustomersViewCommand = new RelayCommand(OpenCustomerList);
            ContractsViewCommand = new RelayCommand(OpenContractList);

            // Selv om databasen ikke svarer, skal vinduet åbne og vise en fejl
            CurrentView = _customerListViewModel;
            OpenCustomerList();
        }

        private void DeleteCustomer(Customer customer)
        {
            var confirmed = ConfirmDelete(
                $"Er du sikker på, at du vil slette kunden '{customer.Name}'? Alle tilhørende kontaktpersoner, opgaver, aftaler og noter slettes også.",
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

        private void OpenCustomerList() => Navigate(() =>
        {
            _customerListViewModel.LoadCustomers();
            IsContractsActive = false;
            BreadcrumbText = "Kunder";
            CurrentView = _customerListViewModel;
        });

        private void OpenContractList() => Navigate(() =>
        {
            _contractListViewModel.LoadContracts();
            IsContractsActive = true;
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
            IsContractsActive = false;
            BreadcrumbText = "Kunder  /  Opret kunde";
            CurrentView = _createCustomerViewModel;
        });

        private void OpenCustomerDetails(Customer customer)
            => OpenCustomerDetails(customer, null);

        private void OpenCustomerDetails(Customer customer, string? bannerMessage) => Navigate(() =>
        {
            _customerDetailsViewModel.LoadCustomer(customer, bannerMessage);
            IsContractsActive = false;
            BreadcrumbText = $"Kunder  /  {customer.Name}";
            CurrentView = _customerDetailsViewModel;
        });

        private void OpenEditCustomer(Customer customer) => Navigate(() =>
        {
            _editCustomerViewModel.LoadCustomer(customer);
            IsContractsActive = false;
            BreadcrumbText = $"Kunder  /  {customer.Name}  /  Rediger kunde";
            CurrentView = _editCustomerViewModel;
        });

        private static bool ConfirmDelete(string message, string title) =>
            MessageBox.Show(
                message,
                title,
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning) == MessageBoxResult.Yes;
    }
}