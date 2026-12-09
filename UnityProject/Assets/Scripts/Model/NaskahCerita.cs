using System.Collections.Generic;

namespace TenseQuest.Model
{
    public class SlideCerita
    {
        public string Judul;
        public string Isi;
        public float Durasi; // detik
    }

    // Naskah intro "Chronos Shatter" (20 detik) dan ending Chronos Core. Core murni: View hanya menampilkan.
    public static class NaskahCerita
    {
        public const float DurasiIntro = 20f;

        public static readonly IReadOnlyList<SlideCerita> Intro = new[]
        {
            new SlideCerita { Judul = "Chronos Core", Isi = "Di jantung waktu, sebuah kristal menjaga semua jam dunia tetap berdetak.", Durasi = 4f },
            new SlideCerita { Judul = "Chronos Shatter", Isi = "Suatu malam, Chronos Core retak. Waktu terpecah menjadi serpihan yang tak bisa dibaca.", Durasi = 4f },
            new SlideCerita { Judul = "Present dan Past", Isi = "Clockwork Town membeku di hari ini, Stone Citadel terjebak di masa lalu.", Durasi = 4f },
            new SlideCerita { Judul = "Professor Oliver", Isi = "Hanya kamu, Time Traveler, yang bisa membaca tense dan memulihkan tiap zona.", Durasi = 4f },
            new SlideCerita { Judul = "Mulai!", Isi = "Pulihkan zona, kalahkan Time Wizard, dan satukan kembali Chronos Core.", Durasi = 4f }
        };

        public static float TotalDurasi(IReadOnlyList<SlideCerita> slide)
        {
            float total = 0f;
            foreach (SlideCerita s in slide) total += s.Durasi;
            return total;
        }

        // Indeks slide pada detik tertentu (menyentuh slide terakhir bila melewati total); -1 bila slide kosong.
        public static int IndeksPadaWaktu(IReadOnlyList<SlideCerita> slide, float detik)
        {
            if (slide.Count == 0) return -1;
            float batas = 0f;
            for (int i = 0; i < slide.Count; i++)
            {
                batas += slide[i].Durasi;
                if (detik < batas) return i;
            }

            return slide.Count - 1;
        }

        public static readonly IReadOnlyList<string> Kredit = new[]
        {
            "TENSE QUEST",
            "Game edukasi 2D top-down untuk belajar 8 tense bahasa Inggris",
            "",
            "Desain & Pemrograman: Tim Tense Quest",
            "Musik & SFX: dibuat tim dengan sintesis kode (milik proyek)",
            "Font: Silkscreen (SIL Open Font License 1.1)",
            "Mesin: Unity 6",
            "",
            "Terima kasih telah memulihkan waktu!"
        };
    }
}
