using System;
using NUnit.Framework;
using TenseQuest.Model;
using TenseQuest.Presenter;

namespace TenseQuest.Tests
{
    public class MissionPresenterTests
    {
        private class FakeMissionView : IMissionView
        {
            public string Petunjuk;
            public int Terkumpul;
            public string Pesan;
            public string Dialog;
            public bool Indonesia;
            public bool Terkunci;
            public int JumlahDialog;
            public int JumlahTutup;

            public void TampilkanPetunjuk(string teks, int terkumpul, int total)
            {
                Petunjuk = teks;
                Terkumpul = terkumpul;
            }

            public void TampilkanPesan(string pesan) => Pesan = pesan;

            public void TampilkanDialog(string namaNpc, string teks, bool bahasaIndonesia)
            {
                Dialog = teks;
                Indonesia = bahasaIndonesia;
                JumlahDialog++;
            }

            public MisiData Kartu;
            public int JumlahKartu;
            public int NomorSoal;
            public int TotalSoal;

            public void TampilkanKartu(MisiData misi)
            {
                Kartu = misi;
                JumlahKartu++;
            }

            public void TampilkanSoalSementara(int nomor, int total)
            {
                NomorSoal = nomor;
                TotalSoal = total;
            }

            public void TutupPanel() => JumlahTutup++;

            public void KunciGerak(bool terkunci) => Terkunci = terkunci;
        }

        private FakeMissionView view;
        private MissionPresenter presenter;

        [SetUp]
        public void Siapkan()
        {
            view = new FakeMissionView();
            var misi = new MisiData
            {
                IdMisi = "PRESENT_M1",
                Npc = "Master Hendra",
                DialogEn = "Hello",
                DialogId = "Halo",
                Petunjuk1 = "papan",
                Petunjuk2 = "lonceng"
            };
            presenter = new MissionPresenter(view, new MissionModel(misi));
        }

        private void KumpulkanDuaPetunjuk()
        {
            presenter.PeriksaPetunjuk(0);
            presenter.Tutup();
            presenter.PeriksaPetunjuk(1);
            presenter.Tutup();
        }

        [Test]
        public void PeriksaPetunjuk_MenampilkanTeksHitunganDanMengunciGerak()
        {
            presenter.PeriksaPetunjuk(1);

            Assert.AreEqual("lonceng", view.Petunjuk);
            Assert.AreEqual(1, view.Terkumpul);
            Assert.IsTrue(view.Terkunci);
            Assert.IsTrue(presenter.PanelTerbuka);
        }

        [Test]
        public void PetunjukYangSama_TidakDihitungDuaKali()
        {
            presenter.PeriksaPetunjuk(0);
            presenter.Tutup();
            presenter.PeriksaPetunjuk(0);

            Assert.AreEqual(1, view.Terkumpul);
        }

        [Test]
        public void SaatPanelTerbuka_InteraksiLainDiabaikan()
        {
            presenter.PeriksaPetunjuk(0);
            presenter.PeriksaPetunjuk(1);
            presenter.BicaraDenganNpc();

            Assert.AreEqual("papan", view.Petunjuk);
            Assert.AreEqual(1, presenter.PetunjukTerkumpul);
            Assert.IsNull(view.Pesan);
            Assert.IsNull(view.Dialog);
        }

        [Test]
        public void NpcSebelumDuaPetunjuk_HanyaMemberiPesan()
        {
            presenter.PeriksaPetunjuk(0);
            presenter.Tutup();
            presenter.BicaraDenganNpc();

            Assert.AreEqual(MissionPresenter.PesanPetunjukBelumLengkap, view.Pesan);
            Assert.IsNull(view.Dialog);
            Assert.IsTrue(view.Terkunci);
        }

        [Test]
        public void NpcSesudahDuaPetunjuk_MenampilkanDialogInggris()
        {
            KumpulkanDuaPetunjuk();
            presenter.BicaraDenganNpc();

            Assert.AreEqual("Hello", view.Dialog);
            Assert.IsFalse(view.Indonesia);
            Assert.IsTrue(view.Terkunci);
        }

        [Test]
        public void GantiBahasa_BolakBalik_DanKembaliInggrisSaatDibukaLagi()
        {
            KumpulkanDuaPetunjuk();
            presenter.BicaraDenganNpc();

            presenter.GantiBahasa();
            Assert.AreEqual("Halo", view.Dialog);
            presenter.GantiBahasa();
            Assert.AreEqual("Hello", view.Dialog);

            presenter.GantiBahasa();
            presenter.Tutup();
            presenter.BicaraDenganNpc();
            Assert.AreEqual("Hello", view.Dialog);
        }

        [Test]
        public void GantiBahasa_TanpaDialog_TidakBerbuatApaApa()
        {
            presenter.PeriksaPetunjuk(0);
            presenter.GantiBahasa();

            Assert.AreEqual(0, view.JumlahDialog);
        }

        [Test]
        public void Tutup_MembukaKunciGerak_HanyaSekali()
        {
            presenter.PeriksaPetunjuk(0);
            presenter.Tutup();
            presenter.Tutup();

            Assert.IsFalse(view.Terkunci);
            Assert.AreEqual(1, view.JumlahTutup);
            Assert.IsFalse(presenter.PanelTerbuka);
        }

        private void BukaDialog()
        {
            KumpulkanDuaPetunjuk();
            presenter.BicaraDenganNpc();
        }

        [Test]
        public void LanjutDariDialog_MenampilkanKartuDanTetapTerkunci()
        {
            BukaDialog();
            presenter.LanjutDariDialog();

            Assert.AreEqual("PRESENT_M1", view.Kartu.IdMisi);
            Assert.IsTrue(view.Terkunci);
            Assert.IsTrue(presenter.PanelTerbuka);
        }

        [Test]
        public void LanjutDariDialog_DiabaikanBilaBukanDialog()
        {
            presenter.LanjutDariDialog();
            presenter.PeriksaPetunjuk(0);
            presenter.LanjutDariDialog();

            Assert.AreEqual(0, view.JumlahKartu);
        }

        [Test]
        public void MulaiStabilisasi_MasukSoalSatuDariTiga()
        {
            BukaDialog();
            presenter.LanjutDariDialog();
            presenter.MulaiStabilisasi();

            Assert.AreEqual(1, view.NomorSoal);
            Assert.AreEqual(3, view.TotalSoal);
            Assert.IsTrue(view.Terkunci);

            presenter.Tutup();
            Assert.IsFalse(view.Terkunci);
        }

        [Test]
        public void MulaiStabilisasi_TanpaKartu_Diabaikan()
        {
            presenter.MulaiStabilisasi();
            BukaDialog();
            presenter.MulaiStabilisasi();

            Assert.AreEqual(0, view.NomorSoal);
        }

        [Test]
        public void SaatKartuTerbuka_InteraksiDanGantiBahasaDiabaikan()
        {
            BukaDialog();
            presenter.LanjutDariDialog();
            int dialog = view.JumlahDialog;

            presenter.BicaraDenganNpc();
            presenter.PeriksaPetunjuk(0);
            presenter.GantiBahasa();

            Assert.AreEqual(dialog, view.JumlahDialog);
            Assert.AreEqual(1, view.JumlahKartu);
        }

        [Test]
        public void IndeksPetunjukSalah_Melempar()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => presenter.PeriksaPetunjuk(2));
        }
    }
}
