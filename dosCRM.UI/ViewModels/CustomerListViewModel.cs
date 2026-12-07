using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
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
        private readonly Func<string, string, bool> _confirmDelete;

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

        private string _statusMessage = string.Empty;
        public string StatusMessage
        {
            get => _statusMessage;
            private set
            {
                if (SetField(ref _statusMessage, value))
                    OnPropertyChanged(nameof(HasStatusMessage));
            }
        }

        public bool HasStatusMessage => !string.IsNullOrWhiteSpace(StatusMessage);

        public RelayCommand OpenCustomerCommand { get; }
        public RelayCommand OpenCreateCustomerCommand { get; }
        public RelayCommand DeleteCustomerCommand { get; }

        public CustomerListViewModel(
            ICustomerRepository customerRepository,
            Action<Customer> openCustomerDetails,
            Action openCreateCustomer,
            Func<string, string, bool>? confirmDelete = null)
        {
            _customerRepository = customerRepository;
            _openCustomerDetails = openCustomerDetails;
            _openCreateCustomer = openCreateCustomer;
            _confirmDelete = confirmDelete ?? ((_, _) => true);

            OpenCustomerCommand = new RelayCommand(parameter =>
            {
                if (parameter is Customer customer)
                    _openCustomerDetails(customer);
            });

            OpenCreateCustomerCommand = new RelayCommand(_openCreateCustomer);

            DeleteCustomerCommand = new RelayCommand(parameter =>
            {
                if (parameter is Customer customer)
                    DeleteCustomer(customer);
            });
        }

        public void LoadCustomers()
        {
            StatusMessage = string.Empty;
            _allCustomers = _customerRepository.GetAll();
            ApplyFilter();
        }

        private void DeleteCustomer(Customer customer)
        {
            var confirmed = _confirmDelete(
                $"Er du sikker på, at du vil slette kunden '{customer.Name}'? Alle tilhørende kontaktpersoner, opgaver, aftaler og noter slettes også.",
                "Bekræft sletning af kunde");

            if (!confirmed)
                return;

            try
            {
                _customerRepository.Delete(customer.CustomerId);
                _allCustomers.RemoveAll(c => c.CustomerId == customer.CustomerId);
                ApplyFilter();
                StatusMessage = $"Kunden '{customer.Name}' blev slettet.";
            }
            catch (InvalidOperationException ex)
            {
                Debug.WriteLine($"[LOG] {ex.Message}");
                StatusMessage = ex.Message;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[LOG] Fejl ved sletning af kunde: {ex.Message}");
                StatusMessage = "Kunden kunne ikke slettes. Prøv igen senere.";
            }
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