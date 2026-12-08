using System;
using System.Collections.Generic;

namespace TenseQuest.Model
{
    // Bentuk data save di disk. Hanya data permainan: tanpa nama, email, atau data pribadi lain.
    [Serializable]
    public class SaveData
    {
        public const int VersiSkemaSaatIni = 1;

        public int versiSkema = VersiSkemaSaatIni;
        public int xp;
        public int jawabanBenar;
        public int benarPertama;
        public List<string> misiSelesai = new List<string>();
        public List<string> kartuCodex = new List<string>();
        public List<string> kristal = new List<string>();
        // Pre/Post-Test per tense ("tense:1" benar, "tense:0" salah). Field baru: save lama tetap terbaca (kosong).
        public List<string> hasilPre = new List<string>();
        public List<string> hasilPost = new List<string>();
        public bool preSelesai;
        public bool postSelesai;
        public string pengaturanAudio = string.Empty;
        public string bahasa = "ID";
    }
}
