namespace TenseQuest.Model
{
    public enum JenisIntro { Sinopsis, PreTest }

    public enum JenisEnding { PenutupExpo, PostTest, Laporan }

    // Semua perbedaan perilaku Expo Showcase dan Full Campaign ada di sini; View tidak boleh bercabang menurut mode.
    public static class AturanMode
    {
        public static bool PakaiPreDanPostTest(ModePermainan mode) => mode == ModePermainan.Kampanye;

        public static bool SimpanKemajuan(ModePermainan mode) => mode == ModePermainan.Kampanye;

        public static bool PakaiPetaWaktu(ModePermainan mode) => mode == ModePermainan.Kampanye;

        public static bool TampilkanLaporan(ModePermainan mode) => mode == ModePermainan.Kampanye;

        // Expo mulai dari kemajuan kosong setiap kali; Kampanye melanjutkan save bila ada.
        public static bool MulaiDariKosong(ModePermainan mode) => mode == ModePermainan.Expo;

        public static JenisIntro IntroUntuk(ModePermainan mode) =>
            PakaiPreDanPostTest(mode) ? JenisIntro.PreTest : JenisIntro.Sinopsis;

        // Kampanye: Post-Test dulu bila belum dikerjakan, lalu Mastery Report Card. Expo: penutup Chronos Core saja.
        public static JenisEnding EndingUntuk(ModePermainan mode, bool postTestSelesai)
        {
            if (!PakaiPreDanPostTest(mode)) return JenisEnding.PenutupExpo;
            return postTestSelesai ? JenisEnding.Laporan : JenisEnding.PostTest;
        }

        // Sinopsis Expo otomatis lewat setelah detik ini (pemain juga bisa melewatinya).
        public const float DurasiSinopsisExpo = 20f;
    }
}
