using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace TenseQuest.View
{
    // HUD kecil di kiri atas: bar Timeline Stability dan pemberitahuan kartu Chronos Codex terbuka.
    // Dibuat lewat kode di bawah canvas supaya tidak perlu mengedit scene.
    public class StabilityHudView : MonoBehaviour
    {
        private const float DurasiToast = 3.5f;

        [SerializeField] private TMP_Text label;
        [SerializeField] private Image isiBar;
        [SerializeField] private bool dibangun;
        [SerializeField] private TMP_Text toast;
        private Coroutine toastBerjalan;

        public const string PathPrefab = "Prefabs/UI/HudStability";

        public static StabilityHudView Buat(Transform canvas)
        {
            var objek = new GameObject("HudStability", typeof(RectTransform));
            objek.transform.SetParent(canvas, false);
            var hud = objek.AddComponent<StabilityHudView>();
            hud.Bangun();
            return hud;
        }

        public void Perbarui(int nilai)
        {
            int persen = Mathf.Clamp(nilai, 0, 100);
            label.text = $"Timeline Stability: {persen}%";
            isiBar.rectTransform.anchorMax = new Vector2(persen / 100f, 1f);
        }

        public void TampilkanKartuCodex(string namaKartu)
        {
            toast.text = $"Kartu Chronos Codex terbuka: {namaKartu}";
            Suara.Sfx(TenseQuest.Model.JenisSfx.CodexTerbuka);
            toast.gameObject.SetActive(true);
            if (toastBerjalan != null)
            {
                StopCoroutine(toastBerjalan);
            }

            toastBerjalan = StartCoroutine(SembunyikanToast());
        }

        private IEnumerator SembunyikanToast()
        {
            yield return new WaitForSeconds(DurasiToast);
            toast.gameObject.SetActive(false);
            toastBerjalan = null;
        }

        private void Bangun()
        {
            if (dibangun)
            {
                return;
            }

            dibangun = true;
            var rect = (RectTransform)transform;
            rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(0f, 1f);
            rect.anchoredPosition = new Vector2(24, -24);
            rect.sizeDelta = new Vector2(360, 76);

            label = BuatTeks("Label", 22, new Vector2(0, -2), new Vector2(360, 30), TextAlignmentOptions.Left);

            var latarBar = new GameObject("LatarBar", typeof(RectTransform)).AddComponent<Image>();
            latarBar.transform.SetParent(transform, false);
            latarBar.color = new Color(0f, 0f, 0f, 0.6f);
            latarBar.raycastTarget = false;
            var rl = latarBar.rectTransform;
            rl.anchorMin = rl.anchorMax = rl.pivot = new Vector2(0f, 1f);
            rl.anchoredPosition = new Vector2(0, -36);
            rl.sizeDelta = new Vector2(360, 20);

            isiBar = new GameObject("IsiBar", typeof(RectTransform)).AddComponent<Image>();
            isiBar.transform.SetParent(latarBar.transform, false);
            isiBar.color = new Color(0.4f, 0.85f, 1f, 1f);
            isiBar.raycastTarget = false;
            var ri = isiBar.rectTransform;
            ri.anchorMin = Vector2.zero;
            ri.anchorMax = new Vector2(0f, 1f);
            ri.offsetMin = ri.offsetMax = Vector2.zero;

            toast = BuatTeks("Toast", 22, new Vector2(0, -64), new Vector2(560, 34), TextAlignmentOptions.Left);
            toast.color = new Color(1f, 0.92f, 0.5f);
            toast.gameObject.SetActive(false);

            Perbarui(0);
        }

        private TMP_Text BuatTeks(string nama, float ukuran, Vector2 posisi, Vector2 dimensi, TextAlignmentOptions rata)
        {
            var teks = new GameObject(nama, typeof(RectTransform)).AddComponent<TextMeshProUGUI>();
            teks.transform.SetParent(transform, false);
            teks.fontSize = ukuran;
            teks.alignment = rata;
            teks.color = Color.white;
            teks.raycastTarget = false;
            teks.textWrappingMode = TextWrappingModes.NoWrap;
            var rt = teks.rectTransform;
            rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0f, 1f);
            rt.anchoredPosition = posisi;
            rt.sizeDelta = dimensi;
            return teks;
        }
    }
}
