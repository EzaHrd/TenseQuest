using System;
using System.Collections.Generic;

namespace TenseQuest.Model
{
    // Satu putaran Pre-Test atau Post-Test: urutan soal dan jawaban. Tidak ada percobaan ulang dan tidak ada kunci jawaban
    // yang diperlihatkan selama tes (agar Post-Test tetap adil). Core murni.
    public class SesiKalibrasi
    {
        private readonly List<KalibrasiData> soal;
        private readonly bool[] benar;

        public SesiKalibrasi(IReadOnlyList<KalibrasiData> semuaSoal, bool postTest)
        {
            if (semuaSoal == null) throw new ArgumentNullException(nameof(semuaSoal));
            PostTest = postTest;
            soal = new List<KalibrasiData>(semuaSoal.Count);
            foreach (KalibrasiData s in semuaSoal)
            {
                if (s.PostTest == postTest) soal.Add(s);
            }

            soal.Sort((a, b) => a.Urutan.CompareTo(b.Urutan));
            benar = new bool[soal.Count];
        }

        public bool PostTest { get; }
        public int Jumlah => soal.Count;
        public int Indeks { get; private set; }
        public bool Selesai => Indeks >= soal.Count;
        public KalibrasiData Aktif => Selesai ? null : soal[Indeks];

        public int Skor
        {
            get
            {
                int n = 0;
                foreach (bool b in benar) if (b) n++;
                return n;
            }
        }

        // pilihan 1..4. Mengembalikan null bila tes sudah selesai atau pilihan tidak valid.
        public bool? Jawab(int pilihan)
        {
            if (Selesai || pilihan < 1 || pilihan > Aktif.Pilihan.Length)
            {
                return null;
            }

            bool tepat = pilihan == Aktif.JawabanBenar;
            benar[Indeks] = tepat;
            Indeks++;
            return tepat;
        }

        public IEnumerable<(string tense, bool benar)> Hasil()
        {
            for (int i = 0; i < Indeks; i++)
            {
                yield return (soal[i].Tense, benar[i]);
            }
        }
    }
}
