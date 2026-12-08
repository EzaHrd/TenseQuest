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
        public static ProgresKampanyeModel Kampanye { get; private set; } = new ProgresKampanyeModel();
        public static PenyimpananProgres Penyimpanan { get; private set; }
        public static BerkasSaveView Berkas { get; private set; }
        public static System.Collections.Generic.HashSet<string> MisiSelesai { get; } = new System.Collections.Generic.HashSet<string>();
        // Expo Showcase Mode tidak menyimpan (F12 mengubahnya ke false).
        public static bool SimpanAktif { get; set; } = true;

        // Pemuat dicek dengan operator Unity: bila objeknya sudah dihancurkan (mis. Play Mode diulang tanpa domain reload),
        // sesi dibuat ulang oleh Pastikan().
        public static bool Siap => Konten != null && Alur != null && Pemuat != null;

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
            Audio = null; // AudioView lama ikut hancur bersama sesi lama
            BuatAudio();
            BuatPenyimpanan();
            Alur.ModeDipilih += MulaiMode;
            return true;
        }

        // Aturan per mode ada di AturanMode (Core): Expo mulai kosong dan tidak menyimpan; Kampanye melanjutkan save.
        private static void MulaiMode(ModePermainan mode)
        {
            Kampanye = new ProgresKampanyeModel();
            MisiSelesai.Clear();
            SimpanAktif = AturanMode.SimpanKemajuan(mode);
            if (!AturanMode.MulaiDariKosong(mode) && SimpanAktif && Penyimpanan != null &&
                Penyimpanan.Muat(Kampanye, out SaveData data) == HasilMuatSave.Berhasil)
            {
                foreach (string id in data.misiSelesai)
                {
                    MisiSelesai.Add(id);
                }
            }

            Alur.Model.PreTestSelesai = Kampanye.Kalibrasi.PreSelesai;
        }

        private static void BuatPenyimpanan()
        {
            Berkas = new BerkasSaveView();
            Penyimpanan = new PenyimpananProgres(Berkas, new KodekJsonUnity());
            if (SimpanAktif && Penyimpanan.Muat(Kampanye, out SaveData data) == HasilMuatSave.Berhasil)
            {
                foreach (string id in data.misiSelesai)
                {
                    MisiSelesai.Add(id);
                }
            }
        }

        // Menyimpan kemajuan saat ini; dipanggil otomatis setelah misi pulih dan kristal didapat.
        public static void Simpan(ProgresDuniaModel dunia)
        {
            if (!SimpanAktif || Penyimpanan == null)
            {
                return;
            }

            Penyimpanan.PengaturanAudio = Audio != null ? Audio.Pengaturan.Serialisasi() : string.Empty;
            Penyimpanan.Simpan(Kampanye, dunia ?? new ProgresDuniaModel(), MisiSelesai);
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
            Kampanye = new ProgresKampanyeModel();
            MisiSelesai.Clear();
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
