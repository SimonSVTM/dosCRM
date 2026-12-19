using dosCRM.Core.Repositories;

namespace dosCRM.Tests
{
    // Enhedstests af TimeReportCsvWriter (Epic C, UC-C1, F07).
    // Tester, at timerapportens filnavn får kundenavn og periode,
    // og at mellemrum i kundenavnet bliver til bindestreger.
    [TestClass]
    public sealed class TimeReportCsvWriterTests
    {
        // Filnavnet bygges af kundenavn, fra-dato og til-dato
        [TestMethod]
        public void BuildFileName_KundeMedMellemrum_GiverFilnavnMedBindestreg()
        {
            // Arrange: kunde med mellemrum i navnet og en periode
            var customerName = "Fjord Partners";
            var fromDate = new DateOnly(2026, 11, 17);
            var toDate = new DateOnly(2026, 12, 16);

            // Act: lav filnavnet
            var fileName = TimeReportCsvWriter.BuildFileName(customerName, "Workshop", fromDate, toDate);

            // Assert: samme filnavn som på wireframen
            Assert.AreEqual("Fjord-Partners_2026-11-17_2026-12-16.csv", fileName);
        }
    }
}