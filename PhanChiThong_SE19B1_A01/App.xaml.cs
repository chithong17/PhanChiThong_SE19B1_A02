using Microsoft.Extensions.Configuration;
using PhanChiThongWPF.Infrastructure;
using PhanChiThongWPF.Views;
using System.Configuration;
using System.Data;
using System.IO;
using System.Windows;

namespace PhanChiThongWPF
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        private IConfiguration _configuration;

        public App()
        {
            ServiceRegistry.Configure();

            _configuration = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .Build();
        }

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);
            ShowLoginAndStartApp();
        }

        private void ShowLoginAndStartApp()
        {
            UserSession.Logout();

            var loginWindow = new LoginWindow();
            var result = loginWindow.ShowDialog();

            if (result == true)
            {
                var currentUser = UserSession.CurrentUser;

                var adminEmail = _configuration["AdminAccount:Email"];
                var adminPassword = _configuration["AdminAccount:Password"];

                if (currentUser.EmailAddress == adminEmail && currentUser.Password == adminPassword)
                {
                    var adminWindow = new MainWindow(currentUser);
                    Application.Current.MainWindow = adminWindow;
                    adminWindow.Show();
                }
                else
                {
                    var customerWindow = new CustomerWindow();
                    Application.Current.MainWindow = customerWindow;
                    customerWindow.Show();
                }
            }
            else
            {
                this.Shutdown();
            }
        }

        public void PerformLogout()
        {
            Application.Current.MainWindow.Close();
            ShowLoginAndStartApp();
        }
    }

}
