using System;
using System.Diagnostics;
using Microsoft.Data.SqlClient;
using dosCRM.Core.Interfaces;
using dosCRM.Core.Models;
using dosCRM.UI.Commands;

namespace dosCRM.UI.ViewModels
{
    public class EditCustomerViewModel : ViewModelBase
    {
        private readonly ICustomerRepository _customerRepository;
        private readonly Action<Customer, string?> _navigateBackToDetails;

        private Customer _originalCustomer = new();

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

        public RelayCommand SaveChangesCommand { get; }
        public RelayCommand CancelCommand { get; }

        public EditCustomerViewModel(
            ICustomerRepository customerRepository,
            Action<Customer, string?> navigateBackToDetails)
        {
            _customerRepository = customerRepository;
            _navigateBackToDetails = navigateBackToDetails;

            SaveChangesCommand = new RelayCommand(SaveChanges);
            CancelCommand = new RelayCommand(() => _navigateBackToDetails(_originalCustomer, null));
        }

        public void LoadCustomer(Customer customer)
        {
            _originalCustomer = customer;

            Name = customer.Name;
            Cvr = customer.Cvr ?? string.Empty;
            Email = customer.Email;
            Phone = customer.Phone ?? string.Empty;
            Address = customer.Address ?? string.Empty;
            PostalCode = customer.PostalCode ?? string.Empty;
            City = customer.City ?? string.Empty;
            Country = string.IsNullOrWhiteSpace(customer.Country) ? "Danmark" : customer.Country;

            BannerMessage = string.Empty;
            NameError = string.Empty;
            EmailError = string.Empty;
        }

        private void SaveChanges()
        {
            BannerMessage = string.Empty;
            NameError = string.Empty;
            EmailError = string.Empty;

            bool isNameMissing = string.IsNullOrWhiteSpace(Name);
            bool isEmailMissing = string.IsNullOrWhiteSpace(Email);

            if (isNameMissing || isEmailMissing)
            {
                if (isNameMissing)
                    NameError = "Kundenavn skal udfyldes.";
                if (isEmailMissing)
                    EmailError = "E-mailadresse skal udfyldes.";

                BannerMessage = isNameMissing && isEmailMissing
                    ? "Ændringerne kunne ikke gemmes. Udfyld kundenavn og e-mailadresse."
                    : isNameMissing
                        ? "Ændringerne kunne ikke gemmes. Udfyld kundenavn."
                        : "Ændringerne kunne ikke gemmes. Udfyld e-mailadresse.";
                return;
            }

            if (!Email.Contains('@'))
            {
                EmailError = "Indtast en gyldig e-mailadresse.";
                BannerMessage = "Ændringerne kunne ikke gemmes. Udfyld en gyldig e-mailadresse.";
                return;
            }

            try
            {
                var updatedCustomer = Customer.CreateNew(
                    Name, Email, Cvr, Phone, Address, PostalCode, City, Country);
                updatedCustomer.CustomerId = _originalCustomer.CustomerId;

                _customerRepository.Update(updatedCustomer);

                _navigateBackToDetails(
                    updatedCustomer,
                    $"Kundeoplysningerne for '{updatedCustomer.Name}' er opdateret.");
            }
            catch (SqlException ex)
            {
                Debug.WriteLine($"[LOG] SQL-fejl {ex.Number}: {ex.Message}");
                Console.Error.WriteLine($"[LOG] SQL-fejl {ex.Number}: {ex.Message}");
                BannerMessage = ex.Number == 2627 || ex.Number == 2601
                    ? "Ændringerne kunne ikke gemmes. E-mailadressen bruges allerede af en anden kunde."
                    : "Der opstod en teknisk fejl ved opdatering af kunden. Prøv igen senere.";
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[LOG] Fejl: {ex.Message}");
                BannerMessage = "Ændringerne kunne ikke gemmes. Kontroller de indtastede oplysninger.";
            }
        }
    }
}