using System.Collections.Generic;
using dosCRM.Core.Models;

namespace dosCRM.Core.Interfaces
{
    public interface ITimeRegistrationRepository
    {
        // Registreringerne på en opgave, nyeste først
        List<TimeRegistration> GetByAssignment(int assignmentId);

        // Gemmer registreringen og sætter dens TimeRegistrationId
        void Add(TimeRegistration registration);

        // Retter dato, ydelsestype, varighed og beskrivelse. Opgave og begivenhed ændres ikke.
        void Update(TimeRegistration registration);

        void Delete(int timeRegistrationId);
    }
}