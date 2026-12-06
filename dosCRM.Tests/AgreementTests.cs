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

        [TestMethod]
        public void CreateNew_FakturerbarTransportMedPris_GemmerTransportpris()
        {
            var agreement = Agreement.CreateNew(Start, 800m, true, "Monthly", transportHourlyRate: 350m);

            Assert.IsTrue(agreement.TransportBillable);
            Assert.AreEqual(350m, agreement.TransportHourlyRate);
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

        // Grænseværdier for timepris: 0 og maksimum er tilladt, maksimum + 1 afvises
        [TestMethod]
        public void CreateNew_TimeprisNul_Accepteres()
        {
            var agreement = Agreement.CreateNew(Start, 0m, false, "Weekly");

            Assert.AreEqual(0m, agreement.HourlyRate);
        }

        [TestMethod]
        public void CreateNew_TimeprisMaksimum_Accepteres()
        {
            var agreement = Agreement.CreateNew(Start, Agreement.MaxHourlyRate, false, "Weekly");

            Assert.AreEqual(Agreement.MaxHourlyRate, agreement.HourlyRate);
        }

        [TestMethod]
        public void CreateNew_TimeprisOverMaksimum_Afvises()
        {
            Assert.ThrowsExactly<ArgumentException>(() =>
                Agreement.CreateNew(Start, Agreement.MaxHourlyRate + 0.01m, false, "Weekly"));
        }

        [TestMethod]
        public void CreateNew_SlutdatoLigStartdato_Accepteres()
        {
            var agreement = Agreement.CreateNew(Start, 800m, false, "Weekly", validTo: Start);

            Assert.AreEqual(Start, agreement.ValidTo);
        }

        [TestMethod]
        public void CreateNew_FilstiForLang_Afvises()
        {
            Assert.ThrowsExactly<ArgumentException>(() =>
                Agreement.CreateNew(Start, 800m, false, "Weekly",
                    agreementDocumentPath: new string('a', Agreement.MaxDocumentPathLength + 1)));
        }

        // Status følger perioden
        [TestMethod]
        public void GetStatus_FoerStartdato_ErIkkeStartet()
        {
            var status = Agreement.GetStatus(Start, new DateOnly(2026, 12, 31), new DateOnly(2025, 12, 31));

            Assert.AreEqual(AgreementStatus.NotStarted, status);
        }

        [TestMethod]
        public void GetStatus_PaaStartdato_ErAktiv()
        {
            var status = Agreement.GetStatus(Start, new DateOnly(2026, 12, 31), Start);

            Assert.AreEqual(AgreementStatus.Active, status);
        }

        [TestMethod]
        public void GetStatus_PaaSlutdato_ErStadigAktiv()
        {
            var end = new DateOnly(2026, 12, 31);

            Assert.AreEqual(AgreementStatus.Active, Agreement.GetStatus(Start, end, end));
        }

        [TestMethod]
        public void GetStatus_DagenEfterSlutdato_ErUdloebet()
        {
            var end = new DateOnly(2026, 12, 31);

            Assert.AreEqual(AgreementStatus.Expired, Agreement.GetStatus(Start, end, end.AddDays(1)));
        }

        [TestMethod]
        public void GetStatus_UdenSlutdato_ErAktivResten()
        {
            var status = Agreement.GetStatus(Start, null, new DateOnly(2040, 1, 1));

            Assert.AreEqual(AgreementStatus.Active, status);
        }
    }
}