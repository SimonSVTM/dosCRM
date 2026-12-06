using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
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

        // Navne på de ANDRE kunder, til dublet-tjekket
        private List<string> _otherCustomerNames = new();

        // Navnet, som konsulenten allerede er blevet advaret om (dublet-tjek)
        private string? _duplicateWarnedName;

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
            set
            {
                if (SetField(ref _postalCode, value))
                    UpdateCityFromPostalCode();
            }
        }

        private string _city = string.Empty;
        public string City
        {
            get => _city;
            set => SetField(ref _city, value);
        }

        // Byen er låst, når den er hentet ud fra et kendt postnummer
        private bool _isCityLocked;
        public bool IsCityLocked
        {
            get => _isCityLocked;
            private set => SetField(ref _isCityLocked, value);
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

        public RelayCommand SaveChangesCommand { get; }
        public RelayCommand CancelCommand { get; }

        public EditCustomerViewModel(
            ICustomerRepository customerRepository,
            Action<Customer, string?> navigateBackToDetails)
        {
            _customerRepository = customerRepository;
            _navigateBackToDetails = navigateBackToDetails;

            // Gem ændringer er kun aktiv, når kundenavnet er udfyldt
            SaveChangesCommand = new RelayCommand(SaveChanges, () => !string.IsNullOrWhiteSpace(Name));
            CancelCommand = new RelayCommand(() => _navigateBackToDetails(_originalCustomer, null));
        }

        public void LoadCustomer(Customer customer)
        {
            // Hent først, så en fejl ikke efterlader siden halvt opdateret
            var otherNames = _customerRepository.GetAll()
                .Where(c => c.CustomerId != customer.CustomerId)
                .Select(c => c.Name)
                .ToList();

            _originalCustomer = customer;
            _otherCustomerNames = otherNames;
            _duplicateWarnedName = null;

            Name = customer.Name;
            Address = customer.Address ?? string.Empty;

            // Postnummeret først: opslaget udfylder og låser byen. Byen sættes bagefter til kundens egen.
            PostalCode = customer.PostalCode ?? string.Empty;
            City = customer.City ?? string.Empty;

            BannerMessage = string.Empty;
            NameError = string.Empty;
        }

        // Kendt postnummer: byen udfyldes og låses. Ellers kan byen skrives frit.
        private void UpdateCityFromPostalCode()
        {
            var code = (PostalCode ?? string.Empty).Trim();

            if (Customer.IsValidPostalCode(code))
            {
                string? city = null;
                try
                {
                    city = _customerRepository.GetCityByPostalCode(code);
                }
                catch (Exception ex)
                {
                    // Opslaget er en hjælp. Fejler det, kan byen skrives i hånden, og Gem melder en evt. fejl.
                    Debug.WriteLine($"[LOG] Opslag af postnummer fejlede: {ex.Message}");
                }

                if (city is not null)
                {
                    City = city;
                    IsCityLocked = true;
                    return;
                }
            }

            // Ukendt, ufuldstændigt eller tomt postnummer: fjern en by, der kom fra et tidligere opslag
            if (IsCityLocked)
                City = string.Empty;

            IsCityLocked = false;
        }

        private void SaveChanges()
        {
            BannerMessage = string.Empty;
            NameError = string.Empty;

            if (string.IsNullOrWhiteSpace(Name))
            {
                NameError = "Kundenavn skal udfyldes.";
                BannerMessage = "Ændringerne kunne ikke gemmes. Udfyld kundenavn.";
                return;
            }

            // Dublet-tjek: advar første gang, gem ved andet tryk på Gem ændringer
            var trimmedName = Name.Trim();
            var nameExists = _otherCustomerNames.Any(n => string.Equals(n, trimmedName, StringComparison.OrdinalIgnoreCase));
            if (nameExists && !string.Equals(_duplicateWarnedName, trimmedName, StringComparison.OrdinalIgnoreCase))
            {
                _duplicateWarnedName = trimmedName;
                BannerMessage = $"Der findes allerede en anden kunde med navnet '{trimmedName}'. Tryk Gem ændringer igen, hvis du vil gemme alligevel.";
                return;
            }

            try
            {
                var updatedCustomer = Customer.CreateNew(Name, Address, PostalCode, City);
                updatedCustomer.CustomerId = _originalCustomer.CustomerId;

                _customerRepository.Update(updatedCustomer);

                // Hent kunden igen, så byen er den, der står i databasen for postnummeret
                var savedCustomer = _customerRepository.GetAll()
                    .FirstOrDefault(c => c.CustomerId == updatedCustomer.CustomerId)
                    ?? updatedCustomer;

                _navigateBackToDetails(
                    savedCustomer,
                    $"Kundeoplysningerne for '{savedCustomer.Name}' er opdateret.");
            }
            catch (ArgumentException ex)
            {
                BannerMessage = $"Ændringerne kunne ikke gemmes. {CleanMessage(ex.Message)}";
            }
            catch (InvalidOperationException ex)
            {
                // Beskeden kommer fra repository og er skrevet til brugeren
                Debug.WriteLine($"[LOG] {ex.Message}");
                BannerMessage = $"Ændringerne kunne ikke gemmes. {ex.Message}";
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[LOG] Fejl: {ex.Message}");
                BannerMessage = "Der opstod en teknisk fejl ved opdatering af kunden. Prøv igen senere.";
            }
        }

        // ArgumentException lægger " (Parameter 'navn')" bag på beskeden. Det skal brugeren ikke se.
        private static string CleanMessage(string message)
        {
            var index = message.IndexOf(" (Parameter", StringComparison.Ordinal);
            return index >= 0 ? message[..index] : message;
        }
    }
}