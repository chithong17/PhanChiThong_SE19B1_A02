using BusinessLogicLayer.Interfaces;
using BusinessObjects.Models;
using DataAccessLayer.Interfaces;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogicLayer.Implementations
{
    public class AuthService : IAuthService
    {
        private readonly ICustomerRepository _repo;
        private readonly IConfiguration _config;

        public AuthService(ICustomerRepository repo)
        {
            _repo = repo;

            // đọc file appsettings.json để lấy thông tin admin
            _config = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .Build();
        }

        public Customer Login(string email, string password)
        {
            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
                return null;

            // 1️⃣ Kiểm tra admin từ appsettings.json
            var adminEmail = _config["AdminAccount:Email"];
            var adminPassword = _config["AdminAccount:Password"];

            if (email.Equals(adminEmail, StringComparison.OrdinalIgnoreCase) &&
                password == adminPassword)
            {
                // Tạo user admin ảo để gắn role
                return new Customer
                {
                    CustomerId = 0,
                    CustomerFullName = "Administrator",
                    EmailAddress = adminEmail,
                    Password = adminPassword,
                    // role logic
                    Telephone = "0000000000"
                };
            }

            // 2️⃣ Nếu không phải admin → kiểm tra trong database
            var customer = _repo.Login(email, password);
            return customer;
        }
    }
}
