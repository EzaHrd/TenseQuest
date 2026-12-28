using System.Collections.Generic;
using System.IO;
using System.Text;
using TenseQuest.Model;
using TenseQuest.View;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace TenseQuest.EditorTools
{
    // Clockwork Town rancangan Julfikar (scene DuniaPresent) dijadikan satu prefab untuk jantung Present World:
    // material diganti ke shader dunia HD, mesh digabung per petak 28 meter, dan pohon datar diganti pohon 3D.
    public static class PembuatKota
    {
        private const string FolderMesh = "Assets/Models/DekorHD/Kota/";
        public const string FolderDekor = "Assets/Resources/HD/Dekor/";
        private const string PrefabKota = FolderDekor + "Kota.prefab";
        private const string FileData = "Assets/Scripts/Model/PetaKota.Data.cs";

        private const string SceneKota = "Assets/Scenes/DuniaPresent.unity";

        // Toko roti dan rumah kaca bertukar tempat, supaya bangunan setinggi itu tidak menutup kamera ke alun-alun timur.
        private static Vector3 Pindahan(Transform t)
        {
            for (; t != null; t = t.parent)
            {
                if (t.name == "VillageBakery_EastMarket") return new Vector3(29f - t.position.x, 0f, -20f - t.position.z);
                if (t.name == "GrandBotanicalConservatory_M4") return new Vector3(36f - t.position.x, 0f, 13f - t.position.z);
            }

            return Vector3.zero;
        }

        // Bangunan dan perabot kota diganti model Blender di letak dan arah yang sama. Tabrakannya mengikuti bentuk model baru.
        private static string Pengganti(string nama, int urut)
        {
            if (nama.StartsWith("GrandChronosAcademy")) return "Kota/Akademi";
            if (nama.StartsWith("ClockworkWindmill")) return "Kota/KincirAngin";
            if (nama.StartsWith("PlazaGlassPavilion")) return "Kota/Paviliun";
            if (nama.StartsWith("GrandBotanicalConservatory")) return "Kota/RumahBotani";
            if (nama.StartsWith("ClockmakerWorkshop")) return "Kota/Bengkel";
            if (nama.StartsWith("VillageBakery")) return "Kota/TokoRoti";
            if (nama.StartsWith("ArchiveLibrary")) return "Kota/Pustaka";
            if (nama.StartsWith("SteamTrainDepot")) return "Kota/Depo";
            if (nama.StartsWith("MarketFountain")) return "Prop/Present_AirMancur";
            if (nama.StartsWith("Cottage_")) return "Kota/Rumah" + (1 + urut % 4);
            if (nama.StartsWith("MarketStall3D")) return "Kota/Lapak" + (1 + urut % 3);
            if (nama.StartsWith("Streetlamp3D")) return "Prop/Present_Lampu";
            if (nama.StartsWith("ParkBench3D")) return "Prop/Present_Bangku";
            if (nama.StartsWith("WoodenFence3D")) return "Prop/Present_Pagar";
            return null;
        }

        private static GameObject Pasang(string kunci, Transform induk, Vector3 p, float putar, float skala)
        {
            var asal = AssetDatabase.LoadAssetAtPath<GameObject>(FolderDekor + kunci + ".benda");
            var go = (GameObject)PrefabUtility.InstantiatePrefab(asal, induk);
            go.transform.SetPositionAndRotation(p, Quaternion.Euler(0f, putar, 0f));
            go.transform.localScale = Vector3.one * skala;
            go.name = kunci;
            BentukTabrak.Pasang(go);
            go.name = kunci.Substring(kunci.LastIndexOf('/') + 1);
            return go;
        }

        [MenuItem("TenseQuest/HD/3 Clockwork Town")]
        public static void BuatMenu() => Debug.Log(Buat());

        public static string Buat()
        {
            PembuatMaterialHD.Kosongkan();
            Directory.CreateDirectory(FolderMesh);
            Scene s = SceneManager.GetSceneByPath(SceneKota);
            bool sudahTerbuka = s.isLoaded; // scene yang sedang dibuka orang hanya dibaca, tidak diubah atau ditutup
            if (!sudahTerbuka) s = EditorSceneManager.OpenScene(SceneKota, OpenSceneMode.Additive);
            var hasil = new GameObject("Kota");
            var kelompok = new Dictionary<string, List<CombineInstance>>();
            var bahan = new Dictionary<string, Material>();
            var lampu = new List<Vector3>();
            var pohon = new List<Vector3>();
            try
            {
                foreach (GameObject akar in s.GetRootGameObjects())
                {
                    if (akar.name == "DioramaFoliage3D")
                    {
                        foreach (Transform t in akar.transform) pohon.Add(t.position);
                        continue;
                    }

                    if (akar.name != "DioramaEnvironment3D" && akar.name != "DioramaBuildings3D" && akar.name != "DioramaProps3D" && akar.name != "Altar_Kristal") continue;
                    var diganti = new HashSet<Transform>();
                    var hitung = new Dictionary<string, int>();
                    if (akar.name == "DioramaBuildings3D" || akar.name == "DioramaProps3D")
                    {
                        foreach (Transform t in akar.transform)
                        {
                            string jenis = t.name.Split('_')[0];
                            hitung.TryGetValue(jenis, out int urut);
                            hitung[jenis] = urut + 1;
                            string kunci = Pengganti(t.name, urut);
                            if (kunci == null) continue;
                            Pasang(kunci, hasil.transform, t.position + Pindahan(t), t.eulerAngles.y, kunci == "Prop/Present_Pagar" ? 0.88f : 1f);
                            diganti.Add(t);
                        }
                    }

                    bool SudahDiganti(Transform t)
                    {
                        for (; t != null; t = t.parent) if (diganti.Contains(t)) return true;
                        return false;
                    }

                    foreach (Light l in akar.GetComponentsInChildren<Light>(true)) if (!SudahDiganti(l.transform)) lampu.Add(l.transform.position + Pindahan(l.transform));
                    if (akar.name == "Altar_Kristal") continue; // altarnya dibangun ulang oleh DuniaView, sisa taman air mancur lama hanya akan menembus altar baru
                    foreach (MeshRenderer r in akar.GetComponentsInChildren<MeshRenderer>(true))
                    {
                        if (SudahDiganti(r.transform)) continue;
                        var f = r.GetComponent<MeshFilter>();
                        if (f == null || f.sharedMesh == null || r.GetComponent<TMPro.TMP_Text>() != null || r.name == "Waterfall_Cascade") continue;
                        for (int i = 0; i < f.sharedMesh.subMeshCount; i++)
                        {
                            Material asal = r.sharedMaterials[Mathf.Min(i, r.sharedMaterials.Length - 1)];
                            if (asal == null) continue;
                            Material m = PembuatMaterialHD.DariKota(asal);
                            Vector3 pindah = Pindahan(r.transform), c = r.bounds.center + pindah;
                            bool besar = r.bounds.size.x > 40f;
                            string k = m.name + (besar ? "_luas" : $"_{Mathf.FloorToInt(c.x / 28f)}_{Mathf.FloorToInt(c.z / 28f)}");
                            if (!kelompok.TryGetValue(k, out List<CombineInstance> isi)) kelompok[k] = isi = new List<CombineInstance>();
                            bahan[k] = m;
                            isi.Add(new CombineInstance { mesh = Putihkan(Lengkapi(r.name, f.sharedMesh)), subMeshIndex = i, transform = Matrix4x4.Translate(pindah + Vector3.up * (r.name.StartsWith("Cobble") ? 0.025f : 0f)) * // jalan batu sedikit di atas tanah supaya tidak berkedip
                                 r.transform.localToWorldMatrix });
                        }
                    }

                    foreach (Collider c in akar.GetComponentsInChildren<Collider>(true)) if (!c.isTrigger && !SudahDiganti(c.transform) && (c is MeshCollider || Mathf.Max(c.bounds.size.x, c.bounds.size.z) < 70f)) SalinTabrakan(c, hasil.transform); // tanpa pagar tak terlihat di batas kota lama
                }
            }
            finally
            {
                if (!sudahTerbuka) EditorSceneManager.CloseScene(s, true);
            }

            foreach (KeyValuePair<string, List<CombineInstance>> k in kelompok)
            {
                string path = FolderMesh + k.Key + ".asset";
                var m = AssetDatabase.LoadAssetAtPath<Mesh>(path);
                bool baru = m == null;
                if (baru) m = new Mesh();
                m.Clear();
                m.name = k.Key;
                m.indexFormat = UnityEngine.Rendering.IndexFormat.UInt32;
                m.CombineMeshes(k.Value.ToArray(), true, true);
                if (m.tangents.Length == 0 && m.uv.Length > 0) m.RecalculateTangents();
                m.RecalculateBounds();
                if (baru) AssetDatabase.CreateAsset(m, path);
                else EditorUtility.SetDirty(m);
                var go = new GameObject(k.Key, typeof(MeshFilter), typeof(MeshRenderer));
                go.transform.SetParent(hasil.transform, false);
                go.GetComponent<MeshFilter>().sharedMesh = m;
                go.GetComponent<MeshRenderer>().sharedMaterial = bahan[k.Key];
                if (bahan[k.Key].name.StartsWith("Air")) go.GetComponent<MeshRenderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            }

            var terjun = new GameObject("Kota_WaterfallFoam", typeof(MeshFilter), typeof(MeshRenderer));
            terjun.transform.SetParent(hasil.transform, false);
            terjun.GetComponent<MeshFilter>().sharedMesh = AirTerjun();
            var rt = terjun.GetComponent<MeshRenderer>();
            rt.sharedMaterial = AssetDatabase.LoadAssetAtPath<Material>("Assets/Materials/DuniaHD/Kota_WaterfallFoam.mat");
            rt.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;

            string[] rupa = KatalogDekor.Untuk("PRESENT").Pohon;
            int n = 0;
            PetaDunia peta = PembangkitPeta.Bangun("PRESENT");
            for (int i = 0; i < pohon.Count; i++)
            {
                Vector3 p = MenepiDariJalan(pohon[i], peta);
                if (p.x > 27f && p.x < 29f && p.z > 15.6f && p.z < 20.6f) p.z = 14.4f; // tempatnya sekarang dilewati tembok teras
                bool tepi = Mathf.Abs(p.x) > 45f || Mathf.Abs(p.z) > 35f;
                if (tepi && i % 5 < 2) continue; // pagar pohon di tepi dibuka supaya kota menyambung ke alam
                GameObject go = Pasang(rupa[i * 7 % rupa.Length], hasil.transform, p - Vector3.up * 0.05f, i * 73 % 360, 0.72f + i * 31 % 17 / 60f);
                n++;
            }

            foreach (Vector3 p in lampu)
            {
                var l = new GameObject("Lampu").transform;
                l.SetParent(hasil.transform, false);
                l.position = p;
            }

            BahanKota.Pasang(hasil);
            PrefabUtility.SaveAsPrefabAsset(hasil, PrefabKota);
            Object.DestroyImmediate(hasil);
            AssetDatabase.SaveAssets();
            return $"{kelompok.Count} bagian, {n} pohon, {lampu.Count} lampu";
        }

        // Jalan keluar kota dulu melewati beberapa batang pohon; pohonnya digeser ke tepi jalan terdekat.
        private static Vector3 MenepiDariJalan(Vector3 p, PetaDunia peta)
        {
            bool Bebas(Vector3 q)
            {
                for (int x = -1; x <= 1; x++) for (int z = -1; z <= 1; z++) if (peta.TileDi(Mathf.FloorToInt(q.x) + x, Mathf.FloorToInt(q.z) + z) != JenisTile.Dasar) return false;
                return true;
            }

            for (float r = 0f; r <= 5f; r += 0.5f)
            {
                for (int a = 0; a < 12; a++)
                {
                    Vector3 q = p + Quaternion.Euler(0f, a * 30f, 0f) * Vector3.forward * r;
                    if (Bebas(q)) return q;
                }
            }

            return p;
        }

        private static readonly Dictionary<Mesh, Mesh> putih = new Dictionary<Mesh, Mesh>();

        // Mesh tanpa warna titik diberi putih, karena shader dunia mengalikan warna titik.
        // Lembar air yang meluap dari sungai teras (y 2,4), melewati bibir tembok (y 2,66), lalu jatuh melengkung ke kanal (y -0,45).
        private static Mesh AirTerjun()
        {
            string path = FolderMesh + "Kota_AirTerjun.asset";
            var m = AssetDatabase.LoadAssetAtPath<Mesh>(path);
            bool baru = m == null;
            if (baru) m = new Mesh();
            m.Clear();
            m.name = "Kota_AirTerjun";
            var jalur = new List<Vector2> { new Vector2(17.5f, 2.43f), new Vector2(17.1f, 2.6f), new Vector2(16.8f, 2.71f), new Vector2(16.4f, 2.72f) };
            for (int i = 1; i <= 14; i++)
            {
                float t = i / 14f * 0.805f; // jatuh bebas 3,17 m = 0,8 detik
                jalur.Add(new Vector2(16.2f - 0.75f * t, 2.7f - 4.9f * t * t));
            }

            const int kolom = 8;
            var v = new List<Vector3>();
            var uv = new List<Vector2>();
            var tri = new List<int>();
            for (int i = 0; i < jalur.Count; i++)
            {
                for (int k = 0; k <= kolom; k++)
                {
                    float u = k / (float)kolom;
                    v.Add(new Vector3(Mathf.Lerp(-20.46f, -17.14f, u), jalur[i].y, jalur[i].x - Mathf.Sin(u * 11f) * 0.05f * Mathf.Min(1f, i / 5f)));
                    uv.Add(new Vector2(u, i / (float)jalur.Count));
                    if (i == 0 || k == 0) continue;
                    int a = v.Count - 1, b = a - 1, c = a - kolom - 1, d = c - 1;
                    tri.AddRange(new[] { a, b, c, b, d, c });
                }
            }

            m.SetVertices(v);
            m.SetUVs(0, uv);
            m.SetTriangles(tri, 0);
            m.RecalculateNormals();
            m.RecalculateBounds();
            if (baru) AssetDatabase.CreateAsset(m, path);
            else EditorUtility.SetDirty(m);
            return m;
        }

        private static Mesh Putihkan(Mesh a)
        {
            if (putih.TryGetValue(a, out Mesh m) && m != null) return m;
            m = Object.Instantiate(a);
            m.hideFlags = HideFlags.HideAndDontSave;
            var c = new Color[a.vertexCount];
            for (int i = 0; i < c.Length; i++) c[i] = Color.white;
            m.colors = c;
            if (m.normals.Length == 0) m.RecalculateNormals();
            if (m.uv.Length == 0) m.uv = new Vector2[a.vertexCount];
            if (m.tangents.Length == 0) m.RecalculateTangents();
            return putih[a] = m;
        }

        private static void SalinTabrakan(Collider c, Transform induk)
        {
            var go = new GameObject(c.name);
            go.transform.SetParent(induk, false);
            go.transform.SetPositionAndRotation(c.transform.position + Pindahan(c.transform), c.transform.rotation);
            go.transform.localScale = c.transform.lossyScale;
            UnityEditorInternal.ComponentUtility.CopyComponent(c);
            UnityEditorInternal.ComponentUtility.PasteComponentAsNew(go);
            if (go.TryGetComponent(out MeshCollider m)) m.sharedMesh = Lengkapi(c.name, m.sharedMesh);
        }

        private static Mesh Lengkapi(string nama, Mesh m) => nama == "MeadowGround_Main" ? PelengkapKota.Tanah(m, FolderMesh) : nama == "StoneWallsAndStairs_3D" ? PelengkapKota.Dinding(m, FolderMesh) : m;

        // ---------- Pengukuran petak yang bisa dilewati ----------
        // Simulasi jalan kaki dari altar: turun dengan sinar, langkah paling tinggi 0,45 m, dan badan harus muat.
        [MenuItem("TenseQuest/Ukur Kota Present")]
        public static void UkurMenu() => Debug.Log(Ukur());

        public static string Ukur()
        {
            const int w = PetaKota.SetengahLebar * 2, h = PetaKota.SetengahTinggi * 2, bagi = 2;
            var kota = (GameObject)Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>(PrefabKota));
            kota.transform.position = new Vector3(0f, 500f, 0f); // jauh dari isi scene lain
            Physics.SyncTransforms();
            int nw = w * bagi, nh = h * bagi;
            var tinggi = new float[nw, nh];
            for (int i = 0; i < nw; i++) for (int j = 0; j < nh; j++) tinggi[i, j] = float.NaN;
            var jalan = new bool[nw, nh];
            var antre = new Queue<Vector2Int>();
            bool Coba(int i, int j, float dari)
            {
                var p = new Vector3((i + 0.5f) / bagi - w / 2f, 500f + dari + 1.2f, (j + 0.5f) / bagi - h / 2f);
                if (!Physics.Raycast(p, Vector3.down, out RaycastHit k, 3f)) return false;
                float y = k.point.y - 500f;
                if (y - dari > 0.45f || dari - y > 1.2f || k.normal.y < 0.6f) return false;
                if (Physics.CheckCapsule(k.point + Vector3.up * 0.85f, k.point + Vector3.up * 1.35f, 0.3f)) return false;
                tinggi[i, j] = y;
                jalan[i, j] = k.collider.name.StartsWith("Cobble") || k.collider.name.StartsWith("StoneBridge");
                antre.Enqueue(new Vector2Int(i, j));
                return true;
            }

            int mi = nw / 2, mj = nh / 2 - 4 * bagi;
            bool mulai = Coba(mi, mj, 0f);
            while (antre.Count > 0)
            {
                Vector2Int q = antre.Dequeue();
                foreach (Vector2Int d in new[] { Vector2Int.up, Vector2Int.down, Vector2Int.left, Vector2Int.right })
                {
                    Vector2Int r = q + d;
                    if (r.x < 0 || r.y < 0 || r.x >= nw || r.y >= nh || !float.IsNaN(tinggi[r.x, r.y])) continue;
                    Coba(r.x, r.y, tinggi[q.x, q.y]);
                }
            }

            var sb = new StringBuilder("namespace TenseQuest.Model\n{\n    // Dibuat otomatis oleh PembuatKota.Ukur. Jangan diubah manual.\n    public static partial class PetaKota\n    {\n        private static readonly string[] Baris =\n        {\n");
            int bisa = 0;
            float maks = 0f;
            var teksJalan = new StringBuilder();
            for (int y = 0; y < h; y++)
            {
                sb.Append("            \"");
                for (int x = 0; x < w; x++)
                {
                    float jumlah = 0f, terendah = 99f, tertinggi = -99f;
                    int n = 0;
                    for (int a = 0; a < bagi; a++)
                    {
                        for (int b = 0; b < bagi; b++)
                        {
                            float t = tinggi[x * bagi + a, y * bagi + b];
                            if (float.IsNaN(t)) continue;
                            jumlah += t;
                            terendah = Mathf.Min(terendah, t);
                            tertinggi = Mathf.Max(tertinggi, t);
                            n++;
                        }
                    }

                    if (n < bagi * bagi || tertinggi - terendah > 0.7f) { sb.Append('.'); continue; }
                    bisa++;
                    maks = Mathf.Max(maks, jumlah / n);
                    sb.Append((char)('0' + Mathf.Clamp(Mathf.RoundToInt(jumlah / n / 0.1f), 0, 42)));
                }

                sb.Append(y < h - 1 ? "\",\n" : "\"\n");
                teksJalan.Append("            \"");
                for (int x = 0; x < w; x++) teksJalan.Append(jalan[x * bagi, y * bagi] || jalan[x * bagi + 1, y * bagi + 1] ? '#' : '.');
                teksJalan.Append(y < h - 1 ? "\",\n" : "\"\n");
            }

            sb.Append("        };\n\n        private static readonly string[] BarisJalan =\n        {\n").Append(teksJalan).Append("        };\n    }\n}\n");
            File.WriteAllText(FileData, sb.ToString().Replace("\r", ""), new UTF8Encoding(false));
            Object.DestroyImmediate(kota);
            AssetDatabase.ImportAsset(FileData);
            return $"mulai={mulai} petak bisa dilewati {bisa}/{w * h}, tertinggi {maks:F1} m";
        }

        // ---------- Rumput dan bunga ----------
        [MenuItem("TenseQuest/HD/4 Rumput")]
        public static void RumputMenu() => Debug.Log(BuatRumput());

        public static string BuatRumput()
        {
            Directory.CreateDirectory(FolderDekor + "Rumput");
            string[] dunia = { "Present", "Past", "Future", "Lost" };
            string[] akar = { "#4d8033", "#8a7a3a", "#25666c", "#5450a0" }, ujung = { "#b9dc6a", "#e2c878", "#74d8bc", "#b9a6f2" };
            string[][] bunga = { new[] { "#ffffff", "#ffd84f", "#f27fa0", "#7fb2ff" }, new[] { "#e8683c", "#f0c060", "#c9443a", "#f3e2c0" }, new[] { "#7ff6ff", "#d8fbff", "#5cc8ff", "#9affd8" }, new[] { "#ffc2f4", "#d9b0ff", "#fff0ff", "#a8b4ff" } };
            Material bahan = AssetDatabase.LoadAssetAtPath<Material>(PembuatMaterialHD.Folder + "RumputBilah.mat");
            if (bahan == null)
            {
                bahan = new Material(Shader.Find("TenseQuest/Dunia"));
                AssetDatabase.CreateAsset(bahan, PembuatMaterialHD.Folder + "RumputBilah.mat");
            }

            bahan.SetFloat("_Cull", 0f);
            bahan.SetFloat("_Goyang", 1f);
            bahan.SetFloat("_Tembus", 0f);
            bahan.SetFloat("_Kasar", 0.8f);
            bahan.SetFloat("_TembusCahaya", 0.7f);
            bahan.enableInstancing = true;
            EditorUtility.SetDirty(bahan);
            for (int d = 0; d < 4; d++)
            {
                for (int jenis = 0; jenis < 3; jenis++)
                {
                    var acak = new System.Random(d * 10 + jenis);
                    float A(float a, float b) => a + (float)acak.NextDouble() * (b - a);
                    var v = new List<Vector3>();
                    var n = new List<Vector3>();
                    var c = new List<Color>();
                    var t = new List<int>();
                    Color ka = Warna(akar[d]), ku = Warna(ujung[d]);
                    int bilah = jenis == 0 ? 9 : jenis == 1 ? 13 : 5;
                    for (int i = 0; i < bilah; i++)
                    {
                        float a = A(0f, 6.283f), r = A(0f, 0.24f), tb = jenis == 0 ? A(0.16f, 0.3f) : jenis == 1 ? A(0.26f, 0.48f) : A(0.14f, 0.24f), l = A(0.022f, 0.04f), miring = A(0.05f, 0.2f);
                        var p = new Vector3(Mathf.Cos(a) * r, 0f, Mathf.Sin(a) * r);
                        var luar = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a));
                        float b = A(0f, 6.283f);
                        var sisi = new Vector3(Mathf.Cos(b), 0f, Mathf.Sin(b)) * l;
                        Color u = Color.Lerp(ku, ka, A(0f, 0.35f));
                        int s = v.Count;
                        v.AddRange(new[] { p - sisi, p + sisi, p + luar * miring * 0.35f + Vector3.up * tb * 0.55f - sisi * 0.75f, p + luar * miring * 0.35f + Vector3.up * tb * 0.55f + sisi * 0.75f, p + luar * miring + Vector3.up * tb });
                        Color tengah = Color.Lerp(ka, u, 0.55f);
                        c.AddRange(new[] { ka, ka, tengah, tengah, u });
                        t.AddRange(new[] { s, s + 2, s + 1, s + 1, s + 2, s + 3, s + 2, s + 4, s + 3 });
                    }

                    if (jenis == 2)
                    {
                        for (int i = 0; i < 5; i++)
                        {
                            float a = A(0f, 6.283f), r = A(0.05f, 0.3f), tb = A(0.2f, 0.42f), ukur = A(0.05f, 0.08f);
                            var p = new Vector3(Mathf.Cos(a) * r, 0f, Mathf.Sin(a) * r);
                            Vector3 atas = p + new Vector3(A(-0.05f, 0.05f), tb, A(-0.05f, 0.05f));
                            int s = v.Count;
                            v.AddRange(new[] { p - Vector3.right * 0.01f, p + Vector3.right * 0.01f, atas });
                            c.AddRange(new[] { ka, ka, Color.Lerp(ka, ku, 0.5f) });
                            t.AddRange(new[] { s, s + 2, s + 1 });
                            Color w = Warna(bunga[d][i % 4]);
                            // Lima kelopak yang condong ke kamera, dengan putik di tengah.
                            Quaternion q = Quaternion.Euler(-38f, A(-30f, 30f), 0f);
                            for (int k = 0; k < 5; k++)
                            {
                                float g = k * 1.2566f;
                                Vector3 ar = q * new Vector3(Mathf.Cos(g), 0f, Mathf.Sin(g)), sp = q * new Vector3(-Mathf.Sin(g), 0f, Mathf.Cos(g));
                                s = v.Count;
                                v.AddRange(new[] { atas, atas + ar * ukur * 0.6f + sp * ukur * 0.45f, atas + ar * ukur * 1.15f, atas + ar * ukur * 0.6f - sp * ukur * 0.45f });
                                c.AddRange(new[] { w * 0.75f, w, w, w });
                                t.AddRange(new[] { s, s + 1, s + 2, s, s + 2, s + 3 });
                            }

                            s = v.Count;
                            Vector3 naik = q * Vector3.up * 0.012f;
                            v.AddRange(new[] { atas + naik + q * new Vector3(-0.022f, 0f, -0.018f), atas + naik + q * new Vector3(0f, 0f, 0.026f), atas + naik + q * new Vector3(0.022f, 0f, -0.018f) });
                            Color inti = Warna("#ffcf3f");
                            c.AddRange(new[] { inti, inti, inti });
                            t.AddRange(new[] { s, s + 1, s + 2 });
                        }
                    }

                    // Normal lurus ke atas: rumput menerima cahaya sama seperti tanahnya, sehingga menyatu.
                    for (int i = 0; i < v.Count; i++) n.Add(Vector3.up);
                    string nama = $"{dunia[d]}_{jenis}", path = "Assets/Models/DekorHD/Rumput_" + nama + ".asset";
                    var m = AssetDatabase.LoadAssetAtPath<Mesh>(path);
                    bool baru = m == null;
                    if (baru) m = new Mesh();
                    m.Clear();
                    m.name = "Rumput_" + nama;
                    m.SetVertices(v);
                    m.SetNormals(n);
                    m.SetColors(c);
                    m.SetUVs(0, new Vector2[v.Count]);
                    m.SetTriangles(t, 0);
                    m.RecalculateBounds();
                    if (baru) AssetDatabase.CreateAsset(m, path);
                    else EditorUtility.SetDirty(m);
                    var go = new GameObject(nama, typeof(MeshFilter), typeof(MeshRenderer));
                    go.GetComponent<MeshFilter>().sharedMesh = m;
                    go.GetComponent<MeshRenderer>().sharedMaterial = bahan;
                    PrefabUtility.SaveAsPrefabAsset(go, FolderDekor + "Rumput/" + nama + ".prefab");
                    Object.DestroyImmediate(go);
                }
            }

            AssetDatabase.SaveAssets();
            return "rumput siap";
        }

        private static Color Warna(string hex)
        {
            ColorUtility.TryParseHtmlString(hex, out Color c);
            return c.linear;
        }
    }
}
