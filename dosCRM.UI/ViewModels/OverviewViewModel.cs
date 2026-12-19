using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using dosCRM.Core.Interfaces;
using dosCRM.Core.Models;
using dosCRM.UI.Commands;

namespace dosCRM.UI.ViewModels
{
    // Overblik: det, der kræver opmærksomhed lige nu (UC-C4). Viser kun lister og knapper, der fører videre.
    public class OverviewViewModel : ViewModelBase
    {
        private readonly IOverviewRepository _overviewRepository;
        private readonly Action<int> _openEvent;
        private readonly Action _openAgreements;
        private readonly Action _openInvoicing;
        private readonly Action<int> _openCustomer;

        public ObservableCollection<EventWithoutTimeItem> EventsWithoutTime { get; } = new();
        public ObservableCollection<ExpiringAgreementItem> ExpiringAgreements { get; } = new();
        public ObservableCollection<AssignmentWithoutAgreementItem> AssignmentsWithoutAgreement { get; } = new();
        public ObservableCollection<UninvoicedHoursItem> UninvoicedHours { get; } = new();
        public ObservableCollection<PersonalDataItem> PersonalData { get; } = new();

        // Besked, hvis overblikket ikke kunne hentes (fx databasen svarer ikke)
        private string _loadError = string.Empty;
        public string LoadError
        {
            get => _loadError;
            private set
            {
                if (SetField(ref _loadError, value))
                    OnPropertyChanged(nameof(HasLoadError));
            }
        }

        public bool HasLoadError => !string.IsNullOrWhiteSpace(LoadError);

        public RelayCommand OpenEventCommand { get; }
        public RelayCommand OpenAgreementsCommand { get; }
        public RelayCommand OpenInvoicingCommand { get; }
        public RelayCommand OpenCustomerCommand { get; }

        public OverviewViewModel(
            IOverviewRepository overviewRepository,
            Action<int> openEvent,
            Action openAgreements,
            Action openInvoicing,
            Action<int> openCustomer)
        {
            _overviewRepository = overviewRepository;
            _openEvent = openEvent;
            _openAgreements = openAgreements;
            _openInvoicing = openInvoicing;
            _openCustomer = openCustomer;

            // Knappen i en række sender rækken med som parameter
            OpenEventCommand = new RelayCommand(parameter =>
            {
                if (parameter is EventWithoutTimeItem item)
                    _openEvent(item.CalendarEventId);
            });

            // Både aftaler, der udløber, og opgaver uden aftale åbner aftalelisten
            OpenAgreementsCommand = new RelayCommand(() => _openAgreements());

            // Ufakturerede timer åbner Opret fakturagrundlag
            OpenInvoicingCommand = new RelayCommand(() => _openInvoicing());

            OpenCustomerCommand = new RelayCommand(parameter =>
            {
                if (parameter is PersonalDataItem item)
                    _openCustomer(item.CustomerId);
            });
        }

        // Henter alle grupper forfra hver gang Overblik åbnes
        public void Load()
        {
            LoadError = string.Empty;

            try
            {
                var events = _overviewRepository.GetEventsWithoutTime();
                var expiring = _overviewRepository.GetExpiringAgreements(OverviewSettings.ExpiringAgreementDays);
                var withoutAgreement = _overviewRepository.GetAssignmentsWithoutAgreement();
                var uninvoiced = _overviewRepository.GetUninvoicedHours();
                var personalData = _overviewRepository.GetPersonalData(OverviewSettings.PersonalDataRetentionYears);

                Fill(EventsWithoutTime, events);
                Fill(ExpiringAgreements, expiring);
                Fill(AssignmentsWithoutAgreement, withoutAgreement);
                Fill(UninvoicedHours, uninvoiced);
                Fill(PersonalData, personalData);
            }
            catch (InvalidOperationException ex)
            {
                // Beskeden kommer fra repository og er skrevet til brugeren
                Debug.WriteLine($"[LOG] {ex.Message}");
                ClearAll();
                LoadError = ex.Message;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[LOG] Fejl ved hentning af overblikket: {ex.Message}");
                ClearAll();
                LoadError = "Overblikket kunne ikke hentes. Prøv igen senere.";
            }
        }

        private void ClearAll()
        {
            EventsWithoutTime.Clear();
            ExpiringAgreements.Clear();
            AssignmentsWithoutAgreement.Clear();
            UninvoicedHours.Clear();
            PersonalData.Clear();
        }

        private static void Fill<T>(ObservableCollection<T> target, List<T> source)
        {
            target.Clear();
            foreach (var item in source)
                target.Add(item);
        }
    }
}