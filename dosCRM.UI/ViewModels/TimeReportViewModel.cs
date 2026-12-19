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
    // Viser tidsregistreringer for en opgave. Bruges til at generere timerrapporter.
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

            ShowCommand = new RelayCommand(Show, CanShow);
            SaveCommand = new RelayCommand(Save, CanSave);

            //Kommandoerne skal findes, før perioden sættes, fordi en ændring af perioden opdaterer dem
            SetDefaultPeriod();

            Message = string.Empty;
        }


        //-------------------------Metoder til indlæsning af rapport-------------------------



        //Henter tidsregistreringer for den valgte opgave og perioden
        public void Load()
        {
            try
            {
                Assignments.Clear();
                SelectedAssignment = null;

                //Perioden nulstilles, hver gang siden åbnes
                SetDefaultPeriod();
                Message = string.Empty;

                var assignments = _assignmentRepository.GetOverview();
                foreach (var assignment in assignments)
                {
                    Assignments.Add(assignment);
                }
            }
            catch (InvalidOperationException ex)
            {
                Debug.WriteLine($"[LOG] {ex.Message}");
                Message = ex.Message;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[LOG] Fejl ved indlæsning af opgaver: {ex.Message}");
                Message = "Opgaverne kunne ikke indlæses";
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
                Message = "Fra-dato må ikke være efter til-dato";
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
                    Message = "Timerrapporten er indlæst";
                }

                else
                {
                    Message = "Ingen registreringer i perioden";
                }
            }

            catch (InvalidOperationException ex)
            {
                Debug.WriteLine($"[LOG] {ex.Message}");
                Message = ex.Message;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[LOG] Uventet fejl ved hentning af timerrapport: {ex.Message}");
                Message = "Timerrapporten kunne ikke indlæses";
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
            if (!HasLines)
            {
                Message = "Der er ingen linjer at gemme";
                return;
            }

            if (SelectedAssignment is null)
            {
                Message = "Vælg en opgave";
                return;
            }

            try
            {
                Message = string.Empty;

                //Gemmer rapporten via CSV-writeren
                var filePath = _csvWriter.Save(
                    Lines.ToList(),
                    SelectedAssignment.CustomerName,
                    SelectedAssignment.Title,
                    DateOnly.FromDateTime(FromDate!.Value),
                    DateOnly.FromDateTime(ToDate!.Value));
                Message = $"Rapporten er gemt: {filePath}";
            }

            catch (InvalidOperationException ex)
            {
                Debug.WriteLine($"[LOG] {ex.Message}");
                Message = ex.Message;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[LOG] Uventet fejl ved gemning af timerrapport: {ex.Message}");
                Message = "Rapporten kunne ikke gemmes";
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
            Message = FromDate > ToDate
                ? "Fra-datoen må ikke ligge efter til-datoen."
                : string.Empty;

            ClearReport();
            ShowCommand.RaiseCanExecuteChanged();
        }

        //Perioden sættes til den aktuelle måned som standard
        private void SetDefaultPeriod()
        {
            var today = DateTime.Today;
            FromDate = new DateTime(today.Year, today.Month, 1);
            ToDate = today;
        }


    }
}