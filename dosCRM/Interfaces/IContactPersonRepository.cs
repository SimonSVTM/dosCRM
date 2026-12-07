using System.Collections.Generic;
using dosCRM.Core.Models;

namespace dosCRM.Core.Interfaces
{
    public interface IContactPersonRepository
    {
        List<ContactPerson> GetByCustomer(int customerId);
        void Add(ContactPerson contactPerson);
        void Update(ContactPerson contactPerson);
        void Delete(int contactPersonId, int customerId);
    }
}