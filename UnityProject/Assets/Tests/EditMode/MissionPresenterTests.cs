using System;
using System.Collections.Generic;
using System.Linq;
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

            public MisiData Kartu;
            public int JumlahKartu;

            public SoalData SoalTampil;
            public int NomorSoal;
            public int TotalSoal;
            public List<string> OpsiTampil = new List<string>();
            public List<int> IndeksTerpilih = new List<int>();
            public string BantuanTampil;
            public string UmpanBalikSalah;
            public int JumlahUmpanBalikSalah;

            public MisiData MisiSelesaiData;
            public int JumlahMisiSelesai;
            public int StabilitasSaatSelesai;
            public bool BaruPulihSaatSelesai;

            public bool VisualZonaPulih;
            public int HudStabilitas;
            public int HudJumlahCodex;
            public IReadOnlyList<MisiData> KartuCodexTampil;
            public int IndeksCodexTampil = -1;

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

            public void TampilkanKartu(MisiData misi)
            {
                Kartu = misi;
                JumlahKartu++;
            }

            public void TampilkanSoal(SoalData soal, int nomor, int total, IReadOnlyList<string> opsiTampil)
            {
                SoalTampil = soal;
                NomorSoal = nomor;
                TotalSoal = total;
                OpsiTampil = new List<string>(opsiTampil);
                IndeksTerpilih.Clear();
                BantuanTampil = null;
                UmpanBalikSalah = null;
            }

            public void PerbaruiSusunKata(IReadOnlyList<string> opsiTampil, IReadOnlyList<int> indeksTerpilih)
            {
                OpsiTampil = new List<string>(opsiTampil);
                IndeksTerpilih = new List<int>(indeksTerpilih);
            }

            public void TampilkanBantuan(string teksBantuan) => BantuanTampil = teksBantuan;

            public void TampilkanUmpanBalikSalah(string penjelasanId)
            {
                UmpanBalikSalah = penjelasanId;
                JumlahUmpanBalikSalah++;
            }

            public void TampilkanMisiSelesai(MisiData misi, int stabilitasDunia, bool baruPulih)
            {
                MisiSelesaiData = misi;
                StabilitasSaatSelesai = stabilitasDunia;
                BaruPulihSaatSelesai = baruPulih;
                JumlahMisiSelesai++;
            }

            public void AturVisualZonaPulih(bool pulih) => VisualZonaPulih = pulih;

            public void PerbaruiHudProgres(int stabilitasDunia, int jumlahCodexTerbuka)
            {
                HudStabilitas = stabilitasDunia;
                HudJumlahCodex = jumlahCodexTerbuka;
            }

            public void TampilkanCodex(IReadOnlyList<MisiData> kartuTerbuka, int indeksAktif)
            {
                KartuCodexTampil = kartuTerbuka;
                IndeksCodexTampil = indeksAktif;
            }

            public void TutupPanel() => JumlahTutup++;

            public void KunciGerak(bool terkunci) => Terkunci = terkunci;
        }

        private FakeMissionView view;
        private MisiData misiContoh;
        private List<SoalData> tigaSoalContoh;
        private WorldProgressModel progresDunia;
        private MissionPresenter presenter;

        [SetUp]
        public void Siapkan()
        {
            view = new FakeMissionView();
            misiContoh = new MisiData
            {
                IdMisi = "PRESENT_M1",
                IdDunia = "PRESENT",
                Tense = "simple_present",
                Zona = "Clockmaker's Workshop",
                Npc = "Master Hendra",
                DialogEn = "Hello",
                DialogId = "Halo",
                Petunjuk1 = "papan",
                Petunjuk2 = "lonceng",
                JudulKartu = "Simple Present"
            };

            tigaSoalContoh = new List<SoalData>
            {
                new SoalData
                {
                    IdSoal = "PRESENT_M1_Q1",
                    IdMisi = "PRESENT_M1",
                    Urutan = 1,
                    Tipe = TipeSoal.PilihanGanda,
                    Tense = "simple_present",
                    KalimatSoal = "Master Hendra ___ the workshop at 7:00 AM.",
                    OpsiAtauToken = new[] { "opens", "is opening", "opened", "has opened" },
                    JawabanBenar = "opens",
                    BantuanId = "Perhatikan jadwal rutin harian.",
                    PenjelasanId = "Jadwal tetap memakai Simple Present (opens)."
                },
                new SoalData
                {
                    IdSoal = "PRESENT_M1_Q2",
                    IdMisi = "PRESENT_M1",
                    Urutan = 2,
                    Tipe = TipeSoal.PilihanGanda,
                    Tense = "simple_present",
                    KalimatSoal = "The workshop ___ on Mondays.",
                    OpsiAtauToken = new[] { "does not open", "is not opening", "did not open" },
                    JawabanBenar = "does not open",
                    BantuanId = "Perhatikan kata on Mondays.",
                    PenjelasanId = "Kalimat negatif tunggal memakai does not open."
                },
                new SoalData
                {
                    IdSoal = "PRESENT_M1_Q3",
                    IdMisi = "PRESENT_M1",
                    Urutan = 3,
                    Tipe = TipeSoal.SusunKata,
                    Tense = "simple_present",
                    KalimatSoal = "___ every hour?",
                    OpsiAtauToken = new[] { "Does", "Do", "Is", "the town bell", "ring", "ringing" },
                    JawabanBenar = "Does the town bell ring",
                    BantuanId = "Letakkan kata bantu Does di depan subjek.",
                    PenjelasanId = "Pola tanya tunggal: Does + the town bell + ring."
                }
            };

            progresDunia = new WorldProgressModel();
            presenter = new MissionPresenter(view, new MissionModel(misiContoh, tigaSoalContoh), new Random(7), progresDunia);
            presenter.SinkronkanAwal();
        }

        private void KumpulkanDuaPetunjuk()
        {
            presenter.PeriksaPetunjuk(0);
            presenter.Tutup();
            presenter.PeriksaPetunjuk(1);
            presenter.Tutup();
        }

        private void BukaDialog()
        {
            KumpulkanDuaPetunjuk();
            presenter.BicaraDenganNpc();
        }

        private void MasukKeSoalPertama()
        {
            BukaDialog();
            presenter.LanjutDariDialog();
            presenter.MulaiStabilisasi();
        }

        private int CariIndeksOpsi(string teks)
        {
            int indeks = view.OpsiTampil.IndexOf(teks);
            Assert.GreaterOrEqual(indeks, 0, $"Opsi '{teks}' tidak ditemukan di OpsiTampil.");
            return indeks;
        }

        private void SelesaikanSemuaSoal()
        {
            MasukKeSoalPertama();
            presenter.PilihOpsi(CariIndeksOpsi("opens"));
            presenter.PilihOpsi(CariIndeksOpsi("does not open"));
            presenter.KlikKepinganKata(CariIndeksOpsi("Does"));
            presenter.KlikKepinganKata(CariIndeksOpsi("the town bell"));
            presenter.KlikKepinganKata(CariIndeksOpsi("ring"));
            presenter.KirimSusunKata();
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
        public void MulaiStabilisasi_MasukSoalSatuDariTiga_DanMengacakOpsi()
        {
            MasukKeSoalPertama();

            Assert.AreEqual(1, view.NomorSoal);
            Assert.AreEqual(3, view.TotalSoal);
            Assert.AreEqual("PRESENT_M1_Q1", view.SoalTampil.IdSoal);
            CollectionAssert.AreEquivalent(tigaSoalContoh[0].OpsiAtauToken, view.OpsiTampil);
            CollectionAssert.AreNotEqual(tigaSoalContoh[0].OpsiAtauToken, view.OpsiTampil);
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

        [Test]
        public void MintaBantuan_MenampilkanBantuanId_TanpaMengacakUlangPilihan()
        {
            MasukKeSoalPertama();
            string[] urutanSebelum = view.OpsiTampil.ToArray();

            presenter.MintaBantuan();

            Assert.AreEqual("Perhatikan jadwal rutin harian.", view.BantuanTampil);
            CollectionAssert.AreEqual(urutanSebelum, view.OpsiTampil);
        }

        [Test]
        public void PilihanGandaSalah_MenampilkanPenjelasanId_TanpaResetKeSoalSatu()
        {
            MasukKeSoalPertama();
            presenter.PilihOpsi(CariIndeksOpsi("opens"));

            Assert.AreEqual(2, view.NomorSoal);
            string[] urutanSoalDua = view.OpsiTampil.ToArray();

            presenter.PilihOpsi(CariIndeksOpsi("did not open"));

            Assert.AreEqual("Kalimat negatif tunggal memakai does not open.", view.UmpanBalikSalah);
            Assert.AreEqual(2, view.NomorSoal);
            CollectionAssert.AreEqual(urutanSoalDua, view.OpsiTampil);

            presenter.PilihOpsi(CariIndeksOpsi("does not open"));
            Assert.AreEqual(3, view.NomorSoal);
            Assert.AreEqual(TipeSoal.SusunKata, view.SoalTampil.Tipe);
        }

        [Test]
        public void SusunKata_KlikKepinganMasukKeluarSlot_DanMenyelesaikanMisi()
        {
            MasukKeSoalPertama();
            presenter.PilihOpsi(CariIndeksOpsi("opens"));
            presenter.PilihOpsi(CariIndeksOpsi("does not open"));

            Assert.AreEqual(3, view.NomorSoal);
            string[] urutanToken = view.OpsiTampil.ToArray();

            int idxDoes = CariIndeksOpsi("Does");
            int idxDo = CariIndeksOpsi("Do");
            int idxBell = CariIndeksOpsi("the town bell");
            int idxRing = CariIndeksOpsi("ring");

            presenter.KlikKepinganKata(idxDo);
            Assert.AreEqual(1, view.IndeksTerpilih.Count);
            presenter.KlikKepinganKata(idxDo);
            Assert.AreEqual(0, view.IndeksTerpilih.Count);

            presenter.KlikKepinganKata(idxBell);
            presenter.KlikKepinganKata(idxDoes);
            presenter.KirimSusunKata();

            Assert.AreEqual("Pola tanya tunggal: Does + the town bell + ring.", view.UmpanBalikSalah);
            Assert.AreEqual(3, view.NomorSoal);
            CollectionAssert.AreEqual(urutanToken, view.OpsiTampil);
            Assert.IsFalse(presenter.MisiSelesai);

            presenter.LepasSlotKata(0);
            Assert.AreEqual(1, view.IndeksTerpilih.Count);
            presenter.ResetSusunKata();
            Assert.AreEqual(0, view.IndeksTerpilih.Count);

            presenter.KlikKepinganKata(idxDoes);
            presenter.KlikKepinganKata(idxBell);
            presenter.KlikKepinganKata(idxRing);
            presenter.KirimSusunKata();

            Assert.IsTrue(presenter.MisiSelesai);
            Assert.AreEqual(1, view.JumlahMisiSelesai);
            Assert.AreEqual("PRESENT_M1", view.MisiSelesaiData.IdMisi);
            Assert.IsTrue(view.Terkunci);

            presenter.Tutup();
            Assert.IsFalse(view.Terkunci);
            Assert.IsFalse(presenter.PanelTerbuka);
        }

        [Test]
        public void AksiSoal_DenganTipeAtauIndeksTidakSesuai_AmanDanTerlindungi()
        {
            MasukKeSoalPertama();

            presenter.KlikKepinganKata(0);
            presenter.KirimSusunKata();
            Assert.AreEqual(1, view.NomorSoal);

            Assert.Throws<ArgumentOutOfRangeException>(() => presenter.PilihOpsi(-1));
            Assert.Throws<ArgumentOutOfRangeException>(() => presenter.PilihOpsi(99));
        }

        [Test]
        public void T07_MisiSelesai_MemulihkanVisualMenambahStabilitas25DanMembukaCodex()
        {
            Assert.IsFalse(view.VisualZonaPulih);
            Assert.AreEqual(0, presenter.StabilitasDunia);
            Assert.AreEqual(0, presenter.KartuCodexTerbuka.Count);

            SelesaikanSemuaSoal();

            Assert.IsTrue(view.VisualZonaPulih);
            Assert.IsTrue(view.BaruPulihSaatSelesai);
            Assert.AreEqual(25, presenter.StabilitasDunia);
            Assert.AreEqual(25, view.HudStabilitas);
            Assert.AreEqual(1, view.HudJumlahCodex);
            Assert.IsTrue(progresDunia.ApakahCodexTerbuka("simple_present"));

            presenter.Tutup();
            Assert.IsTrue(view.VisualZonaPulih);

            // Tekan Tab / tombol Codex -> membuka kartu Simple Present, lalu tekan lagi untuk menutup.
            presenter.ToggleCodex();
            Assert.IsTrue(view.Terkunci);
            Assert.AreEqual(0, view.IndeksCodexTampil);
            Assert.AreEqual("Simple Present", view.KartuCodexTampil[0].JudulKartu);

            presenter.ToggleCodex();
            Assert.IsFalse(view.Terkunci);
        }

        [Test]
        public void T07_MisiSudahPulih_TidakMenambahStabilitasDuaKali()
        {
            SelesaikanSemuaSoal();
            presenter.Tutup();

            // Bicara lagi dengan NPC setelah misi pulih -> hanya menampilkan status stabil tanpa mengulang soal / +25% lagi.
            presenter.BicaraDenganNpc();
            Assert.IsFalse(view.BaruPulihSaatSelesai);
            Assert.AreEqual(25, presenter.StabilitasDunia);
            presenter.Tutup();

            // Bahkan jika TandaiMisiPulih dipanggil ulang pada model progres yang sama, stabilitas tetap 25%.
            bool keduaKali = progresDunia.TandaiMisiPulih(misiContoh);
            Assert.IsFalse(keduaKali);
            Assert.AreEqual(25, progresDunia.AmbilStabilitas("PRESENT"));
            Assert.AreEqual(1, progresDunia.KartuCodexTerbuka.Count);
        }
    }
}
