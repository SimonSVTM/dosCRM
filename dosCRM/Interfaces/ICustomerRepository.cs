using System.Collections.Generic;
using dosCRM.Core.Models;

namespace dosCRM.Core.Interfaces
{
    public interface ICustomerRepository
    {
        void Add(Customer customer);
        void Update(Customer customer);
        List<Customer> GetAll();
    }
}