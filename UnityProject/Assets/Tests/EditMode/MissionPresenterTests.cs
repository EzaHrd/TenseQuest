using System;
using System.Collections.Generic;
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
            public string KalimatSoal;
            public string[] Opsi;
            public bool SusunKata;
            public int JumlahSoalTampil;
            public List<int> Slot = new List<int>();
            public string UmpanBalik;
            public int JumlahUmpanBalik;
            public string Bantuan;
            public bool BantuanTampil;
            public bool MisiSelesai;

            public void TampilkanKartu(MisiData misi)
            {
                Kartu = misi;
                JumlahKartu++;
            }

            public void TampilkanSoalPilihanGanda(int nomor, int total, string kalimat, string[] opsi)
            {
                MulaiSoal(nomor, total, kalimat, opsi, false);
            }

            public void TampilkanSoalSusunKata(int nomor, int total, string kalimat, string[] keping)
            {
                MulaiSoal(nomor, total, kalimat, keping, true);
            }

            private void MulaiSoal(int nomor, int total, string kalimat, string[] opsi, bool susun)
            {
                NomorSoal = nomor;
                TotalSoal = total;
                KalimatSoal = kalimat;
                Opsi = opsi;
                SusunKata = susun;
                Slot = new List<int>();
                UmpanBalik = null;
                BantuanTampil = false;
                JumlahSoalTampil++;
            }

            public void PerbaruiSlot(string[] keping, IReadOnlyList<int> kepingDiSlot)
            {
                Slot = new List<int>(kepingDiSlot);
            }

            public void TampilkanUmpanBalikSalah(string penjelasan)
            {
                UmpanBalik = penjelasan;
                JumlahUmpanBalik++;
            }

            public void TampilkanBantuan(string bantuan)
            {
                Bantuan = bantuan;
                BantuanTampil = true;
            }

            public void SembunyikanBantuan() => BantuanTampil = false;

            public int StabilityHasil;
            public string KartuHasil;
            public int StabilityHud = -1;
            public int JumlahPulih;
            public string KartuPulih;

            public void TampilkanMisiSelesai(int stabilityBaru, string namaKartuCodex)
            {
                MisiSelesai = true;
                StabilityHasil = stabilityBaru;
                KartuHasil = namaKartuCodex;
            }

            public void PerbaruiStability(int persen) => StabilityHud = persen;

            public void PulihkanZona(string namaKartuCodex)
            {
                JumlahPulih++;
                KartuPulih = namaKartuCodex;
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
                Tense = "simple_present",
                JudulKartu = "Judul Kartu",
                Npc = "Master Hendra",
                DialogEn = "Hello",
                DialogId = "Halo",
                Petunjuk1 = "papan",
                Petunjuk2 = "lonceng"
            };
            presenter = new MissionPresenter(view, new MissionModel(misi, BuatSoal()), new Random(1));
        }

        // Presenter memakai urutan daftar apa adanya; pengurutan lewat kolom urutan dilakukan KontenGame.SoalUntukMisi.
        private static List<SoalData> BuatSoal()
        {
            return new List<SoalData>
            {
                new SoalData
                {
                    IdSoal = "Q1", Urutan = 1, Tipe = TipeSoal.PilihanGanda, KalimatSoal = "Soal satu ___",
                    OpsiAtauToken = new[] { "opens", "is opening", "opened" }, JawabanBenar = "opens",
                    BantuanId = "bantu1", PenjelasanId = "jelas1"
                },
                new SoalData
                {
                    IdSoal = "Q2", Urutan = 2, Tipe = TipeSoal.PilihanGanda, KalimatSoal = "Soal dua ___",
                    OpsiAtauToken = new[] { "does not open", "is not opening", "did not open" }, JawabanBenar = "does not open",
                    BantuanId = "bantu2", PenjelasanId = "jelas2"
                },
                new SoalData
                {
                    IdSoal = "Q3", Urutan = 3, Tipe = TipeSoal.SusunKata, KalimatSoal = "Soal tiga",
                    OpsiAtauToken = new[] { "Does", "Do", "Is", "the town bell", "ring", "ringing" },
                    JawabanBenar = "Does the town bell ring", BantuanId = "bantu3", PenjelasanId = "jelas3"
                }
            };
        }

        private void MasukSoal()
        {
            BukaDialog();
            presenter.LanjutDariDialog();
            presenter.MulaiStabilisasi();
        }

        private void JawabPilihanGanda(string teks)
        {
            presenter.PilihOpsi(Array.IndexOf(view.Opsi, teks));
        }

        private void SusunJawabanBenarSoalTiga()
        {
            foreach (string kata in new[] { "Does", "the town bell", "ring" })
            {
                presenter.TaruhKeping(Array.IndexOf(view.Opsi, kata));
            }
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
        public void Dialog_TanpaPengaturan_MulaiDalamBahasaInggris()
        {
            BukaDialog();
            Assert.IsFalse(view.Indonesia);
            Assert.AreEqual("Hello", view.Dialog);
        }

        [Test]
        public void Dialog_PengaturanIndonesia_MulaiDalamBahasaIndonesia_DanTombolMasihBisaMenggantiBahasa()
        {
            presenter.BahasaBawaanIndonesia = () => true;
            BukaDialog();
            Assert.IsTrue(view.Indonesia);
            Assert.AreEqual("Halo", view.Dialog);

            presenter.GantiBahasa();
            Assert.AreEqual("Hello", view.Dialog);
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
            Assert.AreEqual("Soal satu ___", view.KalimatSoal);
            Assert.IsTrue(view.Terkunci);
        }

        [Test]
        public void Tutup_SaatSoalBerjalan_Diabaikan_AgarTidakMengulangDariSoalSatu()
        {
            MasukSoal();
            JawabPilihanGanda("opens");
            int tutupSebelum = view.JumlahTutup; // MasukSoal menutup panel petunjuk lebih dulu

            presenter.Tutup();

            Assert.IsTrue(view.Terkunci);
            Assert.IsTrue(presenter.PanelTerbuka);
            Assert.AreEqual(2, view.NomorSoal);
            Assert.AreEqual(tutupSebelum, view.JumlahTutup);
        }

        [Test]
        public void Opsi_DiacakTetapBerisiSemuaOpsi()
        {
            MasukSoal();

            CollectionAssert.AreEquivalent(new[] { "opens", "is opening", "opened" }, view.Opsi);
        }

        [Test]
        public void Opsi_BenarBenarDiacak_UrutanBerubahUntukSebagianSeed()
        {
            string[] asli = { "opens", "is opening", "opened" };
            bool pernahBerubah = false;
            for (int seed = 0; seed < 20 && !pernahBerubah; seed++)
            {
                var tampilan = new FakeMissionView();
                var p = new MissionPresenter(tampilan, new MissionModel(new MisiData { Petunjuk1 = "a", Petunjuk2 = "b" }, BuatSoal()), new Random(seed));
                p.PeriksaPetunjuk(0);
                p.Tutup();
                p.PeriksaPetunjuk(1);
                p.Tutup();
                p.BicaraDenganNpc();
                p.LanjutDariDialog();
                p.MulaiStabilisasi();
                pernahBerubah = string.Join("|", tampilan.Opsi) != string.Join("|", asli);
            }

            Assert.IsTrue(pernahBerubah);
        }

        private void TamatkanMisi()
        {
            MasukSoal();
            JawabPilihanGanda("opens");
            JawabPilihanGanda("does not open");
            SusunJawabanBenarSoalTiga();
            presenter.KirimJawaban();
        }

        [Test]
        public void Mulai_MenampilkanStabilityAwalNol()
        {
            presenter.Mulai();

            Assert.AreEqual(0, view.StabilityHud);
        }

        [Test]
        public void SoalTerakhirBenar_MenambahStability25DanMembukaCodex()
        {
            TamatkanMisi();

            Assert.AreEqual(25, presenter.Progres.Stability);
            Assert.AreEqual(25, view.StabilityHud);
            Assert.AreEqual(25, view.StabilityHasil);
            Assert.AreEqual("Judul Kartu", view.KartuHasil);
            Assert.IsTrue(presenter.Progres.KartuCodexTerbuka("simple_present"));
            Assert.IsTrue(presenter.Progres.MisiSudahSelesai("PRESENT_M1"));
        }

        [Test]
        public void ZonaBaruPulihSetelahPanelHasilDitutup()
        {
            TamatkanMisi();
            Assert.AreEqual(0, view.JumlahPulih);

            presenter.Tutup();

            Assert.AreEqual(1, view.JumlahPulih);
            Assert.AreEqual("Judul Kartu", view.KartuPulih);
            Assert.IsFalse(view.Terkunci);
        }

        [Test]
        public void InteraksiUlangDenganZonaPulih_TidakMenambahStabilityLagi()
        {
            TamatkanMisi();
            presenter.Tutup();

            presenter.BicaraDenganNpc();
            presenter.Tutup();
            presenter.BicaraDenganNpc();

            Assert.AreEqual(25, presenter.Progres.Stability);
            Assert.AreEqual(1, view.JumlahPulih);
            Assert.AreEqual(MissionPresenter.PesanMisiSudahSelesai, view.Pesan);
        }

        [Test]
        public void ProgresDipakaiBersama_MisiYangSudahPulihTidakDihitungLagi()
        {
            var bersama = new ProgresDuniaModel();
            bersama.CatatMisiSelesai(new MisiData { IdMisi = "PRESENT_M1", Tense = "simple_present" });
            var presenterBaru = new MissionPresenter(view, new MissionModel(new MisiData { IdMisi = "PRESENT_M1", Petunjuk1 = "a", Petunjuk2 = "b" }, BuatSoal()), new Random(1), bersama);
            presenterBaru.PeriksaPetunjuk(0);
            presenterBaru.Tutup();
            presenterBaru.PeriksaPetunjuk(1);
            presenterBaru.Tutup();

            presenterBaru.BicaraDenganNpc();

            Assert.AreEqual(MissionPresenter.PesanMisiSudahSelesai, view.Pesan);
            Assert.AreEqual(25, bersama.Stability);
        }

        [Test]
        public void MisiSudahSelesai_TidakBisaDimainkanLagiDanEventTidakDuaKali()
        {
            int selesai = 0;
            presenter.MisiSelesai += () => selesai++;
            MasukSoal();
            JawabPilihanGanda("opens");
            JawabPilihanGanda("does not open");
            SusunJawabanBenarSoalTiga();
            presenter.KirimJawaban();
            presenter.Tutup();
            int soalTampil = view.JumlahSoalTampil;

            presenter.BicaraDenganNpc();

            Assert.AreEqual(MissionPresenter.PesanMisiSudahSelesai, view.Pesan);
            presenter.Tutup();
            presenter.BicaraDenganNpc();
            presenter.LanjutDariDialog();
            presenter.MulaiStabilisasi();
            Assert.AreEqual(soalTampil, view.JumlahSoalTampil);
            Assert.AreEqual(1, selesai);
        }

        [Test]
        public void SoalBenar_MelaporkanPercobaanPertamaDanPercobaanUlang()
        {
            var hasil = new List<bool>();
            presenter.SoalBenar += hasil.Add;
            MasukSoal();

            JawabPilihanGanda("opens");
            JawabPilihanGanda("is not opening");
            JawabPilihanGanda("does not open");

            CollectionAssert.AreEqual(new[] { true, false }, hasil);
        }

        [Test]
        public void JawabanBenarSemua_MajuSoalSampaiSelesai()
        {
            int selesai = 0;
            presenter.MisiSelesai += () => selesai++;
            MasukSoal();

            JawabPilihanGanda("opens");
            Assert.AreEqual(2, view.NomorSoal);
            Assert.AreEqual("Soal dua ___", view.KalimatSoal);

            JawabPilihanGanda("does not open");
            Assert.AreEqual(3, view.NomorSoal);
            Assert.IsTrue(view.SusunKata);
            Assert.IsFalse(view.MisiSelesai);

            SusunJawabanBenarSoalTiga();
            presenter.KirimJawaban();

            Assert.IsTrue(view.MisiSelesai);
            Assert.AreEqual(1, selesai);
            Assert.AreEqual(0, view.JumlahUmpanBalik);
        }

        [Test]
        public void JawabanSalah_MenampilkanPenjelasan_SoalSamaTanpaResetDanTanpaAcakUlang()
        {
            MasukSoal();
            JawabPilihanGanda("opens");
            string[] urutan = (string[])view.Opsi.Clone();
            int soalTampil = view.JumlahSoalTampil;

            for (int i = 0; i < 4; i++)
            {
                JawabPilihanGanda("did not open");
            }

            Assert.AreEqual(4, view.JumlahUmpanBalik);
            Assert.AreEqual("jelas2", view.UmpanBalik);
            Assert.AreEqual(2, view.NomorSoal);
            Assert.AreEqual(soalTampil, view.JumlahSoalTampil);
            CollectionAssert.AreEqual(urutan, view.Opsi);
            Assert.IsFalse(view.MisiSelesai);

            JawabPilihanGanda("does not open");
            Assert.AreEqual(3, view.NomorSoal);
        }

        [Test]
        public void Bantuan_MenampilkanTeksTanpaMengacakUlangDanBisaDitutup()
        {
            MasukSoal();
            string[] urutan = (string[])view.Opsi.Clone();
            int soalTampil = view.JumlahSoalTampil;

            presenter.BukaBantuan();
            Assert.AreEqual("bantu1", view.Bantuan);
            Assert.IsTrue(view.BantuanTampil);

            presenter.TutupBantuan();
            presenter.BukaBantuan();
            presenter.TutupBantuan();

            Assert.IsFalse(view.BantuanTampil);
            Assert.AreEqual(soalTampil, view.JumlahSoalTampil);
            CollectionAssert.AreEqual(urutan, view.Opsi);
            Assert.AreEqual(0, view.JumlahUmpanBalik);

            JawabPilihanGanda("opens");
            Assert.AreEqual(2, view.NomorSoal);
            Assert.IsFalse(view.BantuanTampil);
        }

        [Test]
        public void SusunKata_KepinganMasukKeluarSlotDanTidakGandaDipilih()
        {
            MasukSoal();
            JawabPilihanGanda("opens");
            JawabPilihanGanda("does not open");

            int does = Array.IndexOf(view.Opsi, "Does");
            int bell = Array.IndexOf(view.Opsi, "the town bell");
            presenter.TaruhKeping(does);
            presenter.TaruhKeping(does);
            presenter.TaruhKeping(bell);
            CollectionAssert.AreEqual(new[] { does, bell }, view.Slot);

            presenter.AmbilKeping(0);
            CollectionAssert.AreEqual(new[] { bell }, view.Slot);
        }

        [Test]
        public void SusunKata_Salah_MengosongkanSlotDanSoalSama()
        {
            MasukSoal();
            JawabPilihanGanda("opens");
            JawabPilihanGanda("does not open");

            presenter.TaruhKeping(Array.IndexOf(view.Opsi, "Do"));
            presenter.TaruhKeping(Array.IndexOf(view.Opsi, "the town bell"));
            presenter.TaruhKeping(Array.IndexOf(view.Opsi, "ring"));
            presenter.KirimJawaban();

            Assert.AreEqual("jelas3", view.UmpanBalik);
            Assert.AreEqual(3, view.NomorSoal);
            Assert.IsEmpty(view.Slot);
            Assert.IsFalse(view.MisiSelesai);

            SusunJawabanBenarSoalTiga();
            presenter.KirimJawaban();
            Assert.IsTrue(view.MisiSelesai);
        }

        [Test]
        public void KirimJawaban_SlotKosong_Diabaikan()
        {
            MasukSoal();
            JawabPilihanGanda("opens");
            JawabPilihanGanda("does not open");

            presenter.KirimJawaban();

            Assert.AreEqual(0, view.JumlahUmpanBalik);
        }

        [Test]
        public void AksiSoal_DiluarFaseSoal_Diabaikan()
        {
            presenter.PilihOpsi(0);
            presenter.TaruhKeping(0);
            presenter.KirimJawaban();
            presenter.BukaBantuan();
            BukaDialog();
            presenter.PilihOpsi(0);

            Assert.AreEqual(0, view.JumlahSoalTampil);
            Assert.AreEqual(0, view.JumlahUmpanBalik);
            Assert.IsFalse(view.BantuanTampil);
        }

        [Test]
        public void AksiTipeSalah_Diabaikan()
        {
            MasukSoal();
            presenter.TaruhKeping(0);
            presenter.KirimJawaban();
            Assert.IsEmpty(view.Slot);

            JawabPilihanGanda("opens");
            JawabPilihanGanda("does not open");
            presenter.PilihOpsi(0);

            Assert.AreEqual(0, view.JumlahUmpanBalik);
            Assert.AreEqual(3, view.NomorSoal);
        }

        [Test]
        public void MisiTanpaSoal_MenampilkanPesanDanTidakMacet()
        {
            var tanpaSoal = new MissionPresenter(view, new MissionModel(new MisiData { Petunjuk1 = "a", Petunjuk2 = "b" }));
            tanpaSoal.PeriksaPetunjuk(0);
            tanpaSoal.Tutup();
            tanpaSoal.PeriksaPetunjuk(1);
            tanpaSoal.Tutup();
            tanpaSoal.BicaraDenganNpc();
            tanpaSoal.LanjutDariDialog();
            tanpaSoal.MulaiStabilisasi();

            Assert.AreEqual(MissionPresenter.PesanSoalKosong, view.Pesan);
            tanpaSoal.Tutup();
            Assert.IsFalse(view.Terkunci);
        }

        [Test]
        public void MulaiStabilisasi_TanpaKartu_Diabaikan()
        {
            presenter.MulaiStabilisasi();
            BukaDialog();
            presenter.MulaiStabilisasi();

            Assert.AreEqual(0, view.JumlahSoalTampil);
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
