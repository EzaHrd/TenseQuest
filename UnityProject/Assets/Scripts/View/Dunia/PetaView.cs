using System.Collections.Generic;
using TenseQuest.Model;
using UnityEngine;
using UnityEngine.Rendering;

namespace TenseQuest.View
{
    // Mewujudkan satu PetaDunia menjadi dunia 3D: medan, air, jembatan, benda hias, tabrakan, dan latar di kejauhan.
    internal class PetaView : MonoBehaviour
    {
        public const int LapisKecil = 20;
        public const int LapisSedang = 21;
        public const int LapisBatas = 22; // dinding tak terlihat: menahan pemain, tidak menahan kamera
        private const int Potongan = 32;

        private PetaDunia peta;
        private readonly List<Vector3> lampu = new List<Vector3>();
        private Transform tabrakan;

        public IReadOnlyList<Vector3> TitikLampu => lampu;
        public List<Transform> Pohon { get; } = new List<Transform>();

        public static PetaView Buat(Transform induk, PetaDunia peta)
        {
            var go = new GameObject("Peta");
            go.transform.SetParent(induk, false);
            var v = go.AddComponent<PetaView>();
            v.peta = peta;
            v.BuatMedan();
            if (peta.IdDunia != "LOST") v.BuatAir();
            v.BuatTembokJembatan();
            v.BuatHias();
            v.BuatTabrakan();
            v.BuatKejauhan();
            if (peta.IdDunia == "PRESENT") v.BuatKota();
            return v;
        }

        private bool DiKota(int x, int y, int susut = 0) =>
            peta.IdDunia == "PRESENT" && x >= -PetaKota.SetengahLebar + susut && x < PetaKota.SetengahLebar - susut && y >= -PetaKota.SetengahTinggi + susut && y < PetaKota.SetengahTinggi - susut;

        // ---------- Medan ----------
        private void BuatMedan()
        {
            Material asal = AsetHD.Bahan("Tanah_" + peta.IdDunia);
            var bahan = new Material(asal);
            bahan.SetTexture("_Petak", BuatPetak());
            var induk = new GameObject("Medan").transform;
            induk.SetParent(transform, false);
            for (int cx = 0; cx < PetaDunia.Lebar; cx += Potongan)
            {
                for (int cy = 0; cy < PetaDunia.Tinggi; cy += Potongan) Bidang(induk, cx, cy, bahan);
            }

            TanahBahan = bahan;
        }

        public Material TanahBahan { get; private set; }

        private void Bidang(Transform induk, int cx, int cy, Material bahan)
        {
            const int n = Potongan;
            var v = new Vector3[(n + 1) * (n + 1)];
            var nr = new Vector3[v.Length];
            for (int j = 0; j <= n; j++)
            {
                for (int i = 0; i <= n; i++)
                {
                    int x = cx + i, y = cy + j, k = j * (n + 1) + i;
                    v[k] = new Vector3(x + PetaDunia.X0, H(x, y), y + PetaDunia.Y0);
                    nr[k] = new Vector3(H(x - 1, y) - H(x + 1, y), 2f, H(x, y - 1) - H(x, y + 1)).normalized;
                }
            }

            var t = new List<int>(n * n * 6);
            for (int j = 0; j < n; j++)
            {
                for (int i = 0; i < n; i++)
                {
                    if (DiKota(cx + i + PetaDunia.X0, cy + j + PetaDunia.Y0)) continue;
                    int a = j * (n + 1) + i, b = a + 1, c = a + n + 1, d = c + 1;
                    // Diagonal dipilih menurut beda tinggi supaya tepi air tidak bergerigi.
                    if (Mathf.Abs(v[a].y - v[d].y) <= Mathf.Abs(v[b].y - v[c].y)) t.AddRange(new[] { a, c, d, a, d, b });
                    else t.AddRange(new[] { a, c, b, b, c, d });
                }
            }

            if (t.Count == 0) return;
            var m = new Mesh { name = "Medan", vertices = v, normals = nr };
            m.SetTriangles(t, 0);
            m.RecalculateBounds();
            var go = new GameObject("Bidang", typeof(MeshFilter), typeof(MeshRenderer), typeof(MeshCollider));
            go.transform.SetParent(induk, false);
            go.GetComponent<MeshFilter>().sharedMesh = m;
            go.GetComponent<MeshCollider>().sharedMesh = m;
            var r = go.GetComponent<MeshRenderer>();
            r.sharedMaterial = bahan;
            r.shadowCastingMode = peta.IdDunia == "LOST" ? ShadowCastingMode.On : ShadowCastingMode.Off;
        }

        private float H(int i, int j) => peta.Ketinggian[Mathf.Clamp(i, 0, PetaDunia.Lebar), Mathf.Clamp(j, 0, PetaDunia.Tinggi)];

        // R = jalan, G = lantai batu (termasuk jembatan), B = teduh di bawah pohon dan bangunan, A = jarak ke tepi air.
        private Texture2D BuatPetak()
        {
            int w = PetaDunia.Lebar, h = PetaDunia.Tinggi;
            var teduh = new float[w, h];
            foreach (Penempatan p in peta.Dekor)
            {
                float rx = Mathf.Max(KatalogDekor.Lebar(p.Kunci) * 0.55f, 0.9f), ry = Mathf.Max(KatalogDekor.Dalam(p.Kunci) * 0.55f, 0.9f), py = p.Y + KatalogDekor.Dalam(p.Kunci) / 2f;
                if (p.LebarTabrak <= 0f) continue;
                for (int x = Mathf.FloorToInt(p.X - rx - 1f); x <= p.X + rx + 1f; x++)
                {
                    for (int y = Mathf.FloorToInt(py - ry - 1f); y <= py + ry + 1f; y++)
                    {
                        if (!PetaDunia.Dalam(x, y)) continue;
                        float d = new Vector2((x + 0.5f - p.X) / rx, (y + 0.5f - py) / ry).magnitude;
                        teduh[x - PetaDunia.X0, y - PetaDunia.Y0] = Mathf.Max(teduh[x - PetaDunia.X0, y - PetaDunia.Y0], Mathf.Clamp01(1.5f - d));
                    }
                }
            }

            float[,] jarak = JarakTepiAir();
            var c = new Color32[w * h];
            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    JenisTile t = peta.Tile[x, y];
                    bool batu = t == JenisTile.Lantai || t == JenisTile.Jalan && peta.Air[x, y];
                    c[y * w + x] = new Color32((byte)(t != JenisTile.Dasar ? 255 : 0), (byte)(batu ? 255 : 0), (byte)(teduh[x, y] * 255f), (byte)(Mathf.Clamp01(jarak[x, y] / 3f) * 255f));
                }
            }

            var tex = new Texture2D(w, h, TextureFormat.RGBA32, false, true) { wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear, name = "Petak" };
            tex.SetPixels32(c);
            tex.Apply(false, true);
            Petak = tex;
            Shader.SetGlobalTexture("_TQ_Petak", tex);
            return tex;
        }

        public Texture2D Petak { get; private set; }

        private float[,] JarakTepiAir()
        {
            int w = PetaDunia.Lebar, h = PetaDunia.Tinggi;
            var d = new float[w, h];
            for (int y = 0; y < h; y++) for (int x = 0; x < w; x++) d[x, y] = peta.Air[x, y] && peta.Tile[x, y] == JenisTile.Dasar ? 9f : 0f;
            for (int y = 1; y < h; y++) for (int x = 1; x < w; x++) d[x, y] = Mathf.Min(d[x, y], Mathf.Min(d[x - 1, y], d[x, y - 1]) + 1f);
            for (int y = h - 2; y >= 0; y--) for (int x = w - 2; x >= 0; x--) d[x, y] = Mathf.Min(d[x, y], Mathf.Min(d[x + 1, y], d[x, y + 1]) + 1f);
            return d;
        }

        // ---------- Air ----------
        private void BuatAir()
        {
            var v = new List<Vector3>();
            var t = new List<int>();
            var indeks = new Dictionary<int, int>();
            int Titik(int x, int y)
            {
                int k = y * 512 + x;
                if (indeks.TryGetValue(k, out int i)) return i;
                v.Add(new Vector3(x + PetaDunia.X0, -0.42f, y + PetaDunia.Y0));
                return indeks[k] = v.Count - 1;
            }

            for (int y = 0; y < PetaDunia.Tinggi; y++)
            {
                for (int x = 0; x < PetaDunia.Lebar; x++)
                {
                    int px = x + PetaDunia.X0, py = y + PetaDunia.Y0;
                    if (DiKota(px, py)) continue;
                    bool ada = false;
                    for (int a = -1; a <= 1 && !ada; a++) for (int b = -1; b <= 1; b++) ada |= PetaDunia.Dalam(px + a, py + b) && peta.AirMenghalangi(px + a, py + b);
                    if (!ada) continue;
                    int i = Titik(x, y), j = Titik(x + 1, y), k = Titik(x, y + 1), l = Titik(x + 1, y + 1);
                    t.AddRange(new[] { i, k, l, i, l, j });
                }
            }

            var m = new Mesh { name = "Air", indexFormat = IndexFormat.UInt32 };
            m.SetVertices(v);
            m.SetTriangles(t, 0);
            m.RecalculateBounds();
            var go = new GameObject("Air", typeof(MeshFilter), typeof(MeshRenderer));
            go.transform.SetParent(transform, false);
            go.GetComponent<MeshFilter>().sharedMesh = m;
            var r = go.GetComponent<MeshRenderer>();
            AirBahan = new Material(AsetHD.Bahan("Air_" + peta.IdDunia));
            AirBahan.SetTexture("_Tepi", Petak);
            r.sharedMaterial = AirBahan;
            r.shadowCastingMode = ShadowCastingMode.Off;
        }

        public Material AirBahan { get; private set; }

        // Pagar batu rendah di sisi jembatan.
        private void BuatTembokJembatan()
        {
            var v = new List<Vector3>();
            var n = new List<Vector3>();
            var uv = new List<Vector2>();
            var t = new List<int>();
            for (int x = PetaDunia.X0; x < -PetaDunia.X0; x++)
            {
                for (int y = PetaDunia.Y0; y < -PetaDunia.Y0; y++)
                {
                    if (DiKota(x, y) || !peta.AirDi(x, y) || peta.TileDi(x, y) == JenisTile.Dasar) continue;
                    if (peta.AirMenghalangi(x - 1, y)) Balok(new Vector3(x + 0.12f, 0.1f, y + 0.5f), new Vector3(0.28f, 0.9f, 1f));
                    if (peta.AirMenghalangi(x + 1, y)) Balok(new Vector3(x + 0.88f, 0.1f, y + 0.5f), new Vector3(0.28f, 0.9f, 1f));
                    if (peta.AirMenghalangi(x, y - 1)) Balok(new Vector3(x + 0.5f, 0.1f, y + 0.12f), new Vector3(1f, 0.9f, 0.28f));
                    if (peta.AirMenghalangi(x, y + 1)) Balok(new Vector3(x + 0.5f, 0.1f, y + 0.88f), new Vector3(1f, 0.9f, 0.28f));
                }
            }

            if (v.Count == 0) return;
            var m = new Mesh { name = "Tembok", indexFormat = IndexFormat.UInt32 };
            m.SetVertices(v);
            m.SetNormals(n);
            m.SetUVs(0, uv);
            m.SetTriangles(t, 0);
            m.RecalculateTangents();
            var go = new GameObject("TembokJembatan", typeof(MeshFilter), typeof(MeshRenderer));
            go.transform.SetParent(transform, false);
            go.GetComponent<MeshFilter>().sharedMesh = m;
            go.GetComponent<MeshRenderer>().sharedMaterial = AsetHD.Bahan("Tembok_" + peta.IdDunia);

            void Balok(Vector3 p, Vector3 u)
            {
                Sisi(p, u, Vector3.up, Vector3.right, Vector3.forward);
                Sisi(p, u, Vector3.left, Vector3.back, Vector3.up);
                Sisi(p, u, Vector3.right, Vector3.forward, Vector3.up);
                Sisi(p, u, Vector3.back, Vector3.right, Vector3.up);
                Sisi(p, u, Vector3.forward, Vector3.left, Vector3.up);
            }

            void Sisi(Vector3 p, Vector3 u, Vector3 normal, Vector3 a, Vector3 b)
            {
                Vector3 c = p + Vector3.Scale(u, normal) / 2f, ka = Vector3.Scale(u, a) / 2f, kb = Vector3.Scale(u, b) / 2f;
                int s = v.Count;
                foreach (Vector2 k in new[] { new Vector2(-1, -1), new Vector2(-1, 1), new Vector2(1, 1), new Vector2(1, -1) })
                {
                    Vector3 q = c + ka * k.x + kb * k.y;
                    v.Add(q);
                    n.Add(normal);
                    uv.Add(new Vector2(Vector3.Dot(q, new Vector3(Mathf.Abs(a.x), 0f, Mathf.Abs(a.z))), Vector3.Dot(q, new Vector3(Mathf.Abs(b.x), Mathf.Abs(b.y), Mathf.Abs(b.z)))) * 0.5f);
                }

                t.AddRange(new[] { s, s + 1, s + 2, s, s + 2, s + 3 });
            }
        }

        // ---------- Benda hias ----------
        private void BuatHias()
        {
            var induk = new GameObject("Hias").transform;
            induk.SetParent(transform, false);
            foreach (Penempatan p in peta.Dekor)
            {
                float d = KatalogDekor.Dalam(p.Kunci), w = KatalogDekor.Lebar(p.Kunci), t = KatalogDekor.Tinggi(p.Kunci);
                uint acak = (uint)(Mathf.RoundToInt(p.X * 10f) * 73856093 ^ Mathf.RoundToInt(p.Y * 10f) * 19349663);
                acak ^= acak >> 13;
                bool alam = p.Kunci.Contains("Pohon") || p.Kunci.Contains("Pinus") || p.Kunci.Contains("Semak") || p.Kunci.Contains("Bunga") || p.Kunci.Contains("Batu") || p.Kunci.Contains("Jamur");
                bool bangunan = p.Kunci.StartsWith("Bangunan/");
                float skala = alam ? 0.82f + acak % 100 / 100f * 0.42f : 1f, putar = alam ? acak % 360 : p.Hadap + (bangunan ? 0f : (acak % 17) - 8f);
                bool melayang = p.LebarTabrak <= 0f && peta.IdDunia == "LOST" && peta.AirMenghalangi(Mathf.FloorToInt(p.X), Mathf.FloorToInt(p.Y));
                // Titik model ada di tengah dasar; (X, Y) pada data adalah tepi depannya.
                var datar = new Vector2(p.X, alam || p.LebarTabrak < 1f ? p.Y + 0.3f : p.Y + d / 2f);
                float y = melayang ? -3f + acak % 60 / 10f : Mathf.Min(AlatDunia.Tanah(datar), Mathf.Min(AlatDunia.Tanah(datar + new Vector2(w * 0.3f, 0f)), AlatDunia.Tanah(datar - new Vector2(w * 0.3f, 0f))));
                GameObject go = AlatDunia.Model(induk, p.Kunci, new Vector3(datar.x, y, datar.y), putar, skala);
                AturLapis(go.transform, t < 1.9f ? LapisKecil : bangunan ? 0 : LapisSedang);
                if (p.Kunci.Contains("Pohon") || p.Kunci.Contains("Pinus")) Pohon.Add(go.transform);
                if (melayang) go.AddComponent<Mengapung>().Fase = acak % 100;
                Transform titikLampu = go.transform.Find("Lampu");
                if (titikLampu != null) lampu.Add(titikLampu.position);
            }
        }

        private static void AturLapis(Transform t, int lapis)
        {
            if (lapis == 0) return;
            t.gameObject.layer = lapis;
            foreach (Transform a in t) AturLapis(a, lapis);
        }

        // ---------- Tabrakan ----------
        private void BuatTabrakan()
        {
            tabrakan = new GameObject("Tabrakan").transform;
            tabrakan.SetParent(transform, false);
            foreach (Penempatan p in peta.Dekor)
            {
                if (p.LebarTabrak <= 0f) continue;
                bool pohon = p.LebarTabrak < 1f;
                float d = pohon ? 0.6f : p.TinggiTabrak, w = pohon ? 0.6f : p.LebarTabrak, t = Mathf.Max(0.9f, KatalogDekor.Tinggi(p.Kunci));
                float py = pohon ? p.Y + 0.3f : p.Y + KatalogDekor.Dalam(p.Kunci) / 2f;
                Kotak(new Vector3(p.X, AlatDunia.Tanah(new Vector2(p.X, py)) + t / 2f - 0.5f, py), new Vector3(w, t + 1f, d));
            }

            foreach (SitusMisi m in peta.Misi) Kotak(new Vector3(m.Pusat.X, AlatDunia.Tanah(AlatDunia.V(m.Pusat)) + 1f, m.Pusat.Y + 1.4f), new Vector3(3.2f, 2.4f, 1.4f));
            if (peta.IdDunia != "PRESENT") Kotak(new Vector3(peta.Altar.X, 1f, peta.Altar.Y + 0.8f), new Vector3(3.2f, 2.4f, 1.6f));

            tabrakan = new GameObject("Batas") { layer = LapisBatas }.transform;
            tabrakan.SetParent(transform, false);

            // Petak air dan tepi peta digabung menjadi balok besar supaya jumlah collider kecil.
            var sudah = new bool[PetaDunia.Lebar, PetaDunia.Tinggi];
            for (int y = 0; y < PetaDunia.Tinggi; y++)
            {
                for (int x = 0; x < PetaDunia.Lebar; x++)
                {
                    if (!Tertutup(x, y) || sudah[x, y]) continue;
                    int w = 1;
                    while (x + w < PetaDunia.Lebar && Tertutup(x + w, y) && !sudah[x + w, y]) w++;
                    int h = 1;
                    bool lanjut = true;
                    while (lanjut && y + h < PetaDunia.Tinggi)
                    {
                        for (int i = 0; i < w && lanjut; i++) lanjut = Tertutup(x + i, y + h) && !sudah[x + i, y + h];
                        if (lanjut) h++;
                    }

                    for (int i = 0; i < w; i++) for (int j = 0; j < h; j++) sudah[x + i, y + j] = true;
                    Kotak(new Vector3(x + PetaDunia.X0 + w / 2f, 0f, y + PetaDunia.Y0 + h / 2f), new Vector3(w, 24f, h));
                }
            }
        }

        private bool Tertutup(int x, int y) =>
            x < 2 || y < 2 || x >= PetaDunia.Lebar - 2 || y >= PetaDunia.Tinggi - 2 ||
            peta.Air[x, y] && peta.Tile[x, y] == JenisTile.Dasar && !DiKota(x + PetaDunia.X0, y + PetaDunia.Y0);

        private void Kotak(Vector3 pusat, Vector3 ukuran)
        {
            var c = tabrakan.gameObject.AddComponent<BoxCollider>();
            c.center = pusat;
            c.size = ukuran;
        }

        // ---------- Latar kejauhan ----------
        private void BuatKejauhan()
        {
            if (peta.IdDunia == "LOST") return;
            const int langkah = 8, luar = 176;
            int nx = (PetaDunia.Lebar + 2 * luar) / langkah, ny = (PetaDunia.Tinggi + 2 * luar) / langkah;
            var v = new Vector3[(nx + 1) * (ny + 1)];
            for (int j = 0; j <= ny; j++)
            {
                for (int i = 0; i <= nx; i++)
                {
                    float x = PetaDunia.X0 - luar + i * langkah, z = PetaDunia.Y0 - luar + j * langkah;
                    float dx = Mathf.Max(0f, Mathf.Abs(x) + PetaDunia.X0), dz = Mathf.Max(0f, Mathf.Abs(z) + PetaDunia.Y0), d = Mathf.Max(dx, dz);
                    float tepi = H(Mathf.RoundToInt(x) - PetaDunia.X0, Mathf.RoundToInt(z) - PetaDunia.Y0);
                    float gunung = Mathf.PerlinNoise(x * 0.013f + 40f, z * 0.013f + 7f) * 0.7f + Mathf.PerlinNoise(x * 0.034f, z * 0.034f + 90f) * 0.3f;
                    float puncak = peta.IdDunia == "FUTURE" ? 5f : peta.IdDunia == "PAST" ? 34f : 42f;
                    float y = d <= 0f ? -6f : Mathf.Lerp(tepi, 3f + gunung * gunung * puncak * 1.6f, Mathf.SmoothStep(0f, 1f, d / 90f));
                    v[j * (nx + 1) + i] = new Vector3(x, y, z);
                }
            }

            var t = new List<int>();
            for (int j = 0; j < ny; j++)
            {
                for (int i = 0; i < nx; i++)
                {
                    int a = j * (nx + 1) + i, b = a + 1, c = a + nx + 1, e = c + 1;
                    float x = v[a].x, z = v[a].z;
                    if (x >= PetaDunia.X0 && x + langkah <= -PetaDunia.X0 && z >= PetaDunia.Y0 && z + langkah <= -PetaDunia.Y0) continue;
                    t.AddRange(new[] { a, c, e, a, e, b });
                }
            }

            // Titik yang tepat di garis tepi memakai ketinggian medan supaya tidak ada celah.
            for (int k = 0; k < v.Length; k++)
            {
                if (Mathf.Abs(v[k].x) <= -PetaDunia.X0 && Mathf.Abs(v[k].z) <= -PetaDunia.Y0) v[k].y = H((int)v[k].x - PetaDunia.X0, (int)v[k].z - PetaDunia.Y0) - 0.15f;
            }

            var m = new Mesh { name = "Kejauhan", indexFormat = IndexFormat.UInt32, vertices = v };
            m.SetTriangles(t, 0);
            m.RecalculateNormals();
            var go = new GameObject("Kejauhan", typeof(MeshFilter), typeof(MeshRenderer));
            go.transform.SetParent(transform, false);
            go.GetComponent<MeshFilter>().sharedMesh = m;
            var r = go.GetComponent<MeshRenderer>();
            r.sharedMaterial = TanahBahan;
            r.shadowCastingMode = ShadowCastingMode.Off;

            var acak = new System.Random(5);
            string[] rupa = peta.IdDunia == "FUTURE" ? new[] { "Latar/Gedung1", "Latar/Gedung2", "Latar/Gedung3" } : KatalogDekor.Untuk(peta.IdDunia).Pohon;
            int banyak = peta.IdDunia == "FUTURE" ? 130 : 260;
            for (int i = 0; i < banyak; i++)
            {
                bool datar = acak.NextDouble() < 0.6;
                float s = (float)acak.NextDouble() * 2f - 1f, jauh = (float)acak.NextDouble();
                float tanda = acak.NextDouble() < (datar ? 0.8 : 0.5) ? 1f : -1f;
                Vector3 p = datar ? new Vector3(s * 165f, 0f, tanda * (100f + jauh * 45f)) : new Vector3(tanda * (133f + jauh * 45f), 0f, s * 130f);
                if (!Physics.Raycast(p + Vector3.up * 90f, Vector3.down, 1f)) p.y = TinggiJauh(m, v, nx, langkah, luar, p);
                AlatDunia.Model(go.transform, rupa[acak.Next(rupa.Length)], p - Vector3.up * 0.4f, acak.Next(360), 1.1f + (float)acak.NextDouble() * 0.9f);
            }
        }

        private static float TinggiJauh(Mesh m, Vector3[] v, int nx, int langkah, int luar, Vector3 p)
        {
            float fx = (p.x - PetaDunia.X0 + luar) / langkah, fz = (p.z - PetaDunia.Y0 + luar) / langkah;
            int i = (int)fx, j = (int)fz, k = j * (nx + 1) + i;
            float u = fx - i, w = fz - j;
            return Mathf.Lerp(Mathf.Lerp(v[k].y, v[k + 1].y, u), Mathf.Lerp(v[k + nx + 1].y, v[k + nx + 2].y, u), w);
        }

        // ---------- Clockwork Town ----------
        private void BuatKota()
        {
            GameObject kota = AlatDunia.Model(transform, "Kota", Vector3.zero);
            foreach (Transform t in kota.GetComponentsInChildren<Transform>())
            {
                if (t.name == "Lampu") lampu.Add(t.position);
                else if (t.name.StartsWith("Present_Pohon") || t.name.StartsWith("Present_Pinus")) Pohon.Add(t);
            }

            foreach (Renderer r in kota.GetComponentsInChildren<Renderer>())
            {
                if (r.sharedMaterial == null) continue;
                if (r.sharedMaterial.name.StartsWith("Tanah_")) r.sharedMaterial = TanahBahan;
                else if (r.sharedMaterial.name.StartsWith("Air_")) r.sharedMaterial = AirBahan;
            }
        }
    }

    // Pulau dan jam yang melayang naik turun di Lost Timeline.
    internal class Mengapung : MonoBehaviour
    {
        public float Fase;
        private Vector3 awal;

        private void Start() => awal = transform.localPosition;

        private void Update()
        {
            transform.localPosition = awal + Vector3.up * (Mathf.Sin(Time.time * 0.5f + Fase) * 0.6f);
            transform.Rotate(0f, Time.deltaTime * 3f, 0f, Space.World);
        }
    }
}
