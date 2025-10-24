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
using System.Windows.Input;

namespace PhanChiThongWPF.ViewModels
{
    public class BookingViewModel : BaseViewModel
    {
        private readonly IRoomService _roomService;
        private readonly IBookingService _bookingService;

        private ObservableCollection<RoomInformation> _availableRooms;
        private ObservableCollection<BookingDetailViewModel> _cartItems = new();

        private DateTime _startDate = DateTime.Now.Date;
        private DateTime _endDate = DateTime.Now.Date.AddDays(1);
        private decimal _totalPrice;

        public ICommand SearchRoomsCommand { get; }
        public ICommand AddToCartCommand { get; }
        public ICommand RemoveFromCartCommand { get; }
        public ICommand PlaceReservationCommand { get; }

        public ObservableCollection<RoomInformation> AvailableRooms
        {
            get => _availableRooms;
            set
            {
                _availableRooms = value;
                OnPropertyChanged(nameof(AvailableRooms));
            }
        }

        public ObservableCollection<BookingDetailViewModel> CartItems
        {
            get => _cartItems;
            set
            {
                _cartItems = value;
                OnPropertyChanged(nameof(CartItems));
                CalculateTotal();
            }
        }

        public decimal TotalPrice
        {
            get => _totalPrice;
            set
            {
                _totalPrice = value;
                OnPropertyChanged(nameof(TotalPrice));
            }
        }

        public DateTime StartDate
        {
            get => _startDate;
            set
            {
                _startDate = value;
                OnPropertyChanged(nameof(StartDate));

                if (_endDate <= _startDate)
                    EndDate = _startDate.AddDays(1);
            }
        }

        public DateTime EndDate
        {
            get => _endDate;
            set
            {
                _endDate = value;

                if (_endDate <= _startDate)
                    _endDate = _startDate.AddDays(1);

                OnPropertyChanged(nameof(EndDate));
                ExecuteSearchRooms(null);
            }
        }

        public BookingViewModel()
        {
            _roomService = ServiceRegistry.RoomService;
            _bookingService = ServiceRegistry.BookingService;

            SearchRoomsCommand = new RelayCommand(ExecuteSearchRooms);
            AddToCartCommand = new RelayCommand(ExecuteAddToCart);
            RemoveFromCartCommand = new RelayCommand(ExecuteRemoveFromCart);
            PlaceReservationCommand = new RelayCommand(ExecutePlaceReservation, CanExecutePlaceReservation);

            ExecuteSearchRooms(null);

            CartItems.CollectionChanged += (s, e) =>
            {
                CalculateTotal();
                (PlaceReservationCommand as RelayCommand)?.RaiseCanExecuteChanged();
            };
        }

        private void CalculateTotal()
        {
            if (CartItems == null || !CartItems.Any())
            {
                TotalPrice = 0m;
                return;
            }

            TotalPrice = CartItems.Sum(item => item.TotalAmount);
        }

        private void ExecuteSearchRooms(object parameter)
        {
            try
            {
                var allRooms = _roomService.GetAll();
                var allBookings = _bookingService.GetAll();

                // 🔍 Danh sách phòng đã bị đặt trong khoảng thời gian chọn
                var bookedRoomIds = allBookings
                    .Where(b => b.BookingDetails != null)
                    .SelectMany(b => b.BookingDetails)
                    .Where(d =>
                        StartDate < d.EndDate.ToDateTime(TimeOnly.MinValue) &&
                        EndDate > d.StartDate.ToDateTime(TimeOnly.MinValue))
                    .Select(d => d.RoomId)
                    .Distinct()
                    .ToList();

                var availableRooms = allRooms
                    .Where(r => !bookedRoomIds.Contains(r.RoomId))
                    .Where(r => !CartItems.Any(c => c.Room.RoomId == r.RoomId))
                    .ToList();

                AvailableRooms = new ObservableCollection<RoomInformation>(availableRooms);
            }
            catch
            {
                AvailableRooms = new ObservableCollection<RoomInformation>();
            }
        }

        private void ExecuteAddToCart(object parameter)
        {
            if (parameter is not RoomInformation roomToAdd)
                return;

            try
            {
                var existingItem = CartItems.FirstOrDefault(i =>
                    i.Room.RoomId == roomToAdd.RoomId &&
                    i.StartDate == StartDate &&
                    i.EndDate == EndDate);

                if (existingItem != null)
                {
                    MessageBox.Show("Phòng này đã có trong giỏ với cùng ngày bạn chọn.",
                        "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }

                var days = (decimal)(EndDate - StartDate).TotalDays;
                if (days <= 0) days = 1;

                var total = (roomToAdd.RoomPricePerDay ?? 0m) * days;

                var detailVM = new BookingDetailViewModel
                {
                    Room = roomToAdd,
                    StartDate = StartDate,
                    EndDate = EndDate,
                    TotalAmount = total
                };

                var dialog = new Views.Dialogs.BookingDetailDialog(detailVM)
                {
                    Owner = Application.Current.MainWindow
                };

                if (dialog.ShowDialog() == true)
                {
                    CartItems.Add(detailVM);
                    var target = AvailableRooms.FirstOrDefault(r => r.RoomId == roomToAdd.RoomId);
                    if (target != null)
                        AvailableRooms.Remove(target);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi thêm phòng: {ex.Message}",
                    "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ExecuteRemoveFromCart(object parameter)
        {
            if (parameter is BookingDetailViewModel itemToRemove)
            {
                CartItems.Remove(itemToRemove);
                ExecuteSearchRooms(null);
            }
        }

        private bool CanExecutePlaceReservation(object parameter) =>
            CartItems.Any() &&
            UserSession.CurrentUser != null &&
            UserSession.CurrentUser.CustomerId != 0;

        private void ExecutePlaceReservation(object parameter)
        {
            if (!CanExecutePlaceReservation(null))
            {
                MessageBox.Show("Vui lòng thêm ít nhất một phòng vào giỏ.",
                    "Lỗi", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                // 🔹 Chuyển giỏ hàng thành danh sách BookingDetail
                var bookingDetails = CartItems.Select(item => new BookingDetail
                {
                    RoomId = item.Room.RoomId,
                    StartDate = DateOnly.FromDateTime(item.StartDate),
                    EndDate = DateOnly.FromDateTime(item.EndDate),
                    ActualPrice = item.TotalAmount
                }).ToList();

                // 🔹 Tự tạo ID mới (vì DB không tự tăng)
                int newId;
                using (var context = new FuminiHotelManagementContext())
                {
                    newId = context.BookingReservations.Any()
                        ? context.BookingReservations.Max(b => b.BookingReservationId) + 1
                        : 1;
                }

                var newBooking = new BookingReservation
                {
                    BookingReservationId = newId,
                    CustomerId = UserSession.CurrentUser.CustomerId,
                    BookingDate = DateOnly.FromDateTime(DateTime.Now),
                    TotalPrice = TotalPrice,
                    BookingStatus = 1,
                    BookingDetails = bookingDetails
                };

                _bookingService.CreateBooking(newBooking);

                MessageBox.Show($"Đặt thành công {CartItems.Count} phòng!",
                    "Thành công", MessageBoxButton.OK, MessageBoxImage.Information);

                CartItems.Clear();
                ExecuteSearchRooms(null);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi đặt phòng: {ex.Message}",
                    "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
