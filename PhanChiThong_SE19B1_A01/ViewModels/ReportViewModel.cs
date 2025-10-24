using BusinessObjects.Models;
using PhanChiThongWPF.Infrastructure;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;

namespace PhanChiThongWPF.ViewModels
{
    public class ReportViewModel : BaseViewModel
    {
        // Thuộc tính để lưu ngày bắt đầu, mặc định là 1 tháng trước
        private DateTime _startDate = DateTime.Now.AddMonths(-1);
        // Thuộc tính để lưu ngày kết thúc, mặc định là hôm nay
        private DateTime _endDate = DateTime.Now;
        // Danh sách để chứa kết quả báo cáo
        private ObservableCollection<BookingReservation> _bookings;

        public DateTime StartDate
        {
            get => _startDate;
            set { _startDate = value; OnPropertyChanged(); }
        }

        public DateTime EndDate
        {
            get => _endDate;
            set { _endDate = value; OnPropertyChanged(); }
        }

        public ObservableCollection<BookingReservation> Bookings
        {
            get => _bookings;
            set { _bookings = value; OnPropertyChanged(); }
        }

        // Command để gắn vào nút "View Report"
        public ICommand ViewReportCommand { get; }

        public ReportViewModel()
        {
            if (DesignerProperties.GetIsInDesignMode(new DependencyObject()))
                return;

            if (ServiceRegistry.ReportService == null)
                ServiceRegistry.Configure();

            // Khởi tạo Command, khi được gọi sẽ chạy hàm LoadReport
            ViewReportCommand = new RelayCommand(_ => LoadReport());
            // Tải báo cáo lần đầu khi trang được mở
            LoadReport();
        }

        private void LoadReport()
        {
            // Kiểm tra logic ngày tháng
            if (StartDate > EndDate)
            {
                MessageBox.Show("Start Date cannot be after End Date.", "Invalid Date Range", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            // Gọi service để lấy dữ liệu booking theo khoảng thời gian
            var reportData = ServiceRegistry.ReportService.GetBookingsByDate(StartDate, EndDate);
            // Cập nhật danh sách Bookings để hiển thị ra DataGrid
            Bookings = new ObservableCollection<BookingReservation>(reportData);
        }
    }
}
