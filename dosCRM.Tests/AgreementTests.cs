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

        // ---------------- Rediger aftale ----------------
        // Før startdatoen kan alt rettes. Fra startdatoen kan kun slutdato og filsti rettes.

        private static readonly DateOnly FoerStart = new(2025, 12, 1);
        private static readonly DateOnly EfterStart = new(2026, 3, 1);

        private static Agreement NyAftale() =>
            Agreement.CreateNew(Start, 800m, true, "Monthly",
                validTo: new DateOnly(2026, 6, 30),
                transportHourlyRate: 350m,
                agreementDocumentPath: @"C:\aftaler\gammel.pdf");

        // Retter kun slutdato og filsti og lader resten stå uændret
        private static void RetSlutOgSti(Agreement agreement, DateOnly today, DateOnly? validTo, string? path) =>
            agreement.Update(today, agreement.ValidFrom, validTo, agreement.HourlyRate,
                agreement.TransportBillable, agreement.TransportHourlyRate,
                agreement.ReportingFrequency, path);

        // ----- Før startdatoen -----
        [TestMethod]
        public void Update_FoerStart_AlleFelterKanRettes()
        {
            var agreement = NyAftale();

            agreement.Update(FoerStart, new DateOnly(2026, 2, 1), new DateOnly(2026, 12, 31),
                900m, false, null, "Weekly", @"C:\aftaler\ny.pdf");

            Assert.AreEqual(new DateOnly(2026, 2, 1), agreement.ValidFrom);
            Assert.AreEqual(new DateOnly(2026, 12, 31), agreement.ValidTo);
            Assert.AreEqual(900m, agreement.HourlyRate);
            Assert.IsFalse(agreement.TransportBillable);
            Assert.IsNull(agreement.TransportHourlyRate);
            Assert.AreEqual("Weekly", agreement.ReportingFrequency);
            Assert.AreEqual(@"C:\aftaler\ny.pdf", agreement.AgreementDocumentPath);
        }

        [TestMethod]
        public void Update_DagenFoerStartdato_PrisKanRettes()
        {
            var agreement = NyAftale();

            agreement.Update(Start.AddDays(-1), Start, agreement.ValidTo, 950m,
                agreement.TransportBillable, agreement.TransportHourlyRate,
                agreement.ReportingFrequency, agreement.AgreementDocumentPath);

            Assert.AreEqual(950m, agreement.HourlyRate);
        }

        [TestMethod]
        public void Update_FoerStart_SlutdatoFoerNyStartdato_AfvisesOgAendrerIngenting()
        {
            var agreement = NyAftale();

            Assert.ThrowsExactly<ArgumentException>(() =>
                agreement.Update(FoerStart, new DateOnly(2026, 7, 1), new DateOnly(2026, 6, 30),
                    900m, true, 350m, "Monthly", agreement.AgreementDocumentPath));

            Assert.AreEqual(Start, agreement.ValidFrom);
            Assert.AreEqual(800m, agreement.HourlyRate);
        }

        [TestMethod]
        public void Update_FoerStart_NegativTimepris_AfvisesOgAendrerIngenting()
        {
            var agreement = NyAftale();

            Assert.ThrowsExactly<ArgumentException>(() =>
                agreement.Update(FoerStart, Start, agreement.ValidTo, -1m, true, 350m, "Monthly", null));

            Assert.AreEqual(800m, agreement.HourlyRate);
            Assert.AreEqual(@"C:\aftaler\gammel.pdf", agreement.AgreementDocumentPath);
        }

        [TestMethod]
        public void Update_FoerStart_FakturerbarTransportUdenPris_Afvises()
        {
            var agreement = NyAftale();

            Assert.ThrowsExactly<ArgumentException>(() =>
                agreement.Update(FoerStart, Start, agreement.ValidTo, 800m, true, null, "Monthly", null));
        }

        [TestMethod]
        public void Update_FoerStart_UgyldigFrekvens_Afvises()
        {
            var agreement = NyAftale();

            Assert.ThrowsExactly<ArgumentException>(() =>
                agreement.Update(FoerStart, Start, agreement.ValidTo, 800m, true, 350m, "Daglig", null));

            Assert.AreEqual("Monthly", agreement.ReportingFrequency);
        }

        // ----- Fra startdatoen: kun slutdato og filsti -----
        [TestMethod]
        public void Update_Startet_NySlutdato_GemmerSlutdato()
        {
            var agreement = NyAftale();

            RetSlutOgSti(agreement, EfterStart, new DateOnly(2026, 12, 31), agreement.AgreementDocumentPath);

            Assert.AreEqual(new DateOnly(2026, 12, 31), agreement.ValidTo);
        }

        [TestMethod]
        public void Update_Startet_ForkortetSlutdato_GemmerSlutdato()
        {
            var agreement = NyAftale();

            RetSlutOgSti(agreement, EfterStart, new DateOnly(2026, 4, 30), agreement.AgreementDocumentPath);

            Assert.AreEqual(new DateOnly(2026, 4, 30), agreement.ValidTo);
        }

        [TestMethod]
        public void Update_Startet_FjernSlutdato_GoerAftalenAaben()
        {
            var agreement = NyAftale();

            RetSlutOgSti(agreement, EfterStart, null, agreement.AgreementDocumentPath);

            Assert.IsNull(agreement.ValidTo);
        }

        [TestMethod]
        public void Update_Startet_SlutdatoFoerStartdato_AfvisesOgAendrerIngenting()
        {
            var agreement = NyAftale();

            Assert.ThrowsExactly<ArgumentException>(() =>
                RetSlutOgSti(agreement, EfterStart, new DateOnly(2025, 12, 31), @"C:\aftaler\ny.pdf"));

            Assert.AreEqual(new DateOnly(2026, 6, 30), agreement.ValidTo);
            Assert.AreEqual(@"C:\aftaler\gammel.pdf", agreement.AgreementDocumentPath);
        }

        // Forlængelse efter udløb gør aftalen aktiv igen (status følger perioden)
        [TestMethod]
        public void Update_Startet_ForlaengelseEfterUdloeb_ErAktivIgen()
        {
            var agreement = NyAftale();
            var today = new DateOnly(2026, 9, 1);
            Assert.AreEqual(AgreementStatus.Expired, agreement.GetStatus(today));

            RetSlutOgSti(agreement, today, new DateOnly(2026, 12, 31), agreement.AgreementDocumentPath);

            Assert.AreEqual(AgreementStatus.Active, agreement.GetStatus(today));
        }

        [TestMethod]
        public void Update_Startet_FilstiMedMellemrum_Trimmes()
        {
            var agreement = NyAftale();

            RetSlutOgSti(agreement, EfterStart, agreement.ValidTo, @"  C:\aftaler\ny.pdf  ");

            Assert.AreEqual(@"C:\aftaler\ny.pdf", agreement.AgreementDocumentPath);
        }

        [TestMethod]
        public void Update_Startet_TomFilsti_BlivNull()
        {
            var agreement = NyAftale();

            RetSlutOgSti(agreement, EfterStart, agreement.ValidTo, "   ");

            Assert.IsNull(agreement.AgreementDocumentPath);
        }

        [TestMethod]
        public void Update_Startet_FilstiForLang_AfvisesOgAendrerIngenting()
        {
            var agreement = NyAftale();

            Assert.ThrowsExactly<ArgumentException>(() =>
                RetSlutOgSti(agreement, EfterStart, new DateOnly(2026, 12, 31),
                    new string('a', Agreement.MaxDocumentPathLength + 1)));

            Assert.AreEqual(new DateOnly(2026, 6, 30), agreement.ValidTo);
            Assert.AreEqual(@"C:\aftaler\gammel.pdf", agreement.AgreementDocumentPath);
        }

        // ----- Fra startdatoen: det låste afvises -----
        [TestMethod]
        public void Update_Startet_AendretPris_AfvisesOgAendrerIngenting()
        {
            var agreement = NyAftale();

            Assert.ThrowsExactly<ArgumentException>(() =>
                agreement.Update(EfterStart, Start, agreement.ValidTo, 900m, true, 350m, "Monthly", null));

            Assert.AreEqual(800m, agreement.HourlyRate);
            Assert.AreEqual(@"C:\aftaler\gammel.pdf", agreement.AgreementDocumentPath);
        }

        [TestMethod]
        public void Update_Startet_AendretStartdato_Afvises()
        {
            var agreement = NyAftale();

            Assert.ThrowsExactly<ArgumentException>(() =>
                agreement.Update(EfterStart, new DateOnly(2026, 2, 1), agreement.ValidTo,
                    800m, true, 350m, "Monthly", agreement.AgreementDocumentPath));

            Assert.AreEqual(Start, agreement.ValidFrom);
        }

        [TestMethod]
        public void Update_Startet_AendretTransport_Afvises()
        {
            var agreement = NyAftale();

            Assert.ThrowsExactly<ArgumentException>(() =>
                agreement.Update(EfterStart, Start, agreement.ValidTo,
                    800m, true, 400m, "Monthly", agreement.AgreementDocumentPath));

            Assert.AreEqual(350m, agreement.TransportHourlyRate);
        }

        [TestMethod]
        public void Update_Startet_AendretFrekvens_Afvises()
        {
            var agreement = NyAftale();

            Assert.ThrowsExactly<ArgumentException>(() =>
                agreement.Update(EfterStart, Start, agreement.ValidTo,
                    800m, true, 350m, "Weekly", agreement.AgreementDocumentPath));

            Assert.AreEqual("Monthly", agreement.ReportingFrequency);
        }

        // Grænsen: på selve startdatoen er aftalen startet og pris, m.m. er låst
        [TestMethod]
        public void Update_PaaStartdatoen_PrisErLaast()
        {
            var agreement = NyAftale();

            Assert.ThrowsExactly<ArgumentException>(() =>
                agreement.Update(Start, Start, agreement.ValidTo, 900m, true, 350m, "Monthly", null));

            Assert.AreEqual(800m, agreement.HourlyRate);
        }
    }
}