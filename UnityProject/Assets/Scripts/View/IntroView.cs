using System.Collections.Generic;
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
        private float berjalan;
        private bool sinopsis;
        private TMP_Text judulSlide;
        private TMP_Text isiSlide;
        private RectTransform bilah;
        private int slideSaatIni = -1;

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
            SerpihanLatar.Buat(kanvas, 22, UiKode.Cyan);
            judulSlide = UiKode.Teks(kanvas, "JudulSlide", string.Empty, 76, new Vector2(0, 150), new Vector2(1600, 120), FontStyles.Bold, UiKode.Emas);
            isiSlide = UiKode.Teks(kanvas, "IsiSlide", string.Empty, 40, new Vector2(0, -20), new Vector2(1400, 260));
            var jalur = UiKode.Gambar(kanvas, "Jalur", new Color(1f, 1f, 1f, 0.12f));
            jalur.rectTransform.anchoredPosition = new Vector2(0, -400);
            jalur.rectTransform.sizeDelta = new Vector2(1200, 10);
            var isiBar = UiKode.Gambar(jalur.transform, "Isi", UiKode.Cyan);
            isiBar.rectTransform.anchorMin = new Vector2(0, 0);
            isiBar.rectTransform.anchorMax = new Vector2(0, 1);
            isiBar.rectTransform.pivot = new Vector2(0, 0.5f);
            isiBar.rectTransform.offsetMin = isiBar.rectTransform.offsetMax = Vector2.zero;
            bilah = isiBar.rectTransform;
            UiKode.BuatTombol(kanvas, "Lewati", new Vector2(780, -460), new Vector2(260, 80), () => SesiGame.Alur.IntroSelesai(), UiKode.Tombol, 32);
            Suara.Sfx(JenisSfx.Mekar);
        }

        private void Update()
        {
            if (!sinopsis)
            {
                return;
            }

            berjalan += Time.unscaledDeltaTime;
            TampilkanSlide();
            sisaWaktu -= Time.unscaledDeltaTime;
            if (sisaWaktu <= 0f)
            {
                sinopsis = false;
                SesiGame.Alur.IntroSelesai();
            }
        }
        // Slide berganti menurut naskah Core; teks memudar masuk lalu keluar di ujung slide.
        private void TampilkanSlide()
        {
            IReadOnlyList<SlideCerita> slide = NaskahCerita.Intro;
            float skala = AturanMode.DurasiSinopsisExpo / NaskahCerita.TotalDurasi(slide);
            float detik = berjalan / skala;
            int indeks = NaskahCerita.IndeksPadaWaktu(slide, detik);
            if (indeks < 0)
            {
                return;
            }

            if (indeks != slideSaatIni)
            {
                slideSaatIni = indeks;
                judulSlide.text = slide[indeks].Judul;
                isiSlide.text = slide[indeks].Isi;
                Suara.Sfx(indeks == slide.Count - 1 ? JenisSfx.ZonaPulih : JenisSfx.PanelBuka);
            }

            float awal = 0f;
            for (int i = 0; i < indeks; i++) awal += slide[i].Durasi;
            float dalam = detik - awal;
            float alfa = Mathf.Clamp01(Mathf.Min(dalam / 0.6f, (slide[indeks].Durasi - dalam) / 0.6f));
            judulSlide.alpha = alfa;
            isiSlide.alpha = alfa;
            bilah.anchorMax = new Vector2(Mathf.Clamp01(berjalan / AturanMode.DurasiSinopsisExpo), 1f);
        }
    }
}
