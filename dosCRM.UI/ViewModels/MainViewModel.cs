using System;
using dosCRM.Core.Interfaces;
using dosCRM.UI.Commands;

namespace dosCRM.UI.ViewModels
{
    public class MainViewModel : ViewModelBase
    {
        private readonly CreateCustomerViewModel _createCustomerViewModel;

        private object _currentView;
        public object CurrentView
        {
            get => _currentView;
            set => SetField(ref _currentView, value);
        }

        public string CurrentDateText { get; } = DateTime.Now.ToString("dddd 'den' d. MMMM yyyy");

        public RelayCommand CustomersViewCommand { get; }

        public MainViewModel(ICustomerRepository customerRepository)
        {
            _createCustomerViewModel = new CreateCustomerViewModel(customerRepository);

            CustomersViewCommand = new RelayCommand(() =>
            {
                _createCustomerViewModel.LoadCustomers();
                CurrentView = _createCustomerViewModel;
            });

            CurrentView = _createCustomerViewModel;
        }
    }
}