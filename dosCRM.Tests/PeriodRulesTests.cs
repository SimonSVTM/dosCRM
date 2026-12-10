using dosCRM.Core.Models;

namespace dosCRM.Tests
{
    [TestClass]
    public sealed class PeriodRulesTests
    {
        private static readonly DateOnly Start = new(2026, 1, 1);
        private static readonly DateOnly End = new(2026, 12, 31);

        [TestMethod]
        public void EnsureWithinPeriod_DatoMidtIPerioden_Godkendes()
        {
            PeriodRules.EnsureWithinPeriod(new DateOnly(2026, 6, 15), Start, End);
        }

        [TestMethod]
        public void EnsureWithinPeriod_DatoLigStartdato_Godkendes()
        {
            PeriodRules.EnsureWithinPeriod(Start, Start, End);
        }

        [TestMethod]
        public void EnsureWithinPeriod_DatoLigSlutdato_Godkendes()
        {
            PeriodRules.EnsureWithinPeriod(End, Start, End);
        }

        [TestMethod]
        public void EnsureWithinPeriod_DatoFoerStartdato_Afvises()
        {
            Assert.ThrowsExactly<ArgumentException>(() =>
                PeriodRules.EnsureWithinPeriod(new DateOnly(2025, 12, 31), Start, End));
        }

        [TestMethod]
        public void EnsureWithinPeriod_DatoEfterSlutdato_Afvises()
        {
            Assert.ThrowsExactly<ArgumentException>(() =>
                PeriodRules.EnsureWithinPeriod(new DateOnly(2027, 1, 1), Start, End));
        }

        [TestMethod]
        public void EnsureWithinPeriod_UdenSlutdato_AccepterSenDato()
        {
            PeriodRules.EnsureWithinPeriod(new DateOnly(2040, 1, 1), Start, null);
        }

        [TestMethod]
        public void EnsureWithinPeriod_UdenSlutdato_AfviserDatoFoerStart()
        {
            Assert.ThrowsExactly<ArgumentException>(() =>
                PeriodRules.EnsureWithinPeriod(new DateOnly(2025, 12, 31), Start, null));
        }
    }
}