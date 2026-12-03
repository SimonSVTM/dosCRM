using System;
using System.Windows;
using dosCRM.Core.Interfaces;
using dosCRM.Core.Repositories;
using dosCRM.UI.ViewModels;

namespace dosCRM.UI.Views
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            var connectionString = Environment.GetEnvironmentVariable("DOSCRM_CONN")
                ?? throw new InvalidOperationException("Miljøvariablen DOSCRM_CONN er ikke sat.");

            ICustomerRepository customerRepository = new CustomerRepository(connectionString);
            IContactPersonRepository contactPersonRepository = new ContactPersonRepository(connectionString);
            IAssignmentRepository assignmentRepository = new AssignmentRepository(connectionString);
            IAssignmentNoteRepository noteRepository = new AssignmentNoteRepository(connectionString);

            DataContext = new MainViewModel(
                customerRepository,
                contactPersonRepository,
                assignmentRepository,
                noteRepository);
        }
    }
}