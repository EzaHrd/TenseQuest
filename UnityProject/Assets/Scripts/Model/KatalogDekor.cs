using System;
using System.Collections.Generic;

namespace TenseQuest.Model
{
    // Ukuran gambar (piksel, 32 px = 1 tile) dan aturan tabrakan benda hias tiap dunia.
    public static class KatalogDekor
    {
        public class Gaya
        {
            public string[] Rumah;
            public string[] Khusus;   // bangunan besar, satu per dunia
            public string[] Pohon;
            public string[] Semak;
            public string[] Kecil;
            public string[] Reruntuk; // pusat pelataran
            public string Lampu;
            public string Bangku;
        }

        private static readonly Dictionary<string, int[]> Ukuran = Urai(
            "Bangunan/Future_Kios:113x122 Bangunan/Future_MenaraSurya:142x211 Bangunan/Future_Pembangkit:154x166 Bangunan/Future_Rumah:150x166 " +
            "Bangunan/Future_Rumahkaca:146x147 Bangunan/Future_Stasiun:192x173 Bangunan/Lost_Cermin:110x173 Bangunan/Lost_Kapel:167x192 " +
            "Bangunan/Lost_MenaraJam:144x192 Bangunan/Lost_Panggung:181x179 Bangunan/Lost_Pondok:126x160 Bangunan/Lost_Pulau:115x147 " +
            "Bangunan/Past_Arsip:184x173 Bangunan/Past_Gerbang:217x205 Bangunan/Past_Lapak:125x115 Bangunan/Past_Menara:106x192 " +
            "Bangunan/Past_Mercusuar:99x224 Bangunan/Past_Rumah:147x166 Bangunan/Present_ArchiveLibrary:134x135 Bangunan/Present_Bakery:133x134 " +
            "Bangunan/Present_GardenGreenhouse:129x146 Bangunan/Present_GrandAcademy:341x335 Bangunan/Present_MarketStall:118x120 " +
            "Bangunan/Present_VillageCottage:149x151 Bangunan/Present_Windmill:169x213 Bangunan/Present_Workshop:133x145 " +
            "Prop/Future_Bangku:44x38 Prop/Future_Baterai:46x109 Prop/Future_Hologram:21x61 Prop/Future_Kristal:44x61 Prop/Future_Lampu:44x83 " +
            "Prop/Future_Mesin:33x58 Prop/Future_Pagar:48x32 Prop/Future_Panel:36x51 Prop/Future_Pohon:79x90 Prop/Future_Semak:42x42 " +
            "Prop/Lost_Bangku:45x38 Prop/Lost_Jam:54x61 Prop/Lost_Jamur:31x42 Prop/Lost_Kristal:40x54 Prop/Lost_Lampu:43x77 Prop/Lost_Patung:50x77 " +
            "Prop/Lost_Pilar:53x70 Prop/Lost_Pohon:93x102 Prop/Lost_PohonMati:78x96 Prop/Lost_Surat:36x45 Prop/Past_Gerobak:71x51 Prop/Past_Lengkung:86x96 " +
            "Prop/Past_Obor:21x64 Prop/Past_Panji:33x80 Prop/Past_Patung:39x83 Prop/Past_Peti:40x42 Prop/Past_Pohon:98x109 Prop/Past_PohonMati:75x102 " +
            "Prop/Past_Rak:59x83 Prop/Past_Semak:40x35 Prop/Past_Sumur:52x70 Prop/Past_Tong:24x34 Prop/Present_Bench:60x58 Prop/Present_Planter:50x47 " +
            "Prop/Present_Signpost:41x55 Prop/Present_Streetlamp:20x76 Prop/Present_TimeCrystal:68x57 Prop/Present_Tree:88x102 Prop/Present_WoodenFence:95x36 " +
            "Prop/Present_Fountain:110x115");

        private static Dictionary<string, int[]> Urai(string teks)
        {
            var hasil = new Dictionary<string, int[]>();
            foreach (string s in teks.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries))
            {
                string[] a = s.Split(':');
                string[] b = a[1].Split('x');
                hasil[a[0]] = new[] { int.Parse(b[0]), int.Parse(b[1]) };
            }

            return hasil;
        }

        public static IEnumerable<string> SemuaKunci => Ukuran.Keys;

        public static Gaya Untuk(string idDunia)
        {
            switch (idDunia)
            {
                case "PAST":
                    return new Gaya
                    {
                        Rumah = new[] { "Bangunan/Past_Rumah", "Bangunan/Past_Rumah", "Bangunan/Past_Lapak", "Bangunan/Past_Menara" },
                        Khusus = new[] { "Bangunan/Past_Gerbang", "Bangunan/Past_Arsip", "Bangunan/Past_Menara" },
                        Pohon = new[] { "Prop/Past_Pohon", "Prop/Past_Pohon", "Prop/Past_PohonMati" },
                        Semak = new[] { "Prop/Past_Semak" },
                        Kecil = new[] { "Prop/Past_Tong", "Prop/Past_Peti", "Prop/Past_Gerobak", "Prop/Past_Sumur" },
                        Reruntuk = new[] { "Prop/Past_Patung", "Prop/Past_Lengkung", "Prop/Past_Panji", "Prop/Past_Sumur" },
                        Lampu = "Prop/Past_Obor", Bangku = "Prop/Past_Peti"
                    };
                case "FUTURE":
                    return new Gaya
                    {
                        Rumah = new[] { "Bangunan/Future_Rumah", "Bangunan/Future_Rumah", "Bangunan/Future_Kios", "Bangunan/Future_Rumahkaca" },
                        Khusus = new[] { "Bangunan/Future_Stasiun", "Bangunan/Future_Pembangkit", "Bangunan/Future_Rumahkaca" },
                        Pohon = new[] { "Prop/Future_Pohon" },
                        Semak = new[] { "Prop/Future_Semak" },
                        Kecil = new[] { "Prop/Future_Mesin", "Prop/Future_Panel", "Prop/Future_Hologram", "Prop/Future_Pagar" },
                        Reruntuk = new[] { "Prop/Future_Kristal", "Prop/Future_Hologram", "Prop/Future_Baterai" },
                        Lampu = "Prop/Future_Lampu", Bangku = "Prop/Future_Bangku"
                    };
                case "LOST":
                    return new Gaya
                    {
                        Rumah = new[] { "Bangunan/Lost_Pondok", "Bangunan/Lost_Pondok", "Bangunan/Lost_Cermin" },
                        Khusus = new[] { "Bangunan/Lost_Kapel", "Bangunan/Lost_MenaraJam", "Bangunan/Lost_Cermin" },
                        Pohon = new[] { "Prop/Lost_Pohon", "Prop/Lost_Pohon", "Prop/Lost_PohonMati" },
                        Semak = new[] { "Prop/Lost_Jamur", "Prop/Lost_Kristal" },
                        Kecil = new[] { "Prop/Lost_Jam", "Prop/Lost_Pilar", "Prop/Lost_Surat", "Prop/Lost_Jamur" },
                        Reruntuk = new[] { "Prop/Lost_Patung", "Prop/Lost_Pilar", "Prop/Lost_Jam" },
                        Lampu = "Prop/Lost_Lampu", Bangku = "Prop/Lost_Bangku"
                    };
                default:
                    return new Gaya
                    {
                        Rumah = new[] { "Bangunan/Present_VillageCottage", "Bangunan/Present_VillageCottage", "Bangunan/Present_MarketStall", "Bangunan/Present_GardenGreenhouse" },
                        Khusus = new[] { "Bangunan/Present_GrandAcademy", "Bangunan/Present_Windmill", "Bangunan/Present_ArchiveLibrary" },
                        Pohon = new[] { "Prop/Present_Tree" },
                        Semak = new[] { "Prop/Present_Planter" },
                        Kecil = new[] { "Prop/Present_WoodenFence", "Prop/Present_Planter", "Prop/Present_Signpost", "Prop/Present_Bench" },
                        Reruntuk = new[] { "Prop/Present_TimeCrystal", "Prop/Present_Signpost", "Prop/Present_Fountain" },
                        Lampu = "Prop/Present_Streetlamp", Bangku = "Prop/Present_Bench"
                    };
            }
        }

        public static Penempatan Buat(string kunci, float x, float y)
        {
            int[] u = Ukuran[kunci];
            float w = u[0] / 32f, h = u[1] / 32f, cw, ch;
            string nama = kunci.Substring(kunci.IndexOf('_') + 1);
            if (kunci.StartsWith("Bangunan/")) { cw = w * 0.84f; ch = h * 0.4f; }
            else if (nama.StartsWith("Pohon") || nama == "Tree") { cw = 0.8f; ch = 0.5f; }
            else if (nama == "Lampu" || nama == "Streetlamp" || nama == "Obor" || nama == "Hologram" || nama == "Panji") { cw = 0.45f; ch = 0.35f; }
            else if (nama == "Jamur" || nama == "Surat") { cw = 0f; ch = 0f; }
            else { cw = w * 0.8f; ch = Math.Min(0.9f, h * 0.45f); }

            return new Penempatan
            {
                Kunci = kunci, X = x, Y = y, LebarTabrak = cw, TinggiTabrak = ch,
                Terang = nama == "Lampu" || nama == "Streetlamp" || nama == "Obor" || nama == "Hologram" || nama == "Kristal" || nama == "TimeCrystal" || nama == "Jamur"
            };
        }

        public static float LebarTile(string kunci) => Ukuran[kunci][0] / 32f;
        public static float TinggiTile(string kunci) => Ukuran[kunci][1] / 32f;
    }
}
