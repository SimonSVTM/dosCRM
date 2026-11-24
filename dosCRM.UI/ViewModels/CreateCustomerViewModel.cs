using System;
using System.Collections.ObjectModel;
using System.Diagnostics;
using Microsoft.Data.SqlClient;
using dosCRM.Core.Interfaces;
using dosCRM.Core.Models;
using dosCRM.UI.Commands;

namespace dosCRM.UI.ViewModels
{
    public class CreateCustomerViewModel : ViewModelBase
    {
        private readonly ICustomerRepository _customerRepository;

        public ObservableCollection<Customer> Customers { get; } = new();

        private string _name = string.Empty;
        public string Name
        {
            get => _name;
            set
            {
                if (SetField(ref _name, value) && !string.IsNullOrWhiteSpace(value))
                    NameError = string.Empty;
            }
        }

        private string _cvr = string.Empty;
        public string Cvr
        {
            get => _cvr;
            set => SetField(ref _cvr, value);
        }

        private string _email = string.Empty;
        public string Email
        {
            get => _email;
            set
            {
                if (SetField(ref _email, value) && !string.IsNullOrWhiteSpace(value))
                    EmailError = string.Empty;
            }
        }

        private string _phone = string.Empty;
        public string Phone
        {
            get => _phone;
            set => SetField(ref _phone, value);
        }

        private string _address = string.Empty;
        public string Address
        {
            get => _address;
            set => SetField(ref _address, value);
        }

        private string _postalCode = string.Empty;
        public string PostalCode
        {
            get => _postalCode;
            set => SetField(ref _postalCode, value);
        }

        private string _city = string.Empty;
        public string City
        {
            get => _city;
            set => SetField(ref _city, value);
        }

        private string _country = "Danmark";
        public string Country
        {
            get => _country;
            set => SetField(ref _country, value);
        }

        private string _bannerMessage = string.Empty;
        public string BannerMessage
        {
            get => _bannerMessage;
            set
            {
                if (SetField(ref _bannerMessage, value))
                    OnPropertyChanged(nameof(HasBannerMessage));
            }
        }

        public bool HasBannerMessage => !string.IsNullOrWhiteSpace(BannerMessage);

        private bool _isError;
        public bool IsError
        {
            get => _isError;
            set => SetField(ref _isError, value);
        }

        private string _nameError = string.Empty;
        public string NameError
        {
            get => _nameError;
            set
            {
                if (SetField(ref _nameError, value))
                    OnPropertyChanged(nameof(HasNameError));
            }
        }

        public bool HasNameError => !string.IsNullOrWhiteSpace(NameError);

        private string _emailError = string.Empty;
        public string EmailError
        {
            get => _emailError;
            set
            {
                if (SetField(ref _emailError, value))
                    OnPropertyChanged(nameof(HasEmailError));
            }
        }

        public bool HasEmailError => !string.IsNullOrWhiteSpace(EmailError);

        public RelayCommand SaveCustomerCommand { get; }
        public RelayCommand CancelCommand { get; }

        public CreateCustomerViewModel(ICustomerRepository customerRepository)
        {
            _customerRepository = customerRepository;
            SaveCustomerCommand = new RelayCommand(SaveCustomer);
            CancelCommand = new RelayCommand(ClearForm);
        }

        public void LoadCustomers()
        {
            Customers.Clear();
            foreach (var customer in _customerRepository.GetAll())
            {
                Customers.Add(customer);
            }
        }

        private void SaveCustomer()
        {
            BannerMessage = string.Empty;
            NameError = string.Empty;
            EmailError = string.Empty;
            IsError = false;

            bool isNameMissing = string.IsNullOrWhiteSpace(Name);
            bool isEmailMissing = string.IsNullOrWhiteSpace(Email);

            if (isNameMissing || isEmailMissing)
            {
                IsError = true;
                if (isNameMissing)
                    NameError = "Kundenavn skal udfyldes.";
                if (isEmailMissing)
                    EmailError = "E-mailadresse skal udfyldes.";

                BannerMessage = isNameMissing && isEmailMissing
                    ? "Kunden kunne ikke gemmes. Udfyld kundenavn og e-mailadresse."
                    : isNameMissing
                        ? "Kunden kunne ikke gemmes. Udfyld kundenavn."
                        : "Kunden kunne ikke gemmes. Udfyld e-mailadresse.";
                return;
            }

            if (!Email.Contains('@'))
            {
                IsError = true;
                EmailError = "Indtast en gyldig e-mailadresse.";
                BannerMessage = "Kunden kunne ikke gemmes. Udfyld en gyldig e-mailadresse.";
                return;
            }

            try
            {
                var customer = Customer.CreateNew(
                    Name, Email, Cvr, Phone, Address, PostalCode, City, Country);

                _customerRepository.Add(customer);
                Customers.Add(customer);

                ClearFieldsOnly();
                IsError = false;
                BannerMessage = $"Kunden '{customer.Name}' er oprettet (Kunde nr. {customer.CustomerId}).";
            }
            catch (SqlException ex)
            {
                Debug.WriteLine($"[LOG] SQL-fejl {ex.Number}: {ex.Message}");
                IsError = true;
                BannerMessage = ex.Number == 2627 || ex.Number == 2601
                    ? "Kunden kunne ikke gemmes. E-mailadressen findes allerede i systemet."
                    : "Der opstod en teknisk fejl ved oprettelse af kunden. Prøv igen senere.";
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[LOG] Fejl: {ex.Message}");
                IsError = true;
                BannerMessage = "Kunden kunne ikke gemmes. Kontroller de indtastede oplysninger.";
            }
        }

        private void ClearForm()
        {
            ClearFieldsOnly();
            BannerMessage = string.Empty;
            NameError = string.Empty;
            EmailError = string.Empty;
            IsError = false;
        }

        private void ClearFieldsOnly()
        {
            Name = string.Empty;
            Cvr = string.Empty;
            Email = string.Empty;
            Phone = string.Empty;
            Address = string.Empty;
            PostalCode = string.Empty;
            City = string.Empty;
            Country = "Danmark";
        }
    }
}