using TenseQuest.Model;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

namespace TenseQuest.View
{
    // Pembangun UI lewat kode. Satuan kanvas: 3 unit = 1 piksel seni, dan skala kanvas selalu kelipatan bulat piksel layar,
    // sehingga UI punya kerapatan piksel yang sama dengan dunia game.
    internal static class UiKode
    {
        public const float Piksel = 3f;
        public const float Kecil = 33f;  // 1 piksel font = 1 piksel seni
        public const float Besar = 66f;
        public const float Judul = 78f;
        public const float JudulBesar = 156f;

        public static readonly Color Latar = Warna("#10131f");
        public static readonly Color Emas = Warna("#ffd76a");
        public static readonly Color Cyan = Warna("#7fe3ff");
        public static readonly Color Hijau = Warna("#8df0a0");
        public static readonly Color Merah = Warna("#ff9a86");
        public static readonly Color Redup = Warna("#b9c0d6");
        public static readonly Color Tinta = Warna("#3a2616");
        public static readonly Color Tombol = Warna("#33508c");

        public static Color Warna(string hex)
        {
            ColorUtility.TryParseHtmlString(hex, out Color c);
            return c;
        }

        public static Color WarnaDunia(string id) =>
            id == "PAST" ? Warna("#ffa45c") : id == "FUTURE" ? Warna("#6ff5c0") : id == "LOST" ? Warna("#c79cff") : Warna("#6fe0f7");

        public static float Bulat(float v) => Mathf.Round(v / Piksel) * Piksel;
        private static Vector2 Pos(Vector2 v) => new Vector2(Bulat(v.x), Bulat(v.y));
        private static Vector2 Uk(Vector2 v) => new Vector2(Mathf.Round(v.x / 6f) * 6f, Mathf.Round(v.y / 6f) * 6f);

        public static void SiapkanEventSystem()
        {
            if (Object.FindAnyObjectByType<EventSystem>() == null)
            {
                new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));
            }
        }

        public static RectTransform BuatKanvas(Transform induk, bool latar = true, int urutan = 0)
        {
            var go = new GameObject("Kanvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster), typeof(SkalaPiksel));
            go.transform.SetParent(induk, false);
            var kanvas = go.GetComponent<Canvas>();
            kanvas.renderMode = RenderMode.ScreenSpaceOverlay;
            kanvas.sortingOrder = urutan;
            var rt = (RectTransform)go.transform;
            if (latar) Penuhi(Gambar(rt, "Latar", Latar).rectTransform);
            return rt;
        }

        // Gambar latar 683x384 piksel seni, dibesarkan bulat sehingga selalu menutup layar.
        public static Image GambarLatar(Transform induk, string path)
        {
            Image g = Sprite(induk, "GambarLatar", path, Vector2.zero);
            g.raycastTarget = false;
            return g;
        }

        public static void Penuhi(RectTransform rt)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = rt.offsetMax = Vector2.zero;
        }

        public static RectTransform Wadah(Transform induk, string nama)
        {
            var go = new GameObject(nama, typeof(RectTransform));
            go.transform.SetParent(induk, false);
            return (RectTransform)go.transform;
        }

        public static RectTransform WadahPenuh(Transform induk, string nama)
        {
            RectTransform rt = Wadah(induk, nama);
            Penuhi(rt);
            return rt;
        }

        // Menempelkan elemen ke sudut/sisi layar; posisi dihitung dari sana.
        public static T Jangkar<T>(T k, float x, float y) where T : Component
        {
            var rt = (RectTransform)k.transform;
            Vector2 p = rt.anchoredPosition;
            rt.anchorMin = rt.anchorMax = new Vector2(x, y);
            rt.anchoredPosition = p;
            return k;
        }

        public static Image Gambar(Transform induk, string nama, Color warna)
        {
            var go = new GameObject(nama, typeof(RectTransform), typeof(Image));
            go.transform.SetParent(induk, false);
            var g = go.GetComponent<Image>();
            g.color = warna;
            return g;
        }

        // Gambar dengan ukuran asli (1 piksel seni = 3 unit), bisa dikali bilangan bulat.
        public static Image Sprite(Transform induk, string nama, string path, Vector2 posisi, int kali = 1)
        {
            Image g = Gambar(induk, nama, Color.white);
            g.sprite = Aset32.Gambar(path);
            g.raycastTarget = false;
            g.rectTransform.anchoredPosition = Pos(posisi);
            if (g.sprite != null) g.rectTransform.sizeDelta = g.sprite.rect.size * Piksel * kali;
            return g;
        }

        public static Image Panel(Transform induk, string nama, Vector2 posisi, Vector2 ukuran, string rupa = "Panel")
        {
            Image g = Gambar(induk, nama, Color.white);
            g.sprite = Aset32.Gambar("UI/" + rupa);
            g.type = Image.Type.Sliced;
            g.rectTransform.anchoredPosition = Pos(posisi);
            g.rectTransform.sizeDelta = Uk(ukuran);
            return g;
        }

        // Ukuran dibulatkan ke kelipatan yang tajam. Tebal dan miring diabaikan karena merusak grid piksel.
        public static TMP_Text Teks(Transform induk, string nama, string isi, float ukuran, Vector2 posisi, Vector2 dimensi,
            FontStyles gaya = FontStyles.Normal, Color? warna = null, TextAlignmentOptions rata = TextAlignmentOptions.Center)
        {
            var go = new GameObject(nama, typeof(RectTransform));
            go.transform.SetParent(induk, false);
            var t = go.AddComponent<TextMeshProUGUI>();
            t.font = Aset32.FontBaca;
            t.text = isi;
            t.fontSize = Mathf.Max(1, Mathf.Round(ukuran / 33f)) * 33f;
            t.fontStyle = gaya & ~(FontStyles.Bold | FontStyles.Italic);
            t.alignment = rata;
            t.color = warna ?? Color.white;
            t.raycastTarget = false;
            t.textWrappingMode = TextWrappingModes.Normal; // bawaan TMP adalah NoWrap bila induknya sedang tidak aktif
            t.lineSpacing = 12f;
            t.rectTransform.anchoredPosition = Pos(posisi);
            t.rectTransform.sizeDelta = Uk(dimensi);
            return t;
        }

        public static TMP_Text TeksJudul(Transform induk, string isi, Vector2 posisi, Vector2 dimensi, Color? warna = null, int kali = 1, TextAlignmentOptions rata = TextAlignmentOptions.Center)
        {
            TMP_Text t = Teks(induk, "Judul", isi, Judul, posisi, dimensi, FontStyles.Normal, warna ?? Emas, rata);
            t.font = Aset32.FontJudul;
            t.fontSize = Judul * kali;
            t.lineSpacing = 0f;
            t.textWrappingMode = TextWrappingModes.NoWrap;
            return t;
        }

        public static Button BuatTombol(Transform induk, string label, Vector2 posisi, Vector2 ukuran, System.Action klik, Color? warna = null, float besarTeks = 33, string rupa = "Tombol")
        {
            Image g = Panel(induk, "Tombol_" + label, posisi, ukuran, rupa);
            var b = g.gameObject.AddComponent<Button>();
            b.targetGraphic = g;
            b.transition = Selectable.Transition.SpriteSwap;
            bool biru = rupa == "Tombol";
            b.spriteState = new SpriteState
            {
                highlightedSprite = biru ? Aset32.Gambar("UI/TombolSorot") : null,
                selectedSprite = biru ? Aset32.Gambar("UI/TombolSorot") : null,
                pressedSprite = biru ? Aset32.Gambar("UI/TombolTekan") : null,
                disabledSprite = Aset32.Gambar(rupa == "RunePakai" ? "UI/RunePakai" : "UI/TombolMati")
            };
            b.onClick.AddListener(() =>
            {
                Suara.Sfx(rupa == "Rune" ? JenisSfx.RuneKlik : JenisSfx.KlikTombol);
                klik?.Invoke();
            });
            TMP_Text t = Teks(g.transform, "Label", label, besarTeks, new Vector2(0, 3), ukuran - new Vector2(18, 12));
            t.textWrappingMode = TextWrappingModes.NoWrap;
            g.gameObject.AddComponent<SorotTombol>();
            return b;
        }

        // Slider uGUI lewat kode (dapat digerakkan panah kiri/kanan saat terpilih). Nilai 0..1.
        public static Slider BuatSlider(Transform induk, Vector2 posisi, Vector2 ukuran, float nilai, System.Action<float> berubah)
        {
            Image akar = Panel(induk, "Slider", posisi, new Vector2(ukuran.x, 36), "BilahBingkai");
            RectTransform area = WadahPenuh(akar.transform, "Area");
            area.offsetMin = new Vector2(6, 6);
            area.offsetMax = new Vector2(-6, -6);
            Image isi = Gambar(area, "Isi", Cyan);
            isi.sprite = Aset32.Gambar("UI/BilahIsi");
            Penuhi(isi.rectTransform);
            Image pegangan = Panel(area, "Pegangan", Vector2.zero, new Vector2(30, 54), "TombolKunci");
            var slider = akar.gameObject.AddComponent<Slider>();
            slider.fillRect = isi.rectTransform;
            slider.handleRect = pegangan.rectTransform;
            pegangan.rectTransform.sizeDelta = new Vector2(30, 24);
            slider.targetGraphic = pegangan;
            slider.colors = new ColorBlock { normalColor = Color.white, highlightedColor = Emas, selectedColor = Emas, pressedColor = Redup, disabledColor = Color.gray, colorMultiplier = 1f };
            slider.value = nilai;
            if (berubah != null) slider.onValueChanged.AddListener(v => berubah(v));
            return slider;
        }

        // Bilah kemajuan: kembalian adalah RectTransform isi, diatur dengan IsiBilah.
        public static RectTransform Bilah(Transform induk, Vector2 posisi, float lebar, Color warna)
        {
            Image bingkai = Panel(induk, "Bilah", posisi, new Vector2(lebar, 36), "BilahBingkai");
            bingkai.raycastTarget = false;
            RectTransform area = WadahPenuh(bingkai.transform, "Area");
            area.offsetMin = new Vector2(6, 6);
            area.offsetMax = new Vector2(-6, -6);
            Image isi = Gambar(area, "Isi", warna);
            isi.sprite = Aset32.Gambar("UI/BilahIsi");
            isi.raycastTarget = false;
            Penuhi(isi.rectTransform);
            return isi.rectTransform;
        }

        public static void IsiBilah(RectTransform isi, float nilai) => isi.anchorMax = new Vector2(Mathf.Clamp01(nilai), 1f);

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

        public static void Pilih(Component c)
        {
            if (EventSystem.current != null && c != null) EventSystem.current.SetSelectedGameObject(c.gameObject);
        }
    }

    // Zoom bulat: 640x360 piksel seni minimal harus muat di layar.
    internal class SkalaPiksel : MonoBehaviour
    {
        private CanvasScaler skala;
        private Vector2Int terakhir;

        public static int Zoom => Mathf.Max(1, Mathf.Min(Screen.width / 640, Screen.height / 360));

        private void Awake()
        {
            skala = GetComponent<CanvasScaler>();
            skala.uiScaleMode = CanvasScaler.ScaleMode.ConstantPixelSize;
            skala.referencePixelsPerUnit = 96f;
            Terapkan();
        }

        private void Update()
        {
            if (terakhir.x != Screen.width || terakhir.y != Screen.height) Terapkan();
        }

        private void Terapkan()
        {
            terakhir = new Vector2Int(Screen.width, Screen.height);
            skala.scaleFactor = Zoom / UiKode.Piksel;
        }
    }

    // Label tombol turun satu piksel saat ditekan, dan memicu keterangan saat disorot mouse atau keyboard.
    internal class SorotTombol : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, ISelectHandler, IPointerDownHandler, IPointerUpHandler
    {
        public System.Action Disorot;
        public System.Action Lepas;
        private RectTransform label;

        private void Awake()
        {
            Transform t = transform.Find("Label");
            label = t != null ? (RectTransform)t : null;
        }

        public void OnPointerEnter(PointerEventData e) => Disorot?.Invoke();
        public void OnPointerExit(PointerEventData e)
        {
            Lepas?.Invoke();
            Geser(3);
        }

        public void OnSelect(BaseEventData e) => Disorot?.Invoke();
        public void OnPointerDown(PointerEventData e) => Geser(0);
        public void OnPointerUp(PointerEventData e) => Geser(3);

        private void Geser(float y)
        {
            if (label != null) label.anchoredPosition = new Vector2(label.anchoredPosition.x, y);
        }
    }
}
