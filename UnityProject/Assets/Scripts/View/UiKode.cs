using TenseQuest.Model;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

namespace TenseQuest.View
{
    // Pembangun UI lewat kode. Satuan kanvas = piksel pada layar 1920 x 1080, lalu diskalakan halus ke resolusi lain.
    internal static class UiKode
    {
        public const float Kecil = 30f;
        public const float Judul = 58f;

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

        public static void SiapkanEventSystem()
        {
            if (Object.FindAnyObjectByType<EventSystem>() == null)
            {
                new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));
            }
        }

        public static RectTransform BuatKanvas(Transform induk, bool latar = true, int urutan = 0)
        {
            var go = new GameObject("Kanvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            go.transform.SetParent(induk, false);
            var kanvas = go.GetComponent<Canvas>();
            kanvas.renderMode = RenderMode.ScreenSpaceOverlay;
            kanvas.sortingOrder = urutan;
            var skala = go.GetComponent<CanvasScaler>();
            skala.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            skala.referenceResolution = new Vector2(1920f, 1080f);
            skala.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
            skala.referencePixelsPerUnit = 256f;
            var rt = (RectTransform)go.transform;
            if (latar) Penuhi(Gambar(rt, "Latar", Latar).rectTransform);
            return rt;
        }

        // Pemandangan dunia yang selalu menutup layar, dengan gerak perlahan supaya tidak terasa diam.
        public static Image GambarLatar(Transform induk, string path)
        {
            RectTransform w = WadahPenuh(induk, "GambarLatar");
            Image g = Gambar(w, "Isi", Color.white);
            g.sprite = AsetHD.Gambar(path);
            g.raycastTarget = false;
            Penuhi(g.rectTransform);
            var pas = g.gameObject.AddComponent<AspectRatioFitter>();
            pas.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent;
            pas.aspectRatio = 16f / 9f;
            w.gameObject.AddComponent<GeserPelan>();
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

        // Gambar dengan tinggi tertentu; lebarnya mengikuti bentuk asli.
        public static Image Sprite(Transform induk, string nama, string path, Vector2 posisi, float tinggi = 40f)
        {
            Image g = Gambar(induk, nama, Color.white);
            g.raycastTarget = false;
            g.rectTransform.anchoredPosition = posisi;
            GantiSprite(g, path, tinggi);
            return g;
        }

        public static void GantiSprite(Image g, string path, float tinggi)
        {
            g.sprite = AsetHD.Gambar(path);
            if (g.sprite != null) g.rectTransform.sizeDelta = new Vector2(tinggi * g.sprite.rect.width / g.sprite.rect.height, tinggi);
        }

        public static Image Panel(Transform induk, string nama, Vector2 posisi, Vector2 ukuran, string rupa = "Panel")
        {
            Image g = Gambar(induk, nama, Color.white);
            g.sprite = AsetHD.Gambar("UI/" + rupa);
            g.type = Image.Type.Sliced;
            // Bingkai ditipiskan pada kotak kecil supaya sudutnya tidak saling menimpa.
            Vector4 tepi = g.sprite != null ? g.sprite.border : Vector4.zero;
            float muat = Mathf.Min(ukuran.y / Mathf.Max(1f, tepi.y + tepi.w), ukuran.x / Mathf.Max(1f, tepi.x + tepi.z));
            g.pixelsPerUnitMultiplier = Mathf.Max(rupa.StartsWith("Panel") && rupa != "PanelTipis" ? 1.25f : rupa == "Slot" || rupa.StartsWith("Rune") ? 2.4f : 1f, 1f / Mathf.Max(0.05f, muat));
            g.rectTransform.anchoredPosition = posisi;
            g.rectTransform.sizeDelta = ukuran;
            return g;
        }

        public static TMP_Text Teks(Transform induk, string nama, string isi, float ukuran, Vector2 posisi, Vector2 dimensi,
            FontStyles gaya = FontStyles.Normal, Color? warna = null, TextAlignmentOptions rata = TextAlignmentOptions.Center)
        {
            var go = new GameObject(nama, typeof(RectTransform));
            go.transform.SetParent(induk, false);
            var t = go.AddComponent<TextMeshProUGUI>();
            t.font = AsetHD.FontBaca;
            t.text = isi;
            t.fontSize = ukuran;
            t.fontStyle = gaya;
            t.alignment = rata;
            t.color = warna ?? Color.white;
            t.raycastTarget = false;
            t.textWrappingMode = TextWrappingModes.Normal; // bawaan TMP adalah NoWrap bila induknya sedang tidak aktif
            t.lineSpacing = 0f;
            t.rectTransform.anchoredPosition = posisi;
            t.rectTransform.sizeDelta = dimensi;
            return t;
        }

        public static TMP_Text TeksJudul(Transform induk, string isi, Vector2 posisi, Vector2 dimensi, Color? warna = null, float kali = 1f, TextAlignmentOptions rata = TextAlignmentOptions.Center)
        {
            TMP_Text t = Teks(induk, "Judul", isi, Judul, posisi, dimensi, FontStyles.Normal, warna ?? Emas, rata);
            t.font = AsetHD.FontJudul;
            t.fontSize = Judul * kali;
            t.lineSpacing = 0f;
            t.textWrappingMode = TextWrappingModes.NoWrap;
            return t;
        }

        // Huruf judul bergradasi emas dengan tepi tinta, seperti papan nama toko jam.
        public static void Timbul(TMP_Text t)
        {
            t.enableVertexGradient = true;
            t.colorGradient = new VertexGradient(Warna("#fff3c4"), Warna("#fff3c4"), Warna("#ffb545"), Warna("#ff9a3d"));
            Material m = t.fontMaterial;
            m.EnableKeyword("UNDERLAY_ON");
            m.SetFloat("_FaceDilate", 0.12f);
            m.SetFloat("_OutlineWidth", 0.2f);
            m.SetColor("_OutlineColor", Warna("#3a1f12"));
            m.SetColor("_UnderlayColor", new Color(0.05f, 0.02f, 0.1f, 0.75f));
            m.SetFloat("_UnderlayOffsetY", -0.8f);
            m.SetFloat("_UnderlaySoftness", 0.25f);
            t.UpdateMeshPadding();
        }

        public static Button BuatTombol(Transform induk, string label, Vector2 posisi, Vector2 ukuran, System.Action klik, Color? warna = null, float besarTeks = Kecil, string rupa = "Tombol")
        {
            Image g = Panel(induk, "Tombol_" + label, posisi, ukuran, rupa);
            var b = g.gameObject.AddComponent<Button>();
            b.targetGraphic = g;
            b.transition = Selectable.Transition.SpriteSwap;
            bool biru = rupa == "Tombol";
            b.spriteState = new SpriteState
            {
                highlightedSprite = biru ? AsetHD.Gambar("UI/TombolSorot") : null,
                selectedSprite = biru ? AsetHD.Gambar("UI/TombolSorot") : null,
                pressedSprite = biru ? AsetHD.Gambar("UI/TombolTekan") : null,
                disabledSprite = AsetHD.Gambar(rupa == "RunePakai" ? "UI/RunePakai" : "UI/TombolMati")
            };
            b.onClick.AddListener(() =>
            {
                Suara.Sfx(rupa == "Rune" ? JenisSfx.RuneKlik : JenisSfx.KlikTombol);
                klik?.Invoke();
            });
            TMP_Text t = Teks(g.transform, "Label", label, besarTeks, new Vector2(0, 2), ukuran - new Vector2(36, 8), FontStyles.Bold);
            t.textWrappingMode = TextWrappingModes.NoWrap;
            t.enableAutoSizing = true;
            t.fontSizeMax = besarTeks;
            t.fontSizeMin = 18f;
            g.gameObject.AddComponent<SorotTombol>();
            return b;
        }

        // Slider uGUI lewat kode (dapat digerakkan panah kiri/kanan saat terpilih). Nilai 0..1.
        public static Slider BuatSlider(Transform induk, Vector2 posisi, Vector2 ukuran, float nilai, System.Action<float> berubah)
        {
            Image akar = Panel(induk, "Slider", posisi, new Vector2(ukuran.x, 34), "BilahBingkai");
            RectTransform area = WadahPenuh(akar.transform, "Area");
            area.offsetMin = new Vector2(6, 6);
            area.offsetMax = new Vector2(-6, -6);
            Image isi = Gambar(area, "Isi", Cyan);
            isi.sprite = AsetHD.Gambar("UI/BilahIsi");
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
            isi.sprite = AsetHD.Gambar("UI/BilahIsi");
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

    // Tombol membesar halus saat disorot dan mengecil saat ditekan, dan memicu keterangan untuk mouse maupun keyboard.
    internal class SorotTombol : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, ISelectHandler, IDeselectHandler, IPointerDownHandler, IPointerUpHandler
    {
        public System.Action Disorot;
        public System.Action Lepas;
        private float tuju = 1f;
        private float kini = 1f;

        private void OnDisable()
        {
            tuju = kini = 1f;
            transform.localScale = Vector3.one;
        }

        private void Update()
        {
            if (Mathf.Approximately(tuju, kini)) return;
            kini = Mathf.Abs(tuju - kini) < 0.001f ? tuju : Mathf.Lerp(kini, tuju, 1f - Mathf.Exp(-18f * Time.unscaledDeltaTime));
            transform.localScale = Vector3.one * kini;
        }

        public void OnPointerEnter(PointerEventData e)
        {
            tuju = 1.045f;
            Disorot?.Invoke();
        }

        public void OnPointerExit(PointerEventData e)
        {
            tuju = 1f;
            Lepas?.Invoke();
        }

        public void OnSelect(BaseEventData e)
        {
            tuju = 1.045f;
            Disorot?.Invoke();
        }

        public void OnDeselect(BaseEventData e) => tuju = 1f;
        public void OnPointerDown(PointerEventData e) => tuju = 0.95f;
        public void OnPointerUp(PointerEventData e) => tuju = 1.045f;
    }

    // Gambar latar bergeser dan membesar sangat pelan.
    internal class GeserPelan : MonoBehaviour
    {
        private void Update()
        {
            float t = Time.unscaledTime * 0.09f;
            var rt = (RectTransform)transform;
            rt.localScale = Vector3.one * (1.06f + 0.03f * Mathf.Sin(t));
            rt.anchoredPosition = new Vector2(Mathf.Sin(t * 1.3f) * 26f, Mathf.Cos(t * 0.9f) * 12f);
        }
    }

    // Panel muncul dengan memantul sedikit (kurva pegas teredam).
    internal class Muncul : MonoBehaviour
    {
        private float t;

        private void OnEnable()
        {
            t = 0f;
            transform.localScale = Vector3.one * 0.94f;
        }

        private void Update()
        {
            if (t > 0.5f) return;
            t += Time.unscaledDeltaTime;
            transform.localScale = Vector3.one * (t > 0.5f ? 1f : 1f - 0.06f * Mathf.Exp(-11f * t) * Mathf.Cos(16f * t));
        }
    }
}
