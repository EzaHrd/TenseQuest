using TenseQuest.Data;
using TenseQuest.Model;
using TenseQuest.Presenter;
using UnityEngine;

namespace TenseQuest.View
{
    // Satu sesi permainan yang dibagikan antar scene: konten CSV (dimuat sekali) dan presenter alur.
    // Dibuat oleh scene Boot. Bila sebuah scene dibuka langsung dari Editor, Pastikan() memuatnya sendiri
    // sehingga scene tetap bisa diuji tanpa lewat Boot.
    public static class SesiGame
    {
        public static KontenGame Konten { get; private set; }
        public static AlurGamePresenter Alur { get; private set; }
        public static SceneLoaderView Pemuat { get; private set; }
        public static string GalatMuat { get; private set; }
        public static AudioPresenter Audio { get; private set; }

        public static bool Siap => Konten != null && Alur != null;

        // Memuat CSV dan membuat presenter alur bila belum ada. Mengembalikan false bila konten gagal dimuat.
        public static bool Pastikan(TujuanScene sceneSaatIni = TujuanScene.Boot)
        {
            if (Siap)
            {
                return true;
            }

            HasilMuat hasil = KontenLoader.Muat(Application.streamingAssetsPath);
            if (!hasil.Berhasil)
            {
                GalatMuat = string.Join("\n", hasil.Galat);
                Debug.LogError("Konten gagal dimuat:\n" + GalatMuat);
                return false;
            }

            GalatMuat = null;
            Konten = hasil.Konten;
            Pemuat = SceneLoaderView.Buat();
            var model = new AlurGameModel { SceneSaatIni = sceneSaatIni };
            Alur = new AlurGamePresenter(Pemuat, model, Konten.Dunia);
            BuatAudio();
            return true;
        }

        private static void BuatAudio()
        {
            if (Audio != null)
            {
                return;
            }

            Audio = new AudioPresenter(AudioView.Buat(), new PengaturanAudioModel());
            Audio.Mulai();
        }

        // Untuk tes dan reset penuh (mis. keluar ke Boot).
        public static void Reset()
        {
            Konten = null;
            Alur = null;
            if (Pemuat != null)
            {
                Object.Destroy(Pemuat.gameObject); // objek DontDestroyOnLoad lama jangan bocor saat Boot dimuat ulang
            }

            Pemuat = null;
            GalatMuat = null;
        }
    }
}
