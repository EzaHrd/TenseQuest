using TenseQuest.Model;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace TenseQuest.View
{
    // HUD: stability, tujuan, peta kecil, tombol interaksi, dan pemberitahuan singkat.
    internal class HudDunia
    {
        private const int PetaL = 84; // petak yang terlihat di peta kecil
        private const int PetaT = 58;
        private const float Zum = 3.6f;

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
        private readonly RectTransform panah;
        private readonly Canvas kanvas;
        private readonly Image strip;
        private readonly TMP_Text stripJudul;
        private readonly TMP_Text stripIsi;
        private readonly RectTransform stripBilah;
        private readonly GameObject stripBingkai;
        private Vector2 posisiLalu;
        private float toastSampai;

        public HudDunia(RectTransform kanvas, string namaDunia, Color warna, Texture gambarPeta)
        {
            this.kanvas = kanvas.GetComponent<Canvas>();
            akar = UiKode.WadahPenuh(kanvas, "Hud");
            Image kiri = UiKode.Jangkar(UiKode.Panel(akar, "Stability", new Vector2(261, -72), new Vector2(492, 114), "PanelTipis"), 0f, 1f);
            kiri.raycastTarget = false;
            UiKode.Teks(kiri.transform, "Nama", namaDunia, UiKode.Kecil, new Vector2(-48, 22), new Vector2(348, 48), FontStyles.Normal, warna, TextAlignmentOptions.Left);
            stability = UiKode.Teks(kiri.transform, "Persen", "0%", UiKode.Kecil, new Vector2(162, 22), new Vector2(120, 48), FontStyles.Normal, Color.white, TextAlignmentOptions.Right);
            bilah = UiKode.Bilah(kiri.transform, new Vector2(0, -25), 448, warna);

            Image t = UiKode.Jangkar(UiKode.Panel(akar, "Tujuan", new Vector2(453, -171), new Vector2(876, 66), "PanelTipis"), 0f, 1f);
            t.raycastTarget = false;
            tujuan = UiKode.Teks(t.transform, "Isi", string.Empty, UiKode.Kecil, new Vector2(0, 0), new Vector2(840, 48), FontStyles.Normal, UiKode.Emas, TextAlignmentOptions.Left);
            tujuan.textWrappingMode = TextWrappingModes.NoWrap;

            Image bingkai = UiKode.Jangkar(UiKode.Panel(akar, "PetaKecil", new Vector2(-181, -134), new Vector2(PetaL * Zum + 24, PetaT * Zum + 24)), 1f, 1f);
            bingkai.raycastTarget = false;
            var go = new GameObject("Gambar", typeof(RectTransform), typeof(RawImage));
            go.transform.SetParent(bingkai.transform, false);
            peta = go.GetComponent<RawImage>();
            peta.texture = gambarPeta;
            peta.raycastTarget = false;
            peta.rectTransform.sizeDelta = new Vector2(PetaL * Zum, PetaT * Zum);
            titikTujuan = UiKode.Sprite(peta.transform, "Tujuan", "UI/Ikon_Titik", Vector2.zero, 26f).rectTransform;
            titikTujuan.GetComponent<Image>().color = UiKode.Emas;
            titikTujuan.gameObject.AddComponent<Kedip>();
            panah = UiKode.Sprite(peta.transform, "Pemain", "UI/Ikon_Kursor", Vector2.zero, 26f).rectTransform;
            Image kotakKoleksi = UiKode.Jangkar(UiKode.Panel(akar, "Koleksi", new Vector2(-181, -290), new Vector2(326, 62), "PanelTipis"), 1f, 1f);
            kotakKoleksi.raycastTarget = false;
            koleksi = UiKode.Teks(kotakKoleksi.transform, "Isi", string.Empty, UiKode.Kecil, Vector2.zero, new Vector2(296, 60));
            koleksi.textWrappingMode = TextWrappingModes.NoWrap;
            koleksi.enableAutoSizing = true;
            koleksi.fontSizeMax = UiKode.Kecil;
            koleksi.fontSizeMin = 22f;

            petunjukTombol = UiKode.Jangkar(UiKode.Panel(akar, "Tombol", new Vector2(0, 42), new Vector2(1300, 54), "PanelTipis"), 0.5f, 0f);
            petunjukTombol.raycastTarget = false;
            teksTombol = UiKode.Teks(petunjukTombol.transform, "Isi", string.Empty, 24f, Vector2.zero, new Vector2(1270, 44), FontStyles.Normal, UiKode.Redup);
            AturSenjata(JenisSenjata.Pedang);

            strip = UiKode.Jangkar(UiKode.Panel(akar, "Tantangan", new Vector2(0, 111), new Vector2(1410, 192), "PanelSihir"), 0.5f, 0f);
            strip.raycastTarget = false;
            stripJudul = UiKode.Teks(strip.transform, "Judul", string.Empty, UiKode.Kecil, new Vector2(0, 54), new Vector2(1240, 44), FontStyles.Normal, UiKode.Emas);
            stripIsi = UiKode.Teks(strip.transform, "Isi", string.Empty, 36f, new Vector2(0, -4), new Vector2(1240, 92));
            stripIsi.enableAutoSizing = true;
            stripIsi.fontSizeMin = 26f;
            stripIsi.fontSizeMax = 38f;
            stripBilah = UiKode.Bilah(strip.transform, new Vector2(0, -66), 1080, UiKode.Emas);
            stripBingkai = strip.transform.GetChild(strip.transform.childCount - 1).gameObject;
            strip.gameObject.SetActive(false);

            Image pr = UiKode.Panel(akar, "Prompt", Vector2.zero, new Vector2(390, 66), "PanelTipis");
            pr.raycastTarget = false;
            prompt = pr.rectTransform;
            prompt.anchorMin = prompt.anchorMax = Vector2.zero;
            Image kunci = UiKode.Panel(prompt, "Kunci", new Vector2(-159, 0), new Vector2(48, 48), "TombolKunci");
            UiKode.Teks(kunci.transform, "E", "E", UiKode.Kecil, new Vector2(0, 3), new Vector2(48, 48), FontStyles.Normal, UiKode.Tinta);
            labelPrompt = UiKode.Teks(prompt, "Label", string.Empty, UiKode.Kecil, new Vector2(27, 0), new Vector2(324, 48));
            labelPrompt.textWrappingMode = TextWrappingModes.NoWrap;

            latarToast = UiKode.Jangkar(UiKode.Panel(akar, "Toast", new Vector2(66, -72), new Vector2(1200, 96), "PanelTipis"), 0.5f, 1f);
            latarToast.raycastTarget = false;
            toast = UiKode.Teks(latarToast.transform, "Isi", string.Empty, UiKode.Kecil, Vector2.zero, new Vector2(1140, 72), FontStyles.Bold, UiKode.Emas);
            latarToast.gameObject.AddComponent<Muncul>();
            latarToast.gameObject.SetActive(false);
        }

        private TMP_Text teksTombol;
        private JenisSenjata? petunjukSenjata;
        private int petunjukLedakan;

        // Petunjuk tombol mengikuti senjata yang sedang dipakai.
        public void AturSenjata(JenisSenjata s, int sisaLedakan = 0)
        {
            if (petunjukSenjata == s && petunjukLedakan == sisaLedakan) return;
            petunjukSenjata = s;
            petunjukLedakan = sisaLedakan;
            teksTombol.text = $"[E] Periksa    <color=#7fe3ff>[J] {(s == JenisSenjata.Pedang ? "Pedang" : "Tongkat")}{(sisaLedakan > 0 ? $", Ledakan {sisaLedakan} dtk" : ", tahan: Ledakan")}</color>    [Q] {(s == JenisSenjata.Pedang ? "Tongkat" : "Pedang")}    [Ctrl] Guling    [Shift] Lari    [Tab] Codex    [M] Peta";
        }

        // Papan tantangan zona. bagian < 0 berarti tanpa batas waktu.
        public void Strip(string judul, string isi, float bagian = -1f)
        {
            if (!strip.gameObject.activeSelf)
            {
                strip.gameObject.SetActive(true);
                petunjukTombol.gameObject.SetActive(false);
            }

            if (stripJudul.text != judul) stripJudul.text = judul;
            if (stripIsi.text != isi) stripIsi.text = isi;
            stripBingkai.SetActive(bagian >= 0f);
            if (bagian < 0f) return;
            UiKode.IsiBilah(stripBilah, bagian);
            stripBilah.GetComponent<Image>().color = bagian < 0.25f ? UiKode.Merah : UiKode.Emas;
        }

        public void TutupStrip()
        {
            strip.gameObject.SetActive(false);
            petunjukTombol.gameObject.SetActive(true);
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
            float w = tujuan.GetPreferredValues(teks, 9999f, 100f).x + 48f;
            var kotak = (RectTransform)tujuan.transform.parent;
            kotak.sizeDelta = new Vector2(w, 66);
            kotak.anchoredPosition = new Vector2(15 + w / 2f, -171);
            tujuan.rectTransform.sizeDelta = new Vector2(w - 36f, 48);
        }

        public void AturKoleksi(int pecahan, int total, int xp) => koleksi.text = $"Pecahan {pecahan}/{total}   XP {xp}";

        public void Toast(string teks, float detik = 3.5f)
        {
            toast.text = teks;
            latarToast.rectTransform.sizeDelta = new Vector2(Mathf.Clamp(toast.GetPreferredValues(teks, 9999f, 100f).x + 84f, 420, 980), toast.GetPreferredValues(teks, 9999f, 100f).x > 896f ? 112 : 72);
            toast.rectTransform.sizeDelta = latarToast.rectTransform.sizeDelta - new Vector2(60, 8);
            latarToast.gameObject.SetActive(true);
            toastSampai = Time.unscaledTime + detik;
        }

        public void Perbarui(Vector2 pemain, string label, Vector3 posisiLabel, Vector2? target)
        {
            if (latarToast.gameObject.activeSelf && Time.unscaledTime > toastSampai) latarToast.gameObject.SetActive(false);

            float u = (pemain.x - PetaDunia.X0 - PetaL / 2f) / PetaDunia.Lebar, v = (pemain.y - PetaDunia.Y0 - PetaT / 2f) / PetaDunia.Tinggi;
            peta.uvRect = new Rect(u, v, (float)PetaL / PetaDunia.Lebar, (float)PetaT / PetaDunia.Tinggi);
            titikTujuan.gameObject.SetActive(target.HasValue);
            if (target.HasValue)
            {
                Vector2 d = target.Value - pemain;
                d.x = Mathf.Clamp(d.x, -PetaL / 2 + 3, PetaL / 2 - 3);
                d.y = Mathf.Clamp(d.y, -PetaT / 2 + 3, PetaT / 2 - 3);
                titikTujuan.anchoredPosition = d * Zum;
            }

            Vector2 gerak = pemain - posisiLalu;
            posisiLalu = pemain;
            if (gerak.sqrMagnitude > 0.0001f) panah.localRotation = Quaternion.Lerp(panah.localRotation, Quaternion.Euler(0f, 0f, Mathf.Atan2(gerak.y, gerak.x) * Mathf.Rad2Deg), 0.3f);

            bool ada = label != null && KameraDunia.Aktif != null;
            prompt.gameObject.SetActive(ada);
            if (!ada) return;
            if (labelPrompt.text != label)
            {
                labelPrompt.text = label;
                float w = labelPrompt.GetPreferredValues(label, 9999f, 100f).x + 112f;
                prompt.sizeDelta = new Vector2(w, 66);
                ((RectTransform)prompt.Find("Kunci")).anchoredPosition = new Vector2(-w / 2 + 36, 0);
                labelPrompt.rectTransform.sizeDelta = new Vector2(w - 72, 48);
            }

            Vector2 layar = KameraDunia.Aktif.KeLayar(posisiLabel) / kanvas.scaleFactor, luas = akar.rect.size;
            prompt.anchoredPosition = new Vector2(Mathf.Clamp(layar.x, 160f, luas.x - 160f), Mathf.Clamp(layar.y, 120f, luas.y - 60f));
        }

        // Peta denah satu titik per petak, dipakai peta kecil dan peta besar.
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

            // Titik emas di tengah arena tantangan, supaya zona terlihat juga di peta kecil.
            foreach (ZonaDunia z in p.Zona)
            {
                for (int dx = -2; dx <= 2; dx++)
                {
                    for (int dy = -2; dy <= 2; dy++)
                    {
                        if (dx * dx + dy * dy <= 5) warna[(Mathf.RoundToInt(z.Pusat.Y) + dy - PetaDunia.Y0) * PetaDunia.Lebar + Mathf.RoundToInt(z.Pusat.X) + dx - PetaDunia.X0] = Hex("#e8892f");
                    }
                }
            }

            var t = new Texture2D(PetaDunia.Lebar, PetaDunia.Tinggi, TextureFormat.RGBA32, false) { filterMode = FilterMode.Bilinear, wrapMode = TextureWrapMode.Clamp };
            t.SetPixels32(warna);
            t.Apply(false);
            return t;
        }

        private static Color32 Hex(string s) => UiKode.Warna(s);
    }
}
