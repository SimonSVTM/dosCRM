using System.Windows;
using System.Windows.Controls;
using dosCRM.UI.ViewModels;

namespace dosCRM.UI.Views
{
    // Trykker man på Åbn på en linje, vælges det fakturagrundlag, linjen viser,
    // og ViewModelens OpenCommand åbner det. Der er ingen anden logik i denne fil.
    public partial class InvoiceListView : UserControl
    {
        public InvoiceListView()
        {
            InitializeComponent();
        }

        private void OpenInvoice_Click(object sender, RoutedEventArgs e)
        {
            if (DataContext is InvoiceListViewModel viewModel
                && sender is Button button
                && button.DataContext is InvoiceRowViewModel row)
            {
                viewModel.SelectedInvoice = row;
                viewModel.OpenCommand.Execute(null);
            }
        }
    }
}