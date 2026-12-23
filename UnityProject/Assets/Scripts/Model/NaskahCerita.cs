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
        public static readonly IReadOnlyList<SlideCerita> Intro = new[]
        {
            new SlideCerita { Judul = "Chronos Core", Isi = "Di jantung waktu, empat kristal menjaga kemarin, hari ini, dan besok tetap pada urutannya.", Durasi = AturanMode.DurasiSinopsis / 5f },
            new SlideCerita { Judul = "Chronos Shatter", Isi = "Suatu malam, Chronos Core retak. Waktu pecah, dan setiap benda lupa kapan ia seharusnya terjadi.", Durasi = AturanMode.DurasiSinopsis / 5f },
            new SlideCerita { Judul = "Time Wizard", Isi = "Empat Time Wizard mengambil kristalnya. Lyra ingin hari ini tidak pernah berakhir.", Durasi = AturanMode.DurasiSinopsis / 5f },
            new SlideCerita { Judul = "Professor Oliver", Isi = "\"Kalimat yang tepat bisa memperbaiki waktu. Pilih tense yang salah, dan dunia ikut berubah!\"", Durasi = AturanMode.DurasiSinopsis / 5f },
            new SlideCerita { Judul = "Time Traveler", Isi = "Itu kamu. Kumpulkan kata, susun mantranya, dan pulihkan waktu.", Durasi = AturanMode.DurasiSinopsis / 5f }
        };

        public const string PenutupExpo =
            "Lyra akhirnya membiarkan hari ini berganti menjadi besok.\nTiga dunia lain masih menunggu: Past, Future, dan Lost Timeline.\nMainkan Full Campaign untuk memulihkan semua 16 tense!";

        public const string PenutupKampanye =
            "Empat kristal kembali ke tempatnya, dan semua jam berdetak bersama lagi.\nOliver membaca surat yang tidak pernah ia kirim, lalu menatapmu lama.\n\"Murid ketigaku,\" katanya. \"You have been here all along.\"";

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
            "Tense Quest: petualangan 16 tense bahasa Inggris",
            "",
            "Desain dan pemrograman: Tim Tense Quest",
            "Clockwork Town dan tokoh awalnya: Julfikar",
            "Model 3D alam, desa, perabot, dan fiksi ilmiah: Quaternius (CC0)",
            "Tokoh, makhluk, dan boss: generator gambar Figma, dirapikan dengan skrip tim",
            "Tekstur tanah, UI, efek, musik, dan suara: dibuat dengan kode oleh tim",
            "Font: Risque oleh Astigmatic, Andika oleh SIL (SIL OFL 1.1)",
            "Mesin: Unity 6",
            "",
            "Terima kasih telah memulihkan waktu!"
        };
    }
}
