using System;
using System.Collections.Generic;

namespace TenseQuest.Model
{
    // Isi satu kartu Chronos Codex yang siap ditampilkan. Kartu terkunci hanya membawa nama tense.
    public class KartuCodexInfo
    {
        public string Tense;
        public bool Terbuka;
        public string Judul;
        public string GarisWaktu;
        public string Arti;
        public string RumusPositif;
        public string RumusNegatif;
        public string RumusTanya;
        public string Contoh;
    }

    // Buku saku 8 kartu tense (dunia Present dan Past). Kartu terbuka saat misi tense itu pulih. Core murni.
    public class CodexModel
    {
        public static readonly string[] UrutanTense =
        {
            "simple_present", "present_continuous", "present_perfect", "present_perfect_continuous",
            "simple_past", "past_continuous", "past_perfect", "past_perfect_continuous"
        };

        private readonly HashSet<string> terbuka = new HashSet<string>();

        public int Jumlah => UrutanTense.Length;
        public int IndeksAktif { get; private set; }
        public bool PanelTerbuka { get; set; }
        public int JumlahTerbuka => terbuka.Count;

        public bool TenseTerbuka(string tense) => terbuka.Contains(tense);

        // false bila tense tidak dikenal atau sudah terbuka.
        public bool Buka(string tense)
        {
            return Array.IndexOf(UrutanTense, tense) >= 0 && terbuka.Add(tense);
        }

        public void PilihIndeks(int indeks)
        {
            IndeksAktif = Math.Max(0, Math.Min(Jumlah - 1, indeks));
        }
    }
}
