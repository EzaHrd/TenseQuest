namespace TenseQuest.Model
{
    public enum JenisEnding { PenutupExpo, Laporan }

    // Semua perbedaan perilaku Expo Showcase dan Full Campaign ada di sini; View tidak boleh bercabang menurut mode.
    public static class AturanMode
    {
        // Misi tunggal yang dimainkan di Expo: air mancur (Present Continuous), lalu duel Lyra. Total 5-7 menit.
        public const string DuniaExpo = "PRESENT";
        public const string MisiExpo = "PRESENT_M2";

        public static bool SimpanKemajuan(ModePermainan mode) => mode == ModePermainan.Kampanye;

        public static bool PakaiPetaWaktu(ModePermainan mode) => mode == ModePermainan.Kampanye;

        // Expo mulai dari kemajuan kosong setiap kali; Kampanye melanjutkan save bila ada.
        public static bool MulaiDariKosong(ModePermainan mode) => mode == ModePermainan.Expo;

        // Stability yang dibutuhkan agar altar boss terbuka.
        public static int AmbangAltar(ModePermainan mode) =>
            mode == ModePermainan.Expo ? ProgresDuniaModel.TambahanPerMisi : ProgresDuniaModel.StabilityMaks;

        public static bool MisiAktif(ModePermainan mode, string idMisi) => mode != ModePermainan.Expo || idMisi == MisiExpo;

        public static JenisEnding EndingUntuk(ModePermainan mode) =>
            mode == ModePermainan.Kampanye ? JenisEnding.Laporan : JenisEnding.PenutupExpo;

        // Sinopsis otomatis lewat setelah detik ini (pemain juga bisa melewatinya).
        public const float DurasiSinopsis = 25f;
    }
}
