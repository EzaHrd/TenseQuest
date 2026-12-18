using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Tilemaps;
using UnityEngine.UI;

namespace TenseQuest.View
{
    // HUD eksplorasi dunia luas: minimap bundar di kanan atas (dengan pembacaan Tilemap otomatis,
    // pin zona anomali, kristal pusat, titik pemain, dan nama distrik) serta petunjuk objektif di kiri bawah.
    public class WorldMinimapHudView : MonoBehaviour
    {
        private const int ResolusiTekstur = 192;
        private const float RadiusUi = 84f;

        private Transform pemain;
        private TopDownPlayerView gerakPemain;
        private Vector2 ukuranDunia = new Vector2(112f, 84f);
        private Vector2 pusatDunia = Vector2.zero;
        private Vector2 posisiAltar = Vector2.zero;
        private readonly List<ZonaAnomaliView> daftarZona = new List<ZonaAnomaliView>();
        private readonly List<Image> pinZona = new List<Image>();

        private RectTransform titikPemain;
        private RectTransform titikAltar;
        private TMP_Text teksDistrik;
        private GameObject panelObjektif;
        private TMP_Text judulObjektif;
        private TMP_Text subObjektif;

        private Texture2D teksturPeta;
        private Sprite spritePeta;
        private Texture2D teksturBulat;
        private Sprite spriteBulat;
        private string idDunia = "PRESENT";
        private bool mode3D;

        public static WorldMinimapHudView Buat(
            Transform canvas,
            Transform targetPemain,
            Vector2 ukuranPeta,
            Vector2 pusatPeta,
            Vector2 letakAltar,
            IEnumerable<ZonaAnomaliView> zonaDunia,
            string kodeDunia)
        {
            var go = new GameObject("HudMinimapDunia", typeof(RectTransform));
            go.transform.SetParent(canvas, false);
            go.transform.SetAsFirstSibling();
            var view = go.AddComponent<WorldMinimapHudView>();
            view.Siapkan(targetPemain, ukuranPeta, pusatPeta, letakAltar, zonaDunia, kodeDunia);
            return view;
        }

        private void Siapkan(
            Transform targetPemain,
            Vector2 ukuranPeta,
            Vector2 pusatPeta,
            Vector2 letakAltar,
            IEnumerable<ZonaAnomaliView> zonaDunia,
            string kodeDunia)
        {
            pemain = targetPemain;
            gerakPemain = targetPemain != null ? targetPemain.GetComponent<TopDownPlayerView>() : null;
            ukuranDunia = new Vector2(Mathf.Max(20f, ukuranPeta.x), Mathf.Max(20f, ukuranPeta.y));
            pusatDunia = pusatPeta;
            posisiAltar = letakAltar;
            idDunia = string.IsNullOrEmpty(kodeDunia) ? "PRESENT" : kodeDunia;
            mode3D = Camera.main != null && !Camera.main.orthographic;
            GameObject altarGo = GameObject.Find("Altar_Kristal");
            if (mode3D && altarGo != null)
            {
                posisiAltar = ProyeksiDatar(altarGo.transform.position);
            }

            if (zonaDunia != null)
            {
                foreach (ZonaAnomaliView z in zonaDunia)
                {
                    if (z != null)
                    {
                        daftarZona.Add(z);
                    }
                }
            }

            BuatSpriteBulat();
            BangunMinimapKananAtas();
            BangunPanelObjektifKiriBawah();
            PerbaruiStatusObjektif();
        }

        private Vector2 ProyeksiDatar(Vector3 pos) =>
            mode3D ? new Vector2(pos.x, pos.z) : new Vector2(pos.x, pos.y);

        private void LateUpdate()
        {
            if (pemain == null)
            {
                return;
            }

            Vector2 pos = ProyeksiDatar(pemain.position);
            if (titikPemain != null)
            {
                titikPemain.anchoredPosition = DuniaKeMinimap(pos);
            }

            float denyut = 0.85f + 0.2f * Mathf.Sin(Time.unscaledTime * 4.2f);
            int pulihCount = 0;
            for (int i = 0; i < daftarZona.Count && i < pinZona.Count; i++)
            {
                ZonaAnomaliView z = daftarZona[i];
                Image pin = pinZona[i];
                if (z == null || pin == null)
                {
                    continue;
                }

                if (z.Pulih)
                {
                    pulihCount++;
                    pin.color = new Color(1f, 0.86f, 0.36f, 0.98f);
                    pin.rectTransform.localScale = Vector3.one;
                }
                else
                {
                    pin.color = new Color(0.82f, 0.36f, 1f, 0.96f);
                    pin.rectTransform.localScale = new Vector3(denyut, denyut, 1f);
                }
            }

            if (teksDistrik != null)
            {
                teksDistrik.text = NamaDistrik(pos);
            }

            if (panelObjektif != null)
            {
                bool sembunyi = (gerakPemain != null && gerakPemain.GerakTerkunci) || KeluarDuniaView.JedaAktif;
                if (panelObjektif.activeSelf == sembunyi)
                {
                    panelObjektif.SetActive(!sembunyi);
                }
            }
        }

        public void PerbaruiStatusObjektif()
        {
            if (judulObjektif == null || subObjektif == null)
            {
                return;
            }

            int total = Mathf.Max(1, daftarZona.Count);
            int selesai = 0;
            foreach (ZonaAnomaliView z in daftarZona)
            {
                if (z != null && z.Pulih)
                {
                    selesai++;
                }
            }

            bool namaPast = idDunia == "PAST";
            string namaKota = namaPast ? "Ancient Stone Citadel" : "Clockwork Town";
            string namaWizard = namaPast ? "Archmage Malakor" : "Wizard Lyra";

            if (selesai >= total)
            {
                judulObjektif.text = "Crystal Altar Awakened!";
                subObjektif.text = $"Return to Central Crystal Plaza to face {namaWizard}";
            }
            else
            {
                judulObjektif.text = $"Restore {namaKota}";
                subObjektif.text = $"Explore districts & stabilize anomalies ({selesai}/{total})  •  Shift: Sprint";
            }
        }

        private Vector2 DuniaKeMinimap(Vector2 posisiDunia)
        {
            float nx = (posisiDunia.x - pusatDunia.x) / (ukuranDunia.x * 0.5f);
            float ny = (posisiDunia.y - pusatDunia.y) / (ukuranDunia.y * 0.5f);
            Vector2 p = new Vector2(nx, ny) * (RadiusUi - 8f);
            if (p.magnitude > RadiusUi - 8f)
            {
                p = p.normalized * (RadiusUi - 8f);
            }

            return p;
        }

        private string NamaDistrik(Vector2 p)
        {
            if (idDunia == "PAST")
            {
                if (p.magnitude < 11f) return "Central Citadel Altar";
                if (p.y > 14f) return "Royal Scribe Vaults";
                if (p.y < -14f) return "Collapsed Bridge & Harbor";
                return p.x < 0f ? "Citadel Gatehouse" : "Great Torch Hall";
            }

            if (Vector2.Distance(p, posisiAltar) < 11.5f)
            {
                return "Central Crystal Plaza";
            }

            if (p.y > 15f)
            {
                return p.x < -18f ? "Windmill & Farmland Overlook" : "Chronos Academy & Archive";
            }

            if (p.y < -13f)
            {
                if (p.x > 12f) return "Botanical Conservatory";
                if (p.x < -14f) return "Steam Train Depot";
                return "South Canal & Stone Bridges";
            }

            return p.x < 0f ? "Artisans & Clockmaker Quarter" : "Market Square & Bakery";
        }

        private void BangunMinimapKananAtas()
        {
            var akar = (RectTransform)transform;
            akar.anchorMin = Vector2.zero;
            akar.anchorMax = Vector2.one;
            akar.offsetMin = Vector2.zero;
            akar.offsetMax = Vector2.zero;

            var bingkaiLuar = BuatLingkaran("BingkaiMinimap", transform, new Vector2(188f, 188f), new Color(0.86f, 0.69f, 0.28f, 0.96f));
            var rtBingkai = bingkaiLuar.rectTransform;
            rtBingkai.anchorMin = rtBingkai.anchorMax = rtBingkai.pivot = new Vector2(1f, 1f);
            rtBingkai.anchoredPosition = new Vector2(-22f, -20f);

            var bingkaiDalam = BuatLingkaran("LatarGelap", bingkaiLuar.transform, new Vector2(178f, 178f), new Color(0.09f, 0.11f, 0.17f, 0.98f));
            Pusatkan(bingkaiDalam.rectTransform);

            teksturPeta = PanggangTeksturPeta();
            spritePeta = Sprite.Create(
                teksturPeta,
                new Rect(0, 0, ResolusiTekstur, ResolusiTekstur),
                new Vector2(0.5f, 0.5f),
                100f);

            var gambarPeta = new GameObject("PetaDunia", typeof(RectTransform)).AddComponent<Image>();
            gambarPeta.transform.SetParent(bingkaiDalam.transform, false);
            gambarPeta.sprite = spritePeta;
            gambarPeta.raycastTarget = false;
            gambarPeta.rectTransform.sizeDelta = new Vector2(RadiusUi * 2f, RadiusUi * 2f);
            Pusatkan(gambarPeta.rectTransform);

            // Pin Altar Kristal di tengah
            var altarImg = BuatLingkaran("PinAltar", gambarPeta.transform, new Vector2(12f, 12f), new Color(0.26f, 0.92f, 1f, 1f));
            titikAltar = altarImg.rectTransform;
            Pusatkan(titikAltar);
            titikAltar.anchoredPosition = DuniaKeMinimap(posisiAltar);

            // Pin setiap zona anomali
            for (int i = 0; i < daftarZona.Count; i++)
            {
                ZonaAnomaliView z = daftarZona[i];
                var pin = BuatLingkaran($"PinZona_{z.IdMisi}", gambarPeta.transform, new Vector2(11f, 11f), new Color(0.82f, 0.36f, 1f, 0.95f));
                Pusatkan(pin.rectTransform);
                pin.rectTransform.anchoredPosition = DuniaKeMinimap(ProyeksiDatar(z.transform.position));
                pinZona.Add(pin);
            }

            // Pin Pemain (cincin gelap + inti putih terang agar selalu terbaca)
            var cincinPemain = BuatLingkaran("TitikPemain", gambarPeta.transform, new Vector2(13f, 13f), new Color(0.08f, 0.12f, 0.20f, 0.95f));
            titikPemain = cincinPemain.rectTransform;
            Pusatkan(titikPemain);

            var intiPemain = BuatLingkaran("IntiPemain", cincinPemain.transform, new Vector2(8.5f, 8.5f), new Color(1f, 0.98f, 0.90f, 1f));
            Pusatkan(intiPemain.rectTransform);

            // Lencana Utara "N"
            var lencanaUtara = BuatLingkaran("LencanaUtara", bingkaiLuar.transform, new Vector2(24f, 24f), new Color(0.11f, 0.13f, 0.20f, 0.98f));
            var rtUtara = lencanaUtara.rectTransform;
            rtUtara.anchorMin = rtUtara.anchorMax = rtUtara.pivot = new Vector2(0.5f, 1f);
            rtUtara.anchoredPosition = new Vector2(0f, 8f);

            var hurufN = BuatTeks("HurufN", lencanaUtara.transform, "N", 14f, FontStyles.Bold, TextAlignmentOptions.Center);
            hurufN.color = new Color(0.96f, 0.84f, 0.44f, 1f);
            hurufN.rectTransform.anchorMin = Vector2.zero;
            hurufN.rectTransform.anchorMax = Vector2.one;
            hurufN.rectTransform.offsetMin = hurufN.rectTransform.offsetMax = Vector2.zero;

            // Papan nama distrik di bawah minimap
            var pitaDistrik = new GameObject("PitaDistrik", typeof(RectTransform)).AddComponent<Image>();
            pitaDistrik.transform.SetParent(bingkaiLuar.transform, false);
            pitaDistrik.color = new Color(0.08f, 0.10f, 0.16f, 0.86f);
            pitaDistrik.raycastTarget = false;
            var rtPita = pitaDistrik.rectTransform;
            rtPita.anchorMin = rtPita.anchorMax = rtPita.pivot = new Vector2(0.5f, 0f);
            rtPita.anchoredPosition = new Vector2(0f, -30f);
            rtPita.sizeDelta = new Vector2(216f, 24f);

            teksDistrik = BuatTeks("TeksDistrik", pitaDistrik.transform, "Central Crystal Plaza", 12.5f, FontStyles.Normal, TextAlignmentOptions.Center);
            teksDistrik.color = new Color(0.95f, 0.91f, 0.78f, 0.98f);
            teksDistrik.rectTransform.anchorMin = Vector2.zero;
            teksDistrik.rectTransform.anchorMax = Vector2.one;
            teksDistrik.rectTransform.offsetMin = new Vector2(6f, 0f);
            teksDistrik.rectTransform.offsetMax = new Vector2(-6f, 0f);
        }

        private void BangunPanelObjektifKiriBawah()
        {
            panelObjektif = new GameObject("PanelObjektifEksplorasi", typeof(RectTransform));
            panelObjektif.transform.SetParent(transform, false);
            var latar = panelObjektif.AddComponent<Image>();
            latar.color = new Color(0.07f, 0.09f, 0.14f, 0.84f);
            latar.raycastTarget = false;

            var rt = latar.rectTransform;
            rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0f, 0f);
            rt.anchoredPosition = new Vector2(24f, 22f);
            rt.sizeDelta = new Vector2(430f, 64f);

            var garisEmas = new GameObject("GarisAksen", typeof(RectTransform)).AddComponent<Image>();
            garisEmas.transform.SetParent(panelObjektif.transform, false);
            garisEmas.color = new Color(0.92f, 0.72f, 0.25f, 0.95f);
            garisEmas.raycastTarget = false;
            var rtGaris = garisEmas.rectTransform;
            rtGaris.anchorMin = new Vector2(0f, 0f);
            rtGaris.anchorMax = new Vector2(0f, 1f);
            rtGaris.pivot = new Vector2(0f, 0.5f);
            rtGaris.anchoredPosition = Vector2.zero;
            rtGaris.sizeDelta = new Vector2(4f, 0f);

            var lencanaSeru = BuatLingkaran("LencanaSeru", panelObjektif.transform, new Vector2(28f, 28f), new Color(0.93f, 0.73f, 0.22f, 1f));
            var rtSeru = lencanaSeru.rectTransform;
            rtSeru.anchorMin = rtSeru.anchorMax = new Vector2(0f, 0.5f);
            rtSeru.pivot = new Vector2(0.5f, 0.5f);
            rtSeru.anchoredPosition = new Vector2(26f, 0f);

            var tandaSeru = BuatTeks("Seru", lencanaSeru.transform, "!", 18f, FontStyles.Bold, TextAlignmentOptions.Center);
            tandaSeru.color = new Color(0.10f, 0.11f, 0.16f, 1f);
            tandaSeru.rectTransform.anchorMin = Vector2.zero;
            tandaSeru.rectTransform.anchorMax = Vector2.one;
            tandaSeru.rectTransform.offsetMin = tandaSeru.rectTransform.offsetMax = Vector2.zero;

            judulObjektif = BuatTeks("JudulObjektif", panelObjektif.transform, "Restore Clockwork Town", 16f, FontStyles.Bold, TextAlignmentOptions.Left);
            judulObjektif.color = new Color(0.97f, 0.85f, 0.44f, 1f);
            var rtJudul = judulObjektif.rectTransform;
            rtJudul.anchorMin = rtJudul.anchorMax = rtJudul.pivot = new Vector2(0f, 1f);
            rtJudul.anchoredPosition = new Vector2(48f, -9f);
            rtJudul.sizeDelta = new Vector2(372f, 22f);

            subObjektif = BuatTeks("SubObjektif", panelObjektif.transform, "", 13.5f, FontStyles.Normal, TextAlignmentOptions.Left);
            subObjektif.color = new Color(0.93f, 0.94f, 0.96f, 0.95f);
            var rtSub = subObjektif.rectTransform;
            rtSub.anchorMin = rtSub.anchorMax = rtSub.pivot = new Vector2(0f, 0f);
            rtSub.anchoredPosition = new Vector2(48f, 9f);
            rtSub.sizeDelta = new Vector2(372f, 22f);
        }

        private Texture2D PanggangTeksturPeta()
        {
            var tex = new Texture2D(ResolusiTekstur, ResolusiTekstur, TextureFormat.RGBA32, false)
            {
                filterMode = FilterMode.Bilinear,
                wrapMode = TextureWrapMode.Clamp
            };

            Tilemap tmLantai = null;
            Tilemap tmAir = null;
            Tilemap tmDinding = null;
            foreach (Tilemap tm in FindObjectsByType<Tilemap>(FindObjectsInactive.Exclude))
            {
                string n = tm.gameObject.name.ToLowerInvariant();
                if (n.Contains("air") || n.Contains("water") || n.Contains("canal")) tmAir = tm;
                else if (n.Contains("dinding") || n.Contains("wall") || n.Contains("border")) tmDinding = tm;
                else if (tmLantai == null || n.Contains("lantai") || n.Contains("floor") || n.Contains("ground")) tmLantai = tm;
            }

            Color32 rumput = idDunia == "PAST" ? new Color32(118, 96, 74, 255) : new Color32(84, 146, 68, 255);
            Color32 jalan = idDunia == "PAST" ? new Color32(182, 148, 112, 255) : new Color32(216, 178, 116, 255);
            Color32 air = new Color32(58, 174, 208, 255);
            Color32 dinding = new Color32(62, 66, 82, 255);
            Color32 bening = new Color32(0, 0, 0, 0);

            var piksel = new Color32[ResolusiTekstur * ResolusiTekstur];
            float tengah = (ResolusiTekstur - 1) * 0.5f;
            float rMaks = tengah - 1f;

            for (int py = 0; py < ResolusiTekstur; py++)
            {
                for (int px = 0; px < ResolusiTekstur; px++)
                {
                    float dx = px - tengah;
                    float dy = py - tengah;
                    float d = Mathf.Sqrt(dx * dx + dy * dy);
                    if (d > rMaks)
                    {
                        piksel[py * ResolusiTekstur + px] = bening;
                        continue;
                    }

                    float wx = pusatDunia.x + (dx / rMaks) * (ukuranDunia.x * 0.5f);
                    float wy = pusatDunia.y + (dy / rMaks) * (ukuranDunia.y * 0.5f);
                    var sel = new Vector3Int(Mathf.FloorToInt(wx), Mathf.FloorToInt(wy), 0);

                    Color32 warna = rumput;
                    if (mode3D && tmLantai == null)
                    {
                        if (Physics.Raycast(new Vector3(wx, 22f, wy), Vector3.down, out RaycastHit hit, 34f))
                        {
                            string nh = hit.collider.gameObject.name.ToLowerInvariant();
                            if (nh.Contains("water") || nh.Contains("canal") || nh.Contains("waterfall"))
                            {
                                warna = air;
                            }
                            else if (nh.Contains("roof") || nh.Contains("cottage") || nh.Contains("academy") ||
                                     nh.Contains("workshop") || nh.Contains("bakery") || nh.Contains("windmill") ||
                                     nh.Contains("greenhouse") || nh.Contains("stall"))
                            {
                                warna = new Color32(94, 116, 154, 255);
                            }
                            else if (nh.Contains("cobble") || nh.Contains("road") || nh.Contains("plaza") ||
                                     nh.Contains("bridge") || nh.Contains("stair") || nh.Contains("terrace"))
                            {
                                warna = jalan;
                            }
                            else if (nh.Contains("wall") || nh.Contains("cliff") || nh.Contains("border"))
                            {
                                warna = dinding;
                            }
                        }
                    }
                    else if (tmLantai != null)
                    {
                        TileBase ubin = tmLantai.GetTile(sel);
                        if (ubin != null)
                        {
                            string nu = ubin.name.ToLowerInvariant();
                            if (nu.Contains("cobble") || nu.Contains("batu") || nu.Contains("plaza") || nu.Contains("road"))
                            {
                                warna = jalan;
                            }
                            else if (nu.Contains("water") || nu.Contains("air"))
                            {
                                warna = air;
                            }
                        }
                    }

                    if (tmAir != null && tmAir.HasTile(sel))
                    {
                        warna = air;
                    }

                    if (tmDinding != null && tmDinding.HasTile(sel))
                    {
                        warna = dinding;
                    }

                    // Haluskan tepi lingkaran minimap
                    if (d > rMaks - 1.5f)
                    {
                        warna.a = (byte)Mathf.Clamp(Mathf.RoundToInt((rMaks - d) / 1.5f * 255f), 0, 255);
                    }

                    piksel[py * ResolusiTekstur + px] = warna;
                }
            }

            tex.SetPixels32(piksel);
            tex.Apply();
            return tex;
        }

        private void BuatSpriteBulat()
        {
            const int S = 64;
            teksturBulat = new Texture2D(S, S, TextureFormat.RGBA32, false)
            {
                filterMode = FilterMode.Bilinear,
                wrapMode = TextureWrapMode.Clamp
            };
            var px = new Color32[S * S];
            float c = (S - 1) * 0.5f;
            float r = c - 0.5f;
            for (int y = 0; y < S; y++)
            {
                for (int x = 0; x < S; x++)
                {
                    float d = Vector2.Distance(new Vector2(x, y), new Vector2(c, c));
                    byte a = (byte)Mathf.Clamp(Mathf.RoundToInt((r - d + 0.75f) * 255f), 0, 255);
                    px[y * S + x] = new Color32(255, 255, 255, a);
                }
            }

            teksturBulat.SetPixels32(px);
            teksturBulat.Apply();
            spriteBulat = Sprite.Create(teksturBulat, new Rect(0, 0, S, S), new Vector2(0.5f, 0.5f), 100f);
        }

        private Image BuatLingkaran(string nama, Transform induk, Vector2 ukuran, Color warna)
        {
            var img = new GameObject(nama, typeof(RectTransform)).AddComponent<Image>();
            img.transform.SetParent(induk, false);
            img.sprite = spriteBulat;
            img.color = warna;
            img.raycastTarget = false;
            img.rectTransform.sizeDelta = ukuran;
            return img;
        }

        private static void Pusatkan(RectTransform rt)
        {
            rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = Vector2.zero;
        }

        private static TMP_Text BuatTeks(
            string nama,
            Transform induk,
            string isi,
            float ukuranFont,
            FontStyles gaya,
            TextAlignmentOptions rata)
        {
            var teks = new GameObject(nama, typeof(RectTransform)).AddComponent<TextMeshProUGUI>();
            teks.transform.SetParent(induk, false);
            teks.text = isi;
            teks.fontSize = ukuranFont;
            teks.fontStyle = gaya;
            teks.alignment = rata;
            teks.raycastTarget = false;
            teks.textWrappingMode = TextWrappingModes.NoWrap;
            teks.overflowMode = TextOverflowModes.Ellipsis;
            return teks;
        }

        private void OnDestroy()
        {
            if (spritePeta != null) Destroy(spritePeta);
            if (teksturPeta != null) Destroy(teksturPeta);
            if (spriteBulat != null) Destroy(spriteBulat);
            if (teksturBulat != null) Destroy(teksturBulat);
        }
    }
}
