using System.Collections.Generic;

namespace TenseQuest.Model
{
    public enum ModePermainan
    {
        Belum,
        Expo,
        Kampanye
    }

    // Layar/scene tujuan. Nama scene Unity dipetakan oleh View, bukan di Core.
    public enum TujuanScene
    {
        Boot,
        MenuUtama,
        Intro,
        PetaWaktu,
        DuniaPresent,
        DuniaPast,
        Ending,
        DuniaFuture,
        DuniaLost
    }

    // Keadaan alur game: mode, scene saat ini, dan dunia yang sedang dimainkan. Hanya data.
    public class AlurGameModel
    {
        public ModePermainan Mode { get; set; }
        public TujuanScene SceneSaatIni { get; set; } = TujuanScene.Boot;
        public string DuniaAktif { get; set; }

        // Intro cerita sudah pernah dilihat (dipulihkan dari save): bila ya, Kampanye langsung ke Peta Waktu.
        public bool IntroSudah { get; set; }

        // Riwayat dunia yang sudah diselesaikan (id dunia), dunia berikutnya terbuka berurutan.
        public List<string> DuniaSelesai { get; } = new List<string>();
    }
}
