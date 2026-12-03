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
    // Én række i listen: færdige tekster, så viewet kun skal vise dem
    public class ContractRowViewModel
    {
        public int CustomerId { get; }
        public string CustomerName { get; }
        public string Title { get; }
        public string StatusText { get; }
        public string PeriodText { get; }
        public string PriceText { get; }
        public string TransportText { get; }
        public string FrequencyText { get; }

        public ContractRowViewModel(AssignmentOverview overview)
        {
            CustomerId = overview.CustomerId;
            CustomerName = overview.CustomerName;
            Title = overview.Title;

            // Status følger aftalens periode
            var today = DateOnly.FromDateTime(DateTime.Today);
            StatusText = AgreementTexts.Status(Agreement.GetStatus(overview.ValidFrom, overview.ValidTo, today));

            PeriodText = AgreementTexts.Period(overview.ValidFrom, overview.ValidTo);
            PriceText = AgreementTexts.Price(overview.HourlyRate);
            TransportText = AgreementTexts.Transport(overview.TransportBillable, overview.TransportHourlyRate);
            FrequencyText = AgreementTexts.Frequency(overview.ReportingFrequency);
        }
    }

    public class ContractListViewModel : ViewModelBase
    {
        private readonly IAssignmentRepository _assignmentRepository;
        private readonly Action<int> _openCustomer;

        private List<ContractRowViewModel> _allContracts = new();
        public ObservableCollection<ContractRowViewModel> FilteredContracts { get; } = new();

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

        // Ingen kontrakter overhovedet
        public bool HasNoContracts => _allContracts.Count == 0 && !HasLoadError;

        // Der er kontrakter, men ingen passer til søgningen
        public bool HasNoMatches => _allContracts.Count > 0 && FilteredContracts.Count == 0;

        private string _loadError = string.Empty;
        public string LoadError
        {
            get => _loadError;
            set
            {
                if (SetField(ref _loadError, value))
                {
                    OnPropertyChanged(nameof(HasLoadError));
                    OnPropertyChanged(nameof(HasNoContracts));
                }
            }
        }

        public bool HasLoadError => !string.IsNullOrWhiteSpace(LoadError);

        public RelayCommand OpenCustomerCommand { get; }

        public ContractListViewModel(IAssignmentRepository assignmentRepository, Action<int> openCustomer)
        {
            _assignmentRepository = assignmentRepository;
            _openCustomer = openCustomer;

            OpenCustomerCommand = new RelayCommand(parameter =>
            {
                if (parameter is ContractRowViewModel row)
                    _openCustomer(row.CustomerId);
            });
        }

        public void LoadContracts()
        {
            try
            {
                LoadError = string.Empty;
                _allContracts = _assignmentRepository.GetOverview()
                    .Select(o => new ContractRowViewModel(o))
                    .ToList();
            }
            catch (InvalidOperationException ex)
            {
                Debug.WriteLine($"[LOG] {ex.Message}");
                _allContracts = new List<ContractRowViewModel>();
                LoadError = ex.Message;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[LOG] Fejl ved hentning af kontrakter: {ex.Message}");
                _allContracts = new List<ContractRowViewModel>();
                LoadError = "Kontrakterne kunne ikke hentes. Prøv igen senere.";
            }

            ApplyFilter();
        }

        private void ApplyFilter()
        {
            FilteredContracts.Clear();

            var query = string.IsNullOrWhiteSpace(SearchText)
                ? _allContracts
                : _allContracts.Where(c =>
                    c.CustomerName.Contains(SearchText, StringComparison.OrdinalIgnoreCase) ||
                    c.Title.Contains(SearchText, StringComparison.OrdinalIgnoreCase));

            foreach (var contract in query)
                FilteredContracts.Add(contract);

            OnPropertyChanged(nameof(HasNoContracts));
            OnPropertyChanged(nameof(HasNoMatches));
        }
    }
}