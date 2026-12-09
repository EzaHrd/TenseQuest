using System;
using System.Collections.Generic;

namespace TenseQuest.Model
{
    // Progres satu dunia: Timeline Stability, misi yang sudah pulih, dan kartu Chronos Codex yang terbuka.
    // Hanya menyimpan data dan aturan hitungan sederhana; tidak bergantung pada UnityEngine.
    public class ProgresDuniaModel
    {
        public const int TambahanPerMisi = 25;
        public const int StabilityMaks = 100;

        private readonly HashSet<string> misiSelesai = new HashSet<string>();
        private readonly List<string> kartuCodex = new List<string>();

        public int Stability { get; private set; }

        // true setelah duel boss dunia ini dimenangkan dan kristal diterima.
        public bool KristalDidapat { get; private set; }

        public void DapatkanKristal()
        {
            KristalDidapat = true;
        }

        // Kode tense kartu Codex yang terbuka, urut sesuai waktu terbuka.
        public IReadOnlyList<string> KartuCodex => kartuCodex;

        public bool MisiSudahSelesai(string idMisi) => misiSelesai.Contains(idMisi);

        public bool KartuCodexTerbuka(string tense) => kartuCodex.Contains(tense);

        // Mengembalikan false (tanpa mengubah apa pun) bila misi itu sudah pernah dicatat,
        // sehingga Stability tidak bertambah dua kali.
        public bool CatatMisiSelesai(MisiData misi)
        {
            if (misi == null)
            {
                throw new ArgumentNullException(nameof(misi));
            }

            if (!misiSelesai.Add(misi.IdMisi))
            {
                return false;
            }

            Stability = Math.Min(StabilityMaks, Stability + TambahanPerMisi);
            if (!kartuCodex.Contains(misi.Tense))
            {
                kartuCodex.Add(misi.Tense);
            }

            return true;
        }
    }
}
