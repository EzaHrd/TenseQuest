using System.Collections.Generic;
using TenseQuest.Model;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace TenseQuest.View
{
    // Cerita pembuka "Chronos Shatter". Slide menurut naskah Core; bisa dimajukan atau dilewati kapan saja.
    public class IntroView : MonoBehaviour
    {
        private static readonly string[] Latar = { "Latar/Judul", "Latar/LOST", "Latar/PRESENT", "Latar/PAST", "Latar/PRESENT" };
        private static readonly string[] Tokoh = { null, "Potret/Penuh_Paradox", "Potret/Penuh_Lyra", "Potret/Penuh_Oliver", "Potret/Penuh_Pemain" };

        private float berjalan;
        private bool aktif;
        private int slideSaatIni = -1;
        private Image latar;
        private Image tokoh;
        private Image kilat;
        private TMP_Text judul;
        private TMP_Text isi;
        private RectTransform bilah;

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
            latar = UiKode.GambarLatar(kanvas, Latar[0]);
            latar.color = new Color(0.72f, 0.72f, 0.86f);
            SerpihanLatar.Buat(kanvas, 30, UiKode.Cyan);
            tokoh = UiKode.Sprite(kanvas, "Tokoh", Tokoh[1], new Vector2(0, 130), 520f);
            Image panel = UiKode.Jangkar(UiKode.Panel(kanvas, "Panel", new Vector2(0, 210), new Vector2(1560, 306)), 0.5f, 0f);
            judul = UiKode.TeksJudul(panel.transform, string.Empty, new Vector2(0, 84), new Vector2(1480, 90));
            isi = UiKode.Teks(panel.transform, "Isi", string.Empty, UiKode.Kecil, new Vector2(0, -24), new Vector2(1440, 150));
            bilah = UiKode.Bilah(panel.transform, new Vector2(0, -114), 720, UiKode.Cyan);
            kilat = UiKode.Gambar(kanvas, "Kilat", Color.clear);
            kilat.raycastTarget = false;
            UiKode.Penuhi(kilat.rectTransform);
            Button lanjut = UiKode.Jangkar(UiKode.BuatTombol(kanvas, "Lanjut", new Vector2(-150, -60), new Vector2(240, 78), Maju), 1f, 1f);
            UiKode.Jangkar(UiKode.BuatTombol(kanvas, "Lewati", new Vector2(-402, -60), new Vector2(240, 78), Selesai), 1f, 1f);
            UiKode.Pilih(lanjut);
            aktif = true;
            Tampilkan(0);
        }

        private void Update()
        {
            if (!aktif)
            {
                return;
            }

            if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
            {
                Selesai();
                return;
            }

            berjalan += Time.unscaledDeltaTime;
            IReadOnlyList<SlideCerita> slide = NaskahCerita.Intro;
            UiKode.IsiBilah(bilah, berjalan / NaskahCerita.TotalDurasi(slide));
            if (berjalan >= NaskahCerita.TotalDurasi(slide))
            {
                Selesai();
                return;
            }

            int indeks = NaskahCerita.IndeksPadaWaktu(slide, berjalan);
            if (indeks != slideSaatIni) Tampilkan(indeks);

            tokoh.rectTransform.anchoredPosition = new Vector2(0, (130 + Mathf.Sin(Time.unscaledTime * 1.6f) * 12f));
            kilat.color = new Color(1, 1, 1, Mathf.Max(0, kilat.color.a - Time.unscaledDeltaTime * 2.5f));
        }

        private void Tampilkan(int i)
        {
            slideSaatIni = i;
            SlideCerita s = NaskahCerita.Intro[i];
            judul.text = s.Judul.ToUpperInvariant();
            isi.text = s.Isi;
            latar.sprite = AsetHD.Gambar(Latar[i % Latar.Length]);
            string rupa = Tokoh[i % Tokoh.Length]; // slide pertama: gambar latarnya sudah memuat jam Chronos
            tokoh.enabled = rupa != null;
            if (rupa != null) UiKode.GantiSprite(tokoh, rupa, 560f);
            kilat.color = new Color(1, 1, 1, 0.7f);
            Suara.Sfx(i == 1 ? JenisSfx.GlitchAcak : i == NaskahCerita.Intro.Count - 1 ? JenisSfx.ZonaPulih : JenisSfx.Mekar);
        }

        private void Maju()
        {
            float awal = 0f;
            for (int i = 0; i <= slideSaatIni; i++) awal += NaskahCerita.Intro[i].Durasi;
            berjalan = awal;
        }

        private void Selesai()
        {
            if (!aktif) return;
            aktif = false;
            SesiGame.Kampanye.IntroSudah = true;
            SesiGame.Simpan();
            SesiGame.Alur.IntroSelesai();
        }
    }
}
