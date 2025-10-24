using PhanChiThongWPF.Infrastructure;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

using System.Windows.Input;

namespace PhanChiThongWPF.ViewModels
{
    public class MainViewModel : BaseViewModel
    {
        public ICommand LogoutCommand { get; }

        public MainViewModel()
        {
            LogoutCommand = new RelayCommand(_ => Logout());
        }

        private void Logout()
        {
            (Application.Current as App)?.PerformLogout();
        }
    }
}
