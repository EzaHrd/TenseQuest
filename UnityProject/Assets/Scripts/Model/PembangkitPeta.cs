using System;
using System.Collections.Generic;

namespace TenseQuest.Model
{
    // Membangkitkan peta dunia secara tetap (dunia yang sama selalu menghasilkan peta yang sama).
    // Pusat Present World mengikuti tata letak Clockwork Town buatan Julfikar (112 x 84), lalu diperluas ke luar.
    public class PembangkitPeta
    {
        private enum Vinyet { Rumpun, Pelataran, Desa, Kolam, Kebun, Pasar, Gudang }

        private class Sel
        {
            public Vinyet Jenis;
            public float X;
            public float Y;
        }

        private static readonly string[] NamaDesaPresent = { "Meadow End", "Pine Hollow", "Millbrook", "Sunny Corner" };
        private static readonly string[] NamaDesaPast = { "Old Watch", "Amber Farm", "Broken Wall", "Quiet Well" };
        private static readonly string[] NamaDesaFuture = { "Sector North", "Neon Garden", "Harbor Nine", "Sky Dock" };
        private static readonly string[] NamaDesaLost = { "Almost Town", "Never Field", "Maybe Hill", "Echo Rest" };

        private readonly PetaDunia peta;
        private readonly KatalogDekor.Gaya gaya;
        private readonly bool[,] isi = new bool[PetaDunia.Lebar, PetaDunia.Tinggi];
        private readonly bool[,] lapang = new bool[PetaDunia.Lebar, PetaDunia.Tinggi];
        private readonly List<Sel> sel = new List<Sel>();
        private readonly List<Titik> desa = new List<Titik>();
        private uint benih;

        private PembangkitPeta(string idDunia)
        {
            peta = new PetaDunia { IdDunia = idDunia };
            gaya = KatalogDekor.Untuk(idDunia);
            benih = (uint)(7919 * (InfoTense.IndeksDunia(idDunia) + 3));
        }

        public static PetaDunia Bangun(string idDunia) => new PembangkitPeta(idDunia).Jalankan();

        private PetaDunia Jalankan()
        {
            Titik[] situs = PusatSitus();
            BuatAir(situs);
            Elips(0, 0, 9, 7, JenisTile.Lantai);
            peta.Altar = Kota ? new Titik(0, 0) : new Titik(0, 1); // tepi depan altar
            peta.DalamAltar = Kota ? 2.8f : 0.8f;
            peta.Mulai = new Titik(0, -4.5f);
            BuatJalan(situs);
            foreach (Titik s in situs)
            {
                Elips(s.X, s.Y, 10, 6, JenisTile.Lantai);
                Cadangkan(s.X, s.Y, 11, 8);
            }

            Cadangkan(0, 0, 10, 8);
            PilihZona(situs);
            LapangkanPandangan(0, 0);
            foreach (Titik s in situs) LapangkanPandangan(s.X, s.Y);
            foreach (ZonaDunia z in peta.Zona) LapangkanPandangan(z.Pusat.X, z.Pusat.Y);
            PilihVinyet(situs);
            BuatTitikPenting(situs);
            TaruhBangunanKhusus();
            TaruhPenanda();
            HiasPelataran(situs);
            foreach (Sel s in sel) IsiVinyet(s);
            TaruhLampuJalan();
            TaruhTepi();
            TaruhTepiAir();
            if (peta.IdDunia == "LOST") TaruhPulauMelayang();
            TaburTanaman();
            IsiYangKosong();
            TandaiAirDanTepi();
            if (Kota) PetaKota.Terapkan(peta);
            PastikanTerjangkau();
            BuatJalurBalapan();
            SebarMakhluk();
            BuatKetinggian();
            return peta;
        }

        // Pusat Present World adalah Clockwork Town buatan Julfikar; petak padat dan ketinggiannya diukur dari model aslinya.
        private bool Kota => peta.IdDunia == "PRESENT";
        private bool DiKota(float x, float y, float jarak = 0f) => Kota && Math.Abs(x) < PetaKota.SetengahLebar + jarak && Math.Abs(y) < PetaKota.SetengahTinggi + jarak;

        private Titik[] PusatSitus()
        {
            switch (peta.IdDunia)
            {
                case "PAST": return new[] { new Titik(-62, 28), new Titik(56, 34), new Titik(-54, -46), new Titik(64, -42) };
                case "FUTURE": return new[] { new Titik(-62, -34), new Titik(58, -32), new Titik(-56, 42), new Titik(62, 40) };
                case "LOST": return new[] { new Titik(-58, 36), new Titik(56, 40), new Titik(-62, -40), new Titik(54, -46) };
                default: return new[] { new Titik(-31, 6), new Titik(31, 8), new Titik(30, -23), new Titik(-31, -25) };
            }
        }

        // ---------- Air ----------
        private void BuatAir(Titik[] situs)
        {
            string id = peta.IdDunia;
            for (int x = PetaDunia.X0; x < PetaDunia.X0 + PetaDunia.Lebar; x++)
            {
                for (int y = PetaDunia.Y0; y < PetaDunia.Y0 + PetaDunia.Tinggi; y++)
                {
                    bool air;
                    if (id == "LOST")
                    {
                        // Pulau-pulau melayang: celah kosong memakai derau halus.
                        air = Derau(x, y, 23, 1) * 0.65 + Derau(x, y, 11, 2) * 0.35 > 0.6;
                    }
                    else if (id == "FUTURE")
                    {
                        // Kanal lurus kota.
                        air = Math.Abs(x + 24) <= 2 || Math.Abs(y - 14 - (x > -24 ? 0 : 6)) <= 1 && Math.Abs(x) > 14 || Math.Abs(x - 96) <= 3;
                    }
                    else if (id == "PAST")
                    {
                        double sungai = 26 + 11 * Math.Sin(y / 19.0) + 4 * Math.Sin(y / 7.0);
                        double parit = -20 + 6 * Math.Sin(x / 15.0);
                        air = Math.Abs(x - sungai) <= 2.6 || x < -4 && Math.Abs(y - parit) <= 2.1;
                    }
                    else
                    {
                        air = AirPresent(x, y);
                    }

                    peta.Air[x - PetaDunia.X0, y - PetaDunia.Y0] = air;
                }
            }

            KosongkanAir(0, 0, 13, 11);
            foreach (Titik s in situs) KosongkanAir(s.X, s.Y, 13, 10);
        }

        private static bool AirPresent(int x, int y)
        {
            if (Math.Abs(x) < 55 && Math.Abs(y) < 41)
            {
                if (y >= -12 && y <= -9) return true;                    // kanal selatan
                if (x >= -20 && x <= -18 && y >= -9 && y <= 35) return true; // anak sungai barat
                return (x + 19f) * (x + 19f) + (y - 35.5f) * (y - 35.5f) <= 10.5f;
            }

            double kanal = -10.5 + 9 * Math.Sin((Math.Abs(x) - 55) / 17.0);
            if (Math.Abs(x) >= 55 && Math.Abs(y - kanal) <= 2) return true;
            double utara = 62 + 7 * Math.Sin(x / 21.0);
            return x > -70 && x < 60 && Math.Abs(y - utara) <= 2.2;
        }

        private void KosongkanAir(float cx, float cy, float rx, float ry) =>
            TiapElips(cx, cy, rx, ry, (x, y) => peta.Air[x, y] = false);

        // ---------- Jalan ----------
        private void BuatJalan(Titik[] situs)
        {
            var pusat = new Titik(0, 0);
            bool siku = peta.IdDunia == "FUTURE";
            if (peta.IdDunia == "PRESENT")
            {
                for (int x = -PetaKota.SetengahLebar; x < PetaKota.SetengahLebar; x++)
                {
                    for (int y = -PetaKota.SetengahTinggi; y < PetaKota.SetengahTinggi; y++)
                    {
                        if (PetaKota.Jalan(x, y)) Set(x, y, JenisTile.Jalan);
                    }
                }

                // Dari ujung kota ke empat penjuru.
                Ukir(new Titik(0, 30), new Titik(-6, 80), 3, false);
                Ukir(new Titik(40, 6), new Titik(108, 14), 3, false);
                Ukir(new Titik(-40, 6), new Titik(-108, -4), 3, false);
                Ukir(new Titik(0, -26), new Titik(8, -82), 3, false);
                Ukir(new Titik(44, 28), new Titik(84, 62), 2.4f, false);
                Ukir(new Titik(-44, 28), new Titik(-88, 58), 2.4f, false);
                Ukir(new Titik(45, -30), new Titik(88, -62), 2.4f, false);
                Ukir(new Titik(-39, -25), new Titik(-90, -60), 2.4f, false);
                return;
            }

            foreach (Titik s in situs) Ukir(pusat, s, 3.4f, siku);
            Ukir(situs[0], situs[2], 2.6f, siku);
            Ukir(situs[1], situs[3], 2.6f, siku);
            Ukir(situs[0], situs[1], 2.6f, siku);
            Ukir(situs[2], situs[3], 2.6f, siku);
            foreach (Titik s in situs)
            {
                var ujung = new Titik(s.X > 0 ? 106 : -106, s.Y > 0 ? 74 : -74);
                Ukir(s, ujung, 2.4f, siku);
            }
        }

        private void Ukir(Titik a, Titik b, float lebar, bool siku)
        {
            if (siku)
            {
                var sudut = new Titik(b.X, a.Y);
                UkirLurus(a, sudut, lebar, 0f, 0f);
                UkirLurus(sudut, b, lebar, 0f, 0f);
                return;
            }

            UkirLurus(a, b, lebar, Acak(-7f, 7f), Acak(0f, 6f));
        }

        private void UkirLurus(Titik a, Titik b, float lebar, float ayun, float fase)
        {
            float jarak = a.JarakKe(b);
            if (jarak < 0.5f) return;
            float nx = -(b.Y - a.Y) / jarak, ny = (b.X - a.X) / jarak;
            for (float s = 0; s <= jarak; s += 0.5f)
            {
                float t = s / jarak;
                float geser = (float)(Math.Sin(Math.PI * t) * ayun * Math.Sin(t * 7f + fase));
                float px = a.X + (b.X - a.X) * t + nx * geser, py = a.Y + (b.Y - a.Y) * t + ny * geser;
                Elips(px, py, lebar / 2f, lebar / 2f, JenisTile.Jalan);
            }
        }

        // ---------- Vinyet ----------
        private void PilihVinyet(Titik[] situs)
        {
            const int w = 16, h = 12;
            Vinyet kiri = Vinyet.Kebun;
            for (int gy = 0; gy < PetaDunia.Tinggi / h; gy++)
            {
                for (int gx = 0; gx < PetaDunia.Lebar / w; gx++)
                {
                    float x = PetaDunia.X0 + gx * w + w / 2f + Acak(-2.5f, 2.5f);
                    float y = PetaDunia.Y0 + gy * h + h / 2f + Acak(-1.5f, 1.5f);
                    var t = new Titik(x, y);
                    if (Math.Abs(x) > 116 || Math.Abs(y) > 86 || t.JarakKe(new Titik(0, 0)) < 15) continue;
                    if (Array.Exists(situs, s => s.JarakKe(t) < 16) || DiKota(x, y, 5f)) continue;
                    if (peta.Zona.Exists(z => z.Pusat.JarakKe(t) < 17)) continue;

                    double r = AcakSatu();
                    Vinyet v = r < 0.26 ? Vinyet.Rumpun : r < 0.42 ? Vinyet.Pelataran : r < 0.62 ? Vinyet.Desa
                        : r < 0.72 ? Vinyet.Kolam : r < 0.84 ? Vinyet.Kebun : r < 0.92 ? Vinyet.Pasar : Vinyet.Gudang;
                    if (v == kiri) v = (Vinyet)(((int)v + 1) % 7);
                    if (v == Vinyet.Kolam && (peta.IdDunia == "LOST" || AdaJalan(x, y, 5, 4))) v = Vinyet.Rumpun;
                    kiri = v;
                    sel.Add(new Sel { Jenis = v, X = (float)Math.Round(x), Y = (float)Math.Round(y) });
                }
            }

            foreach (Sel s in sel)
            {
                switch (s.Jenis)
                {
                    case Vinyet.Kolam:
                        TiapElips(s.X, s.Y, 3.6f, 2.4f, (x, y) => { if (peta.Tile[x, y] == JenisTile.Dasar) peta.Air[x, y] = true; });
                        break;
                    case Vinyet.Pelataran:
                        KosongkanAir(s.X, s.Y, 4.5f, 3.5f);
                        Elips(s.X, s.Y, 3.6f, 2.6f, JenisTile.Lantai);
                        SambungKeJalan(s.X, s.Y);
                        break;
                    case Vinyet.Desa:
                    case Vinyet.Pasar:
                        KosongkanAir(s.X, s.Y, 8f, 6f);
                        Elips(s.X, s.Y - 1.5f, 5.5f, 2.2f, JenisTile.Jalan);
                        SambungKeJalan(s.X, s.Y - 1.5f);
                        desa.Add(new Titik(s.X, s.Y - 1.5f));
                        break;
                }
            }
        }

        // Jalan setapak lurus ke petak jalan terdekat yang bukan bagian vinyet ini.
        private void SambungKeJalan(float cx, float cy, int mulai = 7)
        {
            for (int r = mulai; r < 60; r++)
            {
                for (int k = 0; k < 24; k++)
                {
                    double a = k * Math.PI / 12;
                    float x = cx + (float)(Math.Cos(a) * r), y = cy + (float)(Math.Sin(a) * r);
                    if (!PetaDunia.Dalam((int)x, (int)y) || peta.TileDi((int)Math.Floor(x), (int)Math.Floor(y)) != JenisTile.Jalan) continue;
                    UkirLurus(new Titik(cx, cy), new Titik(x, y), 1.8f, 0f, 0f);
                    return;
                }
            }
        }

        private bool AdaJalan(float cx, float cy, float rx, float ry)
        {
            bool ada = false;
            TiapElips(cx, cy, rx, ry, (x, y) => ada |= peta.Tile[x, y] != JenisTile.Dasar);
            return ada;
        }

        private void IsiVinyet(Sel s)
        {
            float x = s.X, y = s.Y;
            switch (s.Jenis)
            {
                case Vinyet.Rumpun:
                    int n = 5 + (int)(AcakSatu() * 4);
                    for (int i = 0; i < n; i++) Coba(Pilih(gaya.Pohon), x + Acak(-5.5f, 5.5f), y + Acak(-4f, 4f));
                    for (int i = 0; i < 4; i++) Coba(Pilih(gaya.Semak), x + Acak(-6f, 6f), y + Acak(-4.5f, 4.5f));
                    break;
                case Vinyet.Pelataran:
                    Paksa(Pilih(gaya.Reruntuk), x, y);
                    Coba(gaya.Bangku, x - 5f, y);
                    Coba(gaya.Bangku, x + 5f, y);
                    Coba(gaya.Lampu, x - 4.5f, y + 3.2f);
                    Coba(gaya.Lampu, x + 4.5f, y + 3.2f);
                    for (int i = 0; i < 5; i++) Coba(Pilih(gaya.Semak), x + Acak(-7f, 7f), y + (i % 2 == 0 ? 4f : -4f));
                    break;
                case Vinyet.Desa:
                    // Dua baris rumah saling berhadapan di sepanjang jalan desa.
                    Coba(gaya.Rumah[0], x - 4.6f, y + 1.2f);
                    Coba(Pilih(gaya.Rumah), x + 4.6f, y + 1.2f);
                    CobaUtara(Pilih(gaya.Rumah), x - 4.8f, y - 4.3f);
                    CobaUtara(gaya.Rumah[0], x + 4.2f, y - 4.3f);
                    Coba(Pilih(gaya.Kecil), x - 0.2f, y + 3f);
                    Coba(gaya.Lampu, x + 0.2f, y + 1.3f);
                    Coba(Pilih(gaya.Kecil), x - 4f, y - 4.6f);
                    Coba(Pilih(gaya.Semak), x + 3f, y - 4.6f);
                    Coba(Pilih(gaya.Pohon), x + 7f, y - 4.4f);
                    break;
                case Vinyet.Kolam:
                    Coba(gaya.Bangku, x - 1f, y - 3.6f);
                    for (int i = 0; i < 9; i++)
                    {
                        double a = i * Math.PI * 2 / 9 + 0.2;
                        Coba(i % 3 == 0 ? Pilih(gaya.Pohon) : Pilih(gaya.Semak), x + (float)Math.Cos(a) * 5f, y + (float)Math.Sin(a) * 3.8f);
                    }

                    break;
                case Vinyet.Kebun:
                    for (int i = 0; i < 4; i++)
                    {
                        for (int j = 0; j < 3; j++) Coba(gaya.Semak[0], x - 4.5f + i * 3f, y - 3f + j * 2.4f);
                    }

                    Coba(Pilih(gaya.Kecil), x - 6.5f, y);
                    Coba(gaya.Lampu, x + 6.5f, y + 1f);
                    break;
                case Vinyet.Pasar:
                    string lapak = gaya.Lapak;
                    Coba(lapak, x - 5f, y + 1.5f);
                    Coba(lapak, x, y + 1.8f);
                    Coba(lapak, x + 5f, y + 1.5f);
                    CobaUtara(lapak, x - 2.6f, y - 4.2f);
                    CobaUtara(lapak, x + 2.6f, y - 4.2f);
                    Coba(Pilih(gaya.Kecil), x - 5.5f, y - 4.4f);
                    Coba(Pilih(gaya.Kecil), x + 5.5f, y - 4.4f);
                    Coba(gaya.Lampu, x + 0.5f, y - 4.3f);
                    break;
                default:
                    for (int i = 0; i < 8; i++) Coba(Pilih(gaya.Kecil), x + Acak(-5f, 5f), y + Acak(-3.5f, 3.5f));
                    Coba(Pilih(gaya.Pohon), x + 6f, y + 3f);
                    break;
            }
        }

        private void TaruhBangunanKhusus()
        {
            if (Kota) return;
            Paksa(gaya.Khusus[0], 0, 12f);
            Titik[] s = PusatSitus();
            Paksa(gaya.Khusus[1], s[2].X + 7f, s[2].Y + 8f);
            Paksa(gaya.Khusus[2], s[1].X - 7f, s[1].Y + 8f);
        }

        // Satu bangunan tinggi di belakang tiap desa bernama, supaya arahnya terlihat dari jauh.
        private void TaruhPenanda()
        {
            for (int i = 0; i < 4; i++)
            {
                Titik d = Terdekat(desa, new Titik(i % 2 == 0 ? -82 : 82, i < 2 ? 56 : -56));
                for (int k = 0; k < 9; k++)
                {
                    int ada = peta.Dekor.Count;
                    Coba(gaya.Penanda, d.X + (k % 3 - 1) * 5f, d.Y + 9f + k / 3 * 2f);
                    if (peta.Dekor.Count > ada) break;
                }
            }
        }

        private void TaruhLampuJalan()
        {
            for (int x = PetaDunia.X0 + 6; x < PetaDunia.X0 + PetaDunia.Lebar - 6; x += 3)
            {
                for (int y = PetaDunia.Y0 + 6; y < PetaDunia.Y0 + PetaDunia.Tinggi - 6; y++)
                {
                    if (peta.TileDi(x, y) == JenisTile.Dasar && peta.TileDi(x, y - 1) == JenisTile.Jalan && (x + y * 5) % 9 == 0)
                    {
                        Coba(gaya.Lampu, x + 0.5f, y + 0.3f);
                    }
                }
            }
        }

        // Pelataran misi dan altar: lampu di empat sudut, bangku di kiri-kanan, tanaman di luar tepi.
        private void HiasPelataran(Titik[] situs)
        {
            if (Kota) return;
            foreach (Titik s in situs) HiasSatu(s.X, s.Y, 7.6f, 4.6f);
            HiasSatu(0, 0, 6.6f, 4.6f);
        }

        private void HiasSatu(float x, float y, float dx, float dy)
        {
            for (int i = 0; i < 4; i++) Paksa(gaya.Lampu, x + (i % 2 == 0 ? -dx : dx), y + (i < 2 ? -dy : dy));
            Paksa(gaya.Bangku, x - 8f, y + 1f);
            Paksa(gaya.Bangku, x + 8f, y + 1f);
        }

        // Semak dan benda kecil menyusuri tepi air supaya sungai dan celah tidak gundul.
        private void TaruhTepiAir()
        {
            for (int x = PetaDunia.X0 + 6; x < -PetaDunia.X0 - 6; x++)
            {
                for (int y = PetaDunia.Y0 + 6; y < -PetaDunia.Y0 - 6; y++)
                {
                    if (peta.AirDi(x, y) || (x * 7 + y * 13) % 11 != 0) continue;
                    if (peta.AirDi(x + 1, y) || peta.AirDi(x - 1, y) || peta.AirDi(x, y + 1) || peta.AirDi(x, y - 1))
                    {
                        Coba(Pilih(gaya.Semak), x + 0.5f, y + 0.3f);
                    }
                }
            }
        }

        // Lost Timeline: pulau melayang di celah kosong, berjarak supaya tidak saling menembus. Tidak bertabrakan karena tidak bisa didatangi.
        private void TaruhPulauMelayang()
        {
            var sudah = new List<(int X, int Y)>();
            for (int x = PetaDunia.X0 + 6; x < -PetaDunia.X0 - 6; x += 5)
            {
                for (int y = -PetaDunia.Y0 - 7; y >= PetaDunia.Y0 + 6; y -= 5)
                {
                    int kosong = 0;
                    for (int dx = -2; dx <= 2; dx++)
                    {
                        for (int dy = -1; dy <= 4; dy++) if (peta.AirMenghalangi(x + dx, y + dy)) kosong++;
                    }

                    if (kosong < 30 || AcakSatu() > 0.7) continue;
                    if (sudah.Exists(q => (q.X - x) * (q.X - x) + (q.Y - y) * (q.Y - y) < 100)) continue;
                    sudah.Add((x, y));
                    Penempatan p = KatalogDekor.Buat("Bangunan/Lost_Pulau", x, y);
                    p.LebarTabrak = p.TinggiTabrak = 0f;
                    Pasang(p);
                }
            }
        }

        private void TaruhTepi()
        {
            string[] isiTepi = gaya.Tepi ?? gaya.Pohon;
            float lebar = gaya.Tepi == null ? 2.7f : 6.2f;
            for (int baris = 0; baris < 2; baris++)
            {
                float d = 2.5f + baris * lebar;
                for (float x = PetaDunia.X0 + 2; x < -PetaDunia.X0 - 1; x += lebar)
                {
                    Coba(Pilih(isiTepi), x + Acak(-0.5f, 0.5f), PetaDunia.Y0 + d - 1.5f);
                    Coba(Pilih(isiTepi), x + Acak(-0.5f, 0.5f), -PetaDunia.Y0 - d - (gaya.Tepi == null ? 0f : 4f));
                }

                for (float y = PetaDunia.Y0 + 5; y < -PetaDunia.Y0 - 5; y += lebar * 0.9f)
                {
                    Coba(Pilih(isiTepi), PetaDunia.X0 + d + (gaya.Tepi == null ? 0f : 2f), y + Acak(-0.4f, 0.4f));
                    Coba(Pilih(isiTepi), -PetaDunia.X0 - d - (gaya.Tepi == null ? 0f : 2f), y + Acak(-0.4f, 0.4f));
                }
            }
        }

        private void TaburTanaman()
        {
            for (int i = 0; i < (peta.IdDunia == "FUTURE" ? 1300 : 2200); i++)
            {
                float x = Acak(PetaDunia.X0 + 6, -PetaDunia.X0 - 6), y = Acak(PetaDunia.Y0 + 6, -PetaDunia.Y0 - 6);
                double rimbun = Derau((int)x, (int)y, 19, 7);
                if (AcakSatu() > rimbun * rimbun * 1.4) continue;
                Coba(AcakSatu() < 0.6 ? Pilih(gaya.Pohon) : Pilih(gaya.Semak), x, y);
            }
        }

        // Setiap petak 12 x 12 yang masih gundul mendapat semak atau benda kecil.
        private void IsiYangKosong()
        {
            for (int x = -114; x < 114; x += 12)
            {
                for (int y = -84; y < 84; y += 12)
                {
                    if (peta.Dekor.Exists(d => d.X >= x && d.X < x + 12 && d.Y >= y && d.Y < y + 12)) continue;
                    int ada = peta.Dekor.Count;
                    for (int k = 0; k < 24 && peta.Dekor.Count < ada + 3; k++) Coba(Pilih(k % 3 == 0 ? gaya.Kecil : gaya.Semak), x + Acak(0f, 12f), y + Acak(0f, 12f));
                }
            }
        }

        // ---------- Zona tantangan ----------
        private static readonly string[] NamaZonaPresent = { "Glitch Hollow", "Cuckoo Nest", "Crate Yard", "Market Scales", "Tram Dash", "Meadow Rally", "Lost Cellar", "Mossy Shrine", "Letter Garden", "Two Gates", "Balloon Field", "Twin Tiles" };
        private static readonly string[] NamaZonaPast = { "Ashen Den", "Raven Pit", "Siege Yard", "Pendulum Pass", "Messenger Run", "Rampart Race", "Sunken Vault", "King's Tomb", "Scribe Garden", "Oath Gates", "Lantern Sky", "Broken Tiles" };
        private static readonly string[] NamaZonaFuture = { "Bug Sector", "Error Dock", "Load Balance", "Cargo Grid", "Hyper Lane", "Drone Circuit", "Sealed Lab", "Archive Zero", "Letter Grid", "Logic Gates", "Signal Field", "Memory Bank" };
        private static readonly string[] NamaZonaLost = { "Nowhere Nest", "Echo Swarm", "Sway Bridge", "Almost Cannon", "If-Only Run", "Falling Road", "Unsaid Room", "Unlived House", "Drifting Letters", "Maybe Gates", "Wish Sky", "Paired Dreams" };

        private static JenisZona[] UrutanZona(string id)
        {
            JenisZona a = id == "PAST" ? JenisZona.Ketapel : id == "LOST" ? JenisZona.Bandul : id == "FUTURE" ? JenisZona.Timbangan : JenisZona.Balok;
            JenisZona b = id == "PAST" ? JenisZona.Bandul : id == "LOST" ? JenisZona.Ketapel : id == "FUTURE" ? JenisZona.Balok : JenisZona.Timbangan;
            return new[] { JenisZona.Sarang, JenisZona.Sarang, a, b, JenisZona.Balapan, JenisZona.Balapan, JenisZona.Reruntuhan, JenisZona.Reruntuhan, JenisZona.Eja, JenisZona.Gerbang, JenisZona.Balon, JenisZona.Pasangan };
        }

        // Dua belas zona disebar merata: calon terbaik adalah yang paling jauh dari semua yang sudah ada.
        private void PilihZona(Titik[] situs)
        {
            JenisZona[] jenis = UrutanZona(peta.IdDunia);
            string[] nama = peta.IdDunia == "PAST" ? NamaZonaPast : peta.IdDunia == "FUTURE" ? NamaZonaFuture : peta.IdDunia == "LOST" ? NamaZonaLost : NamaZonaPresent;
            var ada = new List<Titik>(situs) { new Titik(0, 0) };
            for (int i = 0; i < jenis.Length; i++)
            {
                Titik terbaik = default;
                float nilai = -1f;
                for (int k = 0; k < 60; k++)
                {
                    var t = new Titik((float)Math.Round(Acak(-108, 108)), (float)Math.Round(Acak(-76, 74)));
                    if (DiKota(t.X, t.Y, 13f)) continue;
                    float d = float.MaxValue;
                    foreach (Titik a in ada) d = Math.Min(d, a.JarakKe(t));
                    if (d <= nilai) continue;
                    nilai = d;
                    terbaik = t;
                }

                ada.Add(terbaik);
                KosongkanAir(terbaik.X, terbaik.Y, 12f, 10f);
                Elips(terbaik.X, terbaik.Y, 9f, 7f, JenisTile.Lantai);
                SambungKeJalan(terbaik.X, terbaik.Y, 11);
                Cadangkan(terbaik.X, terbaik.Y, 11.5f, 9.5f);
                peta.Zona.Add(new ZonaDunia { Id = "ZONA" + (i + 1), Jenis = jenis[i], Nama = nama[i], Pusat = terbaik, Masuk = new Titik(terbaik.X, terbaik.Y - 8f) });
            }
        }

        // Jalur balapan mengikuti jalan sungguhan: langkah terpendek di atas petak jalan, lalu gerbang tiap 9 meter.
        private void BuatJalurBalapan()
        {
            foreach (ZonaDunia z in peta.Zona)
            {
                if (z.Jenis != JenisZona.Balapan) continue;
                int[,] dari = JarakJalan(z.Pusat, out int jauh);
                var urut = new List<Titik>();
                for (int k = jauh; k >= 0; k = dari[k % PetaDunia.Lebar, k / PetaDunia.Lebar])
                {
                    urut.Add(new Titik(k % PetaDunia.Lebar + PetaDunia.X0 + 0.5f, k / PetaDunia.Lebar + PetaDunia.Y0 + 0.5f));
                    if (dari[k % PetaDunia.Lebar, k / PetaDunia.Lebar] == k) break;
                }

                urut.Reverse();
                for (int i = 11; i < urut.Count && z.Jalur.Count < 10; i += 9) z.Jalur.Add(urut[i]);
            }
        }

        private int[,] JarakJalan(Titik t, out int jauh)
        {
            var dari = new int[PetaDunia.Lebar, PetaDunia.Tinggi];
            for (int x = 0; x < PetaDunia.Lebar; x++) for (int y = 0; y < PetaDunia.Tinggi; y++) dari[x, y] = -1;
            int sx = (int)Math.Floor(t.X) - PetaDunia.X0, sy = (int)Math.Floor(t.Y) - PetaDunia.Y0;
            var antre = new Queue<int>();
            jauh = sy * PetaDunia.Lebar + sx;
            dari[sx, sy] = jauh;
            antre.Enqueue(jauh);
            int lapis = 0;
            while (antre.Count > 0 && lapis < 104)
            {
                for (int n = antre.Count; n > 0; n--)
                {
                    int k = antre.Dequeue();
                    jauh = k;
                    int x = k % PetaDunia.Lebar, y = k / PetaDunia.Lebar;
                    for (int a = 0; a < 8; a++)
                    {
                        int nx = x + (a % 4 == 0 ? 1 : a % 4 == 1 ? -1 : 0) + (a == 6 ? 1 : a == 7 ? -1 : 0), ny = y + (a % 4 == 2 ? 1 : a % 4 == 3 ? -1 : 0) + (a == 4 ? 1 : a == 5 ? -1 : 0);
                        if (nx < 2 || ny < 2 || nx >= PetaDunia.Lebar - 2 || ny >= PetaDunia.Tinggi - 2 || dari[nx, ny] >= 0 || peta.Padat[nx, ny]) continue;
                        if (peta.Tile[nx, ny] == JenisTile.Dasar || peta.Padat[nx, y] || peta.Padat[x, ny]) continue;
                        dari[nx, ny] = k;
                        antre.Enqueue(ny * PetaDunia.Lebar + nx);
                    }
                }

                lapis++;
            }

            return dari;
        }

        // Makhluk glitch berkeliaran di alam terbuka, jauh dari desa dan titik mulai.
        private void SebarMakhluk()
        {
            bool[,] bisa = peta.Terjangkau(peta.Mulai);
            for (int i = 0; i < 900 && peta.Makhluk.Count < 22; i++)
            {
                var t = new Titik(Acak(-114, 114), Acak(-84, 84));
                int x = (int)Math.Floor(t.X) - PetaDunia.X0, y = (int)Math.Floor(t.Y) - PetaDunia.Y0;
                if (!bisa[x, y] || DiKota(t.X, t.Y, 4f) || t.JarakKe(peta.Mulai) < 24) continue;
                if (peta.Makhluk.Exists(m => m.JarakKe(t) < 17) || desa.Exists(d => d.JarakKe(t) < 9) || peta.Zona.Exists(z => z.Pusat.JarakKe(t) < 14)) continue;
                if (Array.Exists(peta.Misi, m => m.Pusat.JarakKe(t) < 15)) continue;
                peta.Makhluk.Add(t);
            }
        }

        // ---------- Ketinggian ----------
        // Jalan, lantai, dan bangunan rata; alam di antaranya bergelombang lembut; air turun; tepi dunia menanjak menjadi bukit.
        private void BuatKetinggian()
        {
            bool lost = peta.IdDunia == "LOST";
            int w = PetaDunia.Lebar, h = PetaDunia.Tinggi;
            var jarak = new int[w, h];
            var antre = new Queue<int>();
            for (int x = 0; x < w; x++)
            {
                for (int y = 0; y < h; y++)
                {
                    bool rata = peta.Tile[x, y] != JenisTile.Dasar || peta.Air[x, y] || isi[x, y] && !DiKota(x + PetaDunia.X0, y + PetaDunia.Y0) || DiKota(x + PetaDunia.X0, y + PetaDunia.Y0, 1f);
                    jarak[x, y] = rata ? 0 : 99;
                    if (rata) antre.Enqueue(y * w + x);
                }
            }

            while (antre.Count > 0)
            {
                int k = antre.Dequeue(), x = k % w, y = k / w;
                for (int a = 0; a < 4; a++)
                {
                    int nx = x + (a == 0 ? 1 : a == 1 ? -1 : 0), ny = y + (a == 2 ? 1 : a == 3 ? -1 : 0);
                    if (nx < 0 || ny < 0 || nx >= w || ny >= h || jarak[nx, ny] <= jarak[x, y] + 1) continue;
                    jarak[nx, ny] = jarak[x, y] + 1;
                    antre.Enqueue(ny * w + nx);
                }
            }

            for (int i = 0; i <= w; i++)
            {
                for (int j = 0; j <= h; j++)
                {
                    int air = 0, jr = 99;
                    for (int a = -1; a <= 0; a++)
                    {
                        for (int b = -1; b <= 0; b++)
                        {
                            int x = Math.Max(0, Math.Min(w - 1, i + a)), y = Math.Max(0, Math.Min(h - 1, j + b));
                            if (peta.Air[x, y] && peta.Tile[x, y] == JenisTile.Dasar) air++;
                            jr = Math.Min(jr, jarak[x, y]);
                        }
                    }

                    float t = Math.Min(1f, jr / 5f);
                    float bukit = (float)Math.Max(0, Derau(i, j, 17, 9) * 0.7 + Derau(i, j, 8, 5) * 0.3 - 0.3) * 2.2f * t * t * (3 - 2 * t);
                    int tepi = Math.Min(Math.Min(i, w - i), Math.Min(j, h - j));
                    if (!lost && tepi < 7) bukit += (7 - tepi) * (7 - tepi) * 0.07f * Math.Min(1f, jr / 2f);
                    peta.Ketinggian[i, j] = air == 4 ? (lost ? -11f : -1.3f) : air > 0 ? (lost ? -0.02f : -0.12f) : bukit;
                }
            }

            if (Kota) PetaKota.TerapkanTinggi(peta);
        }

        // ---------- Titik penting ----------
        private void BuatTitikPenting(Titik[] situs)
        {
            peta.Misi = new SitusMisi[situs.Length];
            string[] namaDesa = peta.IdDunia == "PAST" ? NamaDesaPast : peta.IdDunia == "FUTURE" ? NamaDesaFuture
                : peta.IdDunia == "LOST" ? NamaDesaLost : NamaDesaPresent;
            peta.Teleport.Add(new TitikTeleport { Id = "ALTAR", Nama = "Crystal Altar", Posisi = new Titik(6, -4) });
            for (int i = 0; i < situs.Length; i++)
            {
                Titik s = situs[i];
                float putar = 0.6f + i * 0.9f;
                peta.Misi[i] = new SitusMisi
                {
                    Pusat = s,
                    Npc = new Titik(s.X - 4.5f, s.Y - 2f),
                    Petunjuk = new[] { Sekitar(s, 11f, putar), Sekitar(s, 13f, putar + 2.6f) },
                    Kristal = new[] { Sekitar(s, 8.5f, putar + 1.2f), Sekitar(s, 14f, putar + 3.9f), Sekitar(s, 16f, putar + 5.1f) }
                };
                peta.Teleport.Add(new TitikTeleport { Id = "SITUS" + (i + 1), Nama = null, Posisi = new Titik(s.X + 7f, s.Y - 3f) });
            }

            // Satu desa per penjuru: teleport dan papan tantangan.
            for (int i = 0; i < 4; i++)
            {
                float ax = i % 2 == 0 ? -82 : 82, ay = i < 2 ? 56 : -56;
                Titik d = Terdekat(desa, new Titik(ax, ay));
                peta.Teleport.Add(new TitikTeleport { Id = "DESA" + (i + 1), Nama = namaDesa[i], Posisi = Bebas(new Titik(d.X - 3.5f, d.Y)) });
                peta.Tantangan.Add(Bebas(new Titik(d.X + 3.5f, d.Y)));
            }

            for (int i = 0; i < 12; i++)
            {
                Titik d = desa[i * desa.Count / 12];
                peta.Warga.Add(Bebas(new Titik(d.X + Acak(-2f, 2f), d.Y)));
            }

            for (int i = 0; i < 20; i++)
            {
                Titik d = desa[(i * 7 + 3) % desa.Count];
                peta.Hewan.Add(Bebas(new Titik(d.X + Acak(-5f, 5f), d.Y + Acak(-3f, 2f))));
            }

            // Pecahan waktu tersembunyi: enam sektor, jauh dari altar dan bukan di jalan.
            for (int i = 0; i < 6; i++)
            {
                double a = i * Math.PI / 3 + 0.45;
                peta.Pecahan.Add(Bebas(new Titik((float)Math.Cos(a) * Acak(70, 100), (float)Math.Sin(a) * Acak(54, 76)), true));
            }
        }

        private Titik Sekitar(Titik s, float r, float sudut)
        {
            for (int k = 0; k < 24; k++)
            {
                double a = sudut + k * 0.26;
                int x = (int)Math.Floor(s.X + Math.Cos(a) * r), y = (int)Math.Floor(s.Y + Math.Sin(a) * r * 0.72);
                if (PetaDunia.Dalam(x, y) && !peta.AirDi(x, y) && !Terisi(x, y, 1))
                {
                    TandaiIsi(x, y, 1);
                    return new Titik(x + 0.5f, y + 0.5f);
                }
            }

            return Bebas(new Titik(s.X + r, s.Y));
        }

        private Titik Bebas(Titik t, bool bukanJalan = false)
        {
            int cx = (int)Math.Floor(t.X), cy = (int)Math.Floor(t.Y);
            for (int r = 0; r < 30; r++)
            {
                for (int dy = -r; dy <= r; dy++)
                {
                    for (int dx = -r; dx <= r; dx++)
                    {
                        if (Math.Max(Math.Abs(dx), Math.Abs(dy)) != r) continue;
                        int x = cx + dx, y = cy + dy;
                        if (Math.Abs(x) > 120 || Math.Abs(y) > 88 || peta.AirDi(x, y) || Terisi(x, y, 1)) continue;
                        if (bukanJalan && peta.TileDi(x, y) != JenisTile.Dasar) continue;
                        TandaiIsi(x, y, 1);
                        return new Titik(x + 0.5f, y + 0.5f);
                    }
                }
            }

            throw new InvalidOperationException("Tidak ada petak bebas di " + peta.IdDunia);
        }

        // ---------- Penyelesaian ----------
        private void TandaiAirDanTepi()
        {
            for (int x = 0; x < PetaDunia.Lebar; x++)
            {
                for (int y = 0; y < PetaDunia.Tinggi; y++)
                {
                    bool tepi = x < 2 || y < 2 || x >= PetaDunia.Lebar - 2 || y >= PetaDunia.Tinggi - 2;
                    bool air = peta.Air[x, y] && peta.Tile[x, y] == JenisTile.Dasar && !DiKota(x + PetaDunia.X0 + 0.5f, y + PetaDunia.Y0 + 0.5f); // kanal kota sudah diukur PetaKota
                    if (tepi || air) peta.Padat[x, y] = true;
                }
            }

            // Pelataran misi dan altar punya objek besar di tengahnya.
            foreach (SitusMisi m in peta.Misi) TandaiPadat(m.Pusat.X, m.Pusat.Y + 0.5f, 3.4f, 1.6f);
            if (!Kota) TandaiPadat(peta.Altar.X, peta.Altar.Y, 3.2f, 1.6f);
        }

        // Titik yang terkurung dipindahkan ke petak terjangkau terdekat, sehingga misi selalu bisa diselesaikan.
        private void PastikanTerjangkau()
        {
            bool[,] bisa = peta.Terjangkau(peta.Mulai);
            foreach (SitusMisi m in peta.Misi)
            {
                m.Npc = Geser(m.Npc, bisa);
                for (int i = 0; i < m.Petunjuk.Length; i++) m.Petunjuk[i] = Geser(m.Petunjuk[i], bisa);
                for (int i = 0; i < m.Kristal.Length; i++) m.Kristal[i] = Geser(m.Kristal[i], bisa);
            }

            foreach (TitikTeleport t in peta.Teleport) t.Posisi = Geser(t.Posisi, bisa);
            foreach (ZonaDunia z in peta.Zona) z.Masuk = Geser(z.Masuk, bisa);
            foreach (List<Titik> daftar in new[] { peta.Pecahan, peta.Warga, peta.Hewan, peta.Tantangan })
            {
                for (int i = 0; i < daftar.Count; i++) daftar[i] = Geser(daftar[i], bisa);
            }
        }

        private static Titik Geser(Titik t, bool[,] bisa)
        {
            int cx = (int)Math.Floor(t.X) - PetaDunia.X0, cy = (int)Math.Floor(t.Y) - PetaDunia.Y0;
            if (bisa[cx, cy]) return t;
            for (int r = 1; r < 60; r++)
            {
                for (int dy = -r; dy <= r; dy++)
                {
                    for (int dx = -r; dx <= r; dx++)
                    {
                        int x = cx + dx, y = cy + dy;
                        if (Math.Max(Math.Abs(dx), Math.Abs(dy)) != r || x < 0 || y < 0 || x >= PetaDunia.Lebar || y >= PetaDunia.Tinggi || !bisa[x, y]) continue;
                        return new Titik(x + PetaDunia.X0 + 0.5f, y + PetaDunia.Y0 + 0.5f);
                    }
                }
            }

            throw new InvalidOperationException("Titik tidak terjangkau");
        }

        // ---------- Alat ----------
        // Kamera bisa berputar ke segala arah: tidak ada pohon atau rumah tinggi yang menempel di sekeliling arena.
        private void LapangkanPandangan(float x, float y)
        {
            for (int cx = (int)x - 16; cx <= x + 16; cx++)
            {
                for (int cy = (int)y - 19; cy <= y + 13; cy++)
                {
                    if (PetaDunia.Dalam(cx, cy)) lapang[cx - PetaDunia.X0, cy - PetaDunia.Y0] = true;
                }
            }
        }

        // Bangunan yang mukanya ke utara; y = letak mukanya.
        private void CobaUtara(string kunci, float x, float y) => Coba(kunci, x, y - KatalogDekor.Dalam(kunci), 180f);

        private void Coba(string kunci, float x, float y, float hadap = 0f)
        {
            Penempatan p = KatalogDekor.Buat(kunci, x, y);
            p.Hadap = hadap;
            // Tajuk pohon tidak menaungi jalan, supaya kamera di belakang pemain tetap lega.
            if (p.LebarTabrak == 0.9f && KatalogDekor.Tinggi(kunci) > 3.9f && AdaJalan(x, y, 2.6f, 2.6f)) return;
            float w = Math.Max(1f, p.LebarTabrak) + 0.5f, h = Math.Max(0.8f, p.TinggiTabrak) + 0.4f;
            int ax = (int)Math.Floor(x - w / 2), bx = (int)Math.Floor(x + w / 2), ay = (int)Math.Floor(y - 0.2f), by = (int)Math.Floor(y + h);
            for (int cx = ax; cx <= bx; cx++)
            {
                for (int cy = ay; cy <= by; cy++)
                {
                    if (!PetaDunia.Dalam(cx, cy) || DiKota(cx, cy, 1f) || peta.AirDi(cx, cy) || peta.TileDi(cx, cy) != JenisTile.Dasar || isi[cx - PetaDunia.X0, cy - PetaDunia.Y0]) return;
                }
            }

            int px = (int)Math.Floor(x), py = (int)Math.Floor(y);
            if (KatalogDekor.Tinggi(kunci) > 3.9f && lapang[px - PetaDunia.X0, py - PetaDunia.Y0]) return;
            Pasang(p);
        }

        private void Paksa(string kunci, float x, float y) => Pasang(KatalogDekor.Buat(kunci, x, y));

        private void Pasang(Penempatan p)
        {
            peta.Dekor.Add(p);
            for (int cx = (int)Math.Floor(p.X - Math.Max(1f, p.LebarTabrak) / 2); cx <= Math.Floor(p.X + Math.Max(1f, p.LebarTabrak) / 2); cx++)
            {
                for (int cy = (int)Math.Floor(p.Y); cy <= Math.Floor(p.Y + p.TinggiTabrak); cy++)
                {
                    if (PetaDunia.Dalam(cx, cy)) isi[cx - PetaDunia.X0, cy - PetaDunia.Y0] = true;
                }
            }

            if (p.LebarTabrak > 0) TandaiPadat(p.X, p.Y, p.LebarTabrak, p.TinggiTabrak);
        }

        // Petak dianggap padat bila tertutup lebih dari 15 persen pada kedua sumbu.
        private void TandaiPadat(float x, float y, float w, float h)
        {
            for (int cx = (int)Math.Floor(x - w / 2); cx <= Math.Floor(x + w / 2); cx++)
            {
                for (int cy = (int)Math.Floor(y); cy <= Math.Floor(y + h); cy++)
                {
                    float ox = Math.Min(cx + 1, x + w / 2) - Math.Max(cx, x - w / 2), oy = Math.Min(cy + 1, y + h) - Math.Max(cy, y);
                    if (PetaDunia.Dalam(cx, cy) && ox > 0.15f && oy > 0.15f) peta.Padat[cx - PetaDunia.X0, cy - PetaDunia.Y0] = true;
                }
            }
        }

        private bool Terisi(int x, int y, int r)
        {
            for (int cx = x - r; cx <= x + r; cx++)
            {
                for (int cy = y - r; cy <= y + r; cy++)
                {
                    if (!PetaDunia.Dalam(cx, cy) || isi[cx - PetaDunia.X0, cy - PetaDunia.Y0]) return true;
                }
            }

            return false;
        }

        private void TandaiIsi(int x, int y, int r)
        {
            for (int cx = x - r; cx <= x + r; cx++)
            {
                for (int cy = y - r; cy <= y + r; cy++)
                {
                    if (PetaDunia.Dalam(cx, cy)) isi[cx - PetaDunia.X0, cy - PetaDunia.Y0] = true;
                }
            }
        }

        private void Cadangkan(float cx, float cy, float rx, float ry) => TiapElips(cx, cy, rx, ry, (x, y) => isi[x, y] = true);

        private void Elips(float cx, float cy, float rx, float ry, JenisTile jenis) =>
            TiapElips(cx, cy, rx, ry, (x, y) => { if (peta.Tile[x, y] < jenis) peta.Tile[x, y] = jenis; });

        private void Set(int x, int y, JenisTile jenis)
        {
            if (PetaDunia.Dalam(x, y) && peta.Tile[x - PetaDunia.X0, y - PetaDunia.Y0] < jenis) peta.Tile[x - PetaDunia.X0, y - PetaDunia.Y0] = jenis;
        }

        private static void TiapElips(float cx, float cy, float rx, float ry, Action<int, int> kerja)
        {
            for (int x = (int)Math.Floor(cx - rx); x <= Math.Ceiling(cx + rx); x++)
            {
                for (int y = (int)Math.Floor(cy - ry); y <= Math.Ceiling(cy + ry); y++)
                {
                    float dx = (x + 0.5f - cx) / rx, dy = (y + 0.5f - cy) / ry;
                    if (dx * dx + dy * dy <= 1f && PetaDunia.Dalam(x, y)) kerja(x - PetaDunia.X0, y - PetaDunia.Y0);
                }
            }
        }

        private static Titik Terdekat(List<Titik> daftar, Titik t)
        {
            Titik terbaik = daftar[0];
            foreach (Titik d in daftar) if (d.JarakKe(t) < terbaik.JarakKe(t)) terbaik = d;
            return terbaik;
        }

        private string Pilih(string[] daftar) => daftar[(int)(AcakSatu() * daftar.Length)];

        private float Acak(float a, float b) => a + (float)AcakSatu() * (b - a);

        // xorshift: hasilnya sama di semua mesin dan runtime.
        private double AcakSatu()
        {
            benih ^= benih << 13;
            benih ^= benih >> 17;
            benih ^= benih << 5;
            return benih / 4294967296.0;
        }

        private static double Derau(int x, int y, int skala, int garam)
        {
            double fx = (double)(x + 1000) / skala, fy = (double)(y + 1000) / skala;
            int ix = (int)fx, iy = (int)fy;
            double u = fx - ix, v = fy - iy;
            u = u * u * (3 - 2 * u);
            v = v * v * (3 - 2 * v);
            double A(int a, int b)
            {
                unchecked
                {
                    uint h = (uint)(a * 374761393 + b * 668265263 + garam * 2246822519u);
                    h = (h ^ (h >> 13)) * 1274126177u;
                    return ((h ^ (h >> 16)) & 0xFFFFFF) / 16777216.0;
                }
            }

            return (A(ix, iy) * (1 - u) + A(ix + 1, iy) * u) * (1 - v) + (A(ix, iy + 1) * (1 - u) + A(ix + 1, iy + 1) * u) * v;
        }
    }
}
