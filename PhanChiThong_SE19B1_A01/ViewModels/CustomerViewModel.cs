using BusinessObjects.Models;
using PhanChiThongWPF.Infrastructure;
using PhanChiThongWPF.Views.Dialogs;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;

namespace PhanChiThongWPF.ViewModels
{
    public class CustomerViewModel : BaseViewModel
    {
        private ObservableCollection<Customer> _customers;
        private Customer _selectedCustomer;
        private string _searchText; // <-- ĐỔI TÊN TỪ _keyword

        public ObservableCollection<Customer> Customers { get => _customers; set { _customers = value; OnPropertyChanged(); } }
        public Customer SelectedCustomer { get => _selectedCustomer; set { _selectedCustomer = value; OnPropertyChanged(); } }

        // ĐỔI TÊN Keyword thành SearchText để khớp với View
        public string SearchText
        {
            get => _searchText;
            set { _searchText = value; OnPropertyChanged(); }
        }

        public ICommand SearchCommand { get; }
        public ICommand AddCommand { get; }
        public ICommand UpdateCommand { get; }
        public ICommand DeleteCommand { get; }

        public CustomerViewModel()
        {
            LoadCustomers();
            SearchCommand = new RelayCommand(_ => Search());
            AddCommand = new RelayCommand(_ => Add());
            UpdateCommand = new RelayCommand(_ => Update(), _ => SelectedCustomer != null);
            DeleteCommand = new RelayCommand(_ => Delete(), _ => SelectedCustomer != null);
        }

        private void LoadCustomers()
        {
            if (PhanChiThongWPF.Infrastructure.ServiceRegistry.CustomerService != null)
            {
                var list = PhanChiThongWPF.Infrastructure.ServiceRegistry.CustomerService.GetAll();
                Customers = new ObservableCollection<Customer>(list);
            }
        }

        private void Search()
        {
            var list = ServiceRegistry.CustomerService.Search(SearchText ?? "");
            Customers = new ObservableCollection<Customer>(list);
        }

        private void Add()
        {
            var newCustomer = new Customer();
            var dialog = new CustomerDialog(newCustomer);
            dialog.Owner = Application.Current.MainWindow;
            if (dialog.ShowDialog() == true)
            {
                ServiceRegistry.CustomerService.Add(dialog.Customer);
                LoadCustomers();
            }
        }

        private void Update()
        {
            if (SelectedCustomer == null) return;
            var dialog = new CustomerDialog(SelectedCustomer);
            dialog.Owner = Application.Current.MainWindow;
            if (dialog.ShowDialog() == true)
            {
                ServiceRegistry.CustomerService.Update(SelectedCustomer);
                LoadCustomers();
            }
        }

        private void Delete()
        {
            if (SelectedCustomer == null) return;
            if (MessageBox.Show("Delete this customer?", "Confirm",
                MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                ServiceRegistry.CustomerService.Delete(SelectedCustomer.CustomerId);
                LoadCustomers();
            }
        }
    }
}
