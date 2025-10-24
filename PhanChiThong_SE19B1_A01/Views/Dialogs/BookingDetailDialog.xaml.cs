using PhanChiThongWPF.ViewModels;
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
    /// Interaction logic for BookingDetailDialog.xaml
    /// </summary>
    public partial class BookingDetailDialog : Window
    {
        public BookingDetailViewModel BookingData { get; private set; }

        public BookingDetailDialog(BookingDetailViewModel data)
        {
            InitializeComponent();
            BookingData = data;
            this.DataContext = BookingData;
        }

        private void Confirm_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = true;
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = false;
        }
    }
}
