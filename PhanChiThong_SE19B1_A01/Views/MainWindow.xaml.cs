using BusinessObjects.Models;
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

namespace PhanChiThongWPF.Views
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private readonly Customer _currentUser;

        public MainWindow()
        {
            InitializeComponent();
            Application.Current.MainWindow = this;
        }

        public MainWindow(Customer user)
        {
            InitializeComponent();
            _currentUser = user;
            Title = $"FUMiniHotelSystem - Welcome {_currentUser.CustomerFullName}";

            this.DataContext = new MainViewModel();
            Application.Current.MainWindow = this;
        }
    }
}
