using System;
using System.Collections.Generic;

namespace TenseQuest.Model
{
    // Ukuran benda 3D (lebar x kedalaman x tinggi, meter) dan aturan tabrakannya. Modelnya ada di Resources/HD/Dekor.
    public static class KatalogDekor
    {
        public class Gaya
        {
            public string[] Rumah;
            public string[] Khusus;   // bangunan besar, satu per dunia
            public string[] Pohon;
            public string[] Tepi;     // pagar batas dunia; kosong = pohon
            public string[] Semak;
            public string[] Kecil;
            public string[] Reruntuk; // pusat pelataran
            public string Penanda;
            public string Lapak;
            public string Lampu;
            public string Bangku;
        }

        private static readonly Dictionary<string, float[]> Ukuran = Urai(
            "Bangunan/Present_Rumah:6x5.4x6.6 Bangunan/Present_RumahTinggi:4.4x4.4x8 Bangunan/Present_Lapak:3.4x2.2x3 Bangunan/Present_RumahKaca:5x4x3.6 " +
            "Prop/Present_Pohon:3.6x3.6x5.4 Prop/Present_Pohon2:3.4x3.4x6 Prop/Present_Pinus:3.8x3.8x6.4 Prop/Present_Semak:1.7x1.5x1.2 Prop/Present_Bunga:1.7x1.5x1.2 " +
            "Prop/Present_Batu:2.4x2x1.6 Prop/Present_Pagar:3.8x0.4x0.9 Prop/Present_Lampu:0.6x0.6x3.4 Prop/Present_Bangku:2x0.7x0.9 Prop/Present_Penunjuk:1.2x0.5x2.2 " +
            "Prop/Present_AirMancur:4x3.4x3 Prop/Present_Kristal:1.8x1.6x2.6 Prop/Present_Gerobak:2x3x1.4 Prop/Present_Tong:1.8x1x1.1 Prop/Present_Kebun:3.4x2.2x0.9 Prop/Present_Jerami:2.2x1.6x1.5 " +
            "Bangunan/Past_Rumah:6x5.4x6.2 Bangunan/Past_Runtuh:6x5x3.4 Bangunan/Past_Lapak:3.4x2.2x3 Bangunan/Past_Menara:4.6x4.6x10 Bangunan/Past_Mercusuar:4.6x4.6x15 " +
            "Bangunan/Past_Gerbang:11x4x9.5 Bangunan/Past_Arsip:9x7x9 " +
            "Prop/Past_Pohon:4.4x4.4x6.4 Prop/Past_PohonMati:3.4x3.4x6 Prop/Past_Semak:1.7x1.5x1.2 Prop/Past_Tong:1.8x1x1.1 Prop/Past_Peti:1.6x1.2x1.7 Prop/Past_Gerobak:2x3x1.4 " +
            "Prop/Past_Sumur:2.2x2.2x2.6 Prop/Past_Patung:1.4x1.4x3.2 Prop/Past_Lengkung:4.4x1.2x4 Prop/Past_Panji:1.2x0.5x4 Prop/Past_Obor:0.6x0.6x2.4 Prop/Past_Rak:1.6x0.6x2.5 " +
            "Prop/Past_Kolom:1.4x1.4x3.6 Prop/Past_Batu:2.4x2x1.6 Prop/Past_Pagar:3.8x0.4x0.9 " +
            "Bangunan/Future_Rumah:6x6x5 Bangunan/Future_Kios:3.6x2.6x3.2 Bangunan/Future_RumahKaca:5.4x5.4x4 Bangunan/Future_Stasiun:11x5x5 Bangunan/Future_Pembangkit:8x6x7 Bangunan/Future_MenaraSurya:5x5x13 Bangunan/Future_Gedung:5x5x19 Bangunan/Future_Gedung2:4.6x4.6x14 " +
            "Prop/Future_Pohon:3.2x3.2x4.6 Prop/Future_Semak:1.8x1.2x1.1 Prop/Future_Mesin:1.4x0.9x1.7 Prop/Future_Panel:2.6x1.6x1.9 Prop/Future_Hologram:1x1x2.4 Prop/Future_Pagar:4x0.3x1 " +
            "Prop/Future_Kristal:1.8x1.6x2.6 Prop/Future_Baterai:1.6x1.6x3.2 Prop/Future_Lampu:0.6x0.6x3.8 Prop/Future_Bangku:2.2x0.7x0.8 Prop/Future_Kontainer:2.6x1.8x1.8 Prop/Future_Trem:6.4x2.4x3 " +
            "Bangunan/Lost_Pondok:5.6x5.4x6.4 Bangunan/Lost_Cermin:3.4x1.4x5 Bangunan/Lost_Kapel:7x7x12 Bangunan/Lost_MenaraJam:4.6x4.6x13 Bangunan/Lost_Panggung:9x5x5 Bangunan/Lost_Pulau:7x6x7 " +
            "Prop/Lost_Pohon:4.4x4.4x6.4 Prop/Lost_PohonMati:3.4x3.4x6 Prop/Lost_Jamur:1.8x1.6x2 Prop/Lost_Kristal:1.8x1.6x2.6 Prop/Lost_Jam:2x0.8x2.2 Prop/Lost_Pilar:1.4x1.4x4 Prop/Lost_Surat:1.4x0.9x1.6 " +
            "Prop/Lost_Patung:1.4x1.4x3.2 Prop/Lost_Lampu:0.6x0.6x3 Prop/Lost_Bangku:2x0.7x0.9 Prop/Lost_Batu:2.4x2x1.6 Prop/Lost_Jembatan:2x2.4x0.4");

        private static Dictionary<string, float[]> Urai(string teks)
        {
            var hasil = new Dictionary<string, float[]>();
            foreach (string s in teks.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries))
            {
                string[] a = s.Split(':');
                hasil[a[0]] = Array.ConvertAll(a[1].Split('x'), v => float.Parse(v, System.Globalization.CultureInfo.InvariantCulture));
            }

            return hasil;
        }

        public static IEnumerable<string> SemuaKunci => Ukuran.Keys;

        public static float Lebar(string kunci) => Ukuran[kunci][0];
        public static float Dalam(string kunci) => Ukuran[kunci][1];
        public static float Tinggi(string kunci) => Ukuran[kunci][2];

        private static string[] K(string awalan, string daftar) => Array.ConvertAll(daftar.Split(' '), s => awalan + s);

        public static Gaya Untuk(string idDunia)
        {
            switch (idDunia)
            {
                case "PAST":
                    return new Gaya
                    {
                        Rumah = K("Bangunan/Past_", "Rumah Rumah Runtuh Menara"),
                        Khusus = K("Bangunan/Past_", "Gerbang Arsip Menara"),
                        Pohon = K("Prop/Past_", "Pohon Pohon PohonMati"),
                        Semak = K("Prop/Past_", "Semak Semak Batu"),
                        Kecil = K("Prop/Past_", "Tong Peti Gerobak Sumur Pagar"),
                        Reruntuk = K("Prop/Past_", "Patung Lengkung Kolom Sumur"),
                        Penanda = "Bangunan/Past_Menara", Lapak = "Bangunan/Past_Lapak", Lampu = "Prop/Past_Obor", Bangku = "Prop/Past_Peti"
                    };
                case "FUTURE":
                    return new Gaya
                    {
                        Rumah = K("Bangunan/Future_", "Rumah Gedung Gedung2 Kios RumahKaca"),
                        Khusus = K("Bangunan/Future_", "Stasiun Pembangkit RumahKaca"),
                        Pohon = K("Prop/Future_", "Pohon"),
                        Semak = K("Prop/Future_", "Semak"),
                        Kecil = K("Prop/Future_", "Mesin Panel Kontainer Pagar"),
                        Tepi = K("Bangunan/Future_", "Gedung Gedung2 Gedung2"),
                        Reruntuk = K("Prop/Future_", "Kristal Hologram Baterai"),
                        Penanda = "Bangunan/Future_Gedung", Lapak = "Bangunan/Future_Kios", Lampu = "Prop/Future_Lampu", Bangku = "Prop/Future_Bangku"
                    };
                case "LOST":
                    return new Gaya
                    {
                        Rumah = K("Bangunan/Lost_", "Pondok Pondok Cermin"),
                        Khusus = K("Bangunan/Lost_", "Kapel MenaraJam Cermin"),
                        Pohon = K("Prop/Lost_", "Pohon Pohon PohonMati"),
                        Semak = K("Prop/Lost_", "Jamur Kristal Batu"),
                        Kecil = K("Prop/Lost_", "Jam Pilar Surat Jamur"),
                        Reruntuk = K("Prop/Lost_", "Patung Pilar Jam"),
                        Penanda = "Bangunan/Lost_MenaraJam", Lapak = "Bangunan/Lost_Cermin", Lampu = "Prop/Lost_Lampu", Bangku = "Prop/Lost_Bangku"
                    };
                default:
                    return new Gaya
                    {
                        Rumah = K("Bangunan/Present_", "Rumah Rumah RumahTinggi RumahKaca"),
                        Khusus = K("Bangunan/Present_", "RumahKaca"),
                        Pohon = K("Prop/Present_", "Pohon Pohon2 Pinus"),
                        Semak = K("Prop/Present_", "Semak Bunga Bunga Batu"),
                        Kecil = K("Prop/Present_", "Pagar Tong Penunjuk Bangku Gerobak Jerami Kebun"),
                        Reruntuk = K("Prop/Present_", "Kristal Penunjuk AirMancur"),
                        Penanda = "Bangunan/Present_RumahTinggi", Lapak = "Bangunan/Present_Lapak", Lampu = "Prop/Present_Lampu", Bangku = "Prop/Present_Bangku"
                    };
            }
        }

        public static Penempatan Buat(string kunci, float x, float y)
        {
            float w = Lebar(kunci), d = Dalam(kunci), cw = w * 0.92f, cd = d * 0.92f;
            string nama = kunci.Substring(kunci.IndexOf('_') + 1);
            if (nama.StartsWith("Pohon") || nama == "Pinus") cw = cd = 0.9f;
            else if (nama == "Kebun" || nama == "Bunga" || nama == "Semak" && !kunci.Contains("Future")) cw = cd = 0f; // Semak masa depan berupa bak tanaman yang padat

            return new Penempatan
            {
                Kunci = kunci, X = x, Y = y, LebarTabrak = cw, TinggiTabrak = cd,
                Terang = nama == "Lampu" || nama == "Obor" || nama == "Hologram" || nama == "Kristal" || nama == "Jamur" || nama == "Rumah" || nama.StartsWith("Gedung") || nama == "Pondok"
            };
        }
    }
}
