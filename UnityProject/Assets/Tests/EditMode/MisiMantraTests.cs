using System.Collections.Generic;
using NUnit.Framework;
using TenseQuest.Model;
using TenseQuest.Presenter;

namespace TenseQuest.Tests
{
    public class MisiMantraTests
    {
        private class ViewPalsu : IMisiMantraView
        {
            public string Pesan, Bantuan, Kata;
            public int Papan, Pulih, Dialog;
            public HasilMantra Hasil;
            public void TampilkanDialog(MisiData misi, bool sudahPulih) => Dialog++;
            public void TampilkanPetunjuk(int nomor, string teks) { }
            public void TampilkanKristal(string kata, int terkumpul, int total) => Kata = kata;
            public void TampilkanPesan(string teks) => Pesan = teks;
            public void BukaPapan(MisiData misi, MantraData mantra, int nomor, int total) => Papan++;
            public void TampilkanHasil(HasilMantra hasil, int percobaan) => Hasil = hasil;
            public void TampilkanBantuan(string teks) => Bantuan = teks;
            public void MisiPulih(MisiData misi) => Pulih++;
            public void SegarkanTujuan() { }
        }

        private ViewPalsu view;
        private MisiMantraPresenter p;
        private List<CatatanLatihan> catatan;
        private static readonly string[] Benar = { "The", "bell", "is", "ringing", "." };

        [SetUp]
        public void Siapkan()
        {
            var daftar = new List<MantraData>();
            for (int i = 1; i <= 3; i++)
            {
                var m = new MantraData
                {
                    IdMantra = "S" + i, Urutan = i, Pola = "+", Jawaban = Benar, Efek = EfekWaktu.Sedang, BantuanId = "ingat to be",
                    Keping = new[] { "The", "bell", "is", "ringing", "rang", "was", "." }
                };
                m.Varian.Add(new VarianMantra { Token = new[] { "The", "bell", "rang", "." }, Tense = "simple_past", Efek = EfekWaktu.Lampau, AkibatId = "Lonceng tinggal bayangan." });
                daftar.Add(m);
            }

            view = new ViewPalsu();
            p = new MisiMantraPresenter(view, new MisiMantraModel(new MisiData { IdMisi = "M", Npc = "Maya", Tense = "present_continuous" }, daftar));
            catatan = new List<CatatanLatihan>();
            p.MantraBerhasil += catatan.Add;
        }

        private void Lengkapi()
        {
            // Urutan bebas: kristal, petunjuk, baru bicara.
            p.AmbilKristal(2);
            p.PeriksaPetunjuk(1);
            p.AmbilKristal(0);
            p.PeriksaPetunjuk(0);
            p.AmbilKristal(1);
            p.Bicara();
        }

        [Test]
        public void PapanTerbuka_HanyaSetelahSemuaLengkap()
        {
            p.PeriksaAnomali();
            StringAssert.Contains("Maya", view.Pesan);
            p.Bicara();
            p.PeriksaAnomali();
            StringAssert.Contains("0/2", view.Pesan);
            Assert.AreEqual(0, view.Papan);
            Assert.IsNull(p.Rapal(Benar), "mantra tidak bisa dirapal sebelum siap");

            Lengkapi();
            p.PeriksaAnomali();
            Assert.AreEqual(1, view.Papan);
        }

        [Test]
        public void Kristal_BerisiKataMantraPertama_TanpaTandaBaca()
        {
            Assert.AreEqual("The", p.Model.KataKristal(0));
            Assert.AreEqual("is", p.Model.KataKristal(2));
        }

        [Test]
        public void WaktuLain_MengubahDuniaBerbeda_TanpaMengulangDariAwal()
        {
            Lengkapi();
            p.PeriksaAnomali();
            HasilMantra h = p.Rapal(new[] { "The", "bell", "rang", "." });
            Assert.AreEqual(JenisHasil.WaktuLain, h.Jenis);
            Assert.AreEqual(EfekWaktu.Lampau, h.Efek);
            Assert.AreEqual("Lonceng tinggal bayangan.", h.PesanId);
            Assert.AreEqual(0, p.Model.IndeksMantra);
            Assert.IsEmpty(catatan);

            Assert.AreEqual(JenisHasil.Tepat, p.Rapal(Benar).Jenis);
            Assert.AreEqual(2, catatan[0].Percobaan);
            Assert.AreEqual(60, catatan[0].Skor);
        }

        [Test]
        public void BelumUtuh_MenunjukKepinganPertamaYangBerbeda()
        {
            Lengkapi();
            Assert.AreEqual(2, p.Rapal(new[] { "The", "bell", "was", "ringing", "." }).IndeksSalah);
            StringAssert.Contains("was", view.Hasil.PesanId);
            StringAssert.Contains("belum selesai", p.Rapal(new[] { "The", "bell" }).PesanId);
            StringAssert.Contains("terlalu banyak", p.Rapal(new[] { "The", "bell", "is", "ringing", ".", "was" }).PesanId);
            StringAssert.Contains("Pilih kepingan", p.Rapal(new string[0]).PesanId);
        }

        [Test]
        public void TigaMantra_MemulihkanMisiSekali_DanBantuanTercatat()
        {
            int pulih = 0;
            p.Pulih += _ => pulih++;
            Lengkapi();
            p.PeriksaAnomali();
            for (int i = 0; i < 3; i++)
            {
                if (i == 1) p.MintaBantuan();
                p.Rapal(Benar);
                p.Lanjut();
            }

            Assert.AreEqual("ingat to be", view.Bantuan);
            Assert.AreEqual(new[] { 100, 60, 100 }, catatan.ConvertAll(c => c.Skor).ToArray());
            Assert.AreEqual(3, view.Papan);
            p.Lanjut();
            p.PeriksaAnomali();
            Assert.AreEqual(1, pulih);
            Assert.AreEqual(1, view.Pulih);
            StringAssert.Contains("sudah pulih", view.Pesan);
        }

        [Test]
        public void Tantangan_SalahBolehDicobaLagi_DanSelesaiSetelahSemuaBenar()
        {
            var soal = new List<SoalData>
            {
                new SoalData { Tense = "simple_past", KalimatSoal = "She ___ home.", JawabanBenar = "walked" },
                new SoalData { Tense = "simple_past", KalimatSoal = "He ___ it.", JawabanBenar = "did not see" }
            };
            var t = new TantanganPresenter(soal);
            var hasil = new List<CatatanLatihan>();
            t.SoalBenar += hasil.Add;
            Assert.IsFalse(t.Jawab("walks"));
            Assert.IsTrue(t.Jawab("walked"));
            Assert.IsTrue(t.Jawab("did not see"));
            Assert.IsTrue(t.Selesai);
            Assert.AreEqual(2, hasil[0].Percobaan);
            Assert.AreEqual("-", hasil[1].Pola);
            Assert.IsFalse(t.Jawab("apa saja"));
        }
    }

    public class RaporDanFisikaTests
    {
        private static CatatanLatihan C(string t, int n, bool b = false) => new CatatanLatihan { Tense = t, Pola = "+", Percobaan = n, PakaiBantuan = b };

        [Test]
        public void Rapor_MembandingkanLatihanAwalDanAkhir()
        {
            RaporTense r = RaporTense.Bangun(new[] { C("simple_past", 4), C("simple_past", 3), C("simple_past", 1), C("simple_past", 1), C("simple_future", 1) });
            BarisRapor past = r.Baris.Find(b => b.Tense == "simple_past");
            Assert.AreEqual(16, r.Baris.Count);
            Assert.AreEqual(30, past.SkorAwal);
            Assert.AreEqual(100, past.SkorAkhir);
            Assert.AreEqual(70, past.Perubahan);
            Assert.AreEqual(TingkatKuasa.Mahir, past.Kuasa);
            Assert.AreEqual(0, r.Baris.Find(b => b.Tense == "simple_future").Perubahan, "satu latihan belum bisa menunjukkan perubahan");
            Assert.AreEqual(TingkatKuasa.BelumDicoba, r.Baris[0].Kuasa);
            Assert.AreEqual(60, r.PersenBenarPertama);
            Assert.AreEqual(17, r.KeCsv().Trim().Split('\n').Length);
        }

        [Test]
        public void Catatan_TeksRusakDiabaikan()
        {
            Assert.IsTrue(CatatanLatihan.DariTeks(C("simple_past", 2, true).KeTeks(), out CatatanLatihan c));
            Assert.IsTrue(c.PakaiBantuan);
            foreach (string s in new[] { null, "", "a:b", "ngawur:+:1:0", "simple_past:+:0:0", "simple_past:+:x:0" })
            {
                Assert.IsFalse(CatatanLatihan.DariTeks(s, out _));
            }
        }

        [Test]
        public void InfoTense_LabelLangkahDuel()
        {
            Assert.IsTrue(InfoTense.UraiLabel("Future Perfect [?]", out string kode, out string pola));
            Assert.AreEqual("future_perfect", kode);
            Assert.AreEqual("?", pola);
            Assert.IsFalse(InfoTense.UraiLabel("Ngawur", out _, out _));
            Assert.AreEqual("Past Future Perfect", InfoTense.Nama("past_future_perfect"));
        }

        [Test]
        public void Fisika_SesuaiRumus()
        {
            Assert.AreEqual(2.007, FisikaWaktu.PeriodeBandul(1), 0.001);
            Assert.AreEqual(0.5, FisikaWaktu.SudutBandul(0.5, 1, FisikaWaktu.PeriodeBandul(1)), 1e-6);
            Assert.AreEqual(0, FisikaWaktu.Ketinggian(4.9, 0, FisikaWaktu.WaktuJatuh(4.9)), 1e-9);
            double v = FisikaWaktu.KecepatanUntukTinggi(2);
            Assert.AreEqual(2, FisikaWaktu.Ketinggian(0, v, v / FisikaWaktu.G), 1e-9);
            Assert.AreEqual(-2, FisikaWaktu.SudutRodaPasangan(1, 16, 8), 1e-9);
            Assert.AreEqual(2, FisikaWaktu.Jarak(1, 2, 2), 1e-9);
            Assert.AreEqual(4, FisikaWaktu.Jarak(1, 2, 3), 1e-9);
            Assert.AreEqual(180, FisikaWaktu.Suhu(180, 25, 0.1, 0), 1e-9);
            Assert.AreEqual(25, FisikaWaktu.Suhu(180, 25, 0.1, 1000), 1e-6);
            double sudut = 0.05, w = 0;
            for (int i = 0; i < 1000; i++) sudut = FisikaWaktu.LangkahTumbang(sudut, ref w, 3, 0.02);
            Assert.AreEqual(System.Math.PI / 2, sudut, 1e-9);
        }
    }
}
