using System.Collections.Generic;
using dosCRM.Core.Models;

namespace dosCRM.Core.Interfaces
{
    public interface ICustomerRepository
    {
        void Add(Customer customer);
        void Update(Customer customer);
        List<Customer> GetAll();

        void Delete(int customerId);

        // Byen til et postnummer, eller null hvis postnummeret ikke findes
        string? GetCityByPostalCode(string postalCode);
    }
}