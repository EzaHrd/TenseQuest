using System;
using System.Collections.Generic;

namespace TenseQuest.Model
{
    // Susunan Word Runes yang dipilih pemain untuk satu langkah duel. Mendukung klik (indeks) dan hotkey 1-9.
    // Core murni: View hanya menampilkan hasilnya.
    public class SusunanMantra
    {
        public const int HotkeyMaks = 9;

        private string[] rune = new string[0];
        private readonly List<int> dipilih = new List<int>();

        public IReadOnlyList<string> Rune => rune;
        public IReadOnlyList<int> Dipilih => dipilih;
        public int Jumlah => dipilih.Count;

        public void Mulai(string[] kumpulanRune)
        {
            rune = kumpulanRune ?? new string[0];
            dipilih.Clear();
        }

        public bool SudahDipilih(int indeks) => dipilih.Contains(indeks);

        // Memilih rune berdasarkan indeks asli (klik). false bila indeks salah atau sudah dipilih.
        public bool Pilih(int indeks)
        {
            if (indeks < 0 || indeks >= rune.Length || dipilih.Contains(indeks))
            {
                return false;
            }

            dipilih.Add(indeks);
            return true;
        }

        // Hotkey 1-9 memilih rune ke-n pada daftar asli (nomor tetap, tidak bergeser saat rune lain dipilih).
        public bool PilihNomor(int nomor)
        {
            if (nomor < 1 || nomor > HotkeyMaks)
            {
                return false;
            }

            return Pilih(nomor - 1);
        }

        public bool Lepas(int posisi)
        {
            if (posisi < 0 || posisi >= dipilih.Count)
            {
                return false;
            }

            dipilih.RemoveAt(posisi);
            return true;
        }

        public bool LepasTerakhir() => Lepas(dipilih.Count - 1);

        public void Bersihkan() => dipilih.Clear();

        public List<string> Token()
        {
            var hasil = new List<string>(dipilih.Count);
            foreach (int i in dipilih)
            {
                hasil.Add(rune[i]);
            }

            return hasil;
        }
    }

    // Tingkat Combo mantra beruntun: 0 = tidak ada, 1 = Good (2), 2 = Great (3-4), 3 = Perfect (5+).
    public static class TingkatCombo
    {
        public static int Hitung(int combo)
        {
            if (combo >= 5) return 3;
            if (combo >= 3) return 2;
            if (combo >= 2) return 1;
            return 0;
        }

        public static string Nama(int tingkat)
        {
            switch (tingkat)
            {
                case 1: return "Good";
                case 2: return "Great";
                case 3: return "Perfect";
                default: return string.Empty;
            }
        }
    }
}
