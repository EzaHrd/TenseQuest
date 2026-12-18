using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace TenseQuest.View
{
    // Efek partikel ringan tanpa ParticleSystem/shader khusus (aman di build): sprite polos yang digerakkan lewat kode.
    // - Mekar: kilau warna dan cincin di zona yang baru pulih (dunia, SpriteRenderer).
    // - Mantra: percikan dan kilat layar sesuai tingkat Combo (UI, Image).
    public class EfekPartikel : MonoBehaviour
    {
        private class Butir
        {
            public Transform T; public SpriteRenderer Sr; public Image Gambar;
            public Vector3 Kecepatan; public float Umur, Hidup, SkalaAwal, Gravitasi; public Color Warna;
        }

        private static Sprite lingkaran;
        private static Sprite kotak;
        private readonly List<Butir> butir = new List<Butir>();
        private float sampai;

        private static Sprite SpriteLingkaran()
        {
            if (lingkaran == null)
            {
                const int n = 32;
                var tex = new Texture2D(n, n, TextureFormat.RGBA32, false) { filterMode = FilterMode.Point };
                for (int y = 0; y < n; y++)
                    for (int x = 0; x < n; x++)
                    {
                        float dx = x - n / 2f + 0.5f, dy = y - n / 2f + 0.5f;
                        tex.SetPixel(x, y, dx * dx + dy * dy <= (n / 2f) * (n / 2f) ? Color.white : Color.clear);
                    }

                tex.Apply();
                lingkaran = Sprite.Create(tex, new Rect(0, 0, n, n), new Vector2(0.5f, 0.5f), n);
            }

            return lingkaran;
        }

        private static Sprite SpriteKotak()
        {
            if (kotak == null)
            {
                var tex = new Texture2D(2, 2, TextureFormat.RGBA32, false) { filterMode = FilterMode.Point };
                tex.SetPixels(new[] { Color.white, Color.white, Color.white, Color.white });
                tex.Apply();
                kotak = Sprite.Create(tex, new Rect(0, 0, 2, 2), new Vector2(0.5f, 0.5f), 2);
            }

            return kotak;
        }

        // ---------- Dunia: mekar warna saat zona pulih ----------

        private static readonly Color[] PaletMekar =
        {
            new Color(1f, 0.55f, 0.7f), new Color(1f, 0.9f, 0.4f), new Color(0.5f, 1f, 0.6f), new Color(0.5f, 0.9f, 1f), new Color(0.85f, 0.6f, 1f)
        };

        public static void Mekar(Vector3 pusat, Vector2 ukuranZona)
        {
            var go = new GameObject("EfekMekar");
            var e = go.AddComponent<EfekPartikel>();
            e.sampai = Time.unscaledTime + 3f;
            bool dunia3D = Camera.main != null && !Camera.main.orthographic;
            Vector3 pusatEfek = dunia3D ? pusat + Vector3.up * 0.5f : pusat;

            // Cincin cahaya yang melebar dari pusat zona.
            e.TambahDunia(pusatEfek, Vector3.zero, 1.6f, new Color(1f, 0.97f, 0.7f, 0.45f), ukuranZona.x * 0.9f, SpriteLingkaran(), 0f, true);

            var acak = new System.Random(pusat.GetHashCode());
            for (int i = 0; i < 46; i++)
            {
                float ox = (float)(acak.NextDouble() - 0.5) * ukuranZona.x;
                float oy = (float)(acak.NextDouble() - 0.5) * ukuranZona.y;
                Vector3 posisi = dunia3D
                    ? pusat + new Vector3(ox, 0.35f + (float)acak.NextDouble() * 1.1f, oy)
                    : pusat + new Vector3(ox, oy, 0f);
                Vector3 laju = dunia3D
                    ? new Vector3(((float)acak.NextDouble() - 0.5f) * 0.8f, 0.9f + (float)acak.NextDouble() * 1.8f, ((float)acak.NextDouble() - 0.5f) * 0.8f)
                    : new Vector3(((float)acak.NextDouble() - 0.5f) * 0.6f, 0.6f + (float)acak.NextDouble() * 1.4f, 0f);
                Color warna = PaletMekar[acak.Next(PaletMekar.Length)];
                float hidup = 1.2f + (float)acak.NextDouble() * 1.2f;
                e.TambahDunia(posisi, laju, hidup, warna, 0.18f + (float)acak.NextDouble() * 0.22f, SpriteLingkaran(), 0f, false);
            }
        }

        private void TambahDunia(Vector3 posisi, Vector3 kecepatan, float hidup, Color warna, float skala, Sprite sprite, float gravitasi, bool membesar)
        {
            var go = new GameObject("Butir");
            go.transform.SetParent(transform, false);
            go.transform.position = posisi;
            if (Camera.main != null && !Camera.main.orthographic)
            {
                go.transform.rotation = membesar ? Quaternion.Euler(90f, 0f, 0f) : Camera.main.transform.rotation;
            }
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = sprite;
            sr.color = warna;
            sr.sortingOrder = 60;
            go.transform.localScale = membesar ? Vector3.zero : Vector3.one * skala;
            butir.Add(new Butir { T = go.transform, Sr = sr, Kecepatan = kecepatan, Hidup = hidup, SkalaAwal = skala, Warna = warna, Gravitasi = membesar ? -1f : 0f });
        }

        // ---------- UI: mantra per tingkat Combo ----------

        // tingkat: 1 Good, 2 Great, 3 Perfect. Percikan keluar dari pusat wadah; Perfect menambah kilat layar dan guncangan.
        public static void Mantra(RectTransform wadah, int tingkat)
        {
            if (wadah == null || tingkat <= 0)
            {
                return;
            }

            var go = new GameObject("EfekMantra", typeof(RectTransform));
            go.transform.SetParent(wadah, false);
            var rt = (RectTransform)go.transform;
            rt.anchoredPosition = Vector2.zero;
            var e = go.AddComponent<EfekPartikel>();
            e.sampai = Time.unscaledTime + 2f;

            Color[] palet =
                tingkat == 1 ? new[] { new Color(0.5f, 0.9f, 1f), new Color(0.8f, 1f, 1f) }
                : tingkat == 2 ? new[] { new Color(1f, 0.85f, 0.3f), new Color(1f, 0.95f, 0.6f), new Color(1f, 0.6f, 0.2f) }
                : new[] { new Color(1f, 0.4f, 0.6f), new Color(1f, 0.9f, 0.3f), new Color(0.4f, 1f, 0.6f), new Color(0.4f, 0.8f, 1f), new Color(0.8f, 0.5f, 1f) };
            int jumlah = tingkat == 1 ? 14 : tingkat == 2 ? 28 : 52;

            var acak = new System.Random(tingkat * 7919 + Time.frameCount);
            for (int i = 0; i < jumlah; i++)
            {
                float sudut = (float)acak.NextDouble() * Mathf.PI * 2f;
                float laju = 220f + (float)acak.NextDouble() * (tingkat == 3 ? 700f : 420f);
                e.TambahUi(rt, new Vector2(Mathf.Cos(sudut), Mathf.Sin(sudut)) * laju,
                    0.6f + (float)acak.NextDouble() * 0.6f, palet[acak.Next(palet.Length)], 10f + (float)acak.NextDouble() * (tingkat == 3 ? 18f : 10f));
            }

            if (tingkat >= 2)
            {
                e.TambahKilat(rt, tingkat == 3 ? 0.4f : 0.22f, tingkat == 3 ? new Color(1f, 0.95f, 0.8f) : new Color(1f, 0.9f, 0.5f));
            }

            if (tingkat == 3)
            {
                e.Guncang = true;
                e.Wadah = wadah;
                // Efek yang tumpang tindih memakai posisi asal yang sama (bukan posisi tengah guncangan).
                if (asalGuncang.TryGetValue(wadah, out var catatan))
                {
                    e.PosisiAsal = catatan.asal;
                    asalGuncang[wadah] = (catatan.asal, catatan.jumlah + 1);
                }
                else
                {
                    e.PosisiAsal = wadah.anchoredPosition;
                    asalGuncang[wadah] = (e.PosisiAsal, 1);
                }
            }
        }

        private static readonly System.Collections.Generic.Dictionary<RectTransform, (Vector2 asal, int jumlah)> asalGuncang
            = new System.Collections.Generic.Dictionary<RectTransform, (Vector2 asal, int jumlah)>();

        private bool Guncang;
        private RectTransform Wadah;
        private Vector2 PosisiAsal;

        private void TambahUi(RectTransform induk, Vector2 kecepatan, float hidup, Color warna, float ukuran)
        {
            var go = new GameObject("Percik", typeof(RectTransform), typeof(Image));
            go.transform.SetParent(induk, false);
            var img = go.GetComponent<Image>();
            img.sprite = SpriteKotak();
            img.color = warna;
            img.raycastTarget = false;
            ((RectTransform)go.transform).sizeDelta = new Vector2(ukuran, ukuran);
            butir.Add(new Butir { T = go.transform, Gambar = img, Kecepatan = kecepatan, Hidup = hidup, SkalaAwal = 1f, Warna = warna, Gravitasi = -500f });
        }

        private void TambahKilat(RectTransform induk, float hidup, Color warna)
        {
            var go = new GameObject("Kilat", typeof(RectTransform), typeof(Image));
            go.transform.SetParent(induk, false);
            go.transform.SetAsFirstSibling();
            var img = go.GetComponent<Image>();
            img.color = new Color(warna.r, warna.g, warna.b, 0.5f);
            img.raycastTarget = false;
            var rt = (RectTransform)go.transform;
            rt.anchorMin = new Vector2(-5, -5);
            rt.anchorMax = new Vector2(6, 6);
            rt.offsetMin = rt.offsetMax = Vector2.zero;
            butir.Add(new Butir { T = go.transform, Gambar = img, Kecepatan = Vector3.zero, Hidup = hidup, SkalaAwal = 1f, Warna = img.color });
        }

        private void Update()
        {
            for (int i = butir.Count - 1; i >= 0; i--)
            {
                Butir b = butir[i];
                if (b.T == null) { butir.RemoveAt(i); continue; }

                b.Umur += Time.unscaledDeltaTime;
                float k = Mathf.Clamp01(b.Umur / b.Hidup);
                float alfa = 1f - k;

                if (b.Gambar != null)
                {
                    var rt = (RectTransform)b.T;
                    rt.anchoredPosition += (Vector2)b.Kecepatan * Time.unscaledDeltaTime;
                    b.Kecepatan += new Vector3(0f, b.Gravitasi * Time.unscaledDeltaTime, 0f);
                    b.Gambar.color = new Color(b.Warna.r, b.Warna.g, b.Warna.b, b.Warna.a * alfa);
                }
                else if (b.Sr != null)
                {
                    if (b.Gravitasi < 0f)
                    {
                        // cincin: melebar dan memudar
                        b.T.localScale = Vector3.one * Mathf.Lerp(0.2f, b.SkalaAwal, 1f - (1f - k) * (1f - k));
                        b.Sr.color = new Color(b.Warna.r, b.Warna.g, b.Warna.b, b.Warna.a * alfa);
                    }
                    else
                    {
                        b.T.position += b.Kecepatan * Time.unscaledDeltaTime;
                        float pop = k < 0.15f ? k / 0.15f : 1f;
                        b.T.localScale = Vector3.one * b.SkalaAwal * pop * (1f - 0.4f * k);
                        b.Sr.color = new Color(b.Warna.r, b.Warna.g, b.Warna.b, alfa);
                    }
                }

                if (b.Umur >= b.Hidup)
                {
                    Destroy(b.T.gameObject);
                    butir.RemoveAt(i);
                }
            }

            if (Guncang && Wadah != null)
            {
                float sisa = Mathf.Max(0f, sampai - Time.unscaledTime - 1.6f);
                Wadah.anchoredPosition = PosisiAsal + new Vector2(Mathf.Sin(Time.unscaledTime * 90f), Mathf.Cos(Time.unscaledTime * 75f)) * 8f * Mathf.Clamp01(sisa * 3f);
            }

            if (butir.Count == 0 || Time.unscaledTime > sampai)
            {
                if (Wadah != null) Wadah.anchoredPosition = PosisiAsal;
                Destroy(gameObject);
            }
        }

        private void OnDestroy()
        {
            if (!Guncang || Wadah == null)
            {
                return;
            }

            Guncang = false;
            if (asalGuncang.TryGetValue(Wadah, out var catatan))
            {
                if (catatan.jumlah <= 1)
                {
                    asalGuncang.Remove(Wadah);
                    Wadah.anchoredPosition = catatan.asal;
                }
                else
                {
                    asalGuncang[Wadah] = (catatan.asal, catatan.jumlah - 1);
                }
            }
        }
    }
}
