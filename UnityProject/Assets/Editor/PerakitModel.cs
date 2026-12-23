using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace TenseQuest.EditorTools
{
    // Merakit satu benda dari potongan kit CC0 dan bentuk dasar, lalu menggabungkannya menjadi satu mesh per material.
    public class PerakitModel
    {
        private const string Kit = "Assets/Models/Quaternius/";
        private const string FolderMesh = "Assets/Models/DekorHD/";
        public const string FolderPrefab = "Assets/Resources/HD/Dekor/";

        private class Wadah
        {
            public readonly List<Vector3> V = new List<Vector3>();
            public readonly List<Vector3> N = new List<Vector3>();
            public readonly List<Vector4> T = new List<Vector4>();
            public readonly List<Vector2> U = new List<Vector2>();
            public readonly List<Color> C = new List<Color>();
            public readonly List<int> I = new List<int>();
        }

        private readonly Dictionary<Material, Wadah> isi = new Dictionary<Material, Wadah>();
        private readonly char dunia;
        private Vector3? lampu;

        // Transformasi tambahan untuk semua potongan berikutnya.
        public Matrix4x4 Basis = Matrix4x4.identity;

        public PerakitModel(char dunia)
        {
            this.dunia = dunia;
        }

        public void Geser(float x, float y, float z, float putar = 0f, float skala = 1f) =>
            Basis = Matrix4x4.TRS(new Vector3(x, y, z), Quaternion.Euler(0f, putar, 0f), Vector3.one * skala);

        public void Lampu(float x, float y, float z) => lampu = Basis.MultiplyPoint3x4(new Vector3(x, y, z));

        private Wadah Ambil(Material m)
        {
            if (!isi.TryGetValue(m, out Wadah w)) isi[m] = w = new Wadah();
            return w;
        }

        public void P(string path, float x, float y, float z, float putar = 0f, float skala = 1f) => P(path, x, y, z, new Vector3(0f, putar, 0f), Vector3.one * skala);

        public void P(string path, float x, float y, float z, Vector3 putar, Vector3 skala, char warna = ' ')
        {
            var go = AssetDatabase.LoadAssetAtPath<GameObject>(Kit + path + ".fbx");
            if (go == null)
            {
                Debug.LogError("Model kit tidak ada: " + path);
                return;
            }

            string kit = path.Substring(0, path.IndexOf('/'));
            Matrix4x4 m = Basis * Matrix4x4.TRS(new Vector3(x, y, z), Quaternion.Euler(putar), skala);
            foreach (MeshRenderer r in go.GetComponentsInChildren<MeshRenderer>())
            {
                Mesh mesh = r.GetComponent<MeshFilter>().sharedMesh;
                Matrix4x4 k = m * r.transform.localToWorldMatrix;
                Vector3[] v = mesh.vertices, n = mesh.normals;
                Vector4[] t = mesh.tangents;
                Vector2[] u = mesh.uv;
                Color[] c = mesh.colors;
                bool balik = k.determinant < 0f;
                for (int s = 0; s < mesh.subMeshCount; s++)
                {
                    Material asal = r.sharedMaterials[Mathf.Min(s, r.sharedMaterials.Length - 1)];
                    Material bahan = asal == null ? null : PembuatMaterialHD.DariKit(kit, asal.name, warna == ' ' ? dunia : warna);
                    if (bahan == null) continue;
                    bool pakaiWarna = asal.name.EndsWith("_Vertex") && c.Length == v.Length, daun = asal.name.StartsWith("Leaves_");
                    Bounds b = mesh.bounds;
                    Wadah w = Ambil(bahan);
                    var peta = new Dictionary<int, int>();
                    int[] tri = mesh.GetTriangles(s);
                    for (int i = 0; i < tri.Length; i++)
                    {
                        int j = tri[balik ? i - i % 3 + 2 - i % 3 : i];
                        if (!peta.TryGetValue(j, out int baru))
                        {
                            peta[j] = baru = w.V.Count;
                            w.V.Add(k.MultiplyPoint3x4(v[j]));
                            w.N.Add(k.MultiplyVector(n[j]).normalized);
                            Vector3 tg = t.Length == v.Length ? k.MultiplyVector(t[j]).normalized : Vector3.right;
                            w.T.Add(new Vector4(tg.x, tg.y, tg.z, t.Length == v.Length ? t[j].w * (balik ? -1f : 1f) : 1f));
                            w.U.Add(u.Length == v.Length ? u[j] : Vector2.zero);
                            // Daun bagian bawah dan dalam lebih gelap: bayangan ambien yang dipanggang ke warna titik.
                            float g = daun ? Mathf.Lerp(0.5f, 1.22f, Mathf.Clamp01((r.transform.TransformPoint(v[j]).y - r.bounds.min.y) / r.bounds.size.y * 1.25f - 0.2f)) : 1f;
                            w.C.Add(pakaiWarna ? c[j].linear : new Color(g, g, g * (daun ? 0.92f : 1f), 1f));
                        }

                        w.I.Add(baru);
                    }
                }
            }
        }

        // ---------- Bentuk buatan ----------
        private void Segi(Wadah w, Vector3 a, Vector3 b, Vector3 c, Vector3 d, Vector2 ua, Vector2 ub, Vector2 uc, Vector2 ud, Vector3? n = null)
        {
            Vector3 normal = n ?? Vector3.Cross(b - a, c - a).normalized, tg = (d - a).sqrMagnitude > 1e-8f ? (d - a).normalized : Vector3.right;
            int s = w.V.Count;
            foreach (Vector3 p in new[] { a, b, c, d })
            {
                w.V.Add(p);
                w.N.Add(normal);
                w.T.Add(new Vector4(tg.x, tg.y, tg.z, -1f));
                w.C.Add(Color.white);
            }

            w.U.AddRange(new[] { ua, ub, uc, ud });
            w.I.AddRange(new[] { s, s + 1, s + 2, s, s + 2, s + 3 });
        }

        public void Kotak(string bahan, float x, float y, float z, float px, float py, float pz, Vector3 putar = default, float uv = 0.25f)
        {
            Wadah w = Ambil(PembuatMaterialHD.Sendiri(bahan, dunia));
            Matrix4x4 m = Basis * Matrix4x4.TRS(new Vector3(x, y, z), Quaternion.Euler(putar), Vector3.one);
            float t = Mathf.Min(0.06f, Mathf.Min(px, Mathf.Min(py, pz)) * 0.18f); // tepi dimiringkan supaya menangkap cahaya
            var h = new Vector3(px / 2f, py / 2f, pz / 2f);
            foreach (Vector3 n in new[] { Vector3.up, Vector3.down, Vector3.left, Vector3.right, Vector3.forward, Vector3.back })
            {
                Vector3 a = n.y != 0f ? Vector3.right : Vector3.up, b = Vector3.Cross(n, a);
                float ha = Mathf.Abs(Vector3.Dot(h, a)), hb = Mathf.Abs(Vector3.Dot(h, b)), hn = Mathf.Abs(Vector3.Dot(h, n));
                Vector3 T(float sa, float sb, float susut, float maju) => m.MultiplyPoint3x4(n * (hn - maju) + a * (sa * (ha - susut)) + b * (sb * (hb - susut)));
                Vector2 U(float sa, float sb) => new Vector2(sb * hb, sa * ha) * (2f * uv) + new Vector2(x + z, y) * uv;
                Segi(w, T(-1, -1, t, 0), T(1, -1, t, 0), T(1, 1, t, 0), T(-1, 1, t, 0), U(-1, -1), U(1, -1), U(1, 1), U(-1, 1));
                Segi(w, T(1, -1, t, 0), T(1, -1, 0, t), T(1, 1, 0, t), T(1, 1, t, 0), U(1, -1), U(1, -1), U(1, 1), U(1, 1));
                Segi(w, T(-1, 1, t, 0), T(1, 1, t, 0), T(1, 1, 0, t), T(-1, 1, 0, t), U(-1, 1), U(1, 1), U(1, 1), U(-1, 1));
                Segi(w, T(-1, -1, t, 0), T(-1, 1, t, 0), T(-1, 1, 0, t), T(-1, -1, 0, t), U(-1, -1), U(-1, 1), U(-1, 1), U(-1, -1));
                Segi(w, T(-1, -1, t, 0), T(-1, -1, 0, t), T(1, -1, 0, t), T(1, -1, t, 0), U(-1, -1), U(-1, -1), U(1, -1), U(1, -1));
            }
        }

        // Benda putar: profil (jari-jari, tinggi) diputar mengelilingi sumbu Y.
        public void Putar(string bahan, float x, float y, float z, int ruas, bool halus, Vector3 miring, params float[] profil)
        {
            Wadah w = Ambil(PembuatMaterialHD.Sendiri(bahan, dunia));
            Matrix4x4 m = Basis * Matrix4x4.TRS(new Vector3(x, y, z), Quaternion.Euler(miring), Vector3.one);
            int n = profil.Length / 2;
            for (int k = 0; k + 1 < n; k++)
            {
                float r0 = profil[k * 2], y0 = profil[k * 2 + 1], r1 = profil[k * 2 + 2], y1 = profil[k * 2 + 3];
                Vector2 miringProfil = new Vector2(y1 - y0, r0 - r1).normalized;
                for (int i = 0; i < ruas; i++)
                {
                    float a = i * Mathf.PI * 2f / ruas, b = (i + 1) * Mathf.PI * 2f / ruas;
                    Vector3 da = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)), db = new Vector3(Mathf.Cos(b), 0f, Mathf.Sin(b));
                    float keliling = Mathf.Max(r0, r1) * Mathf.PI * 2f * 0.25f;
                    int s = w.V.Count;
                    Vector3 datar = (da + db).normalized;
                    void Titik(Vector3 d, float r, float ty, float uu)
                    {
                        w.V.Add(m.MultiplyPoint3x4(d * r + Vector3.up * ty));
                        Vector3 nd = halus ? d : datar;
                        w.N.Add(m.MultiplyVector(nd * miringProfil.x + Vector3.up * miringProfil.y).normalized);
                        Vector3 tg = m.MultiplyVector(new Vector3(-d.z, 0f, d.x)).normalized;
                        w.T.Add(new Vector4(tg.x, tg.y, tg.z, 1f));
                        w.U.Add(new Vector2(uu, (ty + (Mathf.Abs(y1 - y0) < 0.02f ? r : 0f)) * 0.25f));
                        w.C.Add(Color.white);
                    }

                    Titik(da, r0, y0, i * keliling / ruas);
                    Titik(da, r1, y1, i * keliling / ruas);
                    Titik(db, r1, y1, (i + 1) * keliling / ruas);
                    Titik(db, r0, y0, (i + 1) * keliling / ruas);
                    w.I.AddRange(new[] { s, s + 1, s + 2, s, s + 2, s + 3 });
                }
            }
        }

        public void Silinder(string bahan, float x, float y, float z, float r0, float r1, float tinggi, int ruas = 14, Vector3 miring = default) =>
            Putar(bahan, x, y, z, ruas, true, miring, 0f, 0f, r0, 0f, r0, 0f, r1, tinggi, r1, tinggi, 0f, tinggi);

        public void Bola(string bahan, float x, float y, float z, float r, float gepeng = 1f, int ruas = 14)
        {
            var p = new List<float>();
            for (int i = 0; i <= 8; i++)
            {
                float a = -Mathf.PI / 2f + i * Mathf.PI / 8f;
                p.Add(Mathf.Max(0f, Mathf.Cos(a) * r));
                p.Add(Mathf.Sin(a) * r * gepeng);
            }

            Putar(bahan, x, y, z, ruas, true, Vector3.zero, p.ToArray());
        }

        public void Kubah(string bahan, float x, float y, float z, float r, float gepeng = 1f, int ruas = 20)
        {
            var p = new List<float>();
            for (int i = 0; i <= 6; i++)
            {
                float a = i * Mathf.PI / 12f;
                p.Add(Mathf.Max(0f, Mathf.Cos(a) * r));
                p.Add(Mathf.Sin(a) * r * gepeng);
            }

            Putar(bahan, x, y, z, ruas, true, Vector3.zero, p.ToArray());
        }

        public void Kristal(string bahan, float x, float y, float z, float r, float tinggi, Vector3 miring = default, int ruas = 6) =>
            Putar(bahan, x, y, z, ruas, false, miring, r * 0.55f, 0f, r, tinggi * 0.28f, r * 0.82f, tinggi * 0.72f, 0f, tinggi);

        public void Cincin(string bahan, float x, float y, float z, float besar, float tebal, Vector3 putar = default, int ruas = 28)
        {
            var p = new List<float>();
            for (int i = 0; i <= 8; i++)
            {
                float a = -i * Mathf.PI / 4f;
                p.Add(besar + Mathf.Cos(a) * tebal);
                p.Add(-Mathf.Sin(a) * tebal);
            }

            Putar(bahan, x, y, z, ruas, true, putar, p.ToArray());
        }

        // ---------- Simpan ----------
        public GameObject Simpan(string kunci)
        {
            var v = new List<Vector3>();
            var n = new List<Vector3>();
            var t = new List<Vector4>();
            var u = new List<Vector2>();
            var c = new List<Color>();
            var bahan = new List<Material>();
            var indeks = new List<List<int>>();
            foreach (KeyValuePair<Material, Wadah> k in isi)
            {
                int s = v.Count;
                v.AddRange(k.Value.V);
                n.AddRange(k.Value.N);
                t.AddRange(k.Value.T);
                u.AddRange(k.Value.U);
                c.AddRange(k.Value.C);
                bahan.Add(k.Key);
                indeks.Add(k.Value.I.ConvertAll(i => i + s));
            }

            string berkas = kunci.Replace('/', '_');
            Directory.CreateDirectory(FolderMesh);
            string path = FolderMesh + berkas + ".asset";
            var mesh = AssetDatabase.LoadAssetAtPath<Mesh>(path);
            bool baru = mesh == null;
            if (baru) mesh = new Mesh();
            mesh.Clear();
            mesh.name = berkas;
            mesh.indexFormat = v.Count > 65000 ? UnityEngine.Rendering.IndexFormat.UInt32 : UnityEngine.Rendering.IndexFormat.UInt16;
            mesh.SetVertices(v);
            mesh.SetNormals(n);
            mesh.SetTangents(t);
            mesh.SetUVs(0, u);
            mesh.SetColors(c);
            mesh.subMeshCount = indeks.Count;
            for (int i = 0; i < indeks.Count; i++) mesh.SetTriangles(indeks[i], i);
            mesh.RecalculateBounds();
            MeshUtility.SetMeshCompression(mesh, ModelImporterMeshCompression.Medium);
            if (baru) AssetDatabase.CreateAsset(mesh, path);
            else EditorUtility.SetDirty(mesh);

            var go = new GameObject(berkas, typeof(MeshFilter), typeof(MeshRenderer));
            go.GetComponent<MeshFilter>().sharedMesh = mesh;
            go.GetComponent<MeshRenderer>().sharedMaterials = bahan.ToArray();
            if (lampu.HasValue)
            {
                var l = new GameObject("Lampu").transform;
                l.SetParent(go.transform, false);
                l.localPosition = lampu.Value;
            }

            string pre = FolderPrefab + kunci + ".prefab";
            Directory.CreateDirectory(Path.GetDirectoryName(pre));
            GameObject hasil = PrefabUtility.SaveAsPrefabAsset(go, pre);
            Object.DestroyImmediate(go);
            return hasil;
        }
    }
}
