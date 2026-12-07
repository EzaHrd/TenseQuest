using System.Collections.Generic;
using NUnit.Framework;
using TenseQuest.Model;
using TenseQuest.Presenter;

namespace TenseQuest.Tests
{
    public class DuelPenuhTests
    {
        private class SpyView : IWizardDuelView
        {
            public List<(int fase, int jumlah)> Fase = new List<(int, int)>();
            public int Selesai;
            public int Oliver;
            public MoveAndChangeStep Terakhir;

            public void TampilkanLangkah(MoveAndChangeStep langkah, int nomorLangkah, int totalLangkah, int sisaKesempatan, int comboSaatIni) => Terakhir = langkah;
            public void TampilkanMantraBenar(string kalimatBaru, int comboSaatIni) { }
            public void TampilkanCobaLagi(int sisaKesempatan) { }
            public void TampilkanPenyelamatanOliver(string kalimatStabil, string tipsOliverId) => Oliver++;
            public void TampilkanDuelSelesai(int langkahBenarMandiri, int totalLangkah, int maxCombo) => Selesai++;
            public void TampilkanFaseBaru(int fase, int jumlahFase) => Fase.Add((fase, jumlahFase));
        }

        private static List<MoveAndChangeStep> Rantai(int jumlah, WizardCommandType jenis = WizardCommandType.Move)
        {
            var daftar = new List<MoveAndChangeStep>();
            for (int i = 0; i < jumlah; i++)
            {
                daftar.Add(new MoveAndChangeStep($"S{i + 1}", "PAST", i + 1, "Malakor", "a", "A", jenis, "B",
                    new[] { "x", "y" }, new[] { "x", "y" }, "tips"));
            }

            return daftar;
        }

        private static void Benar(WizardDuelPresenter p) => p.KirimMantra(new[] { "x", "y" });
        private static void Salah(WizardDuelPresenter p) => p.KirimMantra(new[] { "y", "x" });

        // ---- Fase ----

        [Test]
        public void DuelDelapanLangkah_DuaFase_PecahDiTengah()
        {
            var model = new WizardDuelModel(Rantai(8));
            Assert.AreEqual(2, model.JumlahFase);
            model.IndeksLangkahAktif = 3;
            Assert.AreEqual(1, model.FaseAktif);
            model.IndeksLangkahAktif = 4;
            Assert.AreEqual(2, model.FaseAktif);
        }

        [Test]
        public void DuelLima_SatuFase_TanpaPemberitahuanFase()
        {
            var view = new SpyView();
            var p = new WizardDuelPresenter(view, new WizardDuelModel(Rantai(5)));
            p.MulaiDuel();
            for (int i = 0; i < 5; i++) Benar(p);
            Assert.IsEmpty(view.Fase);
            Assert.AreEqual(1, view.Selesai);
        }

        [Test]
        public void DuelDelapan_MemberitahuFaseSatuLaluDua()
        {
            var view = new SpyView();
            var p = new WizardDuelPresenter(view, new WizardDuelModel(Rantai(8)));
            p.MulaiDuel();
            for (int i = 0; i < 8; i++) Benar(p);
            CollectionAssert.AreEqual(new[] { (1, 2), (2, 2) }, view.Fase);
            Assert.AreEqual(1, view.Selesai);
        }

        // ---- Overdrive ----

        [Test]
        public void MoveChange_AdalahOverdrive()
        {
            Assert.IsTrue(Rantai(1, WizardCommandType.MoveAndChange)[0].Overdrive);
            Assert.IsFalse(Rantai(1, WizardCommandType.Move)[0].Overdrive);
            Assert.IsFalse(Rantai(1, WizardCommandType.Change)[0].Overdrive);
        }

        [Test]
        public void OliverTetapMenyelamatkan_DiDuelDelapanLangkah()
        {
            var view = new SpyView();
            var p = new WizardDuelPresenter(view, new WizardDuelModel(Rantai(8)));
            p.MulaiDuel();
            for (int i = 0; i < 8; i++)
            {
                Salah(p);
                Salah(p);
            }

            Assert.AreEqual(8, view.Oliver);
            Assert.AreEqual(1, view.Selesai);
        }

        // ---- Combo bertingkat ----

        [TestCase(0, 0)]
        [TestCase(1, 0)]
        [TestCase(2, 1)]
        [TestCase(3, 2)]
        [TestCase(4, 2)]
        [TestCase(5, 3)]
        [TestCase(9, 3)]
        public void TingkatCombo(int combo, int harapan)
        {
            Assert.AreEqual(harapan, TingkatCombo_(combo));
        }

        private static int TingkatCombo_(int combo) => Model.TingkatCombo.Hitung(combo);

        [Test]
        public void NamaTingkat()
        {
            Assert.AreEqual(string.Empty, Model.TingkatCombo.Nama(0));
            Assert.AreEqual("Good", Model.TingkatCombo.Nama(1));
            Assert.AreEqual("Great", Model.TingkatCombo.Nama(2));
            Assert.AreEqual("Perfect", Model.TingkatCombo.Nama(3));
        }

        // ---- Susunan mantra + hotkey ----

        [Test]
        public void Hotkey_MemilihRuneBerdasarkanNomorAsli()
        {
            var s = new SusunanMantra();
            s.Mulai(new[] { "I", "am", "speaking", "English", "." });
            Assert.IsTrue(s.PilihNomor(3));
            Assert.IsTrue(s.PilihNomor(1));
            CollectionAssert.AreEqual(new[] { "speaking", "I" }, s.Token());
        }

        [Test]
        public void Hotkey_DiLuarRentangDanSudahDipilih_Ditolak()
        {
            var s = new SusunanMantra();
            s.Mulai(new[] { "a", "b" });
            Assert.IsFalse(s.PilihNomor(0));
            Assert.IsFalse(s.PilihNomor(3));
            Assert.IsFalse(s.PilihNomor(10));
            Assert.IsTrue(s.PilihNomor(1));
            Assert.IsFalse(s.PilihNomor(1));
            Assert.AreEqual(1, s.Jumlah);
        }

        [Test]
        public void LepasTerakhirDanBersihkan()
        {
            var s = new SusunanMantra();
            s.Mulai(new[] { "a", "b", "c" });
            s.PilihNomor(1); s.PilihNomor(2);
            Assert.IsTrue(s.LepasTerakhir());
            CollectionAssert.AreEqual(new[] { "a" }, s.Token());
            s.Bersihkan();
            Assert.IsFalse(s.LepasTerakhir());
            Assert.AreEqual(0, s.Jumlah);
        }

        [Test]
        public void Mulai_MengosongkanPilihanLama()
        {
            var s = new SusunanMantra();
            s.Mulai(new[] { "a", "b" });
            s.PilihNomor(1);
            s.Mulai(new[] { "c", "d" });
            Assert.AreEqual(0, s.Jumlah);
            Assert.IsFalse(s.SudahDipilih(0));
        }

        [Test]
        public void Mulai_Null_AmanDipakai()
        {
            var s = new SusunanMantra();
            s.Mulai(null);
            Assert.IsFalse(s.PilihNomor(1));
        }
    }
}
