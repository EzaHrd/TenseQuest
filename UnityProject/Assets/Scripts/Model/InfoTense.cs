using System;
using System.Collections.Generic;

namespace TenseQuest.Model
{
    // Daftar resmi 16 tense: kode, nama tampil, dan dunianya. Core murni.
    public static class InfoTense
    {
        public static readonly string[] Semua =
        {
            "simple_present", "present_continuous", "present_perfect", "present_perfect_continuous",
            "simple_past", "past_continuous", "past_perfect", "past_perfect_continuous",
            "simple_future", "future_continuous", "future_perfect", "future_perfect_continuous",
            "simple_past_future", "past_future_continuous", "past_future_perfect", "past_future_perfect_continuous"
        };

        public static readonly string[] UrutanDunia = { "PRESENT", "PAST", "FUTURE", "LOST" };

        public static string Nama(string kode)
        {
            if (string.IsNullOrEmpty(kode)) return string.Empty;
            string[] kata = kode.Split('_');
            for (int i = 0; i < kata.Length; i++)
            {
                if (kata[i].Length > 0) kata[i] = char.ToUpperInvariant(kata[i][0]) + kata[i].Substring(1);
            }

            return string.Join(" ", kata);
        }

        // "Future Perfect [?]" -> future_perfect dan "?". false bila bukan label tense resmi.
        public static bool UraiLabel(string label, out string kode, out string pola)
        {
            kode = null;
            pola = "+";
            if (string.IsNullOrEmpty(label)) return false;
            int kurung = label.IndexOf('[');
            if (kurung >= 0 && kurung + 1 < label.Length) pola = label.Substring(kurung + 1, 1);
            string nama = (kurung >= 0 ? label.Substring(0, kurung) : label).Trim();
            string calon = nama.ToLowerInvariant().Replace(' ', '_');
            if (Array.IndexOf(Semua, calon) < 0) return false;
            kode = calon;
            return true;
        }

        public static int IndeksDunia(string idDunia) => Math.Max(0, Array.IndexOf(UrutanDunia, idDunia));

        public static IEnumerable<string> UntukDunia(string idDunia)
        {
            int awal = IndeksDunia(idDunia) * 4;
            for (int i = 0; i < 4; i++) yield return Semua[awal + i];
        }
    }
}
