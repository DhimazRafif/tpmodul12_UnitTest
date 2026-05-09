using tpmodul12_103082430003;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace TesterCariTanda
{
    [TestClass]
    public sealed class Test1
    {
        [TestMethod]
        public void TestNegatif()
        {
            tpmodul12_103082430003.CariTanda app = new tpmodul12_103082430003.CariTanda();

            int angka = -5;
            string expected = "Negatif";

            string actual = app.CariTandaBilangan(angka);

            Assert.AreEqual(expected, actual);
        }

        [TestMethod]
        public void TestPositif()
        {
            tpmodul12_103082430003.CariTanda app = new tpmodul12_103082430003.CariTanda();

            int angka = 5;
            string expected = "Positif";

            string actual = app.CariTandaBilangan(angka);

            Assert.AreEqual(expected, actual);
        }

        [TestMethod]
        public void TestNol()
        {
            tpmodul12_103082430003.CariTanda app = new tpmodul12_103082430003.CariTanda();

            int angka = 0;
            string expected = "Nol";

            string actual = app.CariTandaBilangan(angka);

            Assert.AreEqual(expected, actual);
        }
    }
}
