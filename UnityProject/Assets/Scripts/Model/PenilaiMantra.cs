using System;
using System.Collections.Generic;

namespace TenseQuest.Model
{
    public enum JenisHasil
    {
        Tepat,
        WaktuLain,  // kalimat bermakna, tetapi waktunya bukan yang dibutuhkan
        BelumUtuh   // belum membentuk mantra; IndeksSalah menunjuk kepingan pertama yang perlu diperiksa
    }

    public class HasilMantra
    {
        public JenisHasil Jenis;
        public EfekWaktu Efek;
        public string Kalimat;
        public string PesanId;
        public string Tense;
        public int IndeksSalah = -1;
    }

    // Menilai susunan kepingan: tepat, waktu lain (tetap mengubah dunia), atau belum utuh.
    public static class PenilaiMantra
    {
        public static HasilMantra Nilai(MantraData mantra, string tenseMisi, IReadOnlyList<string> token)
        {
            if (mantra == null) throw new ArgumentNullException(nameof(mantra));
            token = token ?? Array.Empty<string>();
            string kalimat = Kalimat.Gabung(token);
            if (Sama(token, mantra.Jawaban))
            {
                return new HasilMantra { Jenis = JenisHasil.Tepat, Efek = mantra.Efek, Kalimat = kalimat, PesanId = mantra.AkibatId, Tense = tenseMisi };
            }

            foreach (VarianMantra v in mantra.Varian)
            {
                if (Sama(token, v.Token))
                {
                    return new HasilMantra { Jenis = JenisHasil.WaktuLain, Efek = v.Efek, Kalimat = kalimat, PesanId = v.AkibatId, Tense = v.Tense };
                }
            }

            int indeks = KepinganPertamaBerbeda(token, mantra.Jawaban);
            string pesan;
            if (indeks >= token.Count)
            {
                pesan = token.Count == 0 ? "Pilih kepingan kata dulu." : "Kalimatnya belum selesai. Lanjutkan setelah \"" + token[token.Count - 1] + "\".";
            }
            else if (indeks >= mantra.Jawaban.Length)
            {
                pesan = "Kepingannya terlalu banyak. Lepaskan mulai dari \"" + token[indeks] + "\".";
            }
            else
            {
                pesan = "Mantranya pudar. Periksa kepingan \"" + token[indeks] + "\".";
            }

            return new HasilMantra { Jenis = JenisHasil.BelumUtuh, Efek = EfekWaktu.Beku, Kalimat = kalimat, PesanId = pesan, IndeksSalah = indeks };
        }

        private static int KepinganPertamaBerbeda(IReadOnlyList<string> token, string[] jawaban)
        {
            int n = Math.Min(token.Count, jawaban.Length);
            for (int i = 0; i < n; i++)
            {
                if (token[i] != jawaban[i]) return i;
            }

            return n;
        }

        private static bool Sama(IReadOnlyList<string> a, string[] b)
        {
            if (a.Count != b.Length) return false;
            for (int i = 0; i < b.Length; i++)
            {
                if (!string.Equals(a[i], b[i], StringComparison.Ordinal)) return false;
            }

            return true;
        }
    }
}
