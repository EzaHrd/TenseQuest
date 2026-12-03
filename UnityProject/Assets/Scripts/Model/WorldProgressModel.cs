using System;
using System.Collections.Generic;

namespace TenseQuest.Model
{
    // Menyimpan progres dunia: persentase Timeline Stability per dunia, misi selesai, dan kartu Chronos Codex terbuka.
    public class WorldProgressModel
    {
        public const int TambahanStabilitasPerMisi = 25;
        public const int MaksimumStabilitas = 100;

        private readonly Dictionary<string, int> stabilitasPerDunia = new Dictionary<string, int>();
        private readonly HashSet<string> idMisiPulih = new HashSet<string>();
        private readonly List<MisiData> kartuCodexTerbuka = new List<MisiData>();

        public IReadOnlyList<MisiData> KartuCodexTerbuka => kartuCodexTerbuka;

        public int AmbilStabilitas(string idDunia)
        {
            if (string.IsNullOrEmpty(idDunia))
            {
                return 0;
            }

            return stabilitasPerDunia.TryGetValue(idDunia, out int nilai) ? nilai : 0;
        }

        public bool ApakahMisiPulih(string idMisi)
        {
            return !string.IsNullOrEmpty(idMisi) && idMisiPulih.Contains(idMisi);
        }

        public bool ApakahCodexTerbuka(string tense)
        {
            if (string.IsNullOrEmpty(tense))
            {
                return false;
            }

            return kartuCodexTerbuka.Exists(m => m.Tense == tense);
        }

        // Mengembalikan true hanya saat pertama kali misi ini dipulihkan (anti tambah 2x).
        public bool TandaiMisiPulih(MisiData misi)
        {
            if (misi == null || string.IsNullOrEmpty(misi.IdMisi))
            {
                return false;
            }

            if (!idMisiPulih.Add(misi.IdMisi))
            {
                return false;
            }

            string idDunia = string.IsNullOrEmpty(misi.IdDunia) ? "PRESENT" : misi.IdDunia;
            int saatIni = AmbilStabilitas(idDunia);
            stabilitasPerDunia[idDunia] = Math.Min(MaksimumStabilitas, saatIni + TambahanStabilitasPerMisi);

            if (!string.IsNullOrEmpty(misi.Tense) && !ApakahCodexTerbuka(misi.Tense))
            {
                kartuCodexTerbuka.Add(misi);
            }
            else if (string.IsNullOrEmpty(misi.Tense))
            {
                kartuCodexTerbuka.Add(misi);
            }

            return true;
        }
    }
}
