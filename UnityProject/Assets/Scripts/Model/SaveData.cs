using System;
using System.Collections.Generic;

namespace TenseQuest.Model
{
    // Bentuk data save di disk. Hanya data permainan: tanpa nama, email, atau data pribadi lain.
    [Serializable]
    public class SaveData
    {
        public const int VersiSkemaSaatIni = 2;

        public int versiSkema = VersiSkemaSaatIni;
        public int xp;
        public int jawabanBenar;
        public int benarPertama;
        public List<string> misiSelesai = new List<string>();
        public List<string> kartuCodex = new List<string>();
        public List<string> kristal = new List<string>();
        // Skema 2. Save skema 1 tetap terbaca: field baru kosong, field Pre/Post-Test lama diabaikan.
        public List<string> catatan = new List<string>();
        public List<string> pecahan = new List<string>();
        public List<string> tantangan = new List<string>();
        public List<string> teleport = new List<string>();
        public string kostum = "biru";
        public string jejak = "cahaya";
        public bool introSudah;
        public string pengaturanAudio = string.Empty;
        public string bahasa = "ID";
    }
}
