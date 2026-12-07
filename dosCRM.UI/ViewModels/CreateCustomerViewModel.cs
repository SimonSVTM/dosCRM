using System;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Linq;
using dosCRM.Core.Interfaces;
using dosCRM.Core.Models;
using dosCRM.UI.Commands;

namespace dosCRM.UI.ViewModels
{
    public class CreateCustomerViewModel : ViewModelBase
    {
        private readonly ICustomerRepository _customerRepository;

        // Åbner kundens side efter oprettelse (kunden + besked til banneren)
        private readonly Action<Customer, string?> _openCustomerDetails;

        // Går tilbage til kundelisten (Annuller)
        private readonly Action _goBackToList;

        // Navnet, som konsulenten allerede er blevet advaret om (dublet-tjek, UC-A1 extension 3b)
        private string? _duplicateWarnedName;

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

        public RelayCommand SaveCustomerCommand { get; }
        public RelayCommand CancelCommand { get; }

        public CreateCustomerViewModel(
            ICustomerRepository customerRepository,
            Action<Customer, string?> openCustomerDetails,
            Action goBackToList)
        {
            _customerRepository = customerRepository;
            _openCustomerDetails = openCustomerDetails;
            _goBackToList = goBackToList;

            // Gem er kun aktiv, når kundenavnet er udfyldt
            SaveCustomerCommand = new RelayCommand(SaveCustomer, () => !string.IsNullOrWhiteSpace(Name));
            CancelCommand = new RelayCommand(Cancel);
        }

        // Kaldes hver gang siden åbnes: hent kunderne til dublet-tjekket og start med en ren formular
        public void LoadCustomers()
        {
            ClearForm();

            Customers.Clear();
            foreach (var customer in _customerRepository.GetAll())
            {
                Customers.Add(customer);
            }
        }

        // Annuller: ryd formularen og gå tilbage til kundelisten
        private void Cancel()
        {
            ClearForm();
            _goBackToList();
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

        private void SaveCustomer()
        {
            BannerMessage = string.Empty;
            NameError = string.Empty;
            IsError = false;

            if (string.IsNullOrWhiteSpace(Name))
            {
                IsError = true;
                NameError = "Kundenavn skal udfyldes.";
                BannerMessage = "Kunden kunne ikke gemmes. Udfyld kundenavn.";
                return;
            }

            // Dublet-tjek: advar første gang, opret ved andet tryk på Gem
            var trimmedName = Name.Trim();
            var nameExists = Customers.Any(c => string.Equals(c.Name, trimmedName, StringComparison.OrdinalIgnoreCase));
            if (nameExists && !string.Equals(_duplicateWarnedName, trimmedName, StringComparison.OrdinalIgnoreCase))
            {
                _duplicateWarnedName = trimmedName;
                IsError = true;
                BannerMessage = $"Der findes allerede en kunde med navnet '{trimmedName}'. Tryk Gem igen, hvis du vil oprette kunden alligevel.";
                return;
            }

            Customer customer;
            try
            {
                customer = Customer.CreateNew(Name, Address, PostalCode, City);
                _customerRepository.Add(customer);
            }
            catch (ArgumentException ex)
            {
                IsError = true;
                BannerMessage = $"Kunden kunne ikke gemmes. {CleanMessage(ex.Message)}";
                return;
            }
            catch (InvalidOperationException ex)
            {
                // Beskeden kommer fra repository og er skrevet til brugeren
                Debug.WriteLine($"[LOG] {ex.Message}");
                IsError = true;
                BannerMessage = $"Kunden kunne ikke gemmes. {ex.Message}";
                return;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[LOG] Fejl: {ex.Message}");
                IsError = true;
                BannerMessage = "Der opstod en teknisk fejl ved oprettelse af kunden. Prøv igen senere.";
                return;
            }

            // Kunden er gemt: ryd formularen og gå til kundens side (UC-A1 → UC-A4/A2)
            ClearForm();
            _openCustomerDetails(
                customer,
                $"Kunden '{customer.Name}' er oprettet. Tilføj kontaktpersoner og opret kundens første opgave.");
        }

        private void ClearForm()
        {
            ClearFieldsOnly();
            _duplicateWarnedName = null;
            BannerMessage = string.Empty;
            NameError = string.Empty;
            IsError = false;
        }

        private void ClearFieldsOnly()
        {
            Name = string.Empty;
            Address = string.Empty;
            PostalCode = string.Empty;
            City = string.Empty;
        }

        // ArgumentException lægger " (Parameter 'navn')" bag på beskeden. Det skal brugeren ikke se.
        private static string CleanMessage(string message)
        {
            var index = message.IndexOf(" (Parameter", StringComparison.Ordinal);
            return index >= 0 ? message[..index] : message;
        }
    }
}