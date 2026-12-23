using System;
using System.Collections.Generic;

namespace TenseQuest.Model
{
    // Keadaan satu misi anomali: petunjuk, bicara, kristal kata, dan mantra yang sudah berhasil.
    public class MisiMantraModel
    {
        public const int JumlahPetunjuk = 2;
        public const int JumlahKristal = 3;
        public const int JumlahMantra = 3;

        private readonly bool[] petunjuk = new bool[JumlahPetunjuk];
        private readonly bool[] kristal = new bool[JumlahKristal];

        public MisiData Misi { get; }
        public IReadOnlyList<MantraData> Mantra { get; }
        public bool SudahBicara { get; set; }
        public int IndeksMantra { get; set; }
        public int PercobaanSaatIni { get; set; } = 1;
        public bool BantuanDipakai { get; set; }
        public bool Selesai { get; set; }

        public MisiMantraModel(MisiData misi, IReadOnlyList<MantraData> mantra)
        {
            Misi = misi ?? throw new ArgumentNullException(nameof(misi));
            Mantra = mantra ?? throw new ArgumentNullException(nameof(mantra));
        }

        public MantraData MantraAktif => !Selesai && IndeksMantra < Mantra.Count ? Mantra[IndeksMantra] : null;

        public int PetunjukDitemukan => Hitung(petunjuk);
        public int KristalDitemukan => Hitung(kristal);
        public bool PetunjukSudah(int i) => petunjuk[i];
        public bool KristalSudah(int i) => kristal[i];

        public bool TandaiPetunjuk(int i) => Tandai(petunjuk, i);
        public bool TandaiKristal(int i) => Tandai(kristal, i);

        public bool SiapMerapal => !Selesai && SudahBicara && PetunjukDitemukan == JumlahPetunjuk && KristalDitemukan == JumlahKristal;

        // Kata yang tersimpan di kristal: kepingan jawaban mantra pertama, tanpa tanda baca.
        public string KataKristal(int i)
        {
            int ke = 0;
            foreach (string t in Mantra[0].Jawaban)
            {
                if (Kalimat.TandaBaca(t)) continue;
                if (ke == i) return t;
                ke++;
            }

            return "...";
        }

        private static bool Tandai(bool[] daftar, int i)
        {
            if (i < 0 || i >= daftar.Length || daftar[i]) return false;
            daftar[i] = true;
            return true;
        }

        private static int Hitung(bool[] daftar)
        {
            int n = 0;
            foreach (bool b in daftar) if (b) n++;
            return n;
        }
    }
}
