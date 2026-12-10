using dosCRM.Core.Models;

namespace dosCRM.Tests
{
    [TestClass]
    public sealed class CalendarEventTests
    {
        private static readonly DateOnly ValidFrom = new(2026, 1, 1);
        private static readonly DateOnly ValidTo = new(2026, 12, 31);
        private static readonly DateOnly Day = new(2026, 11, 18);
        private static readonly TimeOnly Nine = new(9, 0);
        private static readonly TimeOnly Eleven = new(11, 0);

        private static CalendarEvent MakeEvent() =>
            CalendarEvent.CreateNew(5, Day, Nine, Eleven, "Workshop", ValidFrom, ValidTo);

        [TestMethod]
        public void CreateNew_GyldigBegivenhed_OpretterBegivenhed()
        {
            var calendarEvent = MakeEvent();

            Assert.AreEqual(5, calendarEvent.AssignmentId);
            Assert.AreEqual(Day, calendarEvent.EventDate);
            Assert.AreEqual(Nine, calendarEvent.StartTime);
            Assert.AreEqual(Eleven, calendarEvent.EndTime);
            Assert.AreEqual("Workshop", calendarEvent.Description);
        }

        [TestMethod]
        public void CreateNew_BeskrivelseMedMellemrumRundtOm_BliverTrimmet()
        {
            var calendarEvent = CalendarEvent.CreateNew(5, Day, Nine, Eleven, "  Møde  ", ValidFrom, ValidTo);

            Assert.AreEqual("Møde", calendarEvent.Description);
        }

        [TestMethod]
        public void CreateNew_TomBeskrivelse_BliverNull()
        {
            var calendarEvent = CalendarEvent.CreateNew(5, Day, Nine, Eleven, "   ", ValidFrom, ValidTo);

            Assert.IsNull(calendarEvent.Description);
        }

        [TestMethod]
        public void CreateNew_UdenSlutdatoPaaAftalen_Godkendes()
        {
            var calendarEvent = CalendarEvent.CreateNew(5, new DateOnly(2040, 1, 1), Nine, Eleven, null, ValidFrom, null);

            Assert.AreEqual(new DateOnly(2040, 1, 1), calendarEvent.EventDate);
        }

        [TestMethod]
        public void CreateNew_IngenOpgaveValgt_Afvises()
        {
            Assert.ThrowsExactly<ArgumentException>(() =>
                CalendarEvent.CreateNew(0, Day, Nine, Eleven, null, ValidFrom, ValidTo));
        }

        [TestMethod]
        public void CreateNew_SluttidLigStarttid_Afvises()
        {
            Assert.ThrowsExactly<ArgumentException>(() =>
                CalendarEvent.CreateNew(5, Day, Nine, Nine, null, ValidFrom, ValidTo));
        }

        [TestMethod]
        public void CreateNew_SluttidFoerStarttid_Afvises()
        {
            Assert.ThrowsExactly<ArgumentException>(() =>
                CalendarEvent.CreateNew(5, Day, Eleven, Nine, null, ValidFrom, ValidTo));
        }

        [TestMethod]
        public void CreateNew_DatoFoerAftalensStart_Afvises()
        {
            Assert.ThrowsExactly<ArgumentException>(() =>
                CalendarEvent.CreateNew(5, new DateOnly(2025, 12, 31), Nine, Eleven, null, ValidFrom, ValidTo));
        }

        [TestMethod]
        public void CreateNew_DatoEfterAftalensSlut_Afvises()
        {
            Assert.ThrowsExactly<ArgumentException>(() =>
                CalendarEvent.CreateNew(5, new DateOnly(2027, 1, 1), Nine, Eleven, null, ValidFrom, ValidTo));
        }

        // Grænseværdier for beskrivelsen: 500 tegn er tilladt, 501 afvises
        [TestMethod]
        public void CreateNew_BeskrivelsePaaMaksimumLaengde_Godkendes()
        {
            var calendarEvent = CalendarEvent.CreateNew(
                5, Day, Nine, Eleven, new string('a', CalendarEvent.MaxDescriptionLength), ValidFrom, ValidTo);

            Assert.AreEqual(CalendarEvent.MaxDescriptionLength, calendarEvent.Description!.Length);
        }

        [TestMethod]
        public void CreateNew_BeskrivelseForLang_Afvises()
        {
            Assert.ThrowsExactly<ArgumentException>(() =>
                CalendarEvent.CreateNew(
                    5, Day, Nine, Eleven, new string('a', CalendarEvent.MaxDescriptionLength + 1), ValidFrom, ValidTo));
        }

        [TestMethod]
        public void Update_GyldigeVaerdier_RetterBegivenheden()
        {
            var calendarEvent = MakeEvent();

            calendarEvent.Update(new DateOnly(2026, 11, 19), new TimeOnly(13, 0), new TimeOnly(15, 30), "Ny tekst", ValidFrom, ValidTo);

            Assert.AreEqual(new DateOnly(2026, 11, 19), calendarEvent.EventDate);
            Assert.AreEqual(new TimeOnly(13, 0), calendarEvent.StartTime);
            Assert.AreEqual(new TimeOnly(15, 30), calendarEvent.EndTime);
            Assert.AreEqual("Ny tekst", calendarEvent.Description);
        }

        [TestMethod]
        public void Update_UgyldigeVaerdier_EfterladerBegivenhedenUaendret()
        {
            var calendarEvent = MakeEvent();

            Assert.ThrowsExactly<ArgumentException>(() =>
                calendarEvent.Update(new DateOnly(2026, 11, 19), Eleven, Nine, "Ny tekst", ValidFrom, ValidTo));

            Assert.AreEqual(Day, calendarEvent.EventDate);
            Assert.AreEqual(Nine, calendarEvent.StartTime);
            Assert.AreEqual(Eleven, calendarEvent.EndTime);
            Assert.AreEqual("Workshop", calendarEvent.Description);
        }

        [TestMethod]
        public void Update_DatoUdenforAftalen_Afvises()
        {
            var calendarEvent = MakeEvent();

            Assert.ThrowsExactly<ArgumentException>(() =>
                calendarEvent.Update(new DateOnly(2027, 1, 1), Nine, Eleven, null, ValidFrom, ValidTo));
        }

        [TestMethod]
        public void PlannedDuration_NiTilElleve_ErToTimer()
        {
            Assert.AreEqual(TimeSpan.FromHours(2), MakeEvent().PlannedDuration());
        }

        [TestMethod]
        public void GetStatus_FoerSluttid_ErPlanlagt()
        {
            var now = new DateTime(2026, 11, 18, 10, 0, 0);

            Assert.AreEqual(EventStatus.Planned, MakeEvent().GetStatus(now));
            Assert.IsFalse(MakeEvent().HasEnded(now));
        }

        [TestMethod]
        public void GetStatus_PaaSluttidspunktet_ErAfholdt()
        {
            var now = new DateTime(2026, 11, 18, 11, 0, 0);

            Assert.AreEqual(EventStatus.Held, MakeEvent().GetStatus(now));
            Assert.IsTrue(MakeEvent().HasEnded(now));
        }

        [TestMethod]
        public void GetStatus_DagenEfter_ErAfholdt()
        {
            var now = new DateTime(2026, 11, 19, 8, 0, 0);

            Assert.AreEqual(EventStatus.Held, MakeEvent().GetStatus(now));
        }

        [TestMethod]
        public void GetStatus_Statisk_BrugerDatoOgSluttid()
        {
            var date = new DateOnly(2026, 11, 18);

            Assert.AreEqual(EventStatus.Planned, CalendarEvent.GetStatus(date, Eleven, new DateTime(2026, 11, 18, 10, 59, 0)));
            Assert.AreEqual(EventStatus.Held, CalendarEvent.GetStatus(date, Eleven, new DateTime(2026, 11, 18, 11, 0, 0)));
        }
    }
}