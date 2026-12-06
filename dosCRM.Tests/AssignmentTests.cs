using dosCRM.Core.Models;

namespace dosCRM.Tests
{
    [TestClass]
    public sealed class AssignmentTests
    {
        [TestMethod]
        public void CreateNew_KunTitel_OpretterAktivOpgave()
        {
            var assignment = Assignment.CreateNew(1, "Testledelse");

            Assert.AreEqual(1, assignment.CustomerId);
            Assert.AreEqual("Testledelse", assignment.Title);
            Assert.IsNull(assignment.Description);
            Assert.IsTrue(assignment.IsActive);
        }

        [TestMethod]
        public void CreateNew_MedBeskrivelse_GemmerBeskrivelsen()
        {
            var assignment = Assignment.CreateNew(1, "Testledelse", "Ledelse af test af ERP");

            Assert.AreEqual("Ledelse af test af ERP", assignment.Description);
        }

        [TestMethod]
        public void CreateNew_TomTitel_Afvises()
        {
            Assert.ThrowsExactly<ArgumentException>(() => Assignment.CreateNew(1, ""));
        }

        [TestMethod]
        public void CreateNew_TitelKunMellemrum_Afvises()
        {
            Assert.ThrowsExactly<ArgumentException>(() => Assignment.CreateNew(1, "   "));
        }

        [TestMethod]
        public void CreateNew_TitelMedMaksimalLaengde_Accepteres()
        {
            var assignment = Assignment.CreateNew(1, new string('a', Assignment.MaxTitleLength));

            Assert.AreEqual(Assignment.MaxTitleLength, assignment.Title.Length);
        }

        [TestMethod]
        public void CreateNew_TitelForLang_Afvises()
        {
            Assert.ThrowsExactly<ArgumentException>(() =>
                Assignment.CreateNew(1, new string('a', Assignment.MaxTitleLength + 1)));
        }

        [TestMethod]
        public void CreateNew_BeskrivelseForLang_Afvises()
        {
            Assert.ThrowsExactly<ArgumentException>(() =>
                Assignment.CreateNew(1, "Testledelse", new string('a', Assignment.MaxDescriptionLength + 1)));
        }

        [TestMethod]
        public void CreateNew_TomBeskrivelse_BliverNull()
        {
            var assignment = Assignment.CreateNew(1, "Testledelse", "   ");

            Assert.IsNull(assignment.Description);
        }
    }
}