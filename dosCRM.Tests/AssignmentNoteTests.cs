using dosCRM.Core.Models;

namespace dosCRM.Tests
{
    [TestClass]
    public sealed class AssignmentNoteTests
    {
        [TestMethod]
        public void CreateNew_GyldigNote_OpretterNoteMedDagensDato()
        {
            var note = AssignmentNote.CreateNew(5, "Ringede om forlængelse");

            Assert.AreEqual(5, note.AssignmentId);
            Assert.AreEqual("Ringede om forlængelse", note.NoteText);
            Assert.AreEqual(DateOnly.FromDateTime(DateTime.Today), note.NoteDate);
        }

        [TestMethod]
        public void CreateNew_TekstMedMellemrumRundtOm_BliverTrimmet()
        {
            var note = AssignmentNote.CreateNew(5, "  Møde aftalt  ");

            Assert.AreEqual("Møde aftalt", note.NoteText);
        }

        [TestMethod]
        public void CreateNew_TomTekst_Afvises()
        {
            Assert.ThrowsExactly<ArgumentException>(() => AssignmentNote.CreateNew(5, ""));
        }

        [TestMethod]
        public void CreateNew_TekstKunMellemrum_Afvises()
        {
            Assert.ThrowsExactly<ArgumentException>(() => AssignmentNote.CreateNew(5, "   "));
        }

        [TestMethod]
        public void CreateNew_IngenOpgaveValgt_Afvises()
        {
            Assert.ThrowsExactly<ArgumentException>(() => AssignmentNote.CreateNew(0, "En note"));
        }
    }
}