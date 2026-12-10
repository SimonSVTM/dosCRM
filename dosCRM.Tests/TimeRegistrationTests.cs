using dosCRM.Core.Models;

namespace dosCRM.Tests
{
    [TestClass]
    public sealed class TimeRegistrationTests
    {
        private static readonly DateOnly ValidFrom = new(2026, 1, 1);
        private static readonly DateOnly ValidTo = new(2026, 12, 31);
        private static readonly DateOnly Today = new(2026, 11, 17);
        private static readonly DateOnly WorkDay = new(2026, 11, 16);

        private static TimeRegistration MakeRegistration() =>
            TimeRegistration.CreateNew(5, WorkDay, ServiceType.Consulting, 1, 10, Today, ValidFrom, ValidTo, "Forberedelse");

        // ToQuarterHours: rundes op til nærmeste kvarter
        [TestMethod]
        public void ToQuarterHours_EnTimeOgTiMinutter_Giver1Komma25()
        {
            Assert.AreEqual(1.25m, TimeRegistration.ToQuarterHours(1, 10));
        }

        [TestMethod]
        public void ToQuarterHours_SyvogtredivesMinutter_Giver0Komma75()
        {
            Assert.AreEqual(0.75m, TimeRegistration.ToQuarterHours(0, 37));
        }

        [TestMethod]
        public void ToQuarterHours_ToTimerOgSyvMinutter_Giver2Komma25()
        {
            Assert.AreEqual(2.25m, TimeRegistration.ToQuarterHours(2, 7));
        }

        [TestMethod]
        public void ToQuarterHours_PraecisKvarter_RundesIkkeOp()
        {
            Assert.AreEqual(1.25m, TimeRegistration.ToQuarterHours(1, 15));
        }

        [TestMethod]
        public void ToQuarterHours_EtMinut_Giver0Komma25()
        {
            Assert.AreEqual(0.25m, TimeRegistration.ToQuarterHours(0, 1));
        }

        [TestMethod]
        public void ToQuarterHours_NulTid_GiverNul()
        {
            Assert.AreEqual(0m, TimeRegistration.ToQuarterHours(0, 0));
        }

        [TestMethod]
        public void ToQuarterHours_MinutterOver59_Afvises()
        {
            Assert.ThrowsExactly<ArgumentException>(() => TimeRegistration.ToQuarterHours(1, 60));
        }

        [TestMethod]
        public void ToQuarterHours_NegativeMinutter_Afvises()
        {
            Assert.ThrowsExactly<ArgumentException>(() => TimeRegistration.ToQuarterHours(1, -1));
        }

        [TestMethod]
        public void ToQuarterHours_NegativeTimer_Afvises()
        {
            Assert.ThrowsExactly<ArgumentException>(() => TimeRegistration.ToQuarterHours(-1, 0));
        }

        [TestMethod]
        public void ToQuarterHours_MereEnd24Timer_Afvises()
        {
            Assert.ThrowsExactly<ArgumentException>(() => TimeRegistration.ToQuarterHours(25, 0));
        }

        // CreateNew
        [TestMethod]
        public void CreateNew_GyldigRegistrering_OpretterRegistreringUdenBegivenhed()
        {
            var registration = MakeRegistration();

            Assert.AreEqual(5, registration.AssignmentId);
            Assert.IsNull(registration.CalendarEventId);
            Assert.AreEqual(WorkDay, registration.WorkDate);
            Assert.AreEqual(ServiceType.Consulting, registration.ServiceType);
            Assert.AreEqual(1.25m, registration.DurationHours);
            Assert.AreEqual("Forberedelse", registration.Description);
        }

        [TestMethod]
        public void CreateNew_MedBegivenhed_GemmerKoblingen()
        {
            var registration = TimeRegistration.CreateNew(
                5, WorkDay, ServiceType.Transport, 0, 37, Today, ValidFrom, ValidTo, null, calendarEventId: 12);

            Assert.AreEqual(12, registration.CalendarEventId);
            Assert.AreEqual(ServiceType.Transport, registration.ServiceType);
            Assert.AreEqual(0.75m, registration.DurationHours);
        }

        [TestMethod]
        public void CreateNew_BeskrivelseMedMellemrumRundtOm_BliverTrimmet()
        {
            var registration = TimeRegistration.CreateNew(
                5, WorkDay, ServiceType.Consulting, 1, 0, Today, ValidFrom, ValidTo, "  Møde  ");

            Assert.AreEqual("Møde", registration.Description);
        }

        [TestMethod]
        public void CreateNew_TomBeskrivelse_BliverNull()
        {
            var registration = TimeRegistration.CreateNew(
                5, WorkDay, ServiceType.Consulting, 1, 0, Today, ValidFrom, ValidTo, "   ");

            Assert.IsNull(registration.Description);
        }

        [TestMethod]
        public void CreateNew_IngenOpgaveValgt_Afvises()
        {
            Assert.ThrowsExactly<ArgumentException>(() =>
                TimeRegistration.CreateNew(0, WorkDay, ServiceType.Consulting, 1, 0, Today, ValidFrom, ValidTo, null));
        }

        [TestMethod]
        public void CreateNew_NulVarighed_Afvises()
        {
            Assert.ThrowsExactly<ArgumentException>(() =>
                TimeRegistration.CreateNew(5, WorkDay, ServiceType.Consulting, 0, 0, Today, ValidFrom, ValidTo, null));
        }

        // Grænseværdier for varigheden: 24 timer er tilladt, 24 timer og 1 minut afvises
        [TestMethod]
        public void CreateNew_PrecisMaksimumVarighed_Godkendes()
        {
            var registration = TimeRegistration.CreateNew(
                5, WorkDay, ServiceType.Consulting, 24, 0, Today, ValidFrom, ValidTo, null);

            Assert.AreEqual(24m, registration.DurationHours);
        }

        [TestMethod]
        public void CreateNew_OverMaksimumVarighed_Afvises()
        {
            Assert.ThrowsExactly<ArgumentException>(() =>
                TimeRegistration.CreateNew(5, WorkDay, ServiceType.Consulting, 24, 1, Today, ValidFrom, ValidTo, null));
        }

        // Datoen må ikke ligge i fremtiden, men dagen i dag er tilladt
        [TestMethod]
        public void CreateNew_DatoIDag_Godkendes()
        {
            var registration = TimeRegistration.CreateNew(
                5, Today, ServiceType.Consulting, 1, 0, Today, ValidFrom, ValidTo, null);

            Assert.AreEqual(Today, registration.WorkDate);
        }

        [TestMethod]
        public void CreateNew_DatoIFremtiden_Afvises()
        {
            Assert.ThrowsExactly<ArgumentException>(() =>
                TimeRegistration.CreateNew(5, Today.AddDays(1), ServiceType.Consulting, 1, 0, Today, ValidFrom, ValidTo, null));
        }

        [TestMethod]
        public void CreateNew_DatoFoerAftalensStart_Afvises()
        {
            Assert.ThrowsExactly<ArgumentException>(() =>
                TimeRegistration.CreateNew(5, new DateOnly(2025, 12, 31), ServiceType.Consulting, 1, 0, Today, ValidFrom, ValidTo, null));
        }

        [TestMethod]
        public void CreateNew_DatoEfterAftalensSlut_Afvises()
        {
            var expired = new DateOnly(2026, 6, 30);

            Assert.ThrowsExactly<ArgumentException>(() =>
                TimeRegistration.CreateNew(5, new DateOnly(2026, 7, 1), ServiceType.Consulting, 1, 0, Today, ValidFrom, expired, null));
        }

        [TestMethod]
        public void CreateNew_BeskrivelseForLang_Afvises()
        {
            Assert.ThrowsExactly<ArgumentException>(() =>
                TimeRegistration.CreateNew(
                    5, WorkDay, ServiceType.Consulting, 1, 0, Today, ValidFrom, ValidTo,
                    new string('a', TimeRegistration.MaxDescriptionLength + 1)));
        }

        // Update
        [TestMethod]
        public void Update_GyldigeVaerdier_RetterRegistreringen()
        {
            var registration = TimeRegistration.CreateNew(
                5, WorkDay, ServiceType.Consulting, 1, 10, Today, ValidFrom, ValidTo, "Før", calendarEventId: 12);

            registration.Update(new DateOnly(2026, 11, 15), ServiceType.Transport, 0, 37, Today, ValidFrom, ValidTo, "Efter");

            Assert.AreEqual(new DateOnly(2026, 11, 15), registration.WorkDate);
            Assert.AreEqual(ServiceType.Transport, registration.ServiceType);
            Assert.AreEqual(0.75m, registration.DurationHours);
            Assert.AreEqual("Efter", registration.Description);
        }

        [TestMethod]
        public void Update_RetterIkkeOpgaveOgBegivenhed()
        {
            var registration = TimeRegistration.CreateNew(
                5, WorkDay, ServiceType.Consulting, 1, 10, Today, ValidFrom, ValidTo, null, calendarEventId: 12);

            registration.Update(WorkDay, ServiceType.Consulting, 2, 0, Today, ValidFrom, ValidTo, null);

            Assert.AreEqual(5, registration.AssignmentId);
            Assert.AreEqual(12, registration.CalendarEventId);
        }

        [TestMethod]
        public void Update_UgyldigeVaerdier_EfterladerRegistreringenUaendret()
        {
            var registration = MakeRegistration();

            Assert.ThrowsExactly<ArgumentException>(() =>
                registration.Update(Today.AddDays(1), ServiceType.Transport, 3, 0, Today, ValidFrom, ValidTo, "Efter"));

            Assert.AreEqual(WorkDay, registration.WorkDate);
            Assert.AreEqual(ServiceType.Consulting, registration.ServiceType);
            Assert.AreEqual(1.25m, registration.DurationHours);
            Assert.AreEqual("Forberedelse", registration.Description);
        }

        [TestMethod]
        public void Update_NulVarighed_Afvises()
        {
            var registration = MakeRegistration();

            Assert.ThrowsExactly<ArgumentException>(() =>
                registration.Update(WorkDay, ServiceType.Consulting, 0, 0, Today, ValidFrom, ValidTo, null));
        }
    }
}