using System.Collections.Generic;
using dosCRM.Core.Models;

namespace dosCRM.Core.Interfaces
{
    public interface IAssignmentRepository
    {
        List<Assignment> GetByCustomer(int customerId);
        List<AssignmentOverview> GetOverview();
        void Add(Assignment assignment, Agreement agreement);
    }
}