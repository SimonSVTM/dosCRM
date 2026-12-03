using System;
using System.Linq;
using dosCRM.Core.Interfaces;
using dosCRM.Core.Models;
using dosCRM.UI.Commands;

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
                OpenCreateCustomer);
            _createCustomerViewModel = new CreateCustomerViewModel(customerRepository);
            _editCustomerViewModel = new EditCustomerViewModel(customerRepository, OpenCustomerDetails);
            _customerDetailsViewModel = new CustomerDetailsViewModel(
                contactPersonRepository,
                assignmentRepository,
                noteRepository,
                OpenEditCustomer);
            _contractListViewModel = new ContractListViewModel(assignmentRepository, OpenCustomerById);

            CustomersViewCommand = new RelayCommand(OpenCustomerList);
            ContractsViewCommand = new RelayCommand(OpenContractList);

            OpenCustomerList();
        }

        private void OpenCustomerList()
        {
            _customerListViewModel.LoadCustomers();
            IsContractsActive = false;
            BreadcrumbText = "Kunder";
            CurrentView = _customerListViewModel;
        }

        private void OpenContractList()
        {
            _contractListViewModel.LoadContracts();
            IsContractsActive = true;
            BreadcrumbText = "Kontrakter";
            CurrentView = _contractListViewModel;
        }

        private void OpenCustomerById(int customerId)
        {
            var customer = _customerRepository.GetAll().FirstOrDefault(c => c.CustomerId == customerId);
            if (customer is not null)
                OpenCustomerDetails(customer);
        }

        private void OpenCreateCustomer()
        {
            _createCustomerViewModel.LoadCustomers();
            IsContractsActive = false;
            BreadcrumbText = "Kunder  /  Opret kunde";
            CurrentView = _createCustomerViewModel;
        }

        private void OpenCustomerDetails(Customer customer)
            => OpenCustomerDetails(customer, null);

        private void OpenCustomerDetails(Customer customer, string? bannerMessage)
        {
            _customerDetailsViewModel.LoadCustomer(customer, bannerMessage);
            IsContractsActive = false;
            BreadcrumbText = $"Kunder  /  {customer.Name}";
            CurrentView = _customerDetailsViewModel;
        }

        private void OpenEditCustomer(Customer customer)
        {
            _editCustomerViewModel.LoadCustomer(customer);
            IsContractsActive = false;
            BreadcrumbText = $"Kunder  /  {customer.Name}  /  Rediger kunde";
            CurrentView = _editCustomerViewModel;
        }
    }
}
