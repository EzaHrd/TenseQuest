using System.Linq;
using NUnit.Framework;
using TenseQuest.Model;

namespace TenseQuest.Tests
{
    [TestFixture("PRESENT")]
    [TestFixture("PAST")]
    [TestFixture("FUTURE")]
    [TestFixture("LOST")]
    public class PetaDuniaTests
    {
        private readonly string id;
        private PetaDunia peta;

        public PetaDuniaTests(string id)
        {
            this.id = id;
        }

        [OneTimeSetUp]
        public void Bangun() => peta = PembangkitPeta.Bangun(id);

        [Test]
        public void SemuaTitikPenting_BisaDicapaiDariTitikMulai()
        {
            bool[,] bisa = peta.Terjangkau(peta.Mulai);
            void Cek(string nama, Titik t) =>
                Assert.IsTrue(bisa[(int)System.Math.Floor(t.X) - PetaDunia.X0, (int)System.Math.Floor(t.Y) - PetaDunia.Y0], $"{nama} ({t.X}, {t.Y}) terkurung");

            Assert.AreEqual(4, peta.Misi.Length);
            foreach (SitusMisi m in peta.Misi)
            {
                Cek("npc", m.Npc);
                Cek("depan anomali", new Titik(m.Pusat.X + 0.5f, m.Pusat.Y - 0.5f));
                foreach (Titik t in m.Petunjuk.Concat(m.Kristal)) Cek("petunjuk/kristal", t);
            }

            Cek("depan altar", new Titik(0.5f, peta.Altar.Y - 0.8f));
            foreach (TitikTeleport t in peta.Teleport) Cek("teleport " + t.Id, t.Posisi);
            foreach (Titik t in peta.Pecahan.Concat(peta.Warga).Concat(peta.Hewan).Concat(peta.Tantangan)) Cek("isi dunia", t);
            Assert.AreEqual(9, peta.Teleport.Count);
            Assert.AreEqual(6, peta.Pecahan.Count);
            Assert.AreEqual(4, peta.Tantangan.Count);
            Assert.GreaterOrEqual(peta.Makhluk.Count, 14);
            foreach (Titik t in peta.Makhluk) Cek("makhluk", t);
        }

        [Test]
        public void DuaBelasZona_TersebarDanBisaDicapai()
        {
            bool[,] bisa = peta.Terjangkau(peta.Mulai);
            Assert.AreEqual(12, peta.Zona.Count);
            Assert.AreEqual(9, peta.Zona.Select(z => z.Jenis).Distinct().Count(), "sarang, balapan, dan reruntuhan masing-masing dua");
            foreach (ZonaDunia z in peta.Zona)
            {
                Assert.IsTrue(bisa[(int)System.Math.Floor(z.Masuk.X) - PetaDunia.X0, (int)System.Math.Floor(z.Masuk.Y) - PetaDunia.Y0], z.Nama + " terkurung");
                foreach (ZonaDunia l in peta.Zona) if (l != z) Assert.Greater(l.Pusat.JarakKe(z.Pusat), 22f, z.Nama + " berimpit dengan " + l.Nama);
                if (z.Jenis == JenisZona.Balapan) Assert.GreaterOrEqual(z.Jalur.Count, 6, z.Nama + " terlalu pendek");
            }
        }

        [Test]
        public void SebagianBesarDaratan_BisaDijelajahi()
        {
            int bisa = 0, darat = 0;
            bool[,] t = peta.Terjangkau(peta.Mulai);
            for (int x = 0; x < PetaDunia.Lebar; x++)
            {
                for (int y = 0; y < PetaDunia.Tinggi; y++)
                {
                    if (!peta.Padat[x, y]) darat++;
                    if (t[x, y]) bisa++;
                }
            }

            Assert.Greater(bisa, darat * 0.9, $"{bisa} dari {darat}");
            Assert.Greater(darat, PetaDunia.Lebar * PetaDunia.Tinggi * 0.6);
        }

        [Test]
        public void Dunia_TidakKosong_SetiapLayarAdaIsinya()
        {
            // Layar 20 x 12 tile di area bermain tanpa benda sama sekali tidak boleh ada.
            for (int x = -110; x < 90; x += 20)
            {
                for (int y = -84; y < 72; y += 12)
                {
                    // Pusat Present World adalah model kota utuh, bukan benda satuan.
                    if (id == "PRESENT" && x > -PetaKota.SetengahLebar - 20 && x < PetaKota.SetengahLebar && y > -PetaKota.SetengahTinggi - 12 && y < PetaKota.SetengahTinggi + 6) continue;
                    if (peta.Zona.Any(z => System.Math.Abs(z.Pusat.X - x - 10) < 18 && System.Math.Abs(z.Pusat.Y - y - 3) < 16)) continue;
                    int n = peta.Dekor.Count(d => d.X >= x && d.X < x + 20 && d.Y >= y - 6 && d.Y < y + 12);
                    Assert.Greater(n, 0, $"layar kosong di ({x}, {y})");
                }
            }

            Assert.Greater(peta.Dekor.Count, 700);
        }

        [Test]
        public void Hasilnya_SelaluSama()
        {
            PetaDunia lagi = PembangkitPeta.Bangun(id);
            Assert.AreEqual(peta.Dekor.Count, lagi.Dekor.Count);
            Assert.AreEqual(peta.Dekor[peta.Dekor.Count / 2].X, lagi.Dekor[lagi.Dekor.Count / 2].X);
            CollectionAssert.AreEqual(peta.Tile, lagi.Tile);
        }
    }
}
