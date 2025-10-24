using BusinessLogicLayer.Interfaces;
using BusinessObjects.Models;
using DataAccessLayer.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogicLayer.Implementations
{
    public class CustomerService : ICustomerService
    {
        private readonly ICustomerRepository _repo;

        public CustomerService(ICustomerRepository repo)
        {
            _repo = repo;
        }
        public List<Customer> GetAll() => _repo.GetAll();

        public Customer GetById(int id) => _repo.GetById(id);

        public void Add(Customer c)
        {
            if (string.IsNullOrWhiteSpace(c.CustomerFullName))
                throw new Exception("Customer name is required.");
            if (string.IsNullOrWhiteSpace(c.EmailAddress))
                throw new Exception("Email is required.");
            _repo.Add(c);
        }

        public void Update(Customer c)
        {
            if (c.CustomerId <= 0)
                throw new Exception("Invalid Customer ID.");
            _repo.Update(c);
        }

        public void Delete(int id)
        {
            if (id <= 0)
                throw new Exception("Invalid Customer ID.");
            _repo.Delete(id);
        }

        public List<Customer> Search(string keyword) => _repo.Search(keyword);
    }
}
