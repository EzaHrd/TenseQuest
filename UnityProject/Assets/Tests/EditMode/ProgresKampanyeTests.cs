using System;
using System.Collections.Generic;
using NUnit.Framework;
using TenseQuest.Model;
using TenseQuest.Presenter;

namespace TenseQuest.Tests
{
    public class ProgresKampanyeTests
    {
        private class FakeBerkas : IPenyimpananBerkas
        {
            public string Isi;
            public bool GagalTulis;
            public bool GagalBaca;

            public string Baca()
            {
                if (GagalBaca) throw new Exception("io");
                return Isi;
            }

            public void Tulis(string isi)
            {
                if (GagalTulis) throw new Exception("io");
                Isi = isi;
            }
        }

        // Kodek uji: format sederhana, "RUSAK" tidak bisa didekode.
        private class FakeKodek : IKodekJson
        {
            public SaveData Terakhir;

            public string Encode(SaveData data)
            {
                Terakhir = data;
                return "ok";
            }

            public SaveData Decode(string json) => json == "ok" ? Terakhir : null;
        }

        [Test]
        public void SoalPertamaBenar_MenambahXp10()
        {
            var m = new ProgresKampanyeModel();
            m.CatatSoalMisi(true);
            Assert.AreEqual(10, m.Xp);
        }

        [Test]
        public void SoalBenarSetelahSalah_TanpaXp()
        {
            var m = new ProgresKampanyeModel();
            m.CatatSoalMisi(false);
            Assert.AreEqual(0, m.Xp);
            Assert.AreEqual(1, m.JawabanBenar);
        }

        [Test]
        public void LangkahDuel_BonusComboBertingkatDanDibatasi()
        {
            var m = new ProgresKampanyeModel();
            m.CatatLangkahDuel(true, 1);
            Assert.AreEqual(15, m.Xp);
            m.CatatLangkahDuel(true, 3);
            Assert.AreEqual(15 + 25, m.Xp);
            m.CatatLangkahDuel(true, 50);
            Assert.AreEqual(15 + 25 + 35, m.Xp);
        }

        [TestCase(10, 10, RankAkhir.S)]
        [TestCase(9, 10, RankAkhir.S)]
        [TestCase(8, 10, RankAkhir.A)]
        [TestCase(6, 10, RankAkhir.B)]
        [TestCase(5, 10, RankAkhir.B)]
        [TestCase(4, 10, RankAkhir.C)]
        public void Rank_DariPersenBenarPertama(int pertama, int total, RankAkhir harapan)
        {
            var m = new ProgresKampanyeModel();
            for (int i = 0; i < total; i++)
            {
                m.CatatSoalMisi(i < pertama);
            }

            Assert.AreEqual(harapan, m.Rank);
        }

        [Test]
        public void TanpaJawaban_RankC_PersenNol()
        {
            var m = new ProgresKampanyeModel();
            Assert.AreEqual(0f, m.PersenBenarPertama);
            Assert.AreEqual(RankAkhir.C, m.Rank);
        }

        [Test]
        public void Kristal_TidakDobel()
        {
            var m = new ProgresKampanyeModel();
            Assert.IsTrue(m.DapatKristal("PRESENT"));
            Assert.IsFalse(m.DapatKristal("PRESENT"));
            Assert.IsFalse(m.DapatKristal(""));
            Assert.AreEqual(1, m.Kristal.Count);
        }

        [Test]
        public void Pulihkan_MembatasiNilaiAneh()
        {
            var m = new ProgresKampanyeModel();
            m.Pulihkan(-5, 3, 99, new[] { "PAST", "", null });
            Assert.AreEqual(0, m.Xp);
            Assert.AreEqual(3, m.BenarPercobaanPertama);
            Assert.AreEqual(1, m.Kristal.Count);
        }

        [Test]
        public void SimpanLaluMuat_MengembalikanKemajuan()
        {
            var berkas = new FakeBerkas();
            var kodek = new FakeKodek();
            var simpan = new PenyimpananProgres(berkas, kodek) { PengaturanAudio = "Musik=0.5", Bahasa = "EN" };
            var k = new ProgresKampanyeModel();
            k.CatatSoalMisi(true);
            k.DapatKristal("PRESENT");
            simpan.Simpan(k, new ProgresDuniaModel(), new List<string> { "PRESENT_M1" });

            var baru = new ProgresKampanyeModel();
            var muat = new PenyimpananProgres(berkas, kodek);
            Assert.AreEqual(HasilMuatSave.Berhasil, muat.Muat(baru, out SaveData data));
            Assert.AreEqual(10, baru.Xp);
            Assert.IsTrue(baru.PunyaKristal("PRESENT"));
            Assert.AreEqual("Musik=0.5", muat.PengaturanAudio);
            Assert.AreEqual("EN", muat.Bahasa);
            CollectionAssert.AreEqual(new[] { "PRESENT_M1" }, data.misiSelesai);
        }

        [Test]
        public void BerkasHilang_TidakAdaSave()
        {
            var s = new PenyimpananProgres(new FakeBerkas(), new FakeKodek());
            Assert.AreEqual(HasilMuatSave.TidakAdaSave, s.Muat(new ProgresKampanyeModel(), out _));
        }

        [Test]
        public void BerkasRusak_TidakMelempar()
        {
            var s = new PenyimpananProgres(new FakeBerkas { Isi = "{{sampah" }, new FakeKodek());
            Assert.AreEqual(HasilMuatSave.Rusak, s.Muat(new ProgresKampanyeModel(), out SaveData d));
            Assert.IsNull(d);
        }

        [Test]
        public void BerkasKosong_Rusak()
        {
            var s = new PenyimpananProgres(new FakeBerkas { Isi = "  " }, new FakeKodek());
            Assert.AreEqual(HasilMuatSave.Rusak, s.Muat(new ProgresKampanyeModel(), out _));
        }

        [Test]
        public void SimpanLaluMuat_MembawaCatatanLatihanDanKoleksi()
        {
            var berkas = new FakeBerkas();
            var kodek = new FakeKodek();
            var k = new ProgresKampanyeModel { Kostum = "merah", Jejak = "daun", IntroSudah = true };
            k.CatatLatihan(new CatatanLatihan { Tense = "simple_past", Pola = "?", Percobaan = 2, PakaiBantuan = true });
            k.AmbilPecahan("PRESENT_P1");
            k.Tantangan.Add("PRESENT_M1");
            k.Teleport.Add("PRESENT:ALTAR");
            new PenyimpananProgres(berkas, kodek).Simpan(k, new ProgresDuniaModel(), new List<string>());

            var baru = new ProgresKampanyeModel();
            new PenyimpananProgres(berkas, kodek).Muat(baru, out _);

            Assert.AreEqual(1, baru.Catatan.Count);
            Assert.AreEqual("simple_past", baru.Catatan[0].Tense);
            Assert.AreEqual(60, baru.Catatan[0].Skor);
            Assert.AreEqual("merah", baru.Kostum);
            Assert.AreEqual("daun", baru.Jejak);
            Assert.IsTrue(baru.IntroSudah);
            CollectionAssert.Contains(baru.Pecahan, "PRESENT_P1");
            CollectionAssert.Contains(baru.Tantangan, "PRESENT_M1");
            CollectionAssert.Contains(baru.Teleport, "PRESENT:ALTAR");
        }

        [Test]
        public void Pecahan_XpHanyaSekali_DanKosmetikMengikutiSyarat()
        {
            var k = new ProgresKampanyeModel();
            Assert.IsTrue(k.AmbilPecahan("A"));
            int xp = k.Xp;
            Assert.IsFalse(k.AmbilPecahan("A"));
            Assert.AreEqual(xp, k.Xp);
            Assert.IsTrue(Kosmetik.Terbuka(Kosmetik.Cari("biru"), k));
            Assert.IsFalse(Kosmetik.Terbuka(Kosmetik.Cari("hijau"), k));
            foreach (string id in new[] { "B", "C", "D" }) k.AmbilPecahan(id);
            Assert.IsTrue(Kosmetik.Terbuka(Kosmetik.Cari("hijau"), k));
        }

        [Test]
        public void GagalBacaDanGagalTulis_TidakMelempar()
        {
            var berkas = new FakeBerkas { GagalBaca = true, GagalTulis = true };
            var s = new PenyimpananProgres(berkas, new FakeKodek());
            Assert.AreEqual(HasilMuatSave.Rusak, s.Muat(new ProgresKampanyeModel(), out _));
            Assert.DoesNotThrow(() => s.Simpan(new ProgresKampanyeModel(), new ProgresDuniaModel(), new List<string>()));
        }

        [Test]
        public void VersiSkemaLebihBaru_DitolakTanpaMengubahProgres()
        {
            var kodek = new FakeKodek { Terakhir = new SaveData { versiSkema = 99, xp = 500 } };
            var s = new PenyimpananProgres(new FakeBerkas { Isi = "ok" }, kodek);
            var k = new ProgresKampanyeModel();
            Assert.AreEqual(HasilMuatSave.VersiBaru, s.Muat(k, out _));
            Assert.AreEqual(0, k.Xp);
        }
    }
}
