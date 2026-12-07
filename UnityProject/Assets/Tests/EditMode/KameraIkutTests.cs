using NUnit.Framework;
using TenseQuest.Model;

namespace TenseQuest.Tests
{
    public class KameraIkutTests
    {
        private const float LebarPeta = 40f, TinggiPeta = 30f, SetengahTinggi = 5.625f;

        [Test]
        public void FokusDiTengah_TidakBerubah()
        {
            Assert.AreEqual(0f, BatasKamera.Batasi(0f, 10f, LebarPeta, 0f));
        }

        [Test]
        public void FokusDiPojok_TepiTampilanMenempelTepiPeta()
        {
            Assert.AreEqual(-10f, BatasKamera.Batasi(-100f, 10f, LebarPeta, 0f), 0.0001f);
            Assert.AreEqual(15f - SetengahTinggi, BatasKamera.Batasi(100f, SetengahTinggi, TinggiPeta, 0f), 0.0001f);
        }

        [Test]
        public void TampilanLebihBesarDariPeta_DikunciDiTengah()
        {
            Assert.AreEqual(2f, BatasKamera.Batasi(5f, 30f, LebarPeta, 2f));
        }

        [TestCase(16f / 9f)]
        [TestCase(21f / 9f)]
        [TestCase(4f / 3f)]
        public void RasioLayarBerbeda_TidakMemperlihatkanLuarPeta(float aspek)
        {
            float setengahLebar = SetengahTinggi * aspek;
            float x = BatasKamera.Batasi(500f, setengahLebar, LebarPeta, 0f);
            Assert.LessOrEqual(x + setengahLebar, 20.0001f);
        }
    }
}
