using TenseQuest.Model;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace TenseQuest.View
{
    // Menu utama: Full Campaign, Expo Showcase, pengaturan, dan kredit. Aturan tiap mode ada di Core (AturanMode/AlurGamePresenter).
    public class MenuUtamaView : MonoBehaviour
    {
        private PanelPengaturanView pengaturan;
        private GameObject kredit;
        private RectTransform logo;
        private TMP_Text keterangan;
        private Button tombolUtama;

        private void Start()
        {
            if (!SesiGame.Pastikan(TujuanScene.MenuUtama))
            {
                return;
            }

            SesiGame.Alur.Model.SceneSaatIni = TujuanScene.MenuUtama;
            if (FindAnyObjectByType<ResetCepatView>() == null)
            {
                gameObject.AddComponent<ResetCepatView>();
            }

            UiKode.SiapkanEventSystem();
            RectTransform kanvas = UiKode.BuatKanvas(transform);
            UiKode.GambarLatar(kanvas, "Latar/Judul");
            SerpihanLatar.Buat(kanvas, 26, UiKode.Emas);
            logo = UiKode.Wadah(kanvas, "Logo");
            logo.sizeDelta = new Vector2(1200, 260);
            UiKode.Sprite(logo, "Roda", "Objek/MukaJam", new Vector2(0, 18), 330f).color = new Color(1f, 1f, 1f, 0.55f);
            TMP_Text j = UiKode.TeksJudul(logo, "TENSE QUEST", new Vector2(0, 20), new Vector2(1500, 240), Color.white, 3f);
            UiKode.Timbul(j);
            UiKode.Teks(logo, "Sub", "Kata yang tepat, waktu yang pulih", UiKode.Kecil, new Vector2(0, -92), new Vector2(1000, 50), FontStyles.Bold, UiKode.Emas);

            bool adaSave = SesiGame.Berkas != null && SesiGame.Berkas.Baca() != null;
            tombolUtama = Tombol(kanvas, adaSave ? "LANJUTKAN" : "PETUALANGAN", new Vector2(0, 45), new Vector2(720, 126), "TombolEmas",
                () => SesiGame.Alur.PilihMode(ModePermainan.Kampanye),
                "Full Campaign: 4 dunia, 16 tense, dan 4 Time Wizard. Kemajuan tersimpan otomatis.");
            Tombol(kanvas, "EXPO SHOWCASE", new Vector2(0, -99), new Vector2(720, 126), "Tombol",
                () => SesiGame.Alur.PilihMode(ModePermainan.Expo),
                "Demo 5-7 menit: satu misi dan satu duel. Tidak menyimpan. F5 untuk mulai ulang.");
            pengaturan = new PanelPengaturanView(kanvas, true, () => UiKode.Pilih(tombolUtama));
            Kecil(kanvas, "Pengaturan", -252, () => pengaturan.Tampilkan(), "Suara, layar, kecepatan teks, dan bahasa dialog.");
            Kecil(kanvas, "Kredit", 0, () => kredit.SetActive(true), "Tim pembuat dan sumber aset.");
            Kecil(kanvas, "Keluar", 252, Application.Quit, "Tutup game.");

            Image latarKet = UiKode.Jangkar(UiKode.Panel(kanvas, "Keterangan", new Vector2(0, 78), new Vector2(1440, 84), "PanelTipis"), 0.5f, 0f);
            latarKet.raycastTarget = false;
            keterangan = UiKode.Teks(latarKet.transform, "Isi", string.Empty, UiKode.Kecil, Vector2.zero, new Vector2(1400, 60), FontStyles.Normal, UiKode.Redup);

            kredit = UiKode.Panel(kanvas, "PanelKredit", Vector2.zero, new Vector2(1320, 900)).gameObject;
            UiKode.TeksJudul(kredit.transform, "KREDIT", new Vector2(0, 360), new Vector2(900, 90));
            UiKode.Teks(kredit.transform, "Isi", string.Join("\n", NaskahCerita.Kredit), UiKode.Kecil, new Vector2(0, 15), new Vector2(1200, 600));
            UiKode.BuatTombol(kredit.transform, "Tutup", new Vector2(0, -372), new Vector2(360, 84), () => kredit.SetActive(false));
            kredit.SetActive(false);
            pengaturan.KeDepan();
            UiKode.Pilih(tombolUtama);
        }

        private Button Tombol(Transform kanvas, string label, Vector2 posisi, Vector2 ukuran, string rupa, System.Action klik, string info)
        {
            Button b = UiKode.BuatTombol(kanvas, string.Empty, posisi, ukuran, klik, null, UiKode.Kecil, rupa);
            UiKode.TeksJudul(b.transform, label, new Vector2(0, 6), ukuran, Color.white);
            b.GetComponent<SorotTombol>().Disorot = () => keterangan.text = info;
            return b;
        }

        private void Kecil(Transform kanvas, string label, float x, System.Action klik, string info)
        {
            Button b = UiKode.BuatTombol(kanvas, label, new Vector2(x, -222), new Vector2(234, 78), klik);
            b.GetComponent<SorotTombol>().Disorot = () => keterangan.text = info;
        }

        private void Update()
        {
            if (logo != null)
            {
                logo.anchoredPosition = new Vector2(0, (330 + Mathf.Sin(Time.unscaledTime * 1.4f) * 9f));
            }

            if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
            {
                if (pengaturan != null && pengaturan.Terbuka) pengaturan.Tutup();
                else if (kredit != null) kredit.SetActive(false);
            }
        }
    }
}
