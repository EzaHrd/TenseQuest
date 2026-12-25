using NUnit.Framework;
using TenseQuest.Model;

namespace TenseQuest.Tests
{
    public class PengaturanGameTests
    {
        [Test]
        public void Bawaan_PenuhNormalIndonesia()
        {
            var m = new PengaturanGameModel();
            Assert.IsTrue(m.LayarPenuh);
            Assert.AreEqual(KecepatanTeks.Normal, m.Teks);
            Assert.IsTrue(m.DialogBahasaIndonesia);
            Assert.AreEqual(1920, m.ResolusiDipilih.Lebar);
        }

        [Test]
        public void SerialisasiLalu_Muat_MengembalikanNilaiSama()
        {
            var a = new PengaturanGameModel { LayarPenuh = false, Teks = KecepatanTeks.Cepat, Bahasa = BahasaDialog.Inggris };
            a.AturResolusi(2);
            var b = new PengaturanGameModel();
            b.Muat(a.Serialisasi());
            Assert.IsFalse(b.LayarPenuh);
            Assert.AreEqual(KecepatanTeks.Cepat, b.Teks);
            Assert.AreEqual(BahasaDialog.Inggris, b.Bahasa);
            Assert.AreEqual(1366, b.ResolusiDipilih.Lebar);
        }

        [Test]
        public void Guncangan_BisaDikurangiLaluDimatikan_DanTersimpan()
        {
            var m = new PengaturanGameModel();
            Assert.AreEqual(1f, m.KuatGuncangan);
            m.GerakBerikut();
            Assert.IsTrue(m.KurangiGerak);
            Assert.Greater(m.KuatGuncangan, 0f);
            m.GerakBerikut();
            Assert.AreEqual(0f, m.KuatGuncangan);
            var b = new PengaturanGameModel();
            b.Muat(m.Serialisasi());
            Assert.AreEqual(2, b.TingkatGerak);
            b.GerakBerikut();
            Assert.IsFalse(b.KurangiGerak);
        }

        [TestCase("")]
        [TestCase("sampah")]
        [TestCase("teks=Ngawur;res=999;bahasa=7;layar")]
        public void MuatTeksRusak_TidakMelempar_DanNilaiTetapAman(string teks)
        {
            var m = new PengaturanGameModel();
            Assert.DoesNotThrow(() => m.Muat(teks));
            Assert.AreEqual(KecepatanTeks.Normal, m.Teks);
            Assert.AreEqual(BahasaDialog.Indonesia, m.Bahasa);
            Assert.GreaterOrEqual(m.IndeksResolusi, 0);
            Assert.Less(m.IndeksResolusi, PengaturanGameModel.DaftarResolusi.Length);
        }

        [Test]
        public void ResolusiBerikut_MelingkarDuaArah()
        {
            var m = new PengaturanGameModel();
            m.ResolusiBerikut(-1);
            Assert.AreEqual(PengaturanGameModel.DaftarResolusi.Length - 1, m.IndeksResolusi);
            m.ResolusiBerikut(1);
            Assert.AreEqual(0, m.IndeksResolusi);
        }

        [Test]
        public void KecepatanBerikut_MelingkarDanInstanTanpaKetik()
        {
            var m = new PengaturanGameModel { Teks = KecepatanTeks.Instan };
            m.KecepatanBerikut();
            Assert.AreEqual(KecepatanTeks.Lambat, m.Teks);
            Assert.AreEqual(0f, PengaturanGameModel.KarakterPerDetik(KecepatanTeks.Instan));
            Assert.Less(PengaturanGameModel.KarakterPerDetik(KecepatanTeks.Lambat), PengaturanGameModel.KarakterPerDetik(KecepatanTeks.Normal));
            Assert.Less(PengaturanGameModel.KarakterPerDetik(KecepatanTeks.Normal), PengaturanGameModel.KarakterPerDetik(KecepatanTeks.Cepat));
        }

        [Test]
        public void Kontras_PutihDiAtasHitamMaksimal_DanSamaWarnaMinimal()
        {
            Assert.AreEqual(21f, KontrasWarna.Rasio(1, 1, 1, 0, 0, 0), 0.01f);
            Assert.AreEqual(1f, KontrasWarna.Rasio(0.5f, 0.5f, 0.5f, 0.5f, 0.5f, 0.5f), 0.001f);
        }

        // Palet UI utama (lihat UiKode): teks di atas latar/tombol harus lolos 4,5:1.
        [TestCase(0.95f, 0.85f, 0.5f, 0.05f, 0.06f, 0.12f)]  // emas di atas latar
        [TestCase(0.4f, 0.85f, 1f, 0.05f, 0.06f, 0.12f)]     // cyan di atas latar
        [TestCase(1f, 1f, 1f, 0.05f, 0.06f, 0.12f)]          // putih di atas latar
        [TestCase(1f, 1f, 1f, 0.22f, 0.3f, 0.55f)]           // label tombol
        [TestCase(0.7f, 0.75f, 0.9f, 0.05f, 0.06f, 0.12f)]   // subjudul menu
        [TestCase(0.85f, 0.55f, 0.55f, 0.1f, 0.1f, 0.15f)]   // status TERKUNCI di Peta Waktu
        [TestCase(0.93f, 0.93f, 0.96f, 0.35f, 0.3f, 0.28f)]  // teks dunia menunggu
        [TestCase(0.5f, 0.52f, 0.62f, 0.1f, 0.1f, 0.15f)]    // nama dunia terkunci
        public void PaletUi_LolosKontrasMinimum(float r1, float g1, float b1, float r2, float g2, float b2)
        {
            Assert.GreaterOrEqual(KontrasWarna.Rasio(r1, g1, b1, r2, g2, b2), KontrasWarna.Minimum);
        }
    }
}
