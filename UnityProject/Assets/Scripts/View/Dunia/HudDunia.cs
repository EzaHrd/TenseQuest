using TenseQuest.Model;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace TenseQuest.View
{
    // HUD: stability, tujuan, peta kecil, tombol interaksi, dan pemberitahuan singkat.
    internal class HudDunia
    {
        private const int PetaL = 92;
        private const int PetaT = 62;

        private readonly RectTransform akar;
        private readonly RectTransform bilah;
        private readonly TMP_Text stability;
        private readonly TMP_Text tujuan;
        private readonly TMP_Text koleksi;
        private readonly RawImage peta;
        private readonly RectTransform prompt;
        private readonly TMP_Text labelPrompt;
        private readonly Image petunjukTombol;
        private readonly Image latarToast;
        private readonly TMP_Text toast;
        private readonly RectTransform titikTujuan;
        private float toastSampai;

        public HudDunia(RectTransform kanvas, string namaDunia, Color warna, Texture2D gambarPeta)
        {
            akar = UiKode.WadahPenuh(kanvas, "Hud");
            Image kiri = UiKode.Jangkar(UiKode.Panel(akar, "Stability", new Vector2(273, -81), new Vector2(516, 132)), 0f, 1f);
            kiri.raycastTarget = false;
            UiKode.Teks(kiri.transform, "Nama", namaDunia, 33, new Vector2(-54, 27), new Vector2(330, 48), FontStyles.Normal, warna, TextAlignmentOptions.Left);
            stability = UiKode.Teks(kiri.transform, "Persen", "0%", 33, new Vector2(168, 27), new Vector2(120, 48), FontStyles.Normal, Color.white, TextAlignmentOptions.Right);
            bilah = UiKode.Bilah(kiri.transform, new Vector2(0, -24), 450, warna);

            Image t = UiKode.Jangkar(UiKode.Panel(akar, "Tujuan", new Vector2(453, -186), new Vector2(876, 66), "PanelTipis"), 0f, 1f);
            t.raycastTarget = false;
            tujuan = UiKode.Teks(t.transform, "Isi", string.Empty, 33, new Vector2(0, 0), new Vector2(840, 48), FontStyles.Normal, UiKode.Emas, TextAlignmentOptions.Left);
            tujuan.textWrappingMode = TextWrappingModes.NoWrap;

            Image bingkai = UiKode.Jangkar(UiKode.Panel(akar, "PetaKecil", new Vector2(-171, -126), new Vector2(PetaL * 3 + 30, PetaT * 3 + 30)), 1f, 1f);
            bingkai.raycastTarget = false;
            var go = new GameObject("Gambar", typeof(RectTransform), typeof(RawImage));
            go.transform.SetParent(bingkai.transform, false);
            peta = go.GetComponent<RawImage>();
            peta.texture = gambarPeta;
            peta.raycastTarget = false;
            peta.rectTransform.sizeDelta = new Vector2(PetaL * 3, PetaT * 3);
            titikTujuan = UiKode.Sprite(peta.transform, "Tujuan", "UI/Ikon_Titik", Vector2.zero).rectTransform;
            titikTujuan.GetComponent<Image>().color = UiKode.Emas;
            titikTujuan.gameObject.AddComponent<Kedip>();
            UiKode.Sprite(peta.transform, "Pemain", "UI/Ikon_Titik", Vector2.zero);
            Image kotakKoleksi = UiKode.Jangkar(UiKode.Panel(akar, "Koleksi", new Vector2(-171, -285), new Vector2(306, 96), "PanelTipis"), 1f, 1f);
            kotakKoleksi.raycastTarget = false;
            koleksi = UiKode.Teks(kotakKoleksi.transform, "Isi", string.Empty, 33, Vector2.zero, new Vector2(288, 84));

            petunjukTombol = UiKode.Jangkar(UiKode.Panel(akar, "Tombol", new Vector2(0, 42), new Vector2(996, 60), "PanelTipis"), 0.5f, 0f);
            petunjukTombol.raycastTarget = false;
            UiKode.Teks(petunjukTombol.transform, "Isi", "[E] Periksa   [Tab] Codex   [M] Peta   [Shift] Lari   [Esc] Jeda", 33, Vector2.zero, new Vector2(972, 48), FontStyles.Normal, UiKode.Redup);

            Image pr = UiKode.Panel(akar, "Prompt", Vector2.zero, new Vector2(390, 66), "PanelTipis");
            pr.raycastTarget = false;
            prompt = pr.rectTransform;
            prompt.anchorMin = prompt.anchorMax = Vector2.zero;
            Image kunci = UiKode.Panel(prompt, "Kunci", new Vector2(-159, 0), new Vector2(48, 48), "TombolKunci");
            UiKode.Teks(kunci.transform, "E", "E", 33, new Vector2(0, 3), new Vector2(48, 48), FontStyles.Normal, UiKode.Tinta);
            labelPrompt = UiKode.Teks(prompt, "Label", string.Empty, 33, new Vector2(27, 0), new Vector2(324, 48));
            labelPrompt.textWrappingMode = TextWrappingModes.NoWrap;

            latarToast = UiKode.Jangkar(UiKode.Panel(akar, "Toast", new Vector2(66, -72), new Vector2(1200, 96), "PanelSihir"), 0.5f, 1f);
            latarToast.raycastTarget = false;
            toast = UiKode.Teks(latarToast.transform, "Isi", string.Empty, 33, Vector2.zero, new Vector2(1140, 72), FontStyles.Normal, UiKode.Emas);
            latarToast.gameObject.SetActive(false);
        }

        public void Tampak(bool ya) => akar.gameObject.SetActive(ya);
        public void TampakTombol(bool ya) => petunjukTombol.gameObject.SetActive(ya);

        public void AturStability(int persen)
        {
            stability.text = persen + "%";
            UiKode.IsiBilah(bilah, persen / 100f);
        }

        public void AturTujuan(string teks)
        {
            if (tujuan.text == teks) return;
            tujuan.text = teks;
            float w = Mathf.Ceil((tujuan.GetPreferredValues(teks).x + 42f) / 6f) * 6f;
            var kotak = (RectTransform)tujuan.transform.parent;
            kotak.sizeDelta = new Vector2(w, 66);
            kotak.anchoredPosition = new Vector2(15 + w / 2f, -186);
            tujuan.rectTransform.sizeDelta = new Vector2(w - 36f, 48);
        }

        public void AturKoleksi(int pecahan, int total, int xp) => koleksi.text = $"Pecahan {pecahan}/{total}\nXP {xp}";

        public void Toast(string teks, float detik = 3.5f)
        {
            toast.text = teks;
            latarToast.rectTransform.sizeDelta = new Vector2(Mathf.Clamp(Mathf.Ceil((toast.GetPreferredValues(teks).x + 90) / 6f) * 6f, 420, 960), 114);
            toast.rectTransform.sizeDelta = latarToast.rectTransform.sizeDelta - new Vector2(60, 24);
            latarToast.gameObject.SetActive(true);
            toastSampai = Time.unscaledTime + detik;
        }

        public void Perbarui(Vector2 pemain, string label, Vector2 posisiLabel, Vector2? target)
        {
            if (latarToast.gameObject.activeSelf && Time.unscaledTime > toastSampai) latarToast.gameObject.SetActive(false);

            float u = (Mathf.Floor(pemain.x) - PetaDunia.X0 - PetaL / 2) / PetaDunia.Lebar, v = (Mathf.Floor(pemain.y) - PetaDunia.Y0 - PetaT / 2) / PetaDunia.Tinggi;
            peta.uvRect = new Rect(u, v, (float)PetaL / PetaDunia.Lebar, (float)PetaT / PetaDunia.Tinggi);
            titikTujuan.gameObject.SetActive(target.HasValue);
            if (target.HasValue)
            {
                Vector2 d = target.Value - pemain;
                d.x = Mathf.Clamp(d.x, -PetaL / 2 + 3, PetaL / 2 - 3);
                d.y = Mathf.Clamp(d.y, -PetaT / 2 + 3, PetaT / 2 - 3);
                titikTujuan.anchoredPosition = new Vector2(Mathf.Round(d.x) * 3f, Mathf.Round(d.y) * 3f);
            }

            bool ada = label != null && KameraPiksel.Aktif != null;
            prompt.gameObject.SetActive(ada);
            if (!ada) return;
            if (labelPrompt.text != label)
            {
                labelPrompt.text = label;
                float w = Mathf.Ceil((labelPrompt.GetPreferredValues(label).x + 108) / 6f) * 6f;
                prompt.sizeDelta = new Vector2(w, 66);
                ((RectTransform)prompt.Find("Kunci")).anchoredPosition = new Vector2(-w / 2 + 36, 0);
                labelPrompt.rectTransform.sizeDelta = new Vector2(w - 72, 48);
            }

            Vector2 layar = KameraPiksel.Aktif.KeLayar(posisiLabel) * UiKode.Piksel / SkalaPiksel.Zoom;
            float atas = Screen.height * UiKode.Piksel / SkalaPiksel.Zoom - 60f;
            prompt.anchoredPosition = new Vector2(UiKode.Bulat(layar.x), UiKode.Bulat(Mathf.Min(layar.y, atas)));
        }

        // Peta 1 piksel per tile, dipakai peta kecil dan peta besar.
        public static Texture2D BuatGambarPeta(PetaDunia p)
        {
            Color32 dasar, air, jalan, lantai, bangunan, pohon = new Color32(0, 0, 0, 0);
            switch (p.IdDunia)
            {
                case "PAST": dasar = Hex("#8f7a4f"); air = Hex("#3e6a7d"); jalan = Hex("#c9a76a"); lantai = Hex("#d8c8a4"); bangunan = Hex("#5b3a2e"); break;
                case "FUTURE": dasar = Hex("#4a6f86"); air = Hex("#2ec4d6"); jalan = Hex("#9db4c8"); lantai = Hex("#d6e6f0"); bangunan = Hex("#2b3d5e"); break;
                case "LOST": dasar = Hex("#6a5a9a"); air = Hex("#1c1638"); jalan = Hex("#a99ad0"); lantai = Hex("#dccff5"); bangunan = Hex("#3a2a66"); break;
                default: dasar = Hex("#5fa552"); air = Hex("#3b8fd0"); jalan = Hex("#d9b478"); lantai = Hex("#e6ddc8"); bangunan = Hex("#8a4b38"); break;
            }

            var warna = new Color32[PetaDunia.Lebar * PetaDunia.Tinggi];
            for (int y = 0; y < PetaDunia.Tinggi; y++)
            {
                for (int x = 0; x < PetaDunia.Lebar; x++)
                {
                    warna[y * PetaDunia.Lebar + x] = p.Tile[x, y] == JenisTile.Lantai ? lantai : p.Tile[x, y] == JenisTile.Jalan ? jalan : p.Air[x, y] ? air : dasar;
                }
            }

            foreach (Penempatan d in p.Dekor)
            {
                bool rumah = d.Kunci.StartsWith("Bangunan/");
                pohon = Color32.Lerp(dasar, new Color32(20, 30, 30, 255), 0.35f);
                int r = rumah ? 2 : d.Kunci.Contains("Pohon") || d.Kunci.Contains("Tree") ? 0 : -1;
                for (int dx = -r; dx <= r; dx++)
                {
                    for (int dy = 0; dy <= r; dy++)
                    {
                        int x = Mathf.FloorToInt(d.X) + dx, y = Mathf.FloorToInt(d.Y) + dy;
                        if (PetaDunia.Dalam(x, y)) warna[(y - PetaDunia.Y0) * PetaDunia.Lebar + x - PetaDunia.X0] = rumah ? bangunan : pohon;
                    }
                }
            }

            var t = new Texture2D(PetaDunia.Lebar, PetaDunia.Tinggi, TextureFormat.RGBA32, false) { filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp };
            t.SetPixels32(warna);
            t.Apply(false);
            return t;
        }

        private static Color32 Hex(string s) => UiKode.Warna(s);
    }
}
