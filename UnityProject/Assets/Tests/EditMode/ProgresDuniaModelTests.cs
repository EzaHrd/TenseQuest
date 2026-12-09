using System;
using NUnit.Framework;
using TenseQuest.Model;

namespace TenseQuest.Tests
{
    public class ProgresDuniaModelTests
    {
        private static MisiData Misi(string id, string tense) => new MisiData { IdMisi = id, Tense = tense };

        [Test]
        public void Awal_StabilityNolDanCodexKosong()
        {
            var progres = new ProgresDuniaModel();

            Assert.AreEqual(0, progres.Stability);
            Assert.IsEmpty(progres.KartuCodex);
        }

        [Test]
        public void CatatMisiSelesai_Menambah25DanMembukaCodexTense()
        {
            var progres = new ProgresDuniaModel();

            bool baru = progres.CatatMisiSelesai(Misi("PRESENT_M1", "simple_present"));

            Assert.IsTrue(baru);
            Assert.AreEqual(25, progres.Stability);
            Assert.IsTrue(progres.MisiSudahSelesai("PRESENT_M1"));
            Assert.IsTrue(progres.KartuCodexTerbuka("simple_present"));
            Assert.IsFalse(progres.KartuCodexTerbuka("present_continuous"));
        }

        [Test]
        public void MisiYangSama_TidakMenambahStabilityDuaKali()
        {
            var progres = new ProgresDuniaModel();
            progres.CatatMisiSelesai(Misi("PRESENT_M1", "simple_present"));

            bool baru = progres.CatatMisiSelesai(Misi("PRESENT_M1", "simple_present"));

            Assert.IsFalse(baru);
            Assert.AreEqual(25, progres.Stability);
            Assert.AreEqual(1, progres.KartuCodex.Count);
        }

        [Test]
        public void EmpatMisi_MencapaiSeratusDanTidakLebih()
        {
            var progres = new ProgresDuniaModel();
            string[] tense = { "simple_present", "present_continuous", "present_perfect", "present_perfect_continuous" };
            for (int i = 0; i < 4; i++)
            {
                progres.CatatMisiSelesai(Misi("PRESENT_M" + (i + 1), tense[i]));
            }

            progres.CatatMisiSelesai(Misi("PRESENT_M5", "simple_past"));

            Assert.AreEqual(100, progres.Stability);
            Assert.AreEqual(5, progres.KartuCodex.Count);
        }

        [Test]
        public void MisiNull_Melempar()
        {
            Assert.Throws<ArgumentNullException>(() => new ProgresDuniaModel().CatatMisiSelesai(null));
        }
    }
}
