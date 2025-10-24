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
using PhanChiThongWPF.Views.Dialogs;


namespace PhanChiThongWPF.ViewModels
{
    public class RoomViewModel : BaseViewModel
    {
        private ObservableCollection<RoomInformation> _rooms;
        private RoomInformation _selectedRoom;
        private string _keyword;

        public ObservableCollection<RoomInformation> Rooms
        {
            get => _rooms;
            set { _rooms = value; OnPropertyChanged(); }
        }

        public RoomInformation SelectedRoom
        {
            get => _selectedRoom;
            set { _selectedRoom = value; OnPropertyChanged(); }
        }

        public string Keyword
        {
            get => _keyword;
            set { _keyword = value; OnPropertyChanged(); }
        }

        public ICommand SearchCommand { get; }
        public ICommand AddCommand { get; }
        public ICommand EditCommand { get; }
        public ICommand DeleteCommand { get; }

        public RoomViewModel()
        {
            // Đảm bảo ServiceRegistry đã được cấu hình
            if (ServiceRegistry.RoomService == null)
                ServiceRegistry.Configure();

            SearchCommand = new RelayCommand(_ => Search());
            AddCommand = new RelayCommand(_ => Add());
            EditCommand = new RelayCommand(_ => Edit(), _ => SelectedRoom != null);
            DeleteCommand = new RelayCommand(_ => Delete(), _ => SelectedRoom != null);

            LoadRooms();
        }

        private void LoadRooms()
        {
            try
            {
                var list = ServiceRegistry.RoomService.GetAll();
                Rooms = new ObservableCollection<RoomInformation>(list);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tải danh sách phòng: {ex.Message}",
                    "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
                Rooms = new ObservableCollection<RoomInformation>();
            }
        }

        private void Search()
        {
            try
            {
                var keyword = Keyword?.Trim() ?? "";
                var list = ServiceRegistry.RoomService.Search(keyword);
                Rooms = new ObservableCollection<RoomInformation>(list);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tìm kiếm: {ex.Message}",
                    "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Add()
        {
            try
            {
                var dlg = new RoomDialog();
                if (dlg.ShowDialog() == true)
                {
                    ServiceRegistry.RoomService.Add(dlg.Room);
                    MessageBox.Show("Thêm phòng thành công!",
                        "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);
                    LoadRooms();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Không thể thêm phòng: {ex.Message}",
                    "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Edit()
        {
            if (SelectedRoom == null) return;

            try
            {
                var dlg = new RoomDialog(SelectedRoom);
                if (dlg.ShowDialog() == true)
                {
                    ServiceRegistry.RoomService.Update(dlg.Room);
                    MessageBox.Show("Cập nhật phòng thành công!",
                        "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);
                    LoadRooms();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Không thể sửa phòng: {ex.Message}",
                    "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Delete()
        {
            if (SelectedRoom == null) return;

            try
            {
                if (MessageBox.Show("Bạn có chắc muốn xóa phòng này?",
                    "Xác nhận", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
                {
                    ServiceRegistry.RoomService.Delete(SelectedRoom.RoomId);
                    MessageBox.Show("Xóa phòng thành công!",
                        "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);
                    LoadRooms();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Không thể xóa phòng: {ex.Message}",
                    "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
