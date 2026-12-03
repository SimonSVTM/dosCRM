using dosCRM.Core.Models;

namespace dosCRM.Tests
{
    [TestClass]
    public sealed class AgreementTests
    {
        private static readonly DateOnly Start = new(2026, 1, 1);

        [TestMethod]
        public void CreateNew_GyldigAftale_OpretterAftale()
        {
            var agreement = Agreement.CreateNew(Start, 800m, false, "Weekly");

            Assert.AreEqual(800m, agreement.HourlyRate);
            Assert.AreEqual("Weekly", agreement.ReportingFrequency);
            Assert.IsNull(agreement.TransportHourlyRate);
        }

        // T09: negativ timepris afvises
        [TestMethod]
        public void CreateNew_NegativTimepris_Afvises()
        {
            Assert.ThrowsExactly<ArgumentException>(() =>
                Agreement.CreateNew(Start, -1m, false, "Weekly"));
        }

        // T10: transport fakturerbar, men pris mangler
        [TestMethod]
        public void CreateNew_FakturerbarTransportUdenPris_Afvises()
        {
            Assert.ThrowsExactly<ArgumentException>(() =>
                Agreement.CreateNew(Start, 800m, true, "Weekly", transportHourlyRate: null));
        }

        // T11: transportpris angivet, men transport er ikke fakturerbar
        [TestMethod]
        public void CreateNew_TransportprisUdenFakturerbarTransport_Afvises()
        {
            Assert.ThrowsExactly<ArgumentException>(() =>
                Agreement.CreateNew(Start, 800m, false, "Weekly", transportHourlyRate: 350m));
        }

        // T12: slutdato foer startdato
        [TestMethod]
        public void CreateNew_SlutdatoFoerStartdato_Afvises()
        {
            Assert.ThrowsExactly<ArgumentException>(() =>
                Agreement.CreateNew(Start, 800m, false, "Weekly", validTo: new DateOnly(2025, 12, 31)));
        }

        // T13: rapporteringsfrekvens skal vaere en af tre
        [TestMethod]
        public void CreateNew_UgyldigRapporteringsfrekvens_Afvises()
        {
            Assert.ThrowsExactly<ArgumentException>(() =>
                Agreement.CreateNew(Start, 800m, false, "Daglig"));
        }
    }
}