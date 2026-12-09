using NUnit.Framework;
using TenseQuest.Data;
using TenseQuest.Model;
using UnityEngine;

namespace TenseQuest.Tests
{
    // Memastikan keempat misi Present di CSV asli lengkap dan lolos validator.
    public class KontenPresentTests
    {
        private static readonly string[] IdMisi = { "PRESENT_M1", "PRESENT_M2", "PRESENT_M3", "PRESENT_M4" };
        private static readonly string[] Tense = { "simple_present", "present_continuous", "present_perfect", "present_perfect_continuous" };

        private static KontenGame Muat()
        {
            HasilMuat hasil = KontenLoader.Muat(Application.streamingAssetsPath);
            Assert.IsTrue(hasil.Berhasil, string.Join("\n", hasil.Galat));
            return hasil.Konten;
        }

        [Test]
        public void EmpatMisiPresent_UrutanDanTenseBenar()
        {
            KontenGame konten = Muat();
            for (int i = 0; i < IdMisi.Length; i++)
            {
                MisiData m = konten.CariMisi(IdMisi[i]);
                Assert.NotNull(m, IdMisi[i]);
                Assert.AreEqual("PRESENT", m.IdDunia);
                Assert.AreEqual(Tense[i], m.Tense);
                Assert.AreEqual(i + 1, m.Urutan);
            }
        }

        [Test]
        public void TiapMisi_PunyaTigaSoal_DuaPetunjuk_DanDialogDwibahasa()
        {
            KontenGame konten = Muat();
            foreach (string id in IdMisi)
            {
                MisiData m = konten.CariMisi(id);
                Assert.AreEqual(3, konten.SoalUntukMisi(id).Count, id);
                Assert.IsFalse(string.IsNullOrWhiteSpace(m.Petunjuk1), id);
                Assert.IsFalse(string.IsNullOrWhiteSpace(m.Petunjuk2), id);
                Assert.IsFalse(string.IsNullOrWhiteSpace(m.DialogEn), id);
                Assert.IsFalse(string.IsNullOrWhiteSpace(m.DialogId), id);
            }
        }

        [Test]
        public void TiapMisi_PunyaDuaSoalPilihanGandaDanSatuSusunKata()
        {
            KontenGame konten = Muat();
            foreach (string id in IdMisi)
            {
                var soal = konten.SoalUntukMisi(id);
                Assert.AreEqual(TipeSoal.PilihanGanda, soal[0].Tipe, id);
                Assert.AreEqual(TipeSoal.PilihanGanda, soal[1].Tipe, id);
                Assert.AreEqual(TipeSoal.SusunKata, soal[2].Tipe, id);
            }
        }
    }
}
