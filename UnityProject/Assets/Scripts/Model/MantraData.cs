using System.Collections.Generic;

namespace TenseQuest.Model
{
    // Keadaan waktu sebuah objek. Tiap mantra menghasilkan salah satunya, benar maupun keliru.
    public enum EfekWaktu
    {
        Beku,    // keadaan awal: waktu berhenti
        Rutin,   // berulang terus (Simple Present)
        Sedang,  // sedang berlangsung (Continuous)
        Selesai, // hasilnya sudah ada (Perfect)
        Lama,    // berlangsung lama sampai satu titik (Perfect Continuous)
        Lampau,  // bayangan kejadian yang sudah lewat (Simple Past)
        Rencana, // garis rancangan, belum terjadi (Future)
        Andai,   // tembus pandang, tidak pernah terjadi (Past Future)
        Henti,   // benar tata bahasa, tetapi artinya terbalik
        Tanya    // pertanyaan terjawab
    }

    public enum TahapMantra
    {
        Tuntun,
        Petunjuk,
        Mandiri
    }

    // Kalimat lain yang tetap bermakna, tetapi waktunya bukan yang dibutuhkan misi.
    public class VarianMantra
    {
        public string IdMantra;
        public string[] Token;
        public string Tense;
        public EfekWaktu Efek;
        public string AkibatId;
    }

    public class MantraData
    {
        public string IdMantra;
        public string IdMisi;
        public int Urutan;
        public TahapMantra Tahap;
        public string Pola; // "+", "-", "?"
        public string SituasiId;
        public string[] Keping;
        public string[] Jawaban;
        public EfekWaktu Efek;
        public string AkibatId;
        public string BantuanId;
        public List<VarianMantra> Varian { get; } = new List<VarianMantra>();
    }

    public class WargaData
    {
        public string IdWarga;
        public string IdDunia;
        public string Tense;
        public string KalimatEn;
        public string ArtiId;
    }

    public class PecahanData
    {
        public string IdPecahan;
        public string IdDunia;
        public int Urutan;
        public string JudulEn;
        public string JudulId;
        public string IsiId;
    }

    public static class Kalimat
    {
        // Menggabungkan kepingan menjadi kalimat; tanda baca menempel pada kata sebelumnya.
        public static string Gabung(IReadOnlyList<string> token)
        {
            var sb = new System.Text.StringBuilder();
            for (int i = 0; token != null && i < token.Count; i++)
            {
                if (i > 0 && !TandaBaca(token[i])) sb.Append(' ');
                sb.Append(token[i]);
            }

            return sb.ToString();
        }

        public static bool TandaBaca(string t) => t == "." || t == "?" || t == "!" || t == ",";
    }
}
