using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Text;
using TenseQuest.View;
using UnityEditor;
using UnityEditor.AssetImporters;
using UnityEngine;
using UnityEngine.Rendering;

namespace TenseQuest.EditorTools
{
    // Membaca berkas .benda buatan Blender/cetak.py: dua tingkat rincian, bagian yang berputar, dan titik lampu/asap.
    // Hasilnya langsung menjadi GameObject, jadi tidak perlu prefab terpisah.
    [ScriptedImporter(7, "benda")]
    public class ImporterBenda : ScriptedImporter
    {
        [Serializable] private class Bagian { public string bahan; public int nv; public int ni; }
        [Serializable] private class Tingkat { public Bagian[] bagian; }
        [Serializable] private class Anak { public string nama; public float[] pusat; public string sumbu; public float laju; public Bagian[] bagian; }
        [Serializable] private class Titik { public string nama; public float[] p; }
        [Serializable] private class Kepala { public Tingkat[] lod; public Anak[] anak; public Titik[] titik; }

        [System.Runtime.InteropServices.StructLayout(System.Runtime.InteropServices.LayoutKind.Sequential)]
        private struct Sudut
        {
            public Vector3 P;
            public sbyte Nx, Ny, Nz, Nw;
            public Color32 C;
            public ushort U, V;
            public byte G, Tanda, B2, B3;
        }

        private static readonly VertexAttributeDescriptor[] Susunan =
        {
            new VertexAttributeDescriptor(VertexAttribute.Position),
            new VertexAttributeDescriptor(VertexAttribute.Normal, VertexAttributeFormat.SNorm8, 4),
            new VertexAttributeDescriptor(VertexAttribute.Color, VertexAttributeFormat.UNorm8, 4),
            new VertexAttributeDescriptor(VertexAttribute.TexCoord0, VertexAttributeFormat.Float16, 2),
            new VertexAttributeDescriptor(VertexAttribute.TexCoord1, VertexAttributeFormat.UNorm8, 4)
        };

        private AssetImportContext ctx;
        private byte[] data;
        private int baca;

        public override void OnImportAsset(AssetImportContext konteks)
        {
            ctx = konteks;
            byte[] semua = File.ReadAllBytes(ctx.assetPath);
            if (semua.Length < 8 || Encoding.ASCII.GetString(semua, 0, 4) != "BNDA") throw new InvalidDataException("Bukan berkas .benda: " + ctx.assetPath);
            int n = BitConverter.ToInt32(semua, 4);
            var kepala = JsonUtility.FromJson<Kepala>(Encoding.UTF8.GetString(semua, 8, n));
            using (var masuk = new MemoryStream(semua, 8 + n + 2, semua.Length - 10 - n)) // dua bita pertama adalah tajuk zlib
            using (var buka = new DeflateStream(masuk, CompressionMode.Decompress))
            using (var keluar = new MemoryStream())
            {
                buka.CopyTo(keluar);
                data = keluar.ToArray();
            }

            baca = 0;
            var akar = new GameObject(Path.GetFileNameWithoutExtension(ctx.assetPath));
            ctx.AddObjectToAsset("akar", akar);
            var tingkat = new List<Renderer>[kepala.lod.Length];
            var batas = new Bounds();
            for (int i = 0; i < kepala.lod.Length; i++)
            {
                tingkat[i] = new List<Renderer>();
                if (kepala.lod[i].bagian.Length == 0) continue;
                Renderer r = Buat(akar.transform, i == 0 ? "Rinci" : "Jauh", Vector3.zero, kepala.lod[i].bagian);
                tingkat[i].Add(r);
                if (i == 0) batas = r.GetComponent<MeshFilter>().sharedMesh.bounds;
            }

            for (int i = 0; i < kepala.anak.Length; i++)
            {
                Anak a = kepala.anak[i];
                var pusat = new Vector3(a.pusat[0], a.pusat[1], a.pusat[2]);
                Renderer r = Buat(akar.transform, a.nama + i, pusat, a.bagian);
                if (Mathf.Abs(a.laju) > 0.01f)
                {
                    var p = r.gameObject.AddComponent<PutarBenda>();
                    p.Sumbu = a.sumbu == "x" ? Vector3.right : a.sumbu == "z" ? Vector3.up : Vector3.forward;
                    p.Laju = -a.laju;
                }

                foreach (List<Renderer> t in tingkat) t.Add(r);
                Bounds b = r.GetComponent<MeshFilter>().sharedMesh.bounds;
                b.center += pusat;
                batas.Encapsulate(b);
            }

            BuatBentukTabrak(akar, kepala.lod[kepala.lod.Length - 1].bagian);
            foreach (Titik t in kepala.titik)
            {
                var g = new GameObject(t.nama);
                g.transform.SetParent(akar.transform, false);
                g.transform.localPosition = new Vector3(t.p[0], t.p[1], t.p[2]);
            }

            // Jarak pergantian mengikuti ukuran benda: rumah tetap rinci sampai sekitar 30 meter.
            float besar = Mathf.Max(0.3f, Mathf.Max(batas.size.x, Mathf.Max(batas.size.y, batas.size.z)));
            float Layar(float jarak) => Mathf.Clamp(besar / (1.155f * jarak), 0.002f, 0.95f);
            var g0 = akar.AddComponent<LODGroup>();
            g0.fadeMode = LODFadeMode.CrossFade;
            g0.animateCrossFading = true;
            g0.SetLODs(new[]
            {
                new LOD(Layar(Mathf.Clamp(besar * 3.4f, 11f, 38f)), tingkat[0].ToArray()),
                new LOD(Layar(Mathf.Clamp(besar * 30f, 40f, 600f)), tingkat[1].ToArray())
            });
            g0.RecalculateBounds();
            ctx.SetMainObject(akar);
        }

        // Bentuk padat diambil dari tingkat "Jauh" tanpa bagian lunak dan tanpa bagian yang tidak terjangkau pemain.
        private void BuatBentukTabrak(GameObject akar, Bagian[] bagian)
        {
            Transform jauh = akar.transform.Find("Jauh") ?? akar.transform.Find("Rinci");
            if (jauh == null) return;
            Mesh asal = jauh.GetComponent<MeshFilter>().sharedMesh;
            bool pohon = akar.name.Contains("Pohon");
            Vector3[] v = asal.vertices;
            var baru = new Dictionary<int, int>();
            var titik = new List<Vector3>();
            var segitiga = new List<int>();
            for (int k = 0; k < bagian.Length; k++)
            {
                string b = bagian[k].bahan;
                if (b == "Daun" || b == "Pinus" || b == "Air" || b == "Api") continue;
                int[] t = asal.GetTriangles(k);
                for (int i = 0; i < t.Length; i += 3)
                {
                    float bawah = Mathf.Min(v[t[i]].y, Mathf.Min(v[t[i + 1]].y, v[t[i + 2]].y));
                    if (bawah > (pohon ? 1.5f : 5f)) continue;
                    for (int j = 0; j < 3; j++)
                    {
                        if (!baru.TryGetValue(t[i + j], out int n))
                        {
                            baru[t[i + j]] = n = titik.Count;
                            titik.Add(v[t[i + j]]);
                        }

                        segitiga.Add(n);
                    }
                }
            }

            if (segitiga.Count == 0) return;
            var m = new Mesh { name = "Tabrak" };
            m.SetVertices(titik);
            m.SetTriangles(segitiga, 0);
            m.RecalculateBounds();
            ctx.AddObjectToAsset("mesh_Tabrak", m);
            akar.AddComponent<BentukTabrak>().Bentuk = m;
        }

        private Renderer Buat(Transform induk, string nama, Vector3 pusat, Bagian[] bagian)
        {
            int nv = 0, ni = 0;
            foreach (Bagian b in bagian)
            {
                nv += b.nv;
                ni += b.ni;
            }

            var v = new Sudut[nv];
            var t = new uint[ni];
            var sub = new SubMeshDescriptor[bagian.Length];
            var bahan = new Material[bagian.Length];
            int v0 = 0, i0 = 0;
            for (int k = 0; k < bagian.Length; k++)
            {
                Bagian b = bagian[k];
                int pp = baca, pn = pp + b.nv * 12, pc = pn + b.nv * 3, pu = pc + b.nv * 4, pg = pu + b.nv * 8, pi = pg + b.nv;
                for (int i = 0; i < b.nv; i++)
                {
                    v[v0 + i] = new Sudut
                    {
                        P = new Vector3(BitConverter.ToSingle(data, pp + i * 12), BitConverter.ToSingle(data, pp + i * 12 + 4), BitConverter.ToSingle(data, pp + i * 12 + 8)),
                        Nx = (sbyte)data[pn + i * 3],
                        Ny = (sbyte)data[pn + i * 3 + 1],
                        Nz = (sbyte)data[pn + i * 3 + 2],
                        C = new Color32(data[pc + i * 4], data[pc + i * 4 + 1], data[pc + i * 4 + 2], data[pc + i * 4 + 3]),
                        U = Mathf.FloatToHalf(BitConverter.ToSingle(data, pu + i * 8)),
                        V = Mathf.FloatToHalf(BitConverter.ToSingle(data, pu + i * 8 + 4)),
                        G = data[pg + i],
                        Tanda = 255, B2 = 255
                    };
                }

                for (int i = 0; i < b.ni; i++) t[i0 + i] = BitConverter.ToUInt32(data, pi + i * 4) + (uint)v0;
                baca = pi + b.ni * 4;
                sub[k] = new SubMeshDescriptor(i0, b.ni);
                string path = PembuatMaterialHD.FolderBenda + b.bahan + ".mat";
                ctx.DependsOnArtifact(path);
                bahan[k] = AssetDatabase.LoadAssetAtPath<Material>(path);
                if (bahan[k] == null) ctx.LogImportWarning("Material belum ada: " + path);
                v0 += b.nv;
                i0 += b.ni;
            }

            var m = new Mesh { name = nama };
            m.SetVertexBufferParams(nv, Susunan);
            m.SetVertexBufferData(v, 0, 0, nv);
            bool pendek = nv < 65536;
            m.SetIndexBufferParams(ni, pendek ? IndexFormat.UInt16 : IndexFormat.UInt32);
            if (pendek) m.SetIndexBufferData(Array.ConvertAll(t, x => (ushort)x), 0, 0, ni);
            else m.SetIndexBufferData(t, 0, 0, ni);
            m.subMeshCount = sub.Length;
            for (int k = 0; k < sub.Length; k++) m.SetSubMesh(k, sub[k]);
            m.RecalculateBounds();
            Bounds luas = m.bounds;
            luas.Expand(0.3f); // ruang untuk goyangan angin
            m.bounds = luas;
            ctx.AddObjectToAsset("mesh_" + nama, m);

            var go = new GameObject(nama, typeof(MeshFilter), typeof(MeshRenderer));
            go.transform.SetParent(induk, false);
            go.transform.localPosition = pusat;
            go.GetComponent<MeshFilter>().sharedMesh = m;
            var r = go.GetComponent<MeshRenderer>();
            r.sharedMaterials = bahan;
            return r;
        }
    }
}
