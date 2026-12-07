using TenseQuest.Model;
using TenseQuest.Presenter;
using TMPro;
using UnityEngine;

namespace TenseQuest.View
{
    // Scene Intro: Expo menampilkan sinopsis singkat (lewat otomatis), Kampanye menjalankan Pre-Test.
    // Pilihan perilaku datang dari Core (AturanMode.IntroUntuk).
    public class IntroView : MonoBehaviour
    {
        private float sisaWaktu;
        private bool sinopsis;

        private void Start()
        {
            if (!SesiGame.Pastikan(TujuanScene.Intro))
            {
                return;
            }

            SesiGame.Alur.Model.SceneSaatIni = TujuanScene.Intro;
            if (SesiGame.Alur.Model.Mode == ModePermainan.Belum)
            {
                SesiGame.Alur.Model.Mode = ModePermainan.Expo; // scene dibuka langsung dari Editor
            }

            if (FindAnyObjectByType<ResetCepatView>() == null)
            {
                gameObject.AddComponent<ResetCepatView>();
            }

            UiKode.SiapkanEventSystem();
            RectTransform kanvas = UiKode.BuatKanvas(transform);

            if (AturanMode.IntroUntuk(SesiGame.Alur.Model.Mode) == JenisIntro.PreTest)
            {
                var panel = new KalibrasiPanelView(kanvas, () => SesiGame.Alur.KalibrasiSelesai());
                var presenter = new KalibrasiPresenter(panel, SesiGame.Konten.Kalibrasi, SesiGame.Kampanye.Kalibrasi);
                panel.Presenter = presenter;
                presenter.TesSelesai += _ => SesiGame.Simpan(null);
                presenter.Mulai(false);
                return;
            }

            sinopsis = true;
            sisaWaktu = AturanMode.DurasiSinopsisExpo;
            UiKode.Teks(kanvas, "Judul", "CHRONOS CORE RETAK", 70, new Vector2(0, 330), new Vector2(1600, 110), FontStyles.Bold, UiKode.Emas);
            UiKode.Teks(kanvas, "Sinopsis",
                "Waktu di Clockwork Town dan Ancient Stone Citadel terpecah.\nProfessor Oliver memanggilmu, Time Traveler.\n\nPulihkan tiap zona anomali dengan tense yang tepat,\nlalu kalahkan Time Wizard di Crystal Altar\nuntuk mengembalikan Chronos Core.",
                36, new Vector2(0, 80), new Vector2(1500, 400));
            UiKode.BuatTombol(kanvas, "Mulai Petualangan", new Vector2(0, -330), new Vector2(520, 110), () => SesiGame.Alur.IntroSelesai(), UiKode.Tombol, 38);
        }

        private void Update()
        {
            if (!sinopsis)
            {
                return;
            }

            sisaWaktu -= Time.unscaledDeltaTime;
            if (sisaWaktu <= 0f)
            {
                sinopsis = false;
                SesiGame.Alur.IntroSelesai();
            }
        }
    }
}
