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
        // Build rilis (bukan Editor, bukan Development Build) menolak konten berlabel [DUMMY].
        public static bool TolakDummy => !Application.isEditor && !Debug.isDebugBuild;

        public static KontenGame Konten { get; private set; }
        public static AlurGamePresenter Alur { get; private set; }
        public static SceneLoaderView Pemuat { get; private set; }
        public static string GalatMuat { get; private set; }
        public static AudioPresenter Audio { get; private set; }
        public static ProgresKampanyeModel Kampanye { get; private set; } = new ProgresKampanyeModel();
        public static PenyimpananProgres Penyimpanan { get; private set; }

        // Pengaturan non-audio disimpan terpisah dari save kampanye agar tetap berlaku di Expo (yang tidak menyimpan progres).
        public const string KunciPengaturan = "tq.pengaturan";
        public static PengaturanGameModel Pengaturan { get; } = new PengaturanGameModel();
        private static bool pengaturanDimuat;

        public static void MuatPengaturan()
        {
            if (pengaturanDimuat)
            {
                return;
            }

            pengaturanDimuat = true;
            Pengaturan.Muat(PlayerPrefs.GetString(KunciPengaturan, string.Empty));
            TerapkanTampilan();
        }

        public static void SimpanPengaturan()
        {
            PlayerPrefs.SetString(KunciPengaturan, Pengaturan.Serialisasi());
            Audio?.SimpanPengaturan();
            PlayerPrefs.Save();
        }

        public static void TerapkanTampilan()
        {
            Resolusi r = Pengaturan.ResolusiDipilih;
            MutuGambar.Terapkan();
            Screen.SetResolution(r.Lebar, r.Tinggi, Pengaturan.LayarPenuh ? FullScreenMode.FullScreenWindow : FullScreenMode.Windowed);
        }

        // Kampanye baru: hapus berkas save dan semua progres di memori. Pengaturan tidak ikut terhapus.
        public static void HapusProgres()
        {
            Berkas?.Hapus();
            Kampanye = new ProgresKampanyeModel();
            MisiSelesai.Clear();
            if (Alur != null)
            {
                Alur.Model.IntroSudah = false;
                Alur.Model.DuniaSelesai.Clear();
                Alur.Model.DuniaAktif = null;
            }
        }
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

            HasilMuat hasil = KontenLoader.Muat(Application.streamingAssetsPath, TolakDummy);
            if (!hasil.Berhasil)
            {
                GalatMuat = string.Join("\n", hasil.Galat);
                Debug.LogError("Konten gagal dimuat:\n" + GalatMuat);
                return false;
            }

            GalatMuat = null;
            MuatPengaturan();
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

            Alur.Model.IntroSudah = mode == ModePermainan.Kampanye && Kampanye.IntroSudah;
        }

#if UNITY_EDITOR || DEVELOPMENT_BUILD
        // Penguji otomatis memakai folder lain agar save pemain tidak tersentuh.
        public static string FolderSaveUji { get; set; }
#endif

        private static void BuatPenyimpanan()
        {
#if UNITY_EDITOR || DEVELOPMENT_BUILD
            Berkas = new BerkasSaveView(FolderSaveUji);
#else
            Berkas = new BerkasSaveView();
#endif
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

        public static void Simpan()
        {
            var dunia = new ProgresDuniaModel();
            foreach (MisiData m in Konten.Misi)
            {
                if (MisiSelesai.Contains(m.IdMisi)) dunia.CatatMisiSelesai(m);
            }

            Simpan(dunia);
        }

        // Dipakai scene dunia bila dibuka langsung dari Editor.
        public static void MulaiTanpaMenu(ModePermainan mode, string idDunia)
        {
            Alur.Model.Mode = mode;
            Alur.Model.DuniaAktif = idDunia;
            Alur.Model.SceneSaatIni = AlurGamePresenter.SceneDunia(idDunia);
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
