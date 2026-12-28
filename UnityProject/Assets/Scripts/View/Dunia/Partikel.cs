using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace TenseQuest.View
{
    // Partikel dunia: tiap butir punya posisi, laju, gravitasi, hambatan udara, pantulan, dan kurva ukuran sendiri.
    // Semua butir dengan tekstur sama digambar dalam satu mesh, sehingga ribuan butir tetap ringan.
    internal class Partikel : MonoBehaviour
    {
        private const int Jumlah = 2400;

        private struct Butir
        {
            public Vector3 Posisi;
            public Vector3 Laju;
            public float Gravitasi;
            public float Hambat;
            public float Umur;
            public float Sisa;
            public float Tanah;
            public float Ukuran;
            public float UkuranAkhir;
            public float Putar;
            public float LajuPutar;
            public Color32 Warna;
            public int Rupa;
            public bool Rebah;
        }

        private class Kelompok
        {
            public Mesh Mesh;
            public Material Bahan;
            public readonly List<Vector3> V = new List<Vector3>();
            public readonly List<Vector2> U = new List<Vector2>();
            public readonly List<Color32> C = new List<Color32>();
            public readonly List<int> T = new List<int>();
        }

        private static readonly string[] Nama = { "Pendar", "Bintang", "Cincin", "Asap", "Serpih", "Daun", "Tetes", "Nada", "Goresan", "Kilat", "KilatBesar", "Pecik", "Petir", "PetirBulat", "Pusar", "Semburan", "AsapTebal", "Tanah" };
        private static Partikel aktif;
        private readonly Butir[] butir = new Butir[Jumlah];
        private readonly Kelompok[] kelompok = new Kelompok[Nama.Length];
        private int berikut;

        public static void Buat(Transform induk)
        {
            var go = new GameObject("Partikel");
            go.transform.SetParent(induk, false);
            aktif = go.AddComponent<Partikel>();
            for (int i = 0; i < Nama.Length; i++)
            {
                bool cahaya = Nama[i] == "Pendar" || Nama[i] == "Bintang" || Nama[i] == "Cincin" || Nama[i] == "Serpih" || i >= 8 && i < 16;
                var k = new Kelompok { Mesh = new Mesh { name = Nama[i] }, Bahan = new Material(AsetHD.Bahan(cahaya ? "EfekTambah" : "EfekBiasa")) };
                k.Mesh.MarkDynamic();
                k.Mesh.indexFormat = IndexFormat.UInt32;
                k.Bahan.mainTexture = AsetHD.Gambar("Efek/" + Nama[i]).texture;
                k.Bahan.SetFloat("_Lunak", Nama[i] == "Asap" || Nama[i] == "AsapTebal" ? 0.55f : 0f);
                aktif.kelompok[i] = k;
            }
        }

        private const int RupaGoresan = 8;

        private static int Rupa(string nama)
        {
            int i = System.Array.IndexOf(Nama, nama);
            return i < 0 ? 0 : i;
        }

        // tanah: ketinggian tempat butir memantul dan kehilangan energi (NaN = tidak ada lantai).
        public static void Pancar(Vector3 posisi, Vector3 laju, float gravitasi, float umur, Color warna, string rupa = "Pendar", float ukuran = 0.25f, float akhir = -1f, float tanah = float.NaN, float hambat = 0f, float lajuPutar = 0f, bool rebah = false)
        {
            if (aktif == null) return;
            ref Butir b = ref aktif.butir[aktif.berikut];
            aktif.berikut = (aktif.berikut + 1) % Jumlah;
            b.Posisi = posisi;
            b.Laju = laju;
            b.Gravitasi = gravitasi;
            b.Hambat = hambat;
            b.Umur = b.Sisa = Mathf.Max(0.02f, umur);
            b.Tanah = tanah;
            b.Ukuran = ukuran;
            b.UkuranAkhir = akhir < 0f ? ukuran * 0.2f : akhir;
            b.Putar = lajuPutar != 0f ? Random.value * 6.28f : 0f;
            b.LajuPutar = lajuPutar;
            b.Warna = warna;
            b.Rupa = Rupa(rupa);
            b.Rebah = rebah;
        }

        public static void Ledak(Vector3 posisi, int jumlah, Color warna, float laju = 4f, float gravitasi = 6f, float umur = 0.9f, string rupa = null, float ukuran = 0.28f)
        {
            for (int i = 0; i < jumlah; i++)
            {
                Vector3 a = Random.onUnitSphere;
                a.y = Mathf.Abs(a.y) * 0.9f + 0.15f;
                string r = rupa ?? (i % 3 == 0 ? "Bintang" : i % 3 == 1 ? "Serpih" : "Pendar");
                Pancar(posisi, a * (laju * Random.Range(0.35f, 1f)), gravitasi, umur * Random.Range(0.6f, 1.2f), Color.Lerp(warna, Color.white, Random.value * 0.45f), r,
                    ukuran * Random.Range(0.6f, 1.3f), -1f, posisi.y - 1.2f, 1.2f, Random.Range(-6f, 6f));
            }
        }

        // Percikan logam panas: jatuh, memantul di tanah, lalu padam.
        public static void Bara(Vector3 p, Vector3 arah, int jumlah, Color warna, float laju)
        {
            float tanah = Physics.Raycast(p + Vector3.up * 0.2f, Vector3.down, out RaycastHit h, 5f, ~0, QueryTriggerInteraction.Ignore) ? h.point.y + 0.03f : p.y - 1f;
            if (MutuGambar.Ringan) jumlah /= 2;
            for (int i = 0; i < jumlah; i++)
            {
                Vector3 d = (arah * 0.6f + Random.onUnitSphere + Vector3.up * 0.5f).normalized;
                Pancar(p, d * (laju * Random.Range(0.4f, 1f)), 11f, Random.Range(0.55f, 1.15f), Color.Lerp(warna, new Color(1f, 0.86f, 0.6f), Random.Range(0.3f, 0.8f)), "Goresan", Random.Range(0.14f, 0.24f), 0.03f, tanah, 0.5f);
            }
        }

        // Percikan berputar naik, dipakai saat mantra berhasil dan teleport.
        public static void Pusaran(Vector3 posisi, int jumlah, Color warna)
        {
            for (int i = 0; i < jumlah; i++)
            {
                float a = i * Mathf.PI * 2f / jumlah * 3f, r = 0.6f + 0.6f * (i % 3) / 2f;
                Pancar(posisi + new Vector3(Mathf.Cos(a) * r, i * 0.02f, Mathf.Sin(a) * r), new Vector3(-Mathf.Sin(a) * 1.8f, 1.6f + Random.value * 1.8f, Mathf.Cos(a) * 1.8f), -1.5f, Random.Range(0.8f, 1.3f),
                    Color.Lerp(warna, Color.white, Random.value * 0.4f), i % 2 == 0 ? "Bintang" : "Pendar", 0.4f);
            }

            Gelombang(posisi, warna, 3f);
        }

        // Cincin kejut yang melebar di tanah.
        public static void Gelombang(Vector3 posisi, Color warna, float lebar, float umur = 0.55f) =>
            Pancar(posisi + Vector3.up * 0.08f, Vector3.zero, 0f, umur, warna, "Cincin", 0.3f, lebar * 2f, float.NaN, 0f, 0f, true);

        public static void Debu(Vector3 posisi, int jumlah, Color warna, float laju = 1.2f)
        {
            for (int i = 0; i < jumlah; i++)
            {
                float a = Random.value * 6.28f;
                Pancar(posisi + Vector3.up * 0.12f, new Vector3(Mathf.Cos(a) * laju, Random.Range(0.2f, 0.7f), Mathf.Sin(a) * laju), -0.2f, Random.Range(0.35f, 0.7f), warna, "Asap", 0.3f, 0.9f, float.NaN, 3f, Random.Range(-1f, 1f));
            }
        }

        private void LateUpdate()
        {
            float dt = Time.deltaTime;
            Camera kam = Camera.main;
            if (kam == null) return;
            Vector3 kanan = kam.transform.right, atas = kam.transform.up;
            foreach (Kelompok k in kelompok)
            {
                k.V.Clear();
                k.U.Clear();
                k.C.Clear();
                k.T.Clear();
            }

            for (int i = 0; i < Jumlah; i++)
            {
                ref Butir b = ref butir[i];
                if (b.Sisa <= 0f) continue;
                b.Sisa -= dt;
                if (b.Sisa <= 0f) continue;
                b.Laju.y -= b.Gravitasi * dt;
                if (b.Hambat > 0f) b.Laju *= Mathf.Exp(-b.Hambat * dt);
                b.Posisi += b.Laju * dt;
                if (b.Posisi.y < b.Tanah)
                {
                    b.Posisi.y = b.Tanah;
                    b.Laju = new Vector3(b.Laju.x * 0.5f, -b.Laju.y * 0.35f, b.Laju.z * 0.5f); // koefisien restitusi 0,35
                }

                b.Putar += b.LajuPutar * dt;
                float u = 1f - b.Sisa / b.Umur, s = Mathf.Lerp(b.Ukuran, b.UkuranAkhir, b.Rebah ? 1f - (1f - u) * (1f - u) : u) * 0.5f;
                Color32 c = b.Warna;
                c.a = (byte)(c.a * Mathf.Clamp01(Mathf.Min((1f - u) * 2.2f, u * 14f + 0.35f)));
                Vector3 x = b.Rebah ? Vector3.right : kanan, y = b.Rebah ? Vector3.forward : atas;
                float cs = Mathf.Cos(b.Putar) * s, sn = Mathf.Sin(b.Putar) * s;
                Vector3 ax = x * cs + y * sn, ay = y * cs - x * sn;
                if (b.Rupa == RupaGoresan)
                {
                    // Percikan memanjang searah lajunya, makin cepat makin panjang.
                    float v0 = b.Laju.magnitude;
                    Vector3 l = v0 > 0.01f ? b.Laju / v0 : Vector3.up;
                    ax = Vector3.Cross(l, b.Posisi - kam.transform.position).normalized * (s * 0.42f);
                    ay = l * (s * 0.9f + v0 * 0.035f);
                }

                Kelompok k = kelompok[b.Rupa];
                int v = k.V.Count;
                k.V.Add(b.Posisi - ax - ay);
                k.V.Add(b.Posisi - ax + ay);
                k.V.Add(b.Posisi + ax + ay);
                k.V.Add(b.Posisi + ax - ay);
                k.U.Add(new Vector2(0, 0));
                k.U.Add(new Vector2(0, 1));
                k.U.Add(new Vector2(1, 1));
                k.U.Add(new Vector2(1, 0));
                for (int j = 0; j < 4; j++) k.C.Add(c);
                k.T.Add(v);
                k.T.Add(v + 1);
                k.T.Add(v + 2);
                k.T.Add(v);
                k.T.Add(v + 2);
                k.T.Add(v + 3);
            }

            foreach (Kelompok k in kelompok)
            {
                if (k.V.Count == 0) continue;
                k.Mesh.Clear();
                k.Mesh.SetVertices(k.V);
                k.Mesh.SetUVs(0, k.U);
                k.Mesh.SetColors(k.C);
                k.Mesh.SetTriangles(k.T, 0, false);
                k.Mesh.bounds = new Bounds(kam.transform.position, Vector3.one * 600f);
                Graphics.DrawMesh(k.Mesh, Matrix4x4.identity, k.Bahan, 0, null, 0, null, false, false);
            }
        }

        private void OnDestroy()
        {
            if (aktif == this) aktif = null;
        }
    }
}
