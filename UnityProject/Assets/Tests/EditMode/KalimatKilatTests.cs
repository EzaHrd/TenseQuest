using System;
using System.Linq;
using NUnit.Framework;
using TenseQuest.Model;

namespace TenseQuest.Tests
{
    public class KalimatKilatTests
    {
        private static readonly KataKerja Write = KalimatKilat.Kerja.First(k => k.V1 == "write");

        [TestCase("simple_present", "+", "writes")]
        [TestCase("simple_present", "-", "does not write")]
        [TestCase("present_continuous", "+", "is writing")]
        [TestCase("present_perfect", "+", "has written")]
        [TestCase("present_perfect_continuous", "-", "has not been writing")]
        [TestCase("simple_past", "+", "wrote")]
        [TestCase("simple_past", "-", "did not write")]
        [TestCase("past_continuous", "+", "was writing")]
        [TestCase("past_perfect", "+", "had written")]
        [TestCase("past_perfect_continuous", "+", "had been writing")]
        [TestCase("simple_future", "+", "will write")]
        [TestCase("future_continuous", "-", "will not be writing")]
        [TestCase("future_perfect", "+", "will have written")]
        [TestCase("future_perfect_continuous", "+", "will have been writing")]
        [TestCase("simple_past_future", "+", "would write")]
        [TestCase("past_future_continuous", "+", "would be writing")]
        [TestCase("past_future_perfect", "+", "would have written")]
        [TestCase("past_future_perfect_continuous", "-", "would not have been writing")]
        public void FrasaTunggal_Benar(string tense, string pola, string harap) => Assert.AreEqual(harap, KalimatKilat.Frasa(tense, Write, false, pola));

        [TestCase("simple_present", "+", "write")]
        [TestCase("simple_present", "-", "do not write")]
        [TestCase("present_continuous", "+", "are writing")]
        [TestCase("present_perfect", "+", "have written")]
        [TestCase("past_continuous", "+", "were writing")]
        public void FrasaJamak_Benar(string tense, string pola, string harap) => Assert.AreEqual(harap, KalimatKilat.Frasa(tense, Write, true, pola));

        [Test]
        public void SetiapTense_MenghasilkanSoalUtuh()
        {
            foreach (string tense in InfoTense.Semua)
            {
                for (int benih = 0; benih < 150; benih++)
                {
                    SoalKilat s = KalimatKilat.Buat(tense, new Random(benih));
                    Assert.AreEqual(3, s.Opsi.Length, s.Kalimat);
                    Assert.AreEqual(3, s.Opsi.Distinct().Count(), "opsi kembar: " + s.Utuh);
                    CollectionAssert.Contains(s.Opsi, s.Jawaban);
                    StringAssert.Contains("____", s.Kalimat);
                    Assert.IsTrue(char.IsUpper(s.Kalimat[0]) && s.Kalimat.EndsWith("."), s.Kalimat);
                    Assert.IsFalse(s.Utuh.Contains("  ") || s.Utuh.Contains("____"), s.Utuh);
                    Assert.Less(s.Kalimat.Length, 100, s.Kalimat);
                }
            }
        }

        [Test]
        public void EmpatKeping_MerangkaiJawaban()
        {
            foreach (string tense in InfoTense.Semua)
            {
                SoalKilat s = KalimatKilat.BuatEmpatKeping(tense, new Random(5));
                Assert.AreEqual(4, s.Keping.Length);
                Assert.AreEqual(s.Jawaban, s.Keping[1] + " " + s.Keping[2]);
                StringAssert.Contains(s.Keping[1] + " " + s.Keping[2] + " " + s.Keping[3], s.Utuh);
            }
        }

        [Test]
        public void GarisWaktu_SelaluUrut()
        {
            for (int benih = 0; benih < 40; benih++)
            {
                string[] a = DataZona.AmbilUrut(new Random(benih), 4);
                Assert.AreEqual(4, a.Distinct().Count());
                for (int i = 1; i < 4; i++) Assert.Less(Array.IndexOf(DataZona.GarisWaktu, a[i - 1]), Array.IndexOf(DataZona.GarisWaktu, a[i]));
            }
        }

        [Test]
        public void HadiahZona_HanyaSekali_DanMembukaKostum()
        {
            var p = new ProgresKampanyeModel();
            Assert.IsTrue(p.SelesaikanZona("PRESENT", "ZONA1"));
            Assert.IsFalse(p.SelesaikanZona("PRESENT", "ZONA1"));
            Assert.AreEqual(ProgresKampanyeModel.XpZona, p.Xp);
            Assert.IsTrue(p.ZonaSelesai("PRESENT", "ZONA1"));
            Assert.IsFalse(p.ZonaSelesai("PAST", "ZONA1"));
            p.Tantangan.Add("P1");
            Assert.AreEqual(1, p.JumlahZona, "papan tantangan misi tidak dihitung sebagai zona");
            Assert.IsFalse(Kosmetik.Terbuka(Kosmetik.Cari("fajar"), p));
            for (int i = 2; i <= 4; i++) p.SelesaikanZona("PRESENT", "ZONA" + i);
            Assert.IsTrue(Kosmetik.Terbuka(Kosmetik.Cari("fajar"), p));
        }

        [Test]
        public void CeritaReruntuhan_LengkapUntukSetiapDunia()
        {
            foreach (string d in InfoTense.UrutanDunia)
            {
                foreach (string z in new[] { "ZONA7", "ZONA8" })
                {
                    CeritaReruntuhan c = DataZona.Cerita(d, z);
                    Assert.IsNotEmpty(c.Judul);
                    Assert.Less(c.En.Length, 220, c.Judul);
                    Assert.Less(c.Id.Length, 240, c.Judul);
                }
            }
        }

        [Test]
        public void BentukKataKerja_LengkapDanBerbeda()
        {
            foreach (KataKerja k in KalimatKilat.Kerja)
            {
                StringAssert.EndsWith("ing", k.Ving);
                StringAssert.EndsWith("s", k.V1s);
                if (k.Beraturan) Assert.AreEqual(k.V2, k.V3, k.V1);
            }

            for (int i = 0; i < 50; i++) Assert.IsFalse(KalimatKilat.KataTakBeraturan(new Random(i)).Beraturan);
        }
    }
}
