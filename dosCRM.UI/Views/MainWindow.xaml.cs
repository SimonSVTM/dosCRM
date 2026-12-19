using System;
using System.IO;
using System.Windows;
using dosCRM.Core.Interfaces;
using dosCRM.Core.Repositories;
using dosCRM.UI.ViewModels;

namespace dosCRM.UI.Views
{
    public partial class MainWindow : Window
    {
        private const string DefaultConnectionString =
            "Server=localhost;Database=DOSConsult;Trusted_Connection=True;TrustServerCertificate=True;";

        public MainWindow()
        {
            InitializeComponent();

            // Miljøvariablen DOSCRM_CONN kan pege på en anden server. Er den ikke sat
            // (fx når programmet startes uden for Visual Studio), bruges den lokale SQL Server.
            var connectionString = Environment.GetEnvironmentVariable("DOSCRM_CONN");
            if (string.IsNullOrWhiteSpace(connectionString))
                connectionString = DefaultConnectionString;

            ICustomerRepository customerRepository = new CustomerRepository(connectionString);
            IContactPersonRepository contactPersonRepository = new ContactPersonRepository(connectionString);
            IAssignmentRepository assignmentRepository = new AssignmentRepository(connectionString);
            IAssignmentNoteRepository noteRepository = new AssignmentNoteRepository(connectionString);
            ICalendarEventRepository calendarEventRepository = new CalendarEventRepository(connectionString);
            ITimeRegistrationRepository timeRegistrationRepository = new TimeRegistrationRepository(connectionString);
            IOverviewRepository overviewRepository = new OverviewRepository(connectionString);
            IInvoiceRepository invoiceRepository = new InvoiceRepository(connectionString);
            ITimeReportRepository timeReportRepository = new TimeReportRepository(connectionString);

            // Timerrapporter gemmes som CSV-filer i mappen Dokumenter\DOSConsult
            var reportFolder = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
                "DOSConsult");
            var timeReportCsvWriter = new TimeReportCsvWriter(reportFolder);

            DataContext = new MainViewModel(
                customerRepository,
                contactPersonRepository,
                assignmentRepository,
                noteRepository,
                calendarEventRepository,
                timeRegistrationRepository,
                overviewRepository,
                invoiceRepository,
                timeReportRepository,
                timeReportCsvWriter);
        }
    }
}