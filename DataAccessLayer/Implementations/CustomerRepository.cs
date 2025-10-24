using BusinessObjects.Models;
using DataAccessLayer.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Implementations
{
    public class CustomerRepository : ICustomerRepository
    {
        public List<Customer> GetAll()
        {
            using var context = new FuminiHotelManagementContext();
            return context.Customers.ToList();
        }

        public Customer GetById(int id)
        {
            using var context = new FuminiHotelManagementContext();
            return context.Customers.FirstOrDefault(c => c.CustomerId == id);
        }

        public Customer? Login(string email, string password)
        {
            using var context = new FuminiHotelManagementContext();
            return context.Customers
                          .FirstOrDefault(c => c.EmailAddress == email && c.Password == password);
        }

        public void Add(Customer customer)
        {
            using var context = new FuminiHotelManagementContext();
            context.Customers.Add(customer);
            context.SaveChanges();
        }

        public void Update(Customer customer)
        {
            using var context = new FuminiHotelManagementContext();
            context.Customers.Update(customer);
            context.SaveChanges();
        }

        public void Delete(int id)
        {
            using var context = new FuminiHotelManagementContext();
            var entity = context.Customers.Find(id);
            if (entity != null)
            {
                context.Customers.Remove(entity);
                context.SaveChanges();
            }
        }

        public List<Customer> Search(string keyword)
        {
            using var context = new FuminiHotelManagementContext();
            keyword = keyword?.Trim() ?? string.Empty;

            return context.Customers
                          .Where(c =>
                              c.CustomerFullName.Contains(keyword) ||
                              c.EmailAddress.Contains(keyword) ||
                              c.Telephone.Contains(keyword))
                          .ToList();
        }
    }
}
