using BusinessLogicLayer.Interfaces;
using BusinessObjects.Models;
using PhanChiThongWPF.Infrastructure;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace PhanChiThongWPF.ViewModels
{
    public class BookingHistoryViewModel : BaseViewModel
    {
        private readonly IReportService _reportService;
        private readonly IBookingService _bookingService;

        private ObservableCollection<BookingReservation> _bookingHistory;
        private BookingReservation _selectedBooking;

        public ObservableCollection<BookingReservation> BookingHistory
        {
            get => _bookingHistory;
            set
            {
                _bookingHistory = value;
                OnPropertyChanged(nameof(BookingHistory));
            }
        }

        public BookingReservation SelectedBooking
        {
            get => _selectedBooking;
            set
            {
                _selectedBooking = value;
                OnPropertyChanged();
            }
        }

        public RelayCommand CancelBookingCommand { get; }

        public BookingHistoryViewModel()
        {
            _reportService = ServiceRegistry.ReportService;
            _bookingService = ServiceRegistry.BookingService;

            LoadBookingHistory();
        }

        public void LoadBookingHistory()
        {
            try
            {
                int customerId = UserSession.CurrentUser.CustomerId;

                if (customerId == 0)
                {
                    MessageBox.Show(
                        "Không tìm thấy thông tin khách hàng. Vui lòng đăng nhập lại.",
                        "Lỗi",
                        MessageBoxButton.OK,
                        MessageBoxImage.Warning);

                    BookingHistory = new ObservableCollection<BookingReservation>();
                    return;
                }

                var allBookings = _reportService.GetAllBookings();

                var history = allBookings
                    .Where(b => b.CustomerId == customerId)
                    .OrderByDescending(b => b.BookingDate)
                    .ToList();

                BookingHistory = new ObservableCollection<BookingReservation>(history);
            }
            catch (Exception)
            {
                BookingHistory = new ObservableCollection<BookingReservation>();
            }
        }

        
    }
}
