using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace TenseQuest.EditorTools
{
    // Melengkapi tanah dan tembok Clockwork Town tanpa menggeser rancangan Julfikar: teras utara diteruskan sampai tembok kota
    // supaya pohon dan tembok di sana menapak, dan tembok kota diberi gerbang di setiap jalan keluar.
    internal static class PelengkapKota
    {
        private const float TepiX = 56.3f, TepiZ = 42.55f;
        private static readonly Vector2 GerbangUtara = new Vector2(-3.4f, 0.4f), GerbangSelatan = new Vector2(3.6f, 7.4f);
        private static readonly Vector2[] GerbangBarat = { new Vector2(-33.6f, -29.8f), new Vector2(0.6f, 4.4f), new Vector2(34.6f, 38.4f) };
        private static readonly Vector2[] GerbangTimur = { new Vector2(-41.2f, -37.8f), new Vector2(5.6f, 9.4f), new Vector2(36.7f, 40.4f) };

        private class Balok
        {
            public List<int> Sudut;
            public Bounds Batas;
        }

        private class Penyusun
        {
            public Vector3[] V, N;
            public Vector2[] U;
            public int[] T;
            public readonly List<Vector3> Bv = new List<Vector3>(), Bn = new List<Vector3>();
            public readonly List<Vector2> Bu = new List<Vector2>();
            public readonly List<int> Bt = new List<int>();

            // Menyalin satu balok. Bila batas baru diberikan, ukurannya berubah dan tekstur diteruskan, bukan ditarik.
            public void Salin(Balok b, Bounds? baru = null, Vector3 geser = default)
            {
                Bounds a = b.Batas, h = baru ?? a;
                var nomor = new Dictionary<int, int>();
                foreach (int i in b.Sudut)
                {
                    nomor[i] = Bv.Count;
                    Vector3 p = V[i];
                    var q = new Vector3(Pindah(p.x, 0), Pindah(p.y, 1), Pindah(p.z, 2));
                    Vector2 uv = U[i];
                    for (int s = 0; s < 3; s++)
                    {
                        int k = b.Sudut.FindIndex(j => N[j] == N[i] && Mathf.Abs(V[j][s] - p[s]) > 0.01f && Mathf.Abs(V[j][(s + 1) % 3] - p[(s + 1) % 3]) < 0.01f && Mathf.Abs(V[j][(s + 2) % 3] - p[(s + 2) % 3]) < 0.01f);
                        if (k < 0) continue;
                        k = b.Sudut[k];
                        uv += (U[k] - U[i]) * ((q[s] - p[s]) / (V[k][s] - p[s]));
                    }

                    Bv.Add(q + geser);
                    Bn.Add(N[i]);
                    Bu.Add(uv);
                }

                for (int i = 0; i < T.Length; i += 3)
                {
                    if (!nomor.ContainsKey(T[i])) continue;
                    for (int j = 0; j < 3; j++) Bt.Add(nomor[T[i + j]]);
                }

                float Pindah(float x, int s) => Mathf.Abs(x - a.min[s]) < Mathf.Abs(x - a.max[s]) ? h.min[s] : h.max[s];
            }

            public Mesh Simpan(string path, string nama)
            {
                var m = AssetDatabase.LoadAssetAtPath<Mesh>(path);
                bool belum = m == null;
                if (belum) m = new Mesh();
                m.Clear();
                m.name = nama;
                m.SetVertices(Bv);
                m.SetNormals(Bn);
                m.SetUVs(0, Bu);
                m.SetTriangles(Bt, 0);
                m.RecalculateTangents();
                m.RecalculateBounds();
                if (belum) AssetDatabase.CreateAsset(m, path);
                else EditorUtility.SetDirty(m);
                return m;
            }
        }

        private static Bounds Luas(float x0, float y0, float z0, float x1, float y1, float z1)
        {
            var b = new Bounds();
            b.SetMinMax(new Vector3(x0, y0, z0), new Vector3(x1, y1, z1));
            return b;
        }

        private static Penyusun Urai(Mesh m, out List<Balok> balok)
        {
            var p = new Penyusun { V = m.vertices, N = m.normals, U = m.uv, T = m.triangles };
            int[] induk = Enumerable.Range(0, p.V.Length).ToArray();
            int Akar(int i)
            {
                while (induk[i] != i) i = induk[i] = induk[induk[i]];
                return i;
            }

            var titik = new Dictionary<Vector3Int, int>();
            // Balok disimpan berurutan; titik yang sama dari balok berbeda tidak boleh menyatu, jadi hanya digabung lewat 20 titik berurutan.
            for (int i = 0; i < p.V.Length; i++)
            {
                Vector3Int k = Vector3Int.RoundToInt(p.V[i] * 100f) * 1000 + Vector3Int.right * (i / 20);
                if (titik.TryGetValue(k, out int j)) induk[Akar(i)] = Akar(j);
                else titik[k] = i;
            }

            for (int i = 0; i < p.T.Length; i += 3)
            {
                induk[Akar(p.T[i])] = Akar(p.T[i + 1]);
                induk[Akar(p.T[i + 1])] = Akar(p.T[i + 2]);
            }

            balok = Enumerable.Range(0, p.V.Length).GroupBy(Akar).Select(g =>
            {
                var b = new Bounds(p.V[g.First()], Vector3.zero);
                foreach (int i in g) b.Encapsulate(p.V[i]);
                return new Balok { Sudut = g.ToList(), Batas = b };
            }).ToList();
            return p;
        }

        // Tanah: lempeng dasar dipotong tepat di bawah tembok kota, teras diteruskan ke barat laut dan timur laut.
        public static Mesh Tanah(Mesh asal, string folder)
        {
            Penyusun p = Urai(asal, out List<Balok> semua);
            foreach (Balok b in semua)
            {
                Vector3 a = b.Batas.min, z = b.Batas.max;
                p.Salin(b, Luas(a.x < -50f ? -TepiX : a.x, a.y, Mathf.Max(a.z, -TepiZ), z.x > 50f ? TepiX : z.x, z.y, Mathf.Min(z.z, TepiZ)));
            }

            Balok teras = semua.First(b => b.Batas.max.y > 2.1f && b.Batas.max.y < 2.3f);
            p.Salin(teras, Luas(27.9f, 0f, 20f, 41f, 2.2f, TepiZ));
            p.Salin(teras, Luas(41f, 0f, 16.6f, TepiX, 2.2f, TepiZ));
            return p.Simpan(folder + "Kota_Tanah.asset", "Kota_Tanah");
        }

        public static Mesh Dinding(Mesh asal, string folder)
        {
            Penyusun p = Urai(asal, out List<Balok> semua);
            Balok tiang = semua.First(b => Mathf.Abs(b.Batas.min.x - 10.5f) < 0.1f && b.Batas.max.y > 2.4f);
            Balok teras = semua.First(b => Mathf.Abs(b.Batas.min.x - 4f) < 0.1f && Mathf.Abs(b.Batas.max.x - 28f) < 0.1f);
            Balok samping = semua.First(b => b.Batas.min.x > 55f && b.Batas.size.z > 80f);
            foreach (Balok b in semua)
            {
                Vector3 a = b.Batas.min, z = b.Batas.max;
                bool utaraSelatan = b.Batas.size.x > 110f && Mathf.Abs(b.Batas.center.z) > 40f, timurBarat = b.Batas.size.z > 80f;
                if (utaraSelatan) Berpintu(b, 0, a.z > 0f ? new[] { GerbangUtara } : new[] { GerbangSelatan });
                else if (timurBarat) Berpintu(b, 2, a.x > 0f ? GerbangTimur : GerbangBarat);
                else if (a.x < -51f && a.z > 15f) p.Salin(b, Luas(-TepiX, a.y, a.z, z.x, z.y, z.z)); // tembok teras barat laut
                else p.Salin(b, Luas(Mathf.Max(a.x, -TepiX), a.y, a.z, Mathf.Min(z.x, TepiX), z.y, z.z));

                // Tangga agung disalin ke timur supaya teras timur laut punya jalan naik sendiri.
                bool tangga = Mathf.Abs(b.Batas.center.x) < 4.3f && z.x < 4.6f && a.x > -4.6f && a.z > 11.5f && z.z < 16.8f && Mathf.Abs(b.Batas.center.x) < 4.2f && !(Mathf.Abs(b.Batas.size.x - 1f) < 0.05f && a.z > 15.6f);
                if (tangga) p.Salin(b, null, new Vector3(49f, 0f, 0f));
            }

            p.Salin(teras, Luas(27.7f, -0.02f, 19.7f, 41.4f, 2.38f, 20.4f));
            p.Salin(teras, Luas(40.7f, -0.02f, 16.2f, 45f, 2.38f, 16.9f));
            p.Salin(teras, Luas(53f, -0.02f, 16.2f, TepiX, 2.38f, 16.9f));
            p.Salin(samping, Luas(40.7f, -0.02f, 16.9f, 41.4f, 2.38f, 19.7f));
            p.Salin(samping, Luas(27.7f, -0.02f, 16.9f, 28.4f, 2.38f, 19.7f));
            return p.Simpan(folder + "Kota_Dinding.asset", "Kota_Dinding");

            // Tembok panjang dipotong di tiap gerbang, dengan sepasang tiang di kiri kanannya.
            void Berpintu(Balok b, int s, Vector2[] pintu)
            {
                float dari = b.Batas.min[s];
                foreach (Vector2 g in pintu)
                {
                    Ruas(dari, g.x);
                    Tiang(g.x);
                    Tiang(g.y);
                    dari = g.y;
                }

                Ruas(dari, b.Batas.max[s]);

                void Ruas(float a, float z)
                {
                    Vector3 k = b.Batas.min, h = b.Batas.max;
                    if (s == 2 && a < 16.6f && z > 16.6f)
                    {
                        Ruas(a, 16.6f);
                        a = 16.6f;
                    }

                    if (s == 2 && a >= 16.6f) h.y = 3.33f; // di teras utara pagarnya setinggi tembok utara
                    k[s] = a;
                    h[s] = z;
                    p.Salin(b, Luas(k.x, k.y, k.z, h.x, h.y, h.z));
                }

                void Tiang(float a)
                {
                    Vector3 k = b.Batas.min - Vector3.one * 0.2f, h = b.Batas.max + Vector3.one * 0.2f;
                    k[s] = a - 0.6f;
                    h[s] = a + 0.6f;
                    k.y = -0.05f;
                    h.y = s == 0 && b.Batas.center.z < 0f ? 2.4f : 4.3f;
                    if (s == 2 && a < 20f) h.y = 3.5f;
                    p.Salin(tiang, Luas(k.x, k.y, k.z, h.x, h.y, h.z));
                }
            }
        }
    }
}
