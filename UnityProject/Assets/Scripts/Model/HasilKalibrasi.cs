using System;
using System.Collections.Generic;

namespace TenseQuest.Model
{
    // Hasil Pre-Test dan Post-Test per tense (benar/salah). Satu soal per tense, jadi satu catatan per tense per tes.
    public class HasilKalibrasi
    {
        private readonly Dictionary<string, bool> pre = new Dictionary<string, bool>();
        private readonly Dictionary<string, bool> post = new Dictionary<string, bool>();

        public IReadOnlyDictionary<string, bool> Pre => pre;
        public IReadOnlyDictionary<string, bool> Post => post;

        public bool PreSelesai { get; set; }
        public bool PostSelesai { get; set; }

        public void Catat(bool postTest, string tense, bool benar)
        {
            if (string.IsNullOrEmpty(tense))
            {
                return;
            }

            (postTest ? post : pre)[tense] = benar;
        }

        public int Skor(bool postTest)
        {
            int n = 0;
            foreach (bool b in (postTest ? post : pre).Values)
            {
                if (b) n++;
            }

            return n;
        }

        public void Bersihkan()
        {
            pre.Clear();
            post.Clear();
            PreSelesai = PostSelesai = false;
        }

        // Bentuk teks untuk save: "tense:1" (benar) atau "tense:0" (salah).
        public List<string> Serialisasi(bool postTest)
        {
            var hasil = new List<string>();
            foreach (KeyValuePair<string, bool> p in postTest ? post : pre)
            {
                hasil.Add(p.Key + ":" + (p.Value ? "1" : "0"));
            }

            return hasil;
        }

        public void Pulihkan(bool postTest, IEnumerable<string> data, bool selesai)
        {
            Dictionary<string, bool> tujuan = postTest ? post : pre;
            tujuan.Clear();
            if (data != null)
            {
                foreach (string baris in data)
                {
                    if (string.IsNullOrEmpty(baris)) continue;
                    int i = baris.LastIndexOf(':');
                    if (i <= 0 || i != baris.Length - 2) continue;
                    char nilai = baris[i + 1];
                    if (nilai != '0' && nilai != '1') continue;
                    tujuan[baris.Substring(0, i)] = nilai == '1';
                }
            }

            if (postTest) PostSelesai = selesai; else PreSelesai = selesai;
        }
    }
}
