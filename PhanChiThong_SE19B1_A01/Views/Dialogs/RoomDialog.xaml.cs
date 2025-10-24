using BusinessObjects.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace PhanChiThongWPF.Views.Dialogs
{
    /// <summary>
    /// Interaction logic for RoomDialog.xaml
    /// </summary>
    public partial class RoomDialog : Window
    {
        public RoomInformation Room { get; set; }

        public RoomDialog()
        {
            InitializeComponent();
            Room = new RoomInformation { RoomStatus = 1 };
            DataContext = Room;

            LoadRoomTypes();
        }

        public RoomDialog(RoomInformation existing)
        {
            InitializeComponent();

            Room = new RoomInformation
            {
                RoomId = existing.RoomId,
                RoomNumber = existing.RoomNumber,
                RoomDetailDescription = existing.RoomDetailDescription,
                RoomMaxCapacity = existing.RoomMaxCapacity,
                RoomStatus = existing.RoomStatus,
                RoomPricePerDay = existing.RoomPricePerDay,
                RoomTypeId = existing.RoomTypeId
            };
            DataContext = Room;

            LoadRoomTypes();
        }

        private void LoadRoomTypes()
        {
            try
            {
                using var context = new FuminiHotelManagementContext();
                cbType.ItemsSource = context.RoomTypes.ToList();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Không thể tải danh sách RoomType: {ex.Message}",
                    "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(Room.RoomNumber))
            {
                MessageBox.Show("Room number is required.");
                return;
            }

            DialogResult = true;
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
        }
    }
}
