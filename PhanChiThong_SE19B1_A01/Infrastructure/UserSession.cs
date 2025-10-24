using BusinessObjects.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PhanChiThongWPF.Infrastructure
{
    public static class UserSession
    {
        public static Customer CurrentUser { get; private set; }

        public static void Login(Customer user)
        {
            CurrentUser = user;
        }

        public static void Logout()
        {
            CurrentUser = null;
        }
    }
}
