using System.Collections.Generic;
using dosCRM.Core.Models;

namespace dosCRM.Core.Interfaces
{
    public interface IProjectRepository
    {
        List<Project> GetByCustomer(int customerId);
        void Add(Project project);
    }
}