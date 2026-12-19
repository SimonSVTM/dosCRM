using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Linq;
using dosCRM.Core.Interfaces;
using dosCRM.Core.Models;
using dosCRM.Core.Repositories;
using dosCRM.UI.Commands;



namespace dosCRM.UI.ViewModels
{
    // Viser tidsreisteringer for en opgave. Bruges til at generere timerapporter.
    public class TimeReportViewModel : ViewModelBase
    {
        //-------------------------Repositories og services-------------------------
        private readonly ITimeReportRepository _timeReportRepository;
        private readonly IAssignmentRepository _assignmentRepository;
        private readonly TimeReportCsvWriter _csvWriter;

        //-------------------------Opgaver-------------------------
        //Opgaver der kan vælges til rapporten
        public ObservableCollection<AssignmentOverview> Assignments { get; } = new();

        // Den valgte opgave
        private AssignmentOverview? _selectedAssignment;
        public AssignmentOverview? SelectedAssignment
        {
            get => _selectedAssignment;
            set
            {
                if (SetField(ref _selectedAssignment, value))
                    OnInputChanged();
            }
        }

        //-------------------------Rapporteringsperiode-------------------------
        //Rapporteringsperiodens startdato
        private DateTime? _fromDate;
        public DateTime? FromDate
        {
            get => _fromDate;
            set
            {
                if (SetField(ref _fromDate, value))
                    OnInputChanged();
            }
        }

        //Rapporteringsperiodens slutdato
        private DateTime? _toDate;
        public DateTime? ToDate
        {
            get => _toDate;
            set
            {
                if (SetField(ref _toDate, value))
                    OnInputChanged();
            }
        }

        //-------------------------Tidsregistreringer-------------------------
        // Samling af tidsregistreringer, der skal vises i rapporten
        public ObservableCollection<TimeReportLine> Lines { get; } = new();

        //Angiver om rapporten indeholder tidsregistreringer
        public bool HasLines => Lines.Count > 0;


        //Samlet antal konsulenttimer for rapporten
        private decimal _consultingHours;
        public decimal ConsultingHours
        {
            get => _consultingHours;
            set => SetField(ref _consultingHours, value);
        }

        //Samlet antal transporttimer for rapporten
        private decimal _transportHours;
        public decimal TransportHours
        {
            get => _transportHours;
            set => SetField(ref _transportHours, value);
        }

        //-------------------------Beskeder-------------------------
        //Viser beskeder til brugeren om fejl eller status
        private string _message = string.Empty;
        public string Message
        {
            get => _message;
            set => SetField(ref _message, value);
        }

        //-------------------------Commands-------------------------
        public RelayCommand ShowCommand { get; }
        public RelayCommand SaveCommand { get; }

        //-------------------------Konstruktør-------------------------
        public TimeReportViewModel(ITimeReportRepository timeReportRepository, IAssignmentRepository assignmentRepository, TimeReportCsvWriter csvWriter)
        {
            _timeReportRepository = timeReportRepository;
            _assignmentRepository = assignmentRepository;
            _csvWriter = csvWriter;

            //Perioden sættes til den aktuelle måned som standard
            var today = DateTime.Today;
            _fromDate = new DateTime(today.Year, today.Month, 1);
            _toDate = today;


            ShowCommand = new RelayCommand(Show, CanShow);
            SaveCommand = new RelayCommand(Save, CanSave);

            Message = string.Empty;
        }


        //-------------------------Metoder til indlæsning af rapport-------------------------



        //Henter tidsregistreringer for den valgte opgave og perioden
        public void Load()
        {
            try
            {
                Message = string.Empty;
                Assignments.Clear();
                SelectedAssignment = null;

                var assignments = _assignmentRepository.GetOverview();
                foreach (var assignment in assignments)
                {
                    Assignments.Add(assignment);
                }
            }
            catch (InvalidOperationException ex)
            {
                Message = $"Fejl ved indlæsning af opgaver: {ex.Message}";
            }
            catch (Exception ex)
            {
                Message = $"Uventet fejl ved indlæsning af opgaver: {ex.Message}";
            }
        }


        //-------------------------Metoder til visning af rapport-------------------------
        //Rapporten vises kun hvis der er valgt en opgave og en gyldig periode
        private bool CanShow()
        {
            return SelectedAssignment is not null
                && FromDate <= ToDate;
        }

        //Henter tidsregistreringer for den valgte opgave og perioden
        private void Show()
        {
            Message = string.Empty;
            if (SelectedAssignment is null)
            {
                Message = "Vælg en opgave";
                return;
            }

            if (FromDate is null || ToDate is null)
            {
                Message = "Vælg en periode";
                return;
            }

            if (FromDate > ToDate)
            {
                Message = "Startdato skal være før slutdato";
                return;
            }

            try
            {
                //Fjern tidligere indlæste tidsregistreringer
                ClearReport();

                //Henter rapportlinjer fra repository
                var lines = _timeReportRepository.GetReport(
                    SelectedAssignment.AssignmentId,
                    DateOnly.FromDateTime(FromDate.Value),
                    DateOnly.FromDateTime(ToDate.Value));

                //Tilføjer linjerne til samlingen, der vises i UI
                foreach (var line in lines)
                {
                    Lines.Add(line);
                }

                //Beregner de samlede timer for rapporten
                CalculateTotals();

                //Besked til brugergrænsefladen om status
                OnPropertyChanged(nameof(HasLines));
                SaveCommand.RaiseCanExecuteChanged();

                if (HasLines)
                {
                    Message = $"Timerapporten er indlæst";
                }

                else
                {
                    Message = $"Ingen tidsregistreringer for perioden";
                }
            }

            catch (InvalidOperationException ex)
            {
                Debug.WriteLine($"[LOG] {ex.Message}");
                Message = ex.Message;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[LOG] Uventet fejl ved hentning af timerapport: {ex.Message}");
                Message = "Timerapporten kunne ikke indlæses";
            }
        }


        //-------------------------Metoder til gemning af rapport-------------------------
        //Rapporten kan kun gemmes hvis der er indlæst tidsregistreringer
        private bool CanSave()
        {
            return SelectedAssignment is not null && HasLines;
        }

        //Gemmer rapporten som CSV
        private void Save()
        {
            if (SelectedAssignment is null)
            {
                Message = "Vælg en opgave";
                return;
            }

            try
            {
                Message = string.Empty;

                //Gemmer rapporten via CSV-writeren
                _csvWriter.Save(
                    Lines.ToList(),
                    SelectedAssignment.CustomerName,
                    SelectedAssignment.Title,
                    DateOnly.FromDateTime(FromDate!.Value),
                    DateOnly.FromDateTime(ToDate!.Value));
                Message = "Timerapporten er gemt som CSV";
            }

            catch (InvalidOperationException ex)
            {
                Debug.WriteLine($"[LOG] {ex.Message}");
                Message = ex.Message;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[LOG] Uventet fejl ved gemning af timerapport: {ex.Message}");
                Message = "Timerapporten kunne ikke gemmes";
            }
        }


        //-------------------------Hjælpemetoder-------------------------
        //Beregner antallet af konsulent- og transporttimer
        private void CalculateTotals()
        {
            ConsultingHours = Lines
                .Where(line => line.ServiceType == "Consulting")
                .Sum(line => line.DurationHours);

            TransportHours = Lines
                .Where(line => line.ServiceType == "Transport")
                .Sum(line => line.DurationHours);
        }

        //Fjerner tidligere indlæste rapportlinjer og nulstiller timer
        private void ClearReport()
        {
            Lines.Clear();
            ConsultingHours = 0;
            TransportHours = 0;

            OnPropertyChanged(nameof(HasLines));
            SaveCommand.RaiseCanExecuteChanged();
        }


        private void OnInputChanged()
        {
            Message = string.Empty;
            ClearReport();
            ShowCommand.RaiseCanExecuteChanged();
        }


    }
}