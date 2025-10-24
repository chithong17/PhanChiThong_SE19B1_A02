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
    /// Interaction logic for BookingPage.xaml
    /// </summary>
    public partial class BookingPage : UserControl
    {
        private bool _isInitialized = false;

        public BookingPage()
        {
            InitializeComponent();

            // Chỉ gắn DataContext khi màn hình đã load xong
            this.Loaded += BookingPage_Loaded;
        }

        private void BookingPage_Loaded(object sender, RoutedEventArgs e)
        {
            if (!_isInitialized)
            {
                this.DataContext = new BookingViewModel();
                _isInitialized = true;
            }
        }
    }
}
