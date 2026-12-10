using System.Collections.Generic;
using dosCRM.Core.Models;

namespace dosCRM.Core.Interfaces
{
    public interface IAssignmentRepository
    {
        List<Assignment> GetByCustomer(int customerId);
        List<AssignmentOverview> GetOverview();
        void Add(Assignment assignment, Agreement agreement);

        void Delete(int assignmentId);

        // Retter aftalens slutdato og filsti (aftalen findes via AssignmentId)
        void UpdateAgreement(Agreement agreement);
    }
}