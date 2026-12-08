using System.Linq;
using NUnit.Framework;
using TenseQuest.Data;
using TenseQuest.Model;
using UnityEngine;

namespace TenseQuest.Tests
{
    // Memastikan konten asli dunia Past (M5-M8 dan Malakor) lengkap dan lolos validator.
    public class KontenPastTests
    {
        private static readonly string[] IdMisi = { "PAST_M5", "PAST_M6", "PAST_M7", "PAST_M8" };
        private static readonly string[] Tense = { "simple_past", "past_continuous", "past_perfect", "past_perfect_continuous" };

        private static KontenGame Muat()
        {
            HasilMuat hasil = KontenLoader.Muat(Application.streamingAssetsPath);
            Assert.IsTrue(hasil.Berhasil, string.Join("\n", hasil.Galat));
            return hasil.Konten;
        }

        [Test]
        public void EmpatMisiPast_UrutanDanTenseBenar()
        {
            KontenGame konten = Muat();
            for (int i = 0; i < IdMisi.Length; i++)
            {
                MisiData m = konten.CariMisi(IdMisi[i]);
                Assert.NotNull(m, IdMisi[i]);
                Assert.AreEqual("PAST", m.IdDunia);
                Assert.AreEqual(Tense[i], m.Tense);
                Assert.AreEqual(i + 1, m.Urutan);
            }
        }

        [Test]
        public void TiapMisiPast_LengkapDanSoalBerpola_PGPGSusun()
        {
            KontenGame konten = Muat();
            foreach (string id in IdMisi)
            {
                MisiData m = konten.CariMisi(id);
                Assert.IsFalse(string.IsNullOrWhiteSpace(m.Petunjuk1), id);
                Assert.IsFalse(string.IsNullOrWhiteSpace(m.Petunjuk2), id);
                Assert.IsFalse(string.IsNullOrWhiteSpace(m.DialogEn), id);
                Assert.IsFalse(string.IsNullOrWhiteSpace(m.DialogId), id);
                var soal = konten.SoalUntukMisi(id);
                Assert.AreEqual(3, soal.Count, id);
                Assert.AreEqual(TipeSoal.PilihanGanda, soal[0].Tipe, id);
                Assert.AreEqual(TipeSoal.PilihanGanda, soal[1].Tipe, id);
                Assert.AreEqual(TipeSoal.SusunKata, soal[2].Tipe, id);
            }
        }

        [Test]
        public void Malakor_DelapanLangkahDuaFase_DenganPerintahCampuran()
        {
            KontenGame konten = Muat();
            var langkah = konten.LangkahBossUntukDunia("PAST");
            Assert.AreEqual(8, langkah.Count);
            for (int i = 0; i < langkah.Count; i++)
            {
                Assert.AreEqual(i + 1, langkah[i].Urutan);
            }

            Assert.IsTrue(langkah.Any(l => l.JenisPerintah == WizardCommandType.Move));
            Assert.IsTrue(langkah.Any(l => l.JenisPerintah == WizardCommandType.Change));
            Assert.AreEqual(WizardCommandType.MoveAndChange, langkah[7].JenisPerintah);
            Assert.AreEqual(2, new WizardDuelModel(langkah).JumlahFase);
        }

        [Test]
        public void EmpatTenseCodexPast_AdaDiMisi()
        {
            KontenGame konten = Muat();
            foreach (string tense in CodexModel.UrutanTense.Skip(4))
            {
                Assert.IsTrue(konten.Misi.Any(m => m.Tense == tense), tense);
            }
        }
    }
}
