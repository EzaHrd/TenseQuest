using System.Collections.Generic;
using NUnit.Framework;
using TenseQuest.Model;
using TenseQuest.Presenter;

namespace TenseQuest.Tests
{
    public class AlurGamePresenterTests
    {
        private class FakeView : IAlurGameView
        {
            public List<TujuanScene> Riwayat = new List<TujuanScene>();
            public string Pesan;

            public void PindahKe(TujuanScene tujuan) => Riwayat.Add(tujuan);

            public void TampilkanPesan(string pesan) => Pesan = pesan;

            public TujuanScene Terakhir => Riwayat[Riwayat.Count - 1];
        }

        private FakeView view;
        private AlurGamePresenter presenter;

        [SetUp]
        public void Siapkan()
        {
            view = new FakeView();
            var dunia = new List<DuniaData>
            {
                new DuniaData { IdDunia = "PRESENT", BisaDimainkan = true },
                new DuniaData { IdDunia = "PAST", BisaDimainkan = true },
                new DuniaData { IdDunia = "FUTURE", BisaDimainkan = false, PesanTerkunci = "Belum stabil." },
                new DuniaData { IdDunia = "LOST", BisaDimainkan = false }
            };
            presenter = new AlurGamePresenter(view, new AlurGameModel(), dunia);
        }

        private void KeMenu() => presenter.BootSelesai();

        // Kampanye baru: cerita pembuka dulu, lalu Peta Waktu.
        private void MulaiKampanye()
        {
            presenter.PilihMode(ModePermainan.Kampanye);
            presenter.IntroSelesai();
        }

        [Test]
        public void BootSelesai_MenujuMenuUtama_HanyaSekali()
        {
            presenter.BootSelesai();
            presenter.BootSelesai();

            Assert.AreEqual(new[] { TujuanScene.MenuUtama }, view.Riwayat);
        }

        [Test]
        public void PilihMode_SebelumMenu_Diabaikan()
        {
            presenter.PilihMode(ModePermainan.Expo);

            Assert.AreEqual(0, view.Riwayat.Count);
        }

        [Test]
        public void Kampanye_MenujuPetaWaktu_LaluMasukPresent()
        {
            KeMenu();
            MulaiKampanye();
            presenter.PilihDunia("PRESENT");

            Assert.AreEqual(TujuanScene.DuniaPresent, view.Terakhir);
            Assert.AreEqual("PRESENT", presenter.Model.DuniaAktif);
        }

        [Test]
        public void Kampanye_DuniaTerkunci_HanyaMemberiPesan()
        {
            KeMenu();
            MulaiKampanye();
            presenter.PilihDunia("FUTURE");

            Assert.AreEqual(TujuanScene.PetaWaktu, view.Terakhir);
            Assert.AreEqual("Belum stabil.", view.Pesan);
        }

        [Test]
        public void Kampanye_DuniaTerkunciTanpaPesan_MemakaiPesanBawaan()
        {
            KeMenu();
            MulaiKampanye();
            presenter.PilihDunia("LOST");

            Assert.AreEqual(AlurGamePresenter.PesanDuniaTerkunci, view.Pesan);
        }

        [Test]
        public void Kampanye_PastSebelumPresentSelesai_Ditolak()
        {
            KeMenu();
            MulaiKampanye();
            presenter.PilihDunia("PAST");

            Assert.AreEqual(TujuanScene.PetaWaktu, view.Terakhir);
            Assert.AreEqual(AlurGamePresenter.PesanDuniaBelumTerbuka, view.Pesan);
        }

        [Test]
        public void Kampanye_PresentLaluPast_LaluEnding()
        {
            KeMenu();
            MulaiKampanye();
            presenter.PilihDunia("PRESENT");
            presenter.DuniaSelesai();
            Assert.AreEqual(TujuanScene.PetaWaktu, view.Terakhir);

            presenter.PilihDunia("PAST");
            Assert.AreEqual(TujuanScene.DuniaPast, view.Terakhir);
            presenter.DuniaSelesai();

            Assert.AreEqual(TujuanScene.Ending, view.Terakhir);
        }

        [Test]
        public void Expo_IntroLaluPresentLaluEnding_TanpaPetaWaktu()
        {
            KeMenu();
            presenter.PilihMode(ModePermainan.Expo);
            Assert.AreEqual(TujuanScene.Intro, view.Terakhir);

            presenter.IntroSelesai();
            Assert.AreEqual(TujuanScene.DuniaPresent, view.Terakhir);
            presenter.DuniaSelesai();
            Assert.AreEqual(TujuanScene.Ending, view.Terakhir);
            CollectionAssert.DoesNotContain(view.Riwayat, TujuanScene.PetaWaktu);
        }

        [Test]
        public void Kampanye_IntroSudahDilihat_LangsungPetaWaktu()
        {
            KeMenu();
            presenter.ModeDipilih += _ => presenter.Model.IntroSudah = true; // dipulihkan dari save
            presenter.PilihMode(ModePermainan.Kampanye);

            Assert.AreEqual(TujuanScene.PetaWaktu, view.Terakhir);
        }

        [Test]
        public void Kampanye_EmpatDunia_TerbukaBerurutan_LaluEnding()
        {
            var dunia = new List<DuniaData>();
            foreach (string id in InfoTense.UrutanDunia) dunia.Add(new DuniaData { IdDunia = id, BisaDimainkan = true });
            presenter = new AlurGamePresenter(view, new AlurGameModel(), dunia);
            KeMenu();
            MulaiKampanye();
            var scene = new[] { TujuanScene.DuniaPresent, TujuanScene.DuniaPast, TujuanScene.DuniaFuture, TujuanScene.DuniaLost };
            for (int i = 0; i < 4; i++)
            {
                if (i < 3)
                {
                    presenter.PilihDunia("LOST");
                    Assert.AreEqual(TujuanScene.PetaWaktu, view.Terakhir, "LOST tidak boleh terbuka lebih awal");
                }

                presenter.PilihDunia(InfoTense.UrutanDunia[i]);
                Assert.AreEqual(scene[i], view.Terakhir);
                presenter.DuniaSelesai();
                Assert.AreEqual(i == 3 ? TujuanScene.Ending : TujuanScene.PetaWaktu, view.Terakhir);
            }
        }

        [Test]
        public void BukaRapor_HanyaDariPetaWaktu()
        {
            KeMenu();
            presenter.BukaRapor();
            Assert.AreEqual(TujuanScene.MenuUtama, view.Terakhir);
            MulaiKampanye();
            presenter.BukaRapor();
            Assert.AreEqual(TujuanScene.Ending, view.Terakhir);
        }

        [Test]
        public void DuniaSelesai_DiLuarDunia_Diabaikan()
        {
            KeMenu();
            presenter.DuniaSelesai();

            Assert.AreEqual(TujuanScene.MenuUtama, view.Terakhir);
        }

        [Test]
        public void KembaliKePeta_HanyaKampanye()
        {
            KeMenu();
            presenter.PilihMode(ModePermainan.Expo);
            presenter.IntroSelesai();
            presenter.KembaliKePeta();

            Assert.AreEqual(TujuanScene.DuniaPresent, view.Terakhir);
        }

        [Test]
        public void KembaliKePeta_DariDuniaKampanye_MenujuPeta()
        {
            KeMenu();
            MulaiKampanye();
            presenter.PilihDunia("PRESENT");
            presenter.KembaliKePeta();

            Assert.AreEqual(TujuanScene.PetaWaktu, view.Terakhir);
            Assert.IsNull(presenter.Model.DuniaAktif);
        }

        [Test]
        public void ResetCepat_MembersihkanStateDariMana_Pun()
        {
            KeMenu();
            MulaiKampanye();
            presenter.PilihDunia("PRESENT");
            presenter.DuniaSelesai();
            presenter.ResetCepat();

            Assert.AreEqual(TujuanScene.MenuUtama, view.Terakhir);
            Assert.AreEqual(ModePermainan.Belum, presenter.Model.Mode);
            Assert.AreEqual(0, presenter.Model.DuniaSelesai.Count);
        }

        [Test]
        public void ResetCepat_SaatBoot_Diabaikan()
        {
            presenter.ResetCepat();

            Assert.AreEqual(0, view.Riwayat.Count);
        }

        [Test]
        public void KeMenuDariEnding_KembaliKeMenuBersih()
        {
            KeMenu();
            presenter.PilihMode(ModePermainan.Expo);
            presenter.IntroSelesai();
            presenter.DuniaSelesai();
            presenter.KeMenuDariEnding();

            Assert.AreEqual(TujuanScene.MenuUtama, view.Terakhir);
        }
    }
}
