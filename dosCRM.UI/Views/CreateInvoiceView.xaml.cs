using System.Windows;
using System.Windows.Controls;
using dosCRM.UI.ViewModels;

namespace dosCRM.UI.Views
{
    // Datovælgeren i WPF bruger DateTime, men fakturaperioden i ViewModel er DateOnly.
    // Derfor oversætter denne fil mellem de to. Der er ingen anden logik her.
    public partial class CreateInvoiceView : UserControl
    {
        public CreateInvoiceView()
        {
            InitializeComponent();
            DataContextChanged += OnDataContextChanged;
        }

        private CreateInvoiceViewModel? ViewModel => DataContext as CreateInvoiceViewModel;

        // Viser den foreslåede periode (sidste måned), når ViewModel er sat
        private void OnDataContextChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
            if (ViewModel is null)
                return;

            FromPicker.SelectedDate = ViewModel.PeriodFrom.ToDateTime(TimeOnly.MinValue);
            ToPicker.SelectedDate = ViewModel.PeriodTo.ToDateTime(TimeOnly.MinValue);
        }

        private void FromPicker_SelectedDateChanged(object? sender, SelectionChangedEventArgs e)
        {
            if (ViewModel is null || FromPicker.SelectedDate is null)
                return;

            ViewModel.PeriodFrom = DateOnly.FromDateTime(FromPicker.SelectedDate.Value);
        }

        private void ToPicker_SelectedDateChanged(object? sender, SelectionChangedEventArgs e)
        {
            if (ViewModel is null || ToPicker.SelectedDate is null)
                return;

            ViewModel.PeriodTo = DateOnly.FromDateTime(ToPicker.SelectedDate.Value);
        }
    }
}