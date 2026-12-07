using dosCRM.Core.Models;

namespace dosCRM.Tests
{
    [TestClass]
    public sealed class CustomerTests
    {
        [TestMethod]
        public void CreateNew_KunNavn_OpretterKunde()
        {
            var customer = Customer.CreateNew("Nordlys ApS");

            Assert.AreEqual("Nordlys ApS", customer.Name);
            Assert.IsNull(customer.Address);
            Assert.IsNull(customer.PostalCode);
            Assert.IsNull(customer.City);
        }

        [TestMethod]
        public void CreateNew_AlleFelter_GemmerAlleFelter()
        {
            var customer = Customer.CreateNew("Nordlys ApS", "Havnegade 1", "2100", "København Ø");

            Assert.AreEqual("Havnegade 1", customer.Address);
            Assert.AreEqual("2100", customer.PostalCode);
            Assert.AreEqual("København Ø", customer.City);
        }

        [TestMethod]
        public void CreateNew_NavnMedMellemrumRundtOm_BliverTrimmet()
        {
            var customer = Customer.CreateNew("  Nordlys ApS  ");

            Assert.AreEqual("Nordlys ApS", customer.Name);
        }

        [TestMethod]
        public void CreateNew_TomtNavn_Afvises()
        {
            Assert.ThrowsExactly<ArgumentException>(() => Customer.CreateNew(""));
        }

        [TestMethod]
        public void CreateNew_NavnKunMellemrum_Afvises()
        {
            Assert.ThrowsExactly<ArgumentException>(() => Customer.CreateNew("   "));
        }

        // Grænseværdi: præcis maksimal længde er tilladt, én mere afvises
        [TestMethod]
        public void CreateNew_NavnMedMaksimalLaengde_Accepteres()
        {
            var customer = Customer.CreateNew(new string('a', Customer.MaxNameLength));

            Assert.AreEqual(Customer.MaxNameLength, customer.Name.Length);
        }

        [TestMethod]
        public void CreateNew_NavnForLangt_Afvises()
        {
            Assert.ThrowsExactly<ArgumentException>(() =>
                Customer.CreateNew(new string('a', Customer.MaxNameLength + 1)));
        }

        [TestMethod]
        public void CreateNew_PostnummerMedTreCifre_Afvises()
        {
            Assert.ThrowsExactly<ArgumentException>(() =>
                Customer.CreateNew("Nordlys ApS", postalCode: "210"));
        }

        [TestMethod]
        public void CreateNew_PostnummerMedFemCifre_Afvises()
        {
            Assert.ThrowsExactly<ArgumentException>(() =>
                Customer.CreateNew("Nordlys ApS", postalCode: "21000"));
        }

        [TestMethod]
        public void CreateNew_PostnummerMedBogstaver_Afvises()
        {
            Assert.ThrowsExactly<ArgumentException>(() =>
                Customer.CreateNew("Nordlys ApS", postalCode: "21A0"));
        }

        [TestMethod]
        public void CreateNew_ByForLang_Afvises()
        {
            Assert.ThrowsExactly<ArgumentException>(() =>
                Customer.CreateNew("Nordlys ApS", postalCode: "2100", city: new string('a', Customer.MaxCityLength + 1)));
        }

        [TestMethod]
        public void CreateNew_ByUdenPostnummer_Afvises()
        {
            Assert.ThrowsExactly<ArgumentException>(() =>
                Customer.CreateNew("Nordlys ApS", city: "København Ø"));
        }

        [TestMethod]
        public void CreateNew_TomAdresse_BliverNull()
        {
            var customer = Customer.CreateNew("Nordlys ApS", address: "   ");

            Assert.IsNull(customer.Address);
        }
    }
}