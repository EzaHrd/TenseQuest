using TenseQuest.Model;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace TenseQuest.View
{
    // Menu Jeda di scene dunia (Esc): Lanjutkan, Pengaturan, Kembali ke Peta Waktu (hanya Kampanye), Menu Utama.
    // Nama kelas dipertahankan karena sudah terpasang di scene dunia.
    public class KeluarDuniaView : MonoBehaviour
    {
        private TopDownPlayerView pemain;
        private GameObject panelJeda;
        private PanelPengaturanView pengaturan;
        private Button tombolLanjut;

        private bool JedaTerbuka => panelJeda != null && panelJeda.activeSelf;

        // Dipakai panel lain (mis. Codex) agar tidak terbuka/mengubah kunci gerak saat menu Jeda terbuka.
        public static bool JedaAktif { get; private set; }

        private void OnDestroy()
        {
            JedaAktif = false;
        }

        private void Start()
        {
            pemain = FindFirstObjectByType<TopDownPlayerView>();
        }

        private void Update()
        {
            if (Keyboard.current == null || !Keyboard.current.escapeKey.wasPressedThisFrame || !SesiGame.Siap)
            {
                return;
            }

            if (pengaturan != null && pengaturan.Terbuka)
            {
                pengaturan.Tutup();
            }
            else if (JedaTerbuka)
            {
                Lanjutkan();
            }
            else if (pemain != null && !pemain.GerakTerkunci)
            {
                Buka();
            }
        }

        private void Buka()
        {
            if (panelJeda == null)
            {
                Bangun();
            }

            pemain.SetMovementLocked(true);
            panelJeda.SetActive(true);
            JedaAktif = true;
            EventSystem.current?.SetSelectedGameObject(tombolLanjut.gameObject);
        }

        private void Lanjutkan()
        {
            panelJeda.SetActive(false);
            JedaAktif = false;
            pemain.SetMovementLocked(false);
        }

        private void Bangun()
        {
            RectTransform kanvas = UiKode.BuatKanvas(transform);
            kanvas.GetComponent<Canvas>().sortingOrder = 200;
            // Latar penuh dari UiKode dibuat agak transparan agar dunia tetap terlihat di belakang menu.
            kanvas.GetChild(0).GetComponent<Image>().color = new Color(0.02f, 0.03f, 0.08f, 0.8f);
            panelJeda = kanvas.gameObject;

            UiKode.Teks(kanvas, "Judul", "JEDA", 80, new Vector2(0, 300), new Vector2(800, 110), FontStyles(), UiKode.Emas);
            tombolLanjut = UiKode.BuatTombol(kanvas, "Lanjutkan (Esc)", new Vector2(0, 150), new Vector2(560, 90), Lanjutkan, UiKode.Tombol, 34);
            UiKode.BuatTombol(kanvas, "Pengaturan", new Vector2(0, 40), new Vector2(560, 90), () => pengaturan.Tampilkan(), UiKode.Tombol, 34);
            float y = -70f;
            if (SesiGame.Alur.Model.Mode == ModePermainan.Kampanye)
            {
                UiKode.BuatTombol(kanvas, "Kembali ke Peta Waktu", new Vector2(0, y), new Vector2(560, 90), () => SesiGame.Alur.KembaliKePeta(), UiKode.Tombol, 34);
                y -= 110f;
            }

            UiKode.BuatTombol(kanvas, "Menu Utama", new Vector2(0, y), new Vector2(560, 90), () => SesiGame.Alur.ResetCepat(), new Color(0.5f, 0.25f, 0.3f), 34);
            UiKode.Teks(kanvas, "Info", SesiGame.Alur.Model.Mode == ModePermainan.Kampanye ? "Kemajuan Kampanye tersimpan otomatis." : "Mode Expo tidak menyimpan kemajuan.", 24, new Vector2(0, y - 100), new Vector2(900, 50), TMPro.FontStyles.Italic, new Color(0.8f, 0.85f, 1f));

            pengaturan = new PanelPengaturanView(kanvas, false, () => EventSystem.current?.SetSelectedGameObject(tombolLanjut.gameObject));
        }

        private static TMPro.FontStyles FontStyles() => TMPro.FontStyles.Bold;
    }
}
