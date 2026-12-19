using dosCRM.Core.Models;

namespace dosCRM.Tests
{
    // Enhedstests af InvoicePeriod (Epic C, UC-C2, F08).
    // Tester, at systemet foreslår den seneste hele måned som periode,
    // og at en periode, hvor fra-datoen ligger efter til-datoen, afvises.
    [TestClass]
    public sealed class InvoicePeriodTests
    {
        // Systemet foreslår den seneste hele måned (UC-C2)
        [TestMethod]
        public void DefaultFrom_17December_Giver1November()
        {
            // Arrange: dagens dato er 17. december
            var today = new DateOnly(2026, 12, 17);

            // Act: hent forslaget til fra-datoen
            var result = InvoicePeriod.DefaultFrom(today);

            // Assert: forslaget er 1. november
            Assert.AreEqual(new DateOnly(2026, 11, 1), result);
        }

        [TestMethod]
        public void DefaultTo_17December_Giver30November()
        {
            // Arrange: dagens dato er 17. december
            var today = new DateOnly(2026, 12, 17);

            // Act: hent forslaget til til-datoen
            var result = InvoicePeriod.DefaultTo(today);

            // Assert: forslaget er 30. november
            Assert.AreEqual(new DateOnly(2026, 11, 30), result);
        }

        // Fra-datoen må ikke ligge efter til-datoen
        [TestMethod]
        public void EnsureValid_FraEfterTil_Afvises()
        {
            // Arrange: fra-datoen ligger dagen efter til-datoen
            var fromDate = new DateOnly(2026, 12, 2);
            var toDate = new DateOnly(2026, 12, 1);

            // Act og Assert: kontrollen skal kaste en ArgumentException
            Assert.ThrowsExactly<ArgumentException>(() => InvoicePeriod.EnsureValid(fromDate, toDate));
        }
    }
}