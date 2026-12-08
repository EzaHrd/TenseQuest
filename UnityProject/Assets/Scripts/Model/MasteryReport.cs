using System.Collections.Generic;
using System.Text;

namespace TenseQuest.Model
{
    public enum PerubahanTense { Naik, Tetap, Turun, BelumLengkap }

    public class BarisLaporan
    {
        public string Tense;
        public bool? Pre;   // null bila tes tidak dikerjakan
        public bool? Post;
        public PerubahanTense Perubahan;
    }

    // Mastery Report Card: perbandingan Pre dan Post per tense, ringkasan skor, dan ekspor CSV anonim. Core murni.
    public class MasteryReport
    {
        public List<BarisLaporan> Baris { get; } = new List<BarisLaporan>();
        public int SkorPre { get; private set; }
        public int SkorPost { get; private set; }
        public int Xp { get; private set; }
        public RankAkhir Rank { get; private set; }
        public int Kristal { get; private set; }

        public int Peningkatan => SkorPost - SkorPre;

        public static MasteryReport Bangun(HasilKalibrasi hasil, ProgresKampanyeModel progres)
        {
            var r = new MasteryReport { Xp = progres.Xp, Rank = progres.Rank, Kristal = progres.Kristal.Count };
            foreach (string tense in CodexModel.UrutanTense)
            {
                bool? pre = hasil.Pre.TryGetValue(tense, out bool p) ? p : (bool?)null;
                bool? post = hasil.Post.TryGetValue(tense, out bool q) ? q : (bool?)null;
                PerubahanTense ubah = PerubahanTense.BelumLengkap;
                if (pre.HasValue && post.HasValue)
                {
                    ubah = pre.Value == post.Value ? PerubahanTense.Tetap : post.Value ? PerubahanTense.Naik : PerubahanTense.Turun;
                }

                r.Baris.Add(new BarisLaporan { Tense = tense, Pre = pre, Post = post, Perubahan = ubah });
            }

            r.SkorPre = hasil.Skor(false);
            r.SkorPost = hasil.Skor(true);
            return r;
        }

        // CSV anonim: hanya data permainan, tanpa nama, email, atau identitas perangkat.
        public string KeCsv()
        {
            var sb = new StringBuilder();
            sb.Append("tense,pre_test,post_test,perubahan\n");
            foreach (BarisLaporan b in Baris)
            {
                sb.Append(b.Tense).Append(',').Append(Sel(b.Pre)).Append(',').Append(Sel(b.Post)).Append(',').Append(b.Perubahan).Append('\n');
            }

            sb.Append("total,").Append(SkorPre).Append(',').Append(SkorPost).Append(',').Append(Peningkatan >= 0 ? "+" : string.Empty).Append(Peningkatan).Append('\n');
            sb.Append("xp,").Append(Xp).Append(",,\n");
            sb.Append("rank,").Append(Rank).Append(",,\n");
            sb.Append("kristal,").Append(Kristal).Append(",,\n");
            return sb.ToString();
        }

        private static string Sel(bool? nilai) => nilai.HasValue ? (nilai.Value ? "benar" : "salah") : "-";
    }
}
