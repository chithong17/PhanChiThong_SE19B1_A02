using BusinessLogicLayer.Interfaces;
using BusinessObjects.Models;
using PhanChiThongWPF.Infrastructure;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;

namespace PhanChiThongWPF.ViewModels
{
    public class ProfileViewModel : BaseViewModel
    {
        private readonly ICustomerService _customerService;
        private Customer _customer;

        public ICommand UpdateProfileCommand { get; }

        public Customer Customer
        {
            get => _customer;
            set
            {
                _customer = value;
                OnPropertyChanged(nameof(Customer));
                ((RelayCommand)UpdateProfileCommand).RaiseCanExecuteChanged();
            }
        }

        public ProfileViewModel()
        {

            _customerService = ServiceRegistry.CustomerService;

            UpdateProfileCommand = new RelayCommand(ExecuteUpdateProfile, CanExecuteUpdateProfile);

            LoadCustomerData();
        }

        private void LoadCustomerData()
        {
            try
            {
                int customerId = UserSession.CurrentUser.CustomerId;

                if (customerId == 0)
                {
                    MessageBox.Show("Không tìm thấy thông tin khách hàng. Vui lòng đăng nhập lại.", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Warning);
                    Customer = new Customer();
                    return;
                }

                Customer = _customerService.GetById(customerId);

                if (Customer == null)
                {
                    MessageBox.Show("Dữ liệu hồ sơ không tìm thấy.", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
                    Customer = new Customer();
                }
            }
            catch (Exception ex)
            {
                Customer = new Customer();
            }
        }

        private bool CanExecuteUpdateProfile(object parameter)
        {
            return Customer != null &&
                   !string.IsNullOrWhiteSpace(Customer.CustomerFullName) &&
                   !string.IsNullOrWhiteSpace(Customer.Telephone) &&
                   !string.IsNullOrWhiteSpace(Customer.EmailAddress);
        }

        private void ExecuteUpdateProfile(object parameter)
        {
            if (!CanExecuteUpdateProfile(null))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ Tên, Điện thoại và Email hợp lệ.", "Cảnh báo", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                _customerService.Update(Customer);
                MessageBox.Show("Hồ sơ cập nhật thành công!", "Thành công", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi cập nhật hồ sơ: {ex.Message}", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
