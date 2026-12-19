using dosCRM.Core.Models;

namespace dosCRM.Tests
{
    // Enhedstests af UninvoicedSummary (Epic C, UC-C2, F08).
    // Tester, at de ufakturerede registreringer tælles,
    // og at konsulenttid og transporttid lægges sammen hver for sig.
    [TestClass]
    public sealed class UninvoicedSummaryTests
    {
        // Konsulenttid og transporttid summeres hver for sig
        [TestMethod]
        public void From_BlandedeRegistreringer_SummererHverType()
        {
            // Arrange: to registreringer med konsulenttid og én med transporttid
            var registrations = new List<TimeRegistration>
            {
                new TimeRegistration { ServiceType = ServiceType.Consulting, DurationHours = 2.25m },
                new TimeRegistration { ServiceType = ServiceType.Consulting, DurationHours = 1.50m },
                new TimeRegistration { ServiceType = ServiceType.Transport, DurationHours = 0.75m }
            };

            // Act: lav opsummeringen
            var summary = UninvoicedSummary.From(registrations);

            // Assert: 3 registreringer, 3,75 konsulenttimer og 0,75 transporttimer
            Assert.AreEqual(3, summary.Count);
            Assert.AreEqual(3.75m, summary.ConsultingHours);
            Assert.AreEqual(0.75m, summary.TransportHours);
        }

        // Ingen ufakturerede registreringer giver nul overalt
        [TestMethod]
        public void From_TomListe_GiverNul()
        {
            // Arrange: en tom liste
            var registrations = new List<TimeRegistration>();

            // Act: lav opsummeringen
            var summary = UninvoicedSummary.From(registrations);

            // Assert: alt er nul
            Assert.AreEqual(0, summary.Count);
            Assert.AreEqual(0m, summary.ConsultingHours);
            Assert.AreEqual(0m, summary.TransportHours);
        }
    }
}