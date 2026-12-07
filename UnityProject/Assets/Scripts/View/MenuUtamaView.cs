using TenseQuest.Model;
using TMPro;
using UnityEngine;

namespace TenseQuest.View
{
    // Menu utama: pilih Expo Showcase Mode atau Full Campaign Mode. Aturan tiap mode ada di Core (AturanMode/AlurGamePresenter).
    public class MenuUtamaView : MonoBehaviour
    {
        private PanelPengaturanView pengaturan;

        private void Update()
        {
            if (pengaturan != null && pengaturan.Terbuka && UnityEngine.InputSystem.Keyboard.current != null &&
                UnityEngine.InputSystem.Keyboard.current.escapeKey.wasPressedThisFrame)
            {
                pengaturan.Tutup();
            }
        }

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
            UiKode.Teks(kanvas, "Judul", "TENSE QUEST", 110, new Vector2(0, 330), new Vector2(1500, 150), FontStyles.Bold, UiKode.Emas);
            UiKode.Teks(kanvas, "Sub", "Pulihkan lini waktu dengan kekuatan tense!", 34, new Vector2(0, 235), new Vector2(1500, 60), FontStyles.Italic, new Color(0.7f, 0.75f, 0.9f));

            UiKode.BuatTombol(kanvas, "Expo Showcase Mode", new Vector2(-330, -40), new Vector2(560, 150),
                () => SesiGame.Alur.PilihMode(ModePermainan.Expo), new Color(0.85f, 0.55f, 0.25f), 38);
            UiKode.Teks(kanvas, "KetExpo", "5-7 menit. Tanpa Pre/Post-Test dan tanpa save.\nF5 kapan saja untuk reset ke menu.", 26, new Vector2(-330, -190), new Vector2(560, 100));

            UiKode.BuatTombol(kanvas, "Full Campaign Mode", new Vector2(330, -40), new Vector2(560, 150),
                () => SesiGame.Alur.PilihMode(ModePermainan.Kampanye), UiKode.Tombol, 38);
            UiKode.BuatTombol(kanvas, "Pengaturan", new Vector2(0, -400), new Vector2(420, 90), () => pengaturan.Tampilkan(), UiKode.Tombol, 34);
            pengaturan = new PanelPengaturanView(kanvas, true, null);

            UiKode.Teks(kanvas, "KetKampanye", "25-35 menit. Pre-Test, 8 misi + 2 boss,\nPost-Test, lalu Mastery Report Card.\nKemajuan disimpan.", 26, new Vector2(330, -200), new Vector2(560, 130));
        }
    }
}
