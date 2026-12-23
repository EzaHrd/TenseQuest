using System;
using NUnit.Framework;
using TenseQuest.Model;

namespace TenseQuest.Tests
{
    public class SuaraDanCeritaTests
    {
        [Test]
        public void MusikPerScene_SesuaiDaftar()
        {
            Assert.AreEqual(JenisMusik.MenuUtama, PemetaanSuara.MusikUntukScene(TujuanScene.MenuUtama));
            Assert.AreEqual(JenisMusik.MenuUtama, PemetaanSuara.MusikUntukScene(TujuanScene.Intro));
            Assert.AreEqual(JenisMusik.PetaWaktu, PemetaanSuara.MusikUntukScene(TujuanScene.PetaWaktu));
            Assert.AreEqual(JenisMusik.Eksplorasi, PemetaanSuara.MusikUntukScene(TujuanScene.DuniaPresent));
            Assert.AreEqual(JenisMusik.EksplorasiPast, PemetaanSuara.MusikUntukScene(TujuanScene.DuniaPast));
            Assert.AreEqual(JenisMusik.Ending, PemetaanSuara.MusikUntukScene(TujuanScene.Ending));
            Assert.AreEqual(JenisMusik.Tidak, PemetaanSuara.MusikUntukScene(TujuanScene.Boot));
        }

        [Test]
        public void MusikDuel_PresentSatuTrek_PastBerubahDiFaseDua()
        {
            Assert.AreEqual(JenisMusik.Duel, PemetaanSuara.MusikDuel("PRESENT", 1));
            Assert.AreEqual(JenisMusik.Duel, PemetaanSuara.MusikDuel("PRESENT", 2));
            Assert.AreEqual(JenisMusik.DuelMalakor, PemetaanSuara.MusikDuel("PAST", 1));
            Assert.AreEqual(JenisMusik.DuelMalakorFase2, PemetaanSuara.MusikDuel("PAST", 2));
        }

        [Test]
        public void MusikEksplorasi_PerDunia()
        {
            Assert.AreEqual(JenisMusik.Eksplorasi, PemetaanSuara.MusikEksplorasi("PRESENT"));
            Assert.AreEqual(JenisMusik.EksplorasiPast, PemetaanSuara.MusikEksplorasi("PAST"));
            Assert.AreEqual(JenisMusik.EksplorasiFuture, PemetaanSuara.MusikEksplorasi("FUTURE"));
            Assert.AreEqual(JenisMusik.EksplorasiLost, PemetaanSuara.MusikEksplorasi("LOST"));
        }

        [Test]
        public void SfxMantra_MengikutiTingkatCombo_DanSetiapTingkatBerbeda()
        {
            Assert.AreEqual(JenisSfx.BossHit, PemetaanSuara.SfxMantraKena(0));
            Assert.AreEqual(JenisSfx.Combo, PemetaanSuara.SfxMantraKena(TingkatCombo.Hitung(2)));
            Assert.AreEqual(JenisSfx.ComboGreat, PemetaanSuara.SfxMantraKena(TingkatCombo.Hitung(3)));
            Assert.AreEqual(JenisSfx.ComboPerfect, PemetaanSuara.SfxMantraKena(TingkatCombo.Hitung(5)));
        }

        [Test]
        public void Intro_SesuaiDurasiSinopsis_DanTiapSlideTerisi()
        {
            Assert.AreEqual(AturanMode.DurasiSinopsis, NaskahCerita.TotalDurasi(NaskahCerita.Intro), 0.001f);
            foreach (SlideCerita s in NaskahCerita.Intro)
            {
                Assert.IsFalse(string.IsNullOrWhiteSpace(s.Judul));
                Assert.IsFalse(string.IsNullOrWhiteSpace(s.Isi));
                Assert.Greater(s.Durasi, 0f);
            }
        }

        [Test]
        public void IndeksPadaWaktu_MenelusuriSlide()
        {
            Assert.AreEqual(0, NaskahCerita.IndeksPadaWaktu(NaskahCerita.Intro, 0f));
            Assert.AreEqual(0, NaskahCerita.IndeksPadaWaktu(NaskahCerita.Intro, 4.9f));
            Assert.AreEqual(1, NaskahCerita.IndeksPadaWaktu(NaskahCerita.Intro, 5f));
            Assert.AreEqual(4, NaskahCerita.IndeksPadaWaktu(NaskahCerita.Intro, 24.9f));
            Assert.AreEqual(4, NaskahCerita.IndeksPadaWaktu(NaskahCerita.Intro, 99f));
        }

        [Test]
        public void SetiapJenisSuara_PunyaNamaUnik_UntukBerkas()
        {
            var nama = new System.Collections.Generic.HashSet<string>();
            foreach (JenisSfx s in Enum.GetValues(typeof(JenisSfx))) Assert.IsTrue(nama.Add("sfx_" + s));
            foreach (JenisMusik m in Enum.GetValues(typeof(JenisMusik))) Assert.IsTrue(nama.Add("musik_" + m));
        }
    }
}
