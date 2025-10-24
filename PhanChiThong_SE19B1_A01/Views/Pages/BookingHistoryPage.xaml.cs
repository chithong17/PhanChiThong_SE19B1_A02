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
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace PhanChiThongWPF.Views.Pages
{
    /// <summary>
    /// Interaction logic for BookingHistoryPage.xaml
    /// </summary>
    public partial class BookingHistoryPage : UserControl
    {
        private BookingHistoryViewModel _viewModel;
        public BookingHistoryPage()
        {
            InitializeComponent();
            _viewModel = new BookingHistoryViewModel();
            this.DataContext = _viewModel;
            this.Loaded += BookingHistoryPage_Loaded;
        }

        private void BookingHistoryPage_Loaded(object sender, RoutedEventArgs e)
        {
            _viewModel.LoadBookingHistory();
        }
    }
}
