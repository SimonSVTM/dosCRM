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


            // Sæt miljøvariablen før kørsel, fx i PowerShell:
            //   $env:DOSCRM = "Server=localhost;Database=Webshop_Sikkerhed;User Id=login_doscrm_app;Password=<kode>;TrustServerCertificate=True;"
            var connectionString = Environment.GetEnvironmentVariable("DOSCRM_CONN")
            ?? throw new InvalidOperationException("Miljøvariablen DOSCRM_CONN er ikke sat.");

            ICustomerRepository customerRepository = new CustomerRepository(connectionString);
            DataContext = new MainViewModel(customerRepository);
        }
    }
}