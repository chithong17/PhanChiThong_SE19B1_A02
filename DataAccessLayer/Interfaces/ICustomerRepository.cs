using BusinessObjects.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Interfaces
{
    public interface ICustomerRepository
    {
        List<Customer> GetAll();
        Customer GetById(int id);
        void Add(Customer c);
        void Update(Customer c);
        void Delete(int id);
        List<Customer> Search(string keyword);
        Customer Login(string email, string password);
    }
}
