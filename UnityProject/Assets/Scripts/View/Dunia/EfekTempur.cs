using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace TenseQuest.View
{
    // Bentuk cahaya pertarungan: sabit tebasan, tusukan, sinar laser, dinding kejut, lubang hitam, lingkaran jam, dan ledakan benturan.
    // Bentuknya dibuat lewat kode dan shader Tebasan; percikannya memakai Partikel.
    internal class EfekTempur : MonoBehaviour
    {
        private static readonly int IdWarna = Shader.PropertyToID("_Warna"), IdMaju = Shader.PropertyToID("_Maju"), IdEkor = Shader.PropertyToID("_Ekor"),
            IdPudar = Shader.PropertyToID("_Pudar"), IdAcak = Shader.PropertyToID("_Acak"), IdPadat = Shader.PropertyToID("_Padat");

        private static Mesh sabit, dinding, silang, bidang;
        private Material bahan;
        private System.Action<float> gerak;
        private float lama, t;
        private bool hadapKamera;

        // ---------- Bentuk ----------
        // Sabit setengah lingkaran lebih di bidang XZ, tengahnya menghadap +Z. uv.x = sepanjang ayunan, uv.y = dari dalam ke tepi tajam.
        private static Mesh BuatSabit()
        {
            const int N = 40;
            const float Sudut = 210f;
            var v = new List<Vector3>();
            var u = new List<Vector2>();
            var s = new List<int>();
            for (int i = 0; i <= N; i++)
            {
                float x = i / (float)N, a = (x - 0.5f) * Sudut * Mathf.Deg2Rad, dalam = 1f - 0.62f * Mathf.Pow(Mathf.Sin(Mathf.PI * Mathf.Clamp01(x)), 0.65f);
                var d = new Vector3(Mathf.Sin(a), 0f, Mathf.Cos(a));
                v.Add(d * dalam);
                v.Add(d);
                u.Add(new Vector2(x, 0f));
                u.Add(new Vector2(x, 1f));
                if (i == N) break;
                int k = i * 2;
                s.AddRange(new[] { k, k + 1, k + 2, k + 2, k + 1, k + 3 });
            }

            return Jadikan("Sabit", v, u, s);
        }

        private static Mesh BuatDinding()
        {
            const int N = 48;
            var v = new List<Vector3>();
            var u = new List<Vector2>();
            var s = new List<int>();
            for (int i = 0; i <= N; i++)
            {
                float a = i * Mathf.PI * 2f / N;
                v.Add(new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)));
                v.Add(new Vector3(Mathf.Cos(a) * 1.12f, 1f, Mathf.Sin(a) * 1.12f));
                u.Add(new Vector2(i / (float)N, 0f));
                u.Add(new Vector2(i / (float)N, 1f));
                if (i == N) break;
                int k = i * 2;
                s.AddRange(new[] { k, k + 1, k + 2, k + 2, k + 1, k + 3 });
            }

            return Jadikan("Dinding", v, u, s);
        }

        // Tiga lembar bersilang sepanjang +Z, supaya sinar terlihat tebal dari segala arah.
        private static Mesh BuatSilang()
        {
            var v = new List<Vector3>();
            var u = new List<Vector2>();
            var s = new List<int>();
            for (int i = 0; i < 3; i++)
            {
                float a = i * Mathf.PI / 3f;
                var d = new Vector3(Mathf.Cos(a), Mathf.Sin(a), 0f) * 0.5f;
                int k = v.Count;
                v.AddRange(new[] { -d, d, -d + Vector3.forward, d + Vector3.forward });
                u.AddRange(new[] { new Vector2(0, 0), new Vector2(0, 1), new Vector2(1, 0), new Vector2(1, 1) });
                s.AddRange(new[] { k, k + 1, k + 2, k + 2, k + 1, k + 3 });
            }

            return Jadikan("Silang", v, u, s);
        }

        private static Mesh BuatBidang() => Jadikan("Bidang", new List<Vector3> { new Vector3(-1, -1), new Vector3(-1, 1), new Vector3(1, -1), new Vector3(1, 1) },
            new List<Vector2> { new Vector2(0, 0), new Vector2(0, 1), new Vector2(1, 0), new Vector2(1, 1) }, new List<int> { 0, 1, 2, 2, 1, 3 });

        private static Mesh Jadikan(string nama, List<Vector3> v, List<Vector2> u, List<int> s)
        {
            var m = new Mesh { name = nama };
            m.SetVertices(v);
            m.SetUVs(0, u);
            m.SetTriangles(s, 0);
            m.RecalculateBounds();
            return m;
        }

        private static EfekTempur Baru(string nama, Mesh m, string bahan, Color warna, float lama)
        {
            var go = new GameObject(nama);
            go.AddComponent<MeshFilter>().sharedMesh = m;
            var e = go.AddComponent<EfekTempur>();
            e.bahan = new Material(AsetHD.Bahan(bahan));
            e.bahan.SetColor(IdWarna, warna);
            e.bahan.SetFloat(IdAcak, Random.value * 7f);
            e.lama = lama;
            var r = go.AddComponent<MeshRenderer>();
            r.sharedMaterial = e.bahan;
            r.shadowCastingMode = ShadowCastingMode.Off;
            r.receiveShadows = false;
            return e;
        }

        // Warna dunia sengaja lembut untuk antarmuka; efek butuh warna pekat supaya tidak berubah putih saat berpendar.
        public static Color Terang(Color c, float k)
        {
            Color.RGBToHSV(c, out float h, out float s, out float v);
            Color p = Color.HSVToRGB(h, Mathf.Max(s, 0.68f), 1f);
            return new Color(p.r * k, p.g * k, p.b * k, 1f);
        }

        // ---------- Efek ----------
        // Tebasan melengkung. putar = kemiringan bidang ayunan, kiri = mengayun dari kanan ke kiri.
        public static void Sabit(Vector3 pusat, Vector3 arah, float miring, bool kiri, float jari, Color warna, float lama = 0.30f)
        {
            sabit ??= BuatSabit();
            CahayaDunia.Kaburkan(0.38f, 0.14f);
            EfekTempur e = Baru("Sabit", sabit, "TebasSabit", Terang(warna, 1.25f), lama);
            e.transform.SetPositionAndRotation(pusat, Quaternion.LookRotation(arah) * Quaternion.Euler(-20f, 0f, miring));
            float x = kiri ? -1f : 1f;
            e.bahan.SetFloat(IdEkor, 0.85f);
            e.gerak = u =>
            {
                float m = 1f - Mathf.Pow(1f - Mathf.Clamp01(u / 0.62f), 2.4f);
                e.bahan.SetFloat(IdMaju, m * 1.02f + Mathf.Clamp01((u - 0.45f) / 0.55f) * 0.85f);
                e.bahan.SetFloat(IdPudar, Mathf.Clamp01((1f - u) * 2.4f));
                float s = jari * (0.86f + 0.2f * m);
                e.transform.localScale = new Vector3(s * x, s, s);
            };
            e.gerak(0f);
        }

        // Tusukan: sinar pendek yang melesat dengan cincin udara.
        public static void Tusuk(Vector3 dari, Vector3 arah, float panjang, Color warna)
        {
            CahayaDunia.Kaburkan(0.45f, 0.16f);
            Sinar(dari, dari + arah * panjang, 0.75f, warna, 0.24f, 0.25f);
            for (int i = 0; i < 3; i++) Cincin(dari + arah * (panjang * (0.35f + 0.28f * i)), arah, 0.55f + 0.28f * (2 - i), warna, 0.24f + 0.05f * i);
            for (int i = 0; i < 16; i++)
            {
                Vector3 s = Random.insideUnitSphere;
                Partikel.Pancar(dari + s * 0.35f, arah * Random.Range(9f, 17f) + s * 1.6f, 0f, Random.Range(0.12f, 0.3f), Color.Lerp(warna, Color.white, 0.5f), "Goresan", Random.Range(0.25f, 0.5f), 0.1f, float.NaN, 3f);
            }
        }

        // Cincin udara tegak lurus arah tusukan.
        public static void Cincin(Vector3 pusat, Vector3 arah, float jari, Color warna, float lama = 0.3f)
        {
            dinding ??= BuatDinding();
            EfekTempur e = Baru("Cincin", dinding, "TebasDinding", Terang(warna, 1.15f), lama);
            e.transform.SetPositionAndRotation(pusat, Quaternion.FromToRotation(Vector3.up, arah));
            e.gerak = u =>
            {
                float s = jari * (0.45f + 0.9f * (1f - (1f - u) * (1f - u)));
                e.transform.localScale = new Vector3(s, 0.22f * jari, s);
                e.bahan.SetFloat(IdPudar, 1f - u);
            };
            e.gerak(0f);
        }

        // Sinar lurus: melesat dari pangkal, berdenyut, lalu menipis.
        public static void Sinar(Vector3 dari, Vector3 ke, float lebar, Color warna, float lama, float melesat = 0.18f)
        {
            silang ??= BuatSilang();
            Vector3 d = ke - dari;
            float jauh = d.magnitude;
            if (jauh < 0.05f) return;
            EfekTempur e = Baru("Sinar", silang, "TebasSinar", Terang(warna, 1.3f), lama);
            e.transform.SetPositionAndRotation(dari, Quaternion.LookRotation(d));
            e.bahan.SetFloat(IdEkor, jauh);
            e.gerak = u =>
            {
                float l = lebar * (1f - Mathf.Pow(u, 3f)) * (0.9f + 0.1f * Mathf.Sin(u * 60f));
                e.transform.localScale = new Vector3(l, l, jauh);
                e.bahan.SetFloat(IdMaju, Mathf.Clamp01(u / melesat) * 1.03f);
                e.bahan.SetFloat(IdPudar, Mathf.Clamp01((1f - u) * 2.5f));
            };
            e.gerak(0f);
        }

        // Dinding cahaya melingkar yang melebar di tanah.
        public static void Dinding(Vector3 pusat, float jari, float tinggi, Color warna, float lama = 0.55f)
        {
            dinding ??= BuatDinding();
            EfekTempur e = Baru("Dinding", dinding, "TebasDinding", Terang(warna, 1.15f), lama);
            e.transform.position = pusat;
            e.gerak = u =>
            {
                float m = 1f - Mathf.Pow(1f - u, 3f), s = Mathf.Lerp(0.3f, jari, m);
                e.transform.localScale = new Vector3(s, tinggi * Mathf.Sin(Mathf.PI * Mathf.Clamp01(0.18f + u * 0.8f)), s);
                e.bahan.SetFloat(IdPudar, Mathf.Clamp01((1f - u) * 1.8f));
            };
            e.gerak(0f);
        }

        // Lubang hitam: inti gelap dengan piringan pusaran. Kembaliannya dipindah atau dihancurkan pemanggil; bila tidak, hilang sendiri.
        public static Transform LubangHitam(Transform induk, Vector3 pusat, float jari, Color warna, float lama)
        {
            bidang ??= BuatBidang();
            EfekTempur e = Baru("LubangHitam", bidang, "TebasPusaran", Terang(warna, 1.6f), lama);
            e.transform.SetParent(induk, false);
            e.transform.position = pusat;
            e.hadapKamera = true;
            e.bahan.SetFloat(IdPadat, 0.9f);
            AlatDunia.Bentuk(e.transform, PrimitiveType.Sphere, Vector3.zero, Vector3.one * 0.7f, "TebasInti").GetComponent<Renderer>().shadowCastingMode = ShadowCastingMode.Off;
            e.gerak = u =>
            {
                float s = jari * Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(u * 5f)) * Mathf.SmoothStep(0f, 1f, Mathf.Clamp01((1f - u) * 7f));
                e.transform.localScale = Vector3.one * Mathf.Max(0.001f, s * (1f + 0.05f * Mathf.Sin(u * 50f)));
            };
            e.gerak(0f);
            return e.transform;
        }

        // Kilatan benturan: bintang tajam, garis percik searah pukulan, dan cincin.
        public static void Kena(Vector3 p, Vector3 arah, Color warna, float besar = 1f)
        {
            warna = Terang(warna, 1f);
            Color putih = Color.Lerp(warna, Color.white, 0.35f);
            Partikel.Pancar(p, Vector3.zero, 0f, 0.16f, putih, "KilatBesar", 1.1f * besar, 1.9f * besar, float.NaN, 0f, 0.01f);
            Partikel.Pancar(p, Vector3.zero, 0f, 0.22f, warna, "Kilat", 0.8f * besar, 1.7f * besar, float.NaN, 0f, 3f);
            Partikel.Pancar(p, Vector3.zero, 0f, 0.3f, warna, "Cincin", 0.4f * besar, 2.6f * besar);
            int n = Mathf.RoundToInt(12 * besar);
            for (int i = 0; i < n; i++)
            {
                Vector3 d = (arah * 0.8f + Random.onUnitSphere).normalized;
                Partikel.Pancar(p, d * Random.Range(5f, 13f) * Mathf.Sqrt(besar), 7f, Random.Range(0.18f, 0.42f), Color.Lerp(warna, Color.white, Random.value * 0.7f), "Goresan", 0.42f * besar, 0.08f, float.NaN, 3.4f);
            }

            Partikel.Bara(p, arah, Mathf.RoundToInt(10 * besar), warna, 6.5f * Mathf.Sqrt(besar));
            Partikel.Pancar(p + arah * 0.2f, arah * 1.2f + Vector3.up * 0.4f, -0.3f, 0.55f, new Color(0.96f, 0.93f, 0.9f, 0.16f), "Asap", 0.5f * besar, 1.7f * besar, float.NaN, 2.5f, 0.8f);
            for (int i = 0; i < 5; i++) Partikel.Pancar(p, Random.insideUnitSphere * 3f + Vector3.up, 6f, 0.6f, warna, "Bintang", 0.3f * besar, 0f, float.NaN, 1.5f, 5f);
            Kilau(p, warna, 6f * besar, 5f * besar, 0.2f);
        }

        // Cahaya sekejap yang menerangi sekitar.
        public static void Kilau(Vector3 p, Color warna, float radius, float kuat, float lama)
        {
            Light l = AlatDunia.Lampu(null, p, warna, radius, kuat);
            var k = l.gameObject.AddComponent<KilauSekejap>();
            k.Lama = lama;
        }

        // Tanah retak: bekas hangus bercahaya, bongkah tanah, dan debu.
        public static void Retak(Vector3 p, float jari, Color warna)
        {
            Partikel.Pancar(p + Vector3.up * 0.07f, Vector3.zero, 0f, 1.1f, warna, "Pecik", jari * 1.6f, jari * 2.3f, float.NaN, 0f, 0.001f, true);
            int n = Mathf.RoundToInt(7 * jari);
            for (int i = 0; i < n; i++)
            {
                float a = Random.value * 6.28f;
                var d = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a));
                Partikel.Pancar(p + d * (jari * 0.4f), d * Random.Range(1.5f, 4.5f) + Vector3.up * Random.Range(3f, 7f), 16f, Random.Range(0.5f, 0.9f), new Color(0.62f, 0.55f, 0.48f, 0.9f), "Tanah", Random.Range(0.25f, 0.6f), 0.2f, p.y, 0.6f, Random.Range(-7f, 7f));
                Partikel.Pancar(p + d * (jari * 0.5f) + Vector3.up * 0.15f, d * Random.Range(2f, 5f), -0.4f, Random.Range(0.5f, 1f), new Color(0.95f, 0.86f, 0.76f, 0.32f), "AsapTebal", 0.5f, 1.5f, float.NaN, 3f, Random.Range(-1f, 1f));
            }
        }

        // Ledakan waktu: jurus tahan klik milik pemain dan pukulan besar boss.
        public static void LedakanWaktu(Vector3 kaki, float jari, Color warna)
        {
            Dinding(kaki, jari, 1.5f, warna, 0.6f);
            Dinding(kaki, jari * 0.6f, 2.3f, warna, 0.42f);
            LingkaranJam l = LingkaranJam.Buat(null, kaki, jari * 0.9f, warna);
            l.Sisa = 0.35f;
            l.Isi = 1f;
            l.Laju = 4f;
            Partikel.Gelombang(kaki, warna, jari * 1.15f, 0.5f);
            Retak(kaki, jari * 0.42f, warna);
            Vector3 p = kaki + Vector3.up;
            Partikel.Bara(p, Vector3.up, 26, warna, 9f);
            CahayaDunia.Kaburkan(0.6f, 0.35f);
            Partikel.Pancar(p, Vector3.zero, 0f, 0.2f, Color.white, "KilatBesar", jari * 0.45f, jari * 0.95f);
            for (int i = 0; i < 34; i++)
            {
                float a = i * Mathf.PI * 2f / 34f;
                var d = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a));
                Partikel.Pancar(kaki + d * 0.6f + Vector3.up * Random.Range(0.2f, 1.2f), d * Random.Range(9f, 16f), 0f, 0.36f, Color.Lerp(warna, Color.white, Random.value * 0.6f), "Goresan", 0.6f, 0.15f, float.NaN, 3.5f);
                if (i % 2 == 0) Partikel.Pancar(kaki + d * (jari * 0.5f), d * 1.5f + Vector3.up * Random.Range(1.5f, 4f), -0.5f, 0.9f, warna, "Bintang", 0.4f, 0f, float.NaN, 1f, 4f);
            }

            Kilau(p, warna, jari * 2f, 5f, 0.4f);
        }

        // Kilat menyambar dari atas.
        public static void Petir(Vector3 kaki, float tinggi, Color warna)
        {
            Vector3 a = kaki + new Vector3(Random.Range(-0.8f, 0.8f), tinggi, Random.Range(-0.4f, 0.4f));
            for (int i = 0; i < 4; i++)
            {
                Vector3 b = i == 3 ? kaki : Vector3.Lerp(a, kaki, 0.3f + 0.1f * i) + new Vector3(Random.Range(-0.7f, 0.7f), 0f, Random.Range(-0.4f, 0.4f));
                Sinar(a, b, 0.34f, warna, 0.22f, 0.02f);
                a = b;
            }

            Partikel.Pancar(kaki + Vector3.up * 0.3f, Vector3.zero, 0f, 0.2f, warna, "PetirBulat", 1.6f, 2.6f, float.NaN, 0f, 4f);
        }

        private void Update()
        {
            t += Time.deltaTime / lama;
            if (t >= 1f)
            {
                Destroy(gameObject);
                return;
            }

            gerak(t);
        }

        private void LateUpdate()
        {
            if (hadapKamera && Camera.main != null) transform.rotation = Camera.main.transform.rotation;
        }

        private void OnDestroy()
        {
            Destroy(bahan);
        }
    }

    internal class KilauSekejap : MonoBehaviour
    {
        public float Lama = 0.2f;
        private Light l;
        private float awal, t;

        private void Update()
        {
            if (l == null)
            {
                l = GetComponent<Light>();
                awal = l.intensity;
            }

            t += Time.deltaTime / Lama;
            l.intensity = awal * (1f - t) * (1f - t);
            if (t >= 1f) Destroy(gameObject);
        }
    }

    // Lingkaran sihir berbentuk muka jam di tanah. Isi 0..1 mengisi bidangnya searah jarum jam.
    internal class LingkaranJam : MonoBehaviour
    {
        private static Mesh bidang;
        private Material bahan;
        private float pudar, jarum, umur;

        public float Isi { get; set; }
        public float Laju { get; set; } = 0.6f; // putaran jarum per detik
        public float Jari { get; set; } = 2f;
        public float Sisa { get; set; } = float.PositiveInfinity;
        public bool Padam { get; set; }

        public static LingkaranJam Buat(Transform induk, Vector3 pusat, float jari, Color warna)
        {
            if (bidang == null)
            {
                bidang = new Mesh { name = "LingkaranJam", vertices = new[] { new Vector3(-1, 0, -1), new Vector3(-1, 0, 1), new Vector3(1, 0, 1), new Vector3(1, 0, -1) }, uv = new[] { new Vector2(0, 0), new Vector2(0, 1), new Vector2(1, 1), new Vector2(1, 0) }, triangles = new[] { 0, 1, 2, 0, 2, 3 } };
                bidang.RecalculateBounds();
            }

            var go = new GameObject("LingkaranJam");
            go.transform.SetParent(induk, false);
            go.transform.position = pusat + Vector3.up * 0.06f;
            go.AddComponent<MeshFilter>().sharedMesh = bidang;
            var l = go.AddComponent<LingkaranJam>();
            l.bahan = new Material(AsetHD.Bahan("LingkaranJam"));
            l.Warnai(warna);
            var r = go.AddComponent<MeshRenderer>();
            r.sharedMaterial = l.bahan;
            r.shadowCastingMode = ShadowCastingMode.Off;
            l.Jari = jari;
            l.Update();
            return l;
        }

        public void Warnai(Color c) => bahan.SetColor("_Warna", EfekTempur.Terang(c, 1.35f));

        private void Update()
        {
            float dt = Time.deltaTime;
            Sisa -= dt;
            umur += dt;
            if (Sisa <= 0f) Padam = true;
            pudar = Mathf.MoveTowards(pudar, Padam ? 0f : 1f, dt * (Padam ? 4f : 7f));
            jarum += dt * Laju;
            float s = Jari * (0.7f + 0.3f * Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(umur * 5f))) * (Padam ? 1f + (1f - pudar) * 0.25f : 1f);
            transform.localScale = new Vector3(s, 1f, s);
            bahan.SetFloat("_Isi", Isi);
            bahan.SetFloat("_Jarum", jarum);
            bahan.SetFloat("_Pudar", pudar);
            if (Padam && pudar <= 0f) Destroy(gameObject);
        }

        private void OnDestroy() => Destroy(bahan);
    }

    // Pita cahaya yang mengikuti lintasan bilah senjata yang sebenarnya.
    [DefaultExecutionOrder(61)]
    internal class JejakSenjata : MonoBehaviour
    {
        private const float Umur = 0.17f;
        private const int Halus = 5; // titik sisipan di antara dua bingkai, supaya lengkungnya mulus

        private struct Titik
        {
            public Vector3 A, B;
            public float T;
        }

        private readonly List<Titik> titik = new List<Titik>();
        private readonly List<Vector3> v = new List<Vector3>();
        private readonly List<Vector2> u = new List<Vector2>();
        private readonly List<int> s = new List<int>();
        private PegangSenjata senjata;
        private Mesh mesh;
        private Material bahan;
        private float menyala, menunggu;

        public static JejakSenjata Pasang(PegangSenjata senjata, Color warna)
        {
            var j = senjata.gameObject.AddComponent<JejakSenjata>();
            j.senjata = senjata;
            j.mesh = new Mesh { name = "JejakSenjata" };
            j.mesh.MarkDynamic();
            j.bahan = new Material(AsetHD.Bahan("TebasPita"));
            j.Warnai(warna);
            return j;
        }

        public void Warnai(Color c) => bahan.SetColor("_Warna", EfekTempur.Terang(c, 1.15f));

        // tunda: pita baru muncul saat bilah benar-benar mengayun, bukan saat badan bersiap.
        public void Nyala(float detik, float tunda = 0f)
        {
            menyala = detik;
            menunggu = tunda;
        }

        private void LateUpdate()
        {
            float kini = Time.time;
            menunggu -= Time.deltaTime;
            if (menunggu <= 0f) menyala -= Time.deltaTime;
            if (menyala > 0f && menunggu <= 0f) titik.Add(new Titik { A = senjata.Pangkal, B = senjata.Ujung, T = kini });
            while (titik.Count > 0 && kini - titik[0].T > Umur) titik.RemoveAt(0);
            if (titik.Count < 3) return;
            v.Clear();
            u.Clear();
            s.Clear();
            for (int i = 0; i < titik.Count - 1; i++)
            {
                Titik p0 = titik[Mathf.Max(0, i - 1)], p1 = titik[i], p2 = titik[i + 1], p3 = titik[Mathf.Min(titik.Count - 1, i + 2)];
                for (int h = 0; h < Halus; h++)
                {
                    float f = h / (float)Halus, usia = 1f - (kini - Mathf.Lerp(p1.T, p2.T, f)) / Umur;
                    v.Add(Lengkung(p0.A, p1.A, p2.A, p3.A, f));
                    v.Add(Lengkung(p0.B, p1.B, p2.B, p3.B, f));
                    u.Add(new Vector2(usia, 0f));
                    u.Add(new Vector2(usia, 1f));
                }
            }

            for (int k = 0; k + 3 < v.Count; k += 2) s.AddRange(new[] { k, k + 1, k + 2, k + 2, k + 1, k + 3 });
            mesh.Clear();
            mesh.SetVertices(v);
            mesh.SetUVs(0, u);
            mesh.SetTriangles(s, 0);
            Graphics.DrawMesh(mesh, Matrix4x4.identity, bahan, 0, null, 0, null, false, false);
        }

        // Kurva Catmull-Rom.
        private static Vector3 Lengkung(Vector3 a, Vector3 b, Vector3 c, Vector3 d, float t) =>
            0.5f * (2f * b + (c - a) * t + (2f * a - 5f * b + 4f * c - d) * (t * t) + (3f * b - a - 3f * c + d) * (t * t * t));

        private void OnDestroy()
        {
            Destroy(mesh);
            Destroy(bahan);
        }
    }
}
