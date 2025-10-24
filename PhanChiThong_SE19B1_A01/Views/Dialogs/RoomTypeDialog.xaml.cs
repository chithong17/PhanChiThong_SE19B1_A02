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
    /// Interaction logic for RoomTypeDialog.xaml
    /// </summary>
    public partial class RoomTypeDialog : Window
    {
        public RoomType RoomType { get; set; }

        public RoomTypeDialog()
        {
            InitializeComponent();
            RoomType = new RoomType();
            DataContext = RoomType;
        }

        public RoomTypeDialog(RoomType existing)
        {
            InitializeComponent();

            RoomType = new RoomType
            {
                RoomTypeId = existing.RoomTypeId,        
                RoomTypeName = existing.RoomTypeName,
                TypeDescription = existing.TypeDescription,
                TypeNote = existing.TypeNote              
            };

            DataContext = RoomType;
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(RoomType.RoomTypeName))
            {
                MessageBox.Show("Tên loại phòng không được để trống.",
                                "Lỗi", MessageBoxButton.OK, MessageBoxImage.Warning);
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
