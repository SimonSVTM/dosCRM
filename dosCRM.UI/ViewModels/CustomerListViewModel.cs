using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using dosCRM.Core.Interfaces;
using dosCRM.Core.Models;
using dosCRM.UI.Commands;

namespace dosCRM.UI.ViewModels
{
    public class CustomerListViewModel : ViewModelBase
    {
        private readonly ICustomerRepository _customerRepository;
        private readonly Action<Customer> _openCustomerDetails;
        private readonly Action _openCreateCustomer;

        private List<Customer> _allCustomers = new();
        public ObservableCollection<Customer> FilteredCustomers { get; } = new();

        private string _searchText = string.Empty;
        public string SearchText
        {
            get => _searchText;
            set
            {
                if (SetField(ref _searchText, value))
                    ApplyFilter();
            }
        }

        // Besked når listen er tom: enten ingen kunder endnu, eller ingen der matcher søgningen
        private string _emptyMessage = string.Empty;
        public string EmptyMessage
        {
            get => _emptyMessage;
            private set
            {
                if (SetField(ref _emptyMessage, value))
                    OnPropertyChanged(nameof(HasEmptyMessage));
            }
        }

        public bool HasEmptyMessage => !string.IsNullOrWhiteSpace(EmptyMessage);

        public RelayCommand OpenCustomerCommand { get; }
        public RelayCommand OpenCreateCustomerCommand { get; }

        public CustomerListViewModel(
            ICustomerRepository customerRepository,
            Action<Customer> openCustomerDetails,
            Action openCreateCustomer)
        {
            _customerRepository = customerRepository;
            _openCustomerDetails = openCustomerDetails;
            _openCreateCustomer = openCreateCustomer;

            OpenCustomerCommand = new RelayCommand(parameter =>
            {
                if (parameter is Customer customer)
                    _openCustomerDetails(customer);
            });

            OpenCreateCustomerCommand = new RelayCommand(_openCreateCustomer);
        }

        public void LoadCustomers()
        {
            _allCustomers = _customerRepository.GetAll();
            ApplyFilter();
        }

        private void ApplyFilter()
        {
            FilteredCustomers.Clear();

            var query = string.IsNullOrWhiteSpace(SearchText)
                ? _allCustomers
                : _allCustomers.Where(c =>
                    c.Name.Contains(SearchText, StringComparison.OrdinalIgnoreCase) ||
                    (c.City?.Contains(SearchText, StringComparison.OrdinalIgnoreCase) ?? false) ||
                    (c.PostalCode?.Contains(SearchText, StringComparison.OrdinalIgnoreCase) ?? false));

            foreach (var customer in query)
                FilteredCustomers.Add(customer);

            if (FilteredCustomers.Count > 0)
                EmptyMessage = string.Empty;
            else if (_allCustomers.Count == 0)
                EmptyMessage = "Der er ingen kunder endnu. Tryk på '+ Opret kunde' for at oprette den første.";
            else
                EmptyMessage = "Ingen kunder matcher søgningen.";
        }
    }
}