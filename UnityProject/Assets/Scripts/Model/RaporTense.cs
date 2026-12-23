using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace TenseQuest.Model
{
    // Satu kalimat yang berhasil disusun: tense, pola, berhasil pada percobaan ke berapa, dan apakah memakai Bantuan.
    public struct CatatanLatihan
    {
        public string Tense;
        public string Pola;
        public int Percobaan;
        public bool PakaiBantuan;

        // 100 = sekali coba tanpa bantuan, 60 = dua kali coba atau memakai bantuan, 30 = lebih dari itu.
        public int Skor => Percobaan <= 1 && !PakaiBantuan ? 100 : Percobaan <= 2 ? 60 : 30;

        public string KeTeks() => string.Join(":", Tense, Pola, Percobaan.ToString(CultureInfo.InvariantCulture), PakaiBantuan ? "1" : "0");

        public static bool DariTeks(string teks, out CatatanLatihan c)
        {
            c = default;
            string[] b = (teks ?? string.Empty).Split(':');
            if (b.Length != 4 || Array.IndexOf(InfoTense.Semua, b[0]) < 0 ||
                !int.TryParse(b[2], NumberStyles.Integer, CultureInfo.InvariantCulture, out int n) || n < 1)
            {
                return false;
            }

            c = new CatatanLatihan { Tense = b[0], Pola = b[1], Percobaan = n, PakaiBantuan = b[3] == "1" };
            return true;
        }
    }

    public enum TingkatKuasa
    {
        BelumDicoba,
        Berlatih,
        Paham,
        Mahir
    }

    public class BarisRapor
    {
        public string Tense;
        public int Jumlah;
        public int SkorAwal;  // rata-rata paruh pertama percobaan tense ini
        public int SkorAkhir; // rata-rata paruh kedua
        public int BenarPertama;
        public int Perubahan => Jumlah < 2 ? 0 : SkorAkhir - SkorAwal;
        public TingkatKuasa Kuasa => Jumlah == 0 ? TingkatKuasa.BelumDicoba
            : SkorAkhir >= 85 ? TingkatKuasa.Mahir
            : SkorAkhir >= 60 ? TingkatKuasa.Paham : TingkatKuasa.Berlatih;
    }

    // Rapor dari permainan: membandingkan latihan awal dan akhir tiap tense. Bukan pengganti pre/post-test penelitian.
    public class RaporTense
    {
        public List<BarisRapor> Baris { get; } = new List<BarisRapor>();
        public int TotalLatihan { get; private set; }
        public int PersenBenarPertama { get; private set; }
        public int Dikuasai { get; private set; }

        public static RaporTense Bangun(IReadOnlyList<CatatanLatihan> catatan)
        {
            var rapor = new RaporTense();
            int pertama = 0;
            foreach (string tense in InfoTense.Semua)
            {
                var milik = new List<CatatanLatihan>();
                foreach (CatatanLatihan c in catatan)
                {
                    if (c.Tense == tense) milik.Add(c);
                }

                var b = new BarisRapor { Tense = tense, Jumlah = milik.Count };
                int batas = (milik.Count + 1) / 2;
                b.SkorAwal = Rata(milik, 0, batas);
                b.SkorAkhir = milik.Count < 2 ? b.SkorAwal : Rata(milik, batas, milik.Count);
                foreach (CatatanLatihan c in milik)
                {
                    if (c.Percobaan == 1) b.BenarPertama++;
                }

                pertama += b.BenarPertama;
                rapor.TotalLatihan += b.Jumlah;
                if (b.Kuasa == TingkatKuasa.Mahir) rapor.Dikuasai++;
                rapor.Baris.Add(b);
            }

            rapor.PersenBenarPertama = rapor.TotalLatihan == 0 ? 0 : (int)Math.Round(100.0 * pertama / rapor.TotalLatihan);
            return rapor;
        }

        public string KeCsv()
        {
            var sb = new StringBuilder("tense,jumlah_latihan,skor_awal,skor_akhir,perubahan,benar_percobaan_pertama,tingkat\n");
            foreach (BarisRapor b in Baris)
            {
                sb.Append(string.Join(",", b.Tense, b.Jumlah, b.SkorAwal, b.SkorAkhir, b.Perubahan, b.BenarPertama, b.Kuasa)).Append('\n');
            }

            return sb.ToString();
        }

        private static int Rata(List<CatatanLatihan> c, int dari, int sampai)
        {
            if (sampai <= dari) return 0;
            int total = 0;
            for (int i = dari; i < sampai; i++) total += c[i].Skor;
            return (int)Math.Round((double)total / (sampai - dari));
        }
    }
}
