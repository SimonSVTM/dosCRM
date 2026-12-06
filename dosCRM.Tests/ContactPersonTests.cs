using dosCRM.Core.Models;

namespace dosCRM.Tests
{
    [TestClass]
    public sealed class ContactPersonTests
    {
        [TestMethod]
        public void CreateNew_KunNavn_OpretterKontaktperson()
        {
            var contact = ContactPerson.CreateNew(1, "Mette Hansen");

            Assert.AreEqual(1, contact.CustomerId);
            Assert.AreEqual("Mette Hansen", contact.Name);
            Assert.IsNull(contact.Phone);
            Assert.IsNull(contact.Email);
        }

        [TestMethod]
        public void CreateNew_AlleFelter_GemmerAlleFelter()
        {
            var contact = ContactPerson.CreateNew(1, "Mette Hansen", "12345678", "mette@nordlys.dk");

            Assert.AreEqual("12345678", contact.Phone);
            Assert.AreEqual("mette@nordlys.dk", contact.Email);
        }

        [TestMethod]
        public void CreateNew_TomtNavn_Afvises()
        {
            Assert.ThrowsExactly<ArgumentException>(() => ContactPerson.CreateNew(1, ""));
        }

        [TestMethod]
        public void CreateNew_NavnForLangt_Afvises()
        {
            Assert.ThrowsExactly<ArgumentException>(() =>
                ContactPerson.CreateNew(1, new string('a', ContactPerson.MaxNameLength + 1)));
        }

        [TestMethod]
        public void CreateNew_TelefonForLang_Afvises()
        {
            Assert.ThrowsExactly<ArgumentException>(() =>
                ContactPerson.CreateNew(1, "Mette Hansen", new string('1', ContactPerson.MaxPhoneLength + 1)));
        }

        [TestMethod]
        public void CreateNew_EmailForLang_Afvises()
        {
            Assert.ThrowsExactly<ArgumentException>(() =>
                ContactPerson.CreateNew(1, "Mette Hansen", email: new string('a', ContactPerson.MaxEmailLength + 1)));
        }

        [TestMethod]
        public void CreateNew_TomTelefonOgEmail_BliverNull()
        {
            var contact = ContactPerson.CreateNew(1, "Mette Hansen", "  ", "  ");

            Assert.IsNull(contact.Phone);
            Assert.IsNull(contact.Email);
        }
    }
}