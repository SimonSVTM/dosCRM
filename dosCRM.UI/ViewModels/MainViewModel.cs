using System;
using dosCRM.Core.Interfaces;
using dosCRM.Core.Models;
using dosCRM.UI.Commands;

namespace dosCRM.UI.ViewModels
{
    public class MainViewModel : ViewModelBase
    {
        private readonly CustomerListViewModel _customerListViewModel;
        private readonly CustomerDetailsViewModel _customerDetailsViewModel;
        private readonly CreateCustomerViewModel _createCustomerViewModel;
        private readonly EditCustomerViewModel _editCustomerViewModel;

        private object _currentView;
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

        public string CurrentDateText { get; } = DateTime.Now.ToString("dddd 'den' d. MMMM yyyy");

        public RelayCommand CustomersViewCommand { get; }

        public MainViewModel(
            ICustomerRepository customerRepository,
            IContactPersonRepository contactPersonRepository,
            IAssignmentRepository projectRepository)
        {
            _customerDetailsViewModel = new CustomerDetailsViewModel(contactPersonRepository, projectRepository);
            _customerListViewModel = new CustomerListViewModel(
                customerRepository,
                OpenCustomerDetails,
                OpenCreateCustomer);
            _createCustomerViewModel = new CreateCustomerViewModel(customerRepository);



            CustomersViewCommand = new RelayCommand(OpenCustomerList);

            OpenCustomerList();
            _editCustomerViewModel = new EditCustomerViewModel(customerRepository, OpenCustomerDetails);
            _customerDetailsViewModel = new CustomerDetailsViewModel(
                contactPersonRepository,
                projectRepository,
                OpenEditCustomer);
        }

        private void OpenCustomerList()
        {
            _customerListViewModel.LoadCustomers();
            BreadcrumbText = "Kunder";
            CurrentView = _customerListViewModel;
        }

        private void OpenCreateCustomer()
        {
            _createCustomerViewModel.LoadCustomers();
            BreadcrumbText = "Kunder  /  Opret kunde";
            CurrentView = _createCustomerViewModel;
        }

        private void OpenCustomerDetails(Customer customer)
    => OpenCustomerDetails(customer, null);

        private void OpenCustomerDetails(Customer customer, string? bannerMessage)
        {
            _customerDetailsViewModel.LoadCustomer(customer, bannerMessage);
            BreadcrumbText = $"Kunder  /  {customer.Name}";
            CurrentView = _customerDetailsViewModel;
        }

        private void OpenEditCustomer(Customer customer)
        {
            _editCustomerViewModel.LoadCustomer(customer);
            BreadcrumbText = $"Kunder  /  {customer.Name}  /  Rediger kunde";
            CurrentView = _editCustomerViewModel;
        }
    }
}