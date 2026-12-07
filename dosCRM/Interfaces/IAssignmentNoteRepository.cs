using System.Collections.Generic;
using dosCRM.Core.Models;

namespace dosCRM.Core.Interfaces
{
    public interface IAssignmentNoteRepository
    {
        List<AssignmentNote> GetByAssignment(int assignmentId);
        void Add(AssignmentNote note);
    }
}