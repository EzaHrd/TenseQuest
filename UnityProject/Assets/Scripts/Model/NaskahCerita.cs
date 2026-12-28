using System.Collections.Generic;

namespace TenseQuest.Model
{
    public class SlideCerita
    {
        public string Judul;
        public string Isi;
        public float Durasi; // detik
    }

    // Satu ucapan dalam bahasa Inggris (yang disuarakan) dan artinya.
    public class DwiBahasa
    {
        public readonly string En, Id;

        public DwiBahasa(string en, string id)
        {
            En = en;
            Id = id;
        }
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

        public static readonly DwiBahasa TerimaKasih = new DwiBahasa(
            "Everything is moving in its own time again. Thank you, traveler!",
            "Semuanya bergerak pada waktunya lagi. Terima kasih, penjelajah!");

        public static readonly DwiBahasa AltarBangun = new DwiBahasa(
            "The Crystal Altar is awake! The Time Wizard is waiting there. I will open a path for you.",
            "Crystal Altar sudah bangun! Time Wizard menunggu di sana. Aku akan membukakan jalan untukmu.");

        // Ucapan Professor Oliver saat pertama kali masuk ke satu dunia.
        public static DwiBahasa Sambutan(string idDunia)
        {
            switch (idDunia)
            {
                case "PAST":
                    return new DwiBahasa(
                        "Welcome to the Past World. Old events are falling apart here. Your sentences must say WHEN they happened.",
                        "Selamat datang di Past World. Kejadian lama di sini mulai runtuh. Kalimatmu harus menyatakan KAPAN semuanya terjadi.");
                case "FUTURE":
                    return new DwiBahasa(
                        "This city has not been built yet. Plans, schedules, and deadlines: your words will decide them.",
                        "Kota ini belum selesai dibangun. Rencana, jadwal, dan tenggat: kata-katamu yang akan menentukannya.");
                case "LOST":
                    return new DwiBahasa(
                        "Here live the things that would have happened. Be careful: nothing here is real until you name it.",
                        "Di sini tinggal hal-hal yang seharusnya terjadi. Hati-hati: tidak ada yang nyata sampai kamu menyebutnya.");
                default:
                    return new DwiBahasa(
                        "Time is broken here. Talk to people, look for clues, and collect word crystals. Then cast a sentence, and the world will obey its tense!",
                        "Waktu di sini rusak. Bicaralah dengan warga, cari petunjuk, dan kumpulkan kristal kata. Lalu rapalkan kalimat, dan dunia akan menuruti tense-nya!");
            }
        }

        // Tantangan Time Wizard di altar sebelum duel.
        public static DwiBahasa BossBuka(string idDunia)
        {
            switch (idDunia)
            {
                case "PAST":
                    return new DwiBahasa(
                        "I ruled these ruins long before you came. If you know what had happened, change my words!",
                        "Aku sudah menguasai reruntuhan ini jauh sebelum kau datang. Kalau kau tahu apa yang telah terjadi, ubah kalimatku!");
                case "FUTURE":
                    return new DwiBahasa(
                        "By tonight I will have rewritten tomorrow. Will you be standing here then?",
                        "Malam ini aku sudah akan selesai menulis ulang hari esok. Apakah kau masih akan berdiri di sini?");
                case "LOST":
                    return new DwiBahasa(
                        "I would have been your teacher, if time had been kind. Show me the sentence that never was.",
                        "Aku seharusnya menjadi gurumu, andai waktu berbaik hati. Tunjukkan kalimat yang tidak pernah ada itu.");
                default:
                    return new DwiBahasa(
                        "I hold this moment still because I am afraid of losing it. Move my words, if you can.",
                        "Aku menahan momen ini karena aku takut kehilangannya. Geser kalimatku, kalau kau bisa.");
            }
        }

        // Ucapan terakhir Time Wizard ketika sihirnya luruh.
        public static DwiBahasa BossKalah(string idDunia)
        {
            switch (idDunia)
            {
                case "PAST": return new DwiBahasa("So that is how it happened. I had forgotten.", "Jadi begitulah kejadiannya. Aku sudah lupa.");
                case "FUTURE": return new DwiBahasa("Then tomorrow will be yours to write.", "Kalau begitu, hari esok milikmu untuk ditulis.");
                case "LOST": return new DwiBahasa("If I had met you sooner, none of this would have happened.", "Andai aku bertemu denganmu lebih awal, semua ini tidak akan terjadi.");
                default: return new DwiBahasa("Time is moving again. It does not hurt as much as I feared.", "Waktu berjalan lagi. Ternyata tidak sesakit yang kutakutkan.");
            }
        }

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
            "Model 3D tokoh, makhluk, bangunan, dan benda: dibuat tim di Blender",
            "Gerakan dasar tokoh: Universal Animation Library oleh Quaternius (CC0)",
            "Tekstur foto: ambientCG (CC0)",
            "Foto langit: Poly Haven (CC0)",
            "Tekstur dasar efek pertarungan: Particle Pack oleh Kenney (CC0)",
            "Musik: karangan tim dengan instrumen VSCO 2 CE dari Versilian Studios (CC0)",
            "Efek suara: rekaman rubberduck, TinyWorlds, qubodup, dan kawan-kawan di OpenGameArt (CC0)",
            "Suara tokoh: Kokoro-82M oleh hexgrad (Apache 2.0)",
            "UI dan efek gambar: dibuat dengan kode oleh tim",
            "Font: Risque oleh Astigmatic, Andika oleh SIL (SIL OFL 1.1)",
            "Mesin: Unity 6",
            "",
            "Terima kasih telah memulihkan waktu!"
        };
    }
}
