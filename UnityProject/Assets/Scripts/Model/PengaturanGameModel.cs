using System;
using System.Globalization;

namespace TenseQuest.Model
{
    public enum KecepatanTeks
    {
        Lambat,
        Normal,
        Cepat,
        Instan
    }

    public enum BahasaDialog
    {
        Indonesia,
        Inggris
    }

    public struct Resolusi
    {
        public int Lebar;
        public int Tinggi;

        public Resolusi(int lebar, int tinggi)
        {
            Lebar = lebar;
            Tinggi = tinggi;
        }

        public override string ToString() => $"{Lebar} x {Tinggi}";
    }

    // Pengaturan non-audio: tampilan, kecepatan teks dialog, dan bahasa dialog bawaan. Core murni (tanpa Unity);
    // disimpan sebagai teks "kunci=nilai;..." dan tahan terhadap teks rusak (nilai tak dikenal diabaikan).
    public class PengaturanGameModel
    {
        public static readonly Resolusi[] DaftarResolusi =
        {
            new Resolusi(1920, 1080),
            new Resolusi(1600, 900),
            new Resolusi(1366, 768),
            new Resolusi(1280, 720)
        };

        public bool LayarPenuh { get; set; } = true;
        public int IndeksResolusi { get; private set; }
        public KecepatanTeks Teks { get; set; } = KecepatanTeks.Normal;
        public BahasaDialog Bahasa { get; set; } = BahasaDialog.Indonesia;

        // Guncangan kamera dan kilatan: 0 = penuh, 1 = dikurangi, 2 = mati.
        public int TingkatGerak { get; private set; }
        public bool KurangiGerak => TingkatGerak > 0;
        public float KuatGuncangan => TingkatGerak == 0 ? 1f : TingkatGerak == 1 ? 0.25f : 0f;
        public string NamaTingkatGerak => TingkatGerak == 0 ? "Penuh" : TingkatGerak == 1 ? "Dikurangi" : "Mati";
        public void GerakBerikut() => TingkatGerak = (TingkatGerak + 1) % 3;

        public bool GrafisRingan { get; set; } // untuk komputer tanpa kartu grafis terpisah

        // Kepekaan tetikus memutar kamera: 1 = biasa.
        public static readonly float[] DaftarKepekaan = { 0.5f, 0.75f, 1f, 1.35f, 1.8f };
        public int IndeksKepekaan { get; private set; } = 2;
        public float KepekaanTetikus => DaftarKepekaan[IndeksKepekaan];
        public void KepekaanBerikut() => IndeksKepekaan = (IndeksKepekaan + 1) % DaftarKepekaan.Length;

        public Resolusi ResolusiDipilih => DaftarResolusi[IndeksResolusi];
        public bool DialogBahasaIndonesia => Bahasa == BahasaDialog.Indonesia;

        public void AturResolusi(int indeks)
        {
            IndeksResolusi = Math.Max(0, Math.Min(DaftarResolusi.Length - 1, indeks));
        }

        public void ResolusiBerikut(int arah) =>
            AturResolusi((IndeksResolusi + arah + DaftarResolusi.Length) % DaftarResolusi.Length);

        public void KecepatanBerikut() => Teks = (KecepatanTeks)(((int)Teks + 1) % Enum.GetValues(typeof(KecepatanTeks)).Length);

        public void GantiBahasa() => Bahasa = Bahasa == BahasaDialog.Indonesia ? BahasaDialog.Inggris : BahasaDialog.Indonesia;

        // Karakter per detik untuk efek ketik dialog; 0 berarti teks langsung tampil utuh.
        public static float KarakterPerDetik(KecepatanTeks kecepatan)
        {
            switch (kecepatan)
            {
                case KecepatanTeks.Lambat: return 25f;
                case KecepatanTeks.Normal: return 55f;
                case KecepatanTeks.Cepat: return 120f;
                default: return 0f;
            }
        }

        public string Serialisasi() =>
            string.Join(";",
                "layar=" + (LayarPenuh ? "1" : "0"),
                "res=" + IndeksResolusi.ToString(CultureInfo.InvariantCulture),
                "teks=" + Teks,
                "bahasa=" + Bahasa,
                "gerak=" + TingkatGerak.ToString(CultureInfo.InvariantCulture),
                "grafis=" + (GrafisRingan ? "ringan" : "tinggi"),
                "tetikus=" + IndeksKepekaan.ToString(CultureInfo.InvariantCulture));

        public void Muat(string teks)
        {
            if (string.IsNullOrWhiteSpace(teks))
            {
                return;
            }

            foreach (string bagian in teks.Split(';'))
            {
                string[] kv = bagian.Split('=');
                if (kv.Length != 2)
                {
                    continue;
                }

                string nilai = kv[1].Trim();
                switch (kv[0].Trim())
                {
                    case "layar":
                        LayarPenuh = nilai != "0";
                        break;
                    case "gerak":
                        TingkatGerak = nilai == "2" ? 2 : nilai == "1" ? 1 : 0;
                        break;
                    case "grafis":
                        GrafisRingan = nilai == "ringan";
                        break;
                    case "tetikus":
                        if (int.TryParse(nilai, NumberStyles.Integer, CultureInfo.InvariantCulture, out int peka) && peka >= 0 && peka < DaftarKepekaan.Length)
                        {
                            IndeksKepekaan = peka;
                        }

                        break;
                    case "res":
                        if (int.TryParse(nilai, NumberStyles.Integer, CultureInfo.InvariantCulture, out int indeks))
                        {
                            AturResolusi(indeks);
                        }

                        break;
                    case "teks":
                        if (Enum.TryParse(nilai, out KecepatanTeks k) && Enum.IsDefined(typeof(KecepatanTeks), k))
                        {
                            Teks = k;
                        }

                        break;
                    case "bahasa":
                        if (Enum.TryParse(nilai, out BahasaDialog b) && Enum.IsDefined(typeof(BahasaDialog), b))
                        {
                            Bahasa = b;
                        }

                        break;
                }
            }
        }
    }

    // Rasio kontras WCAG 2.x antara dua warna sRGB (komponen 0..1). Syarat teks biasa: minimal 4,5.
    public static class KontrasWarna
    {
        public const float Minimum = 4.5f;

        public static float Luminans(float r, float g, float b) =>
            0.2126f * Linear(r) + 0.7152f * Linear(g) + 0.0722f * Linear(b);

        public static float Rasio(float r1, float g1, float b1, float r2, float g2, float b2)
        {
            float a = Luminans(r1, g1, b1);
            float c = Luminans(r2, g2, b2);
            float terang = Math.Max(a, c);
            float gelap = Math.Min(a, c);
            return (terang + 0.05f) / (gelap + 0.05f);
        }

        private static float Linear(float v) =>
            v <= 0.03928f ? v / 12.92f : (float)Math.Pow((v + 0.055f) / 1.055f, 2.4f);
    }
}
