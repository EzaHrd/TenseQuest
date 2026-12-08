using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TenseQuest.Data;
using TenseQuest.Model;
using TenseQuest.Presenter;
using UnityEngine;

namespace TenseQuest.Tests
{
    public class KalibrasiDanLaporanTests
    {
        private class ViewKalibrasi : IKalibrasiView
        {
            public int Nomor, Total;
            public bool Post;
            public string Kalimat;
            public string[] Pilihan;
            public bool Selesai;
            public int Skor;

            public void TampilkanSoal(int nomor, int total, bool postTest, string kalimat, string[] pilihan)
            {
                Nomor = nomor; Total = total; Post = postTest; Kalimat = kalimat; Pilihan = pilihan;
            }

            public void TampilkanSelesai(bool postTest, int skor, int total) { Selesai = true; Skor = skor; Total = total; Post = postTest; }
        }

        private class AlurPalsu : IAlurGameView
        {
            public List<TujuanScene> Riwayat = new List<TujuanScene>();
            public void PindahKe(TujuanScene tujuan) => Riwayat.Add(tujuan);
            public void TampilkanPesan(string pesan) { }
        }

        private static List<KalibrasiData> Soal()
        {
            var daftar = new List<KalibrasiData>();
            for (int i = 0; i < CodexModel.UrutanTense.Length; i++)
            {
                foreach (bool post in new[] { false, true })
                {
                    daftar.Add(new KalibrasiData
                    {
                        IdTes = (post ? "POST_Q" : "PRE_Q") + (i + 1), PostTest = post, Urutan = i + 1,
                        Tense = CodexModel.UrutanTense[i], KalimatSoal = "k" + i, Pilihan = new[] { "a", "b", "c", "d" }, JawabanBenar = 2
                    });
                }
            }

            return daftar;
        }

        // ---------- SesiKalibrasi & presenter ----------

        [Test]
        public void Sesi_HanyaMemuatSoalJenisItu_DanBerurutan()
        {
            var acak = Soal();
            acak.Reverse();
            var sesi = new SesiKalibrasi(acak, postTest: false);

            Assert.AreEqual(8, sesi.Jumlah);
            Assert.AreEqual(1, sesi.Aktif.Urutan);
            Assert.IsFalse(sesi.Aktif.PostTest);
        }

        [Test]
        public void Sesi_TanpaPercobaanUlang_SkorDanSelesai()
        {
            var sesi = new SesiKalibrasi(Soal(), false);
            for (int i = 0; i < 8; i++)
            {
                Assert.IsNotNull(sesi.Jawab(i % 2 == 0 ? 2 : 1));
            }

            Assert.IsTrue(sesi.Selesai);
            Assert.AreEqual(4, sesi.Skor);
            Assert.IsNull(sesi.Jawab(2)); // tidak bisa menjawab lagi
            Assert.AreEqual(4, sesi.Skor);
        }

        [Test]
        public void Sesi_PilihanTidakValid_Diabaikan()
        {
            var sesi = new SesiKalibrasi(Soal(), false);
            Assert.IsNull(sesi.Jawab(0));
            Assert.IsNull(sesi.Jawab(5));
            Assert.AreEqual(0, sesi.Indeks);
        }

        [Test]
        public void Presenter_MencatatPerTense_DanMemberitahuSelesai_TanpaMembocorkanKunci()
        {
            var view = new ViewKalibrasi();
            var hasil = new HasilKalibrasi();
            var p = new KalibrasiPresenter(view, Soal(), hasil);
            bool? post = null;
            p.TesSelesai += x => post = x;

            p.Mulai(false);
            Assert.AreEqual(1, view.Nomor);
            Assert.AreEqual(8, view.Total);
            for (int i = 0; i < 8; i++) p.Jawab(i < 3 ? 2 : 4);

            Assert.IsTrue(view.Selesai);
            Assert.AreEqual(3, view.Skor);
            Assert.AreEqual(false, post);
            Assert.IsTrue(hasil.PreSelesai);
            Assert.IsFalse(hasil.PostSelesai);
            Assert.AreEqual(3, hasil.Skor(false));
            Assert.IsTrue(hasil.Pre["simple_present"]);
            Assert.IsFalse(hasil.Pre["past_perfect_continuous"]);
            Assert.IsFalse(p.Berjalan);
        }

        [Test]
        public void Presenter_PostTest_MencatatKeSisiPost()
        {
            var hasil = new HasilKalibrasi();
            var p = new KalibrasiPresenter(new ViewKalibrasi(), Soal(), hasil);
            p.Mulai(true);
            for (int i = 0; i < 8; i++) p.Jawab(2);

            Assert.AreEqual(8, hasil.Skor(true));
            Assert.IsTrue(hasil.PostSelesai);
            Assert.AreEqual(0, hasil.Skor(false));
        }

        [Test]
        public void Presenter_JawabSetelahSelesai_Diabaikan()
        {
            var hasil = new HasilKalibrasi();
            var p = new KalibrasiPresenter(new ViewKalibrasi(), Soal(), hasil);
            p.Mulai(false);
            for (int i = 0; i < 8; i++) p.Jawab(2);
            p.Jawab(1);

            Assert.AreEqual(8, hasil.Skor(false));
        }

        // ---------- HasilKalibrasi & save ----------

        [Test]
        public void HasilKalibrasi_SerialisasiDanPulihkan_BolakBalik()
        {
            var a = new HasilKalibrasi();
            a.Catat(false, "simple_past", true);
            a.Catat(false, "past_perfect", false);
            a.Catat(true, "simple_past", true);
            a.PreSelesai = true;

            var b = new HasilKalibrasi();
            b.Pulihkan(false, a.Serialisasi(false), a.PreSelesai);
            b.Pulihkan(true, a.Serialisasi(true), a.PostSelesai);

            Assert.IsTrue(b.Pre["simple_past"]);
            Assert.IsFalse(b.Pre["past_perfect"]);
            Assert.IsTrue(b.Post["simple_past"]);
            Assert.IsTrue(b.PreSelesai);
            Assert.IsFalse(b.PostSelesai);
        }

        [Test]
        public void HasilKalibrasi_PulihkanMengabaikanBarisRusak()
        {
            var h = new HasilKalibrasi();
            h.Pulihkan(false, new[] { "simple_past:1", "rusak", ":1", "x:2", "", null, "present_perfect:0" }, true);

            Assert.AreEqual(2, h.Pre.Count);
            Assert.IsTrue(h.Pre["simple_past"]);
            Assert.IsFalse(h.Pre["present_perfect"]);
        }

        // ---------- MasteryReport ----------

        [Test]
        public void Laporan_MembandingkanPrePostPerTense()
        {
            var h = new HasilKalibrasi();
            h.Catat(false, "simple_present", false); h.Catat(true, "simple_present", true);   // naik
            h.Catat(false, "simple_past", true); h.Catat(true, "simple_past", true);           // tetap
            h.Catat(false, "past_perfect", true); h.Catat(true, "past_perfect", false);         // turun
            h.Catat(false, "present_perfect", true);                                           // post hilang

            var laporan = MasteryReport.Bangun(h, new ProgresKampanyeModel());

            Assert.AreEqual(8, laporan.Baris.Count);
            Assert.AreEqual(PerubahanTense.Naik, laporan.Baris.First(b => b.Tense == "simple_present").Perubahan);
            Assert.AreEqual(PerubahanTense.Tetap, laporan.Baris.First(b => b.Tense == "simple_past").Perubahan);
            Assert.AreEqual(PerubahanTense.Turun, laporan.Baris.First(b => b.Tense == "past_perfect").Perubahan);
            Assert.AreEqual(PerubahanTense.BelumLengkap, laporan.Baris.First(b => b.Tense == "present_perfect").Perubahan);
            Assert.AreEqual(3, laporan.SkorPre);
            Assert.AreEqual(2, laporan.SkorPost);
            Assert.AreEqual(-1, laporan.Peningkatan);
        }

        [Test]
        public void LaporanCsv_AnonimDanLengkap()
        {
            var progres = new ProgresKampanyeModel();
            progres.CatatSoalMisi(true);
            progres.DapatKristal("PRESENT");
            progres.Kalibrasi.Catat(false, "simple_present", false);
            progres.Kalibrasi.Catat(true, "simple_present", true);

            string csv = MasteryReport.Bangun(progres.Kalibrasi, progres).KeCsv();
            string[] baris = csv.Split('\n');

            Assert.AreEqual("tense,pre_test,post_test,perubahan", baris[0]);
            StringAssert.Contains("simple_present,salah,benar,Naik", csv);
            StringAssert.Contains("total,0,1,+1", csv);
            StringAssert.Contains("xp,10", csv);
            StringAssert.Contains("kristal,1", csv);
            StringAssert.DoesNotContain("@", csv);
            Assert.AreEqual(8 + 1 + 4 + 1, baris.Length); // header + 8 tense + total/xp/rank/kristal + baris kosong akhir
        }

        // ---------- AturanMode & alur ----------

        [Test]
        public void AturanMode_ExpoTanpaTesDanSave_KampanyeDenganKeduanya()
        {
            Assert.IsFalse(AturanMode.PakaiPreDanPostTest(ModePermainan.Expo));
            Assert.IsFalse(AturanMode.SimpanKemajuan(ModePermainan.Expo));
            Assert.IsFalse(AturanMode.PakaiPetaWaktu(ModePermainan.Expo));
            Assert.IsTrue(AturanMode.MulaiDariKosong(ModePermainan.Expo));
            Assert.IsTrue(AturanMode.PakaiPreDanPostTest(ModePermainan.Kampanye));
            Assert.IsTrue(AturanMode.SimpanKemajuan(ModePermainan.Kampanye));
            Assert.IsTrue(AturanMode.TampilkanLaporan(ModePermainan.Kampanye));
            Assert.IsFalse(AturanMode.MulaiDariKosong(ModePermainan.Kampanye));
        }

        private static AlurGamePresenter BuatAlur(out AlurPalsu view, out AlurGameModel model)
        {
            view = new AlurPalsu();
            model = new AlurGameModel();
            var dunia = new List<DuniaData>
            {
                new DuniaData { IdDunia = "PRESENT", BisaDimainkan = true },
                new DuniaData { IdDunia = "PAST", BisaDimainkan = true }
            };
            var alur = new AlurGamePresenter(view, model, dunia);
            alur.BootSelesai();
            return alur;
        }

        [Test]
        public void Kampanye_BaruMulaiDariPreTestDiIntro_LaluPetaWaktu()
        {
            AlurGamePresenter alur = BuatAlur(out AlurPalsu view, out AlurGameModel model);
            alur.PilihMode(ModePermainan.Kampanye);
            Assert.AreEqual(TujuanScene.Intro, view.Riwayat.Last());

            alur.KalibrasiSelesai();
            Assert.AreEqual(TujuanScene.PetaWaktu, view.Riwayat.Last());
            Assert.IsTrue(model.PreTestSelesai);
        }

        [Test]
        public void Kampanye_SaveDenganPreTestSelesai_LangsungKePetaWaktu()
        {
            AlurGamePresenter alur = BuatAlur(out AlurPalsu view, out AlurGameModel model);
            alur.ModeDipilih += mode => model.PreTestSelesai = true; // View memulihkan dari save
            alur.PilihMode(ModePermainan.Kampanye);

            Assert.AreEqual(TujuanScene.PetaWaktu, view.Riwayat.Last());
        }

        [Test]
        public void Expo_TanpaPreTest_KalibrasiSelesaiDiabaikan()
        {
            AlurGamePresenter alur = BuatAlur(out AlurPalsu view, out _);
            alur.PilihMode(ModePermainan.Expo);
            int sebelum = view.Riwayat.Count;
            alur.KalibrasiSelesai();

            Assert.AreEqual(TujuanScene.Intro, view.Riwayat.Last());
            Assert.AreEqual(sebelum, view.Riwayat.Count);
        }

        [Test]
        public void ModeDipilih_TerpicuSebelumPindahScene_DenganModeYangBenar()
        {
            AlurGamePresenter alur = BuatAlur(out AlurPalsu view, out _);
            ModePermainan? diterima = null;
            int riwayatSaatEvent = -1;
            alur.ModeDipilih += m => { diterima = m; riwayatSaatEvent = view.Riwayat.Count; };
            alur.PilihMode(ModePermainan.Expo);

            Assert.AreEqual(ModePermainan.Expo, diterima);
            Assert.AreEqual(1, riwayatSaatEvent); // baru MenuUtama; Intro belum dimuat
        }

        // ---------- Konten CSV asli ----------

        [Test]
        public void CsvKalibrasiAsli_DelapanPreDelapanPost_SatuPerTense_Paralel()
        {
            HasilMuat hasil = KontenLoader.Muat(Application.streamingAssetsPath);
            Assert.IsTrue(hasil.Berhasil, string.Join("\n", hasil.Galat));
            var kal = hasil.Konten.Kalibrasi;

            foreach (bool post in new[] { false, true })
            {
                var jenis = kal.Where(k => k.PostTest == post).OrderBy(k => k.Urutan).ToList();
                Assert.AreEqual(8, jenis.Count, post ? "POST" : "PRE");
                CollectionAssert.AreEqual(CodexModel.UrutanTense, jenis.Select(k => k.Tense).ToArray(), post ? "POST" : "PRE");
            }

            for (int i = 0; i < 8; i++)
            {
                string pre = kal.First(k => !k.PostTest && k.Urutan == i + 1).KalimatSoal;
                string post = kal.First(k => k.PostTest && k.Urutan == i + 1).KalimatSoal;
                Assert.AreNotEqual(pre, post, "kalimat Pre dan Post harus berbeda (urutan " + (i + 1) + ")");
            }
        }
    }
}
