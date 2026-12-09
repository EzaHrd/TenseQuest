using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

namespace TenseQuest.View
{
    // Bantuan kecil untuk membangun layar uGUI lewat kode (menu, intro, ending). Scene hanya berisi satu objek View.
    internal static class UiKode
    {
        public static readonly Color Latar = new Color(0.05f, 0.06f, 0.12f);
        public static readonly Color Emas = new Color(0.95f, 0.85f, 0.5f);
        public static readonly Color Cyan = new Color(0.4f, 0.85f, 1f);
        public static readonly Color Tombol = new Color(0.22f, 0.3f, 0.55f);

        public static void SiapkanEventSystem()
        {
            if (Object.FindAnyObjectByType<EventSystem>() == null)
            {
                new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));
            }
        }

        public static RectTransform BuatKanvas(Transform induk)
        {
            var go = new GameObject("Kanvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            go.transform.SetParent(induk, false);
            go.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
            var skala = go.GetComponent<CanvasScaler>();
            skala.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            skala.referenceResolution = new Vector2(1920, 1080);
            skala.matchWidthOrHeight = 0.5f;
            var rt = (RectTransform)go.transform;
            var latar = Gambar(rt, "Latar", Latar);
            latar.rectTransform.anchorMin = Vector2.zero;
            latar.rectTransform.anchorMax = Vector2.one;
            latar.rectTransform.offsetMin = latar.rectTransform.offsetMax = Vector2.zero;
            return rt;
        }

        public static Image Gambar(Transform induk, string nama, Color warna)
        {
            var go = new GameObject(nama, typeof(RectTransform), typeof(Image));
            go.transform.SetParent(induk, false);
            var g = go.GetComponent<Image>();
            g.color = warna;
            return g;
        }

        public static TMP_Text Teks(Transform induk, string nama, string isi, float ukuran, Vector2 posisi, Vector2 dimensi,
            FontStyles gaya = FontStyles.Normal, Color? warna = null, TextAlignmentOptions rata = TextAlignmentOptions.Center)
        {
            var go = new GameObject(nama, typeof(RectTransform));
            go.transform.SetParent(induk, false);
            var t = go.AddComponent<TextMeshProUGUI>();
            t.text = isi;
            t.fontSize = ukuran;
            t.fontStyle = gaya;
            t.alignment = rata;
            t.color = warna ?? Color.white;
            t.raycastTarget = false;
            t.rectTransform.anchoredPosition = posisi;
            t.rectTransform.sizeDelta = dimensi;
            return t;
        }

        public static Button BuatTombol(Transform induk, string label, Vector2 posisi, Vector2 ukuran, System.Action klik, Color? warna = null, float besarTeks = 30)
        {
            var g = Gambar(induk, "Tombol_" + label, warna ?? Tombol);
            g.rectTransform.anchoredPosition = posisi;
            g.rectTransform.sizeDelta = ukuran;
            var b = g.gameObject.AddComponent<Button>();
            b.targetGraphic = g;
            if (klik != null) b.onClick.AddListener(() => klik());
            Teks(g.transform, "Label", label, besarTeks, Vector2.zero, ukuran, FontStyles.Bold);
            return b;
        }

        // Slider uGUI lewat kode (dapat digerakkan panah kiri/kanan saat terpilih). Nilai 0..1.
        public static Slider BuatSlider(Transform induk, Vector2 posisi, Vector2 ukuran, float nilai, System.Action<float> berubah)
        {
            var akar = Gambar(induk, "Slider", new Color(0.12f, 0.14f, 0.24f));
            akar.rectTransform.anchoredPosition = posisi;
            akar.rectTransform.sizeDelta = ukuran;

            var isi = Gambar(akar.transform, "Isi", Cyan);
            isi.rectTransform.anchorMin = Vector2.zero;
            isi.rectTransform.anchorMax = Vector2.one;
            isi.rectTransform.offsetMin = isi.rectTransform.offsetMax = Vector2.zero;

            var pegangan = Gambar(akar.transform, "Pegangan", Color.white);
            pegangan.rectTransform.sizeDelta = new Vector2(24, ukuran.y + 18);

            var slider = akar.gameObject.AddComponent<Slider>();
            slider.fillRect = isi.rectTransform;
            slider.handleRect = pegangan.rectTransform;
            slider.targetGraphic = pegangan;
            slider.direction = Slider.Direction.LeftToRight;
            slider.minValue = 0f;
            slider.maxValue = 1f;
            slider.wholeNumbers = false;
            slider.value = nilai;
            slider.navigation = new Navigation { mode = Navigation.Mode.Automatic };
            if (berubah != null) slider.onValueChanged.AddListener(v => berubah(v));
            return slider;
        }

        public static void UbahLabel(Button tombol, string teks)
        {
            TMP_Text label = tombol.GetComponentInChildren<TMP_Text>();
            if (label != null) label.text = teks;
        }

        public static void Kosongkan(Transform wadah)
        {
            for (int i = wadah.childCount - 1; i >= 0; i--)
            {
                Transform anak = wadah.GetChild(i);
                anak.SetParent(null);
                Object.Destroy(anak.gameObject);
            }
        }
    }
}
