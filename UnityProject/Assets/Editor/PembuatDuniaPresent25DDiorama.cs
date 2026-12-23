#if UNITY_EDITOR
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using TenseQuest.View;
using TMPro;
using Unity.Cinemachine;
using Unity.Cinemachine.TargetTracking;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace TenseQuest.EditorTools
{
    // Membangun DuniaPresent (Clockwork Town) dalam gaya Option A: 2.5D "HD-2D Diorama" (Octopath / Dragon Quest HD-2D):
    // - Lingkungan 3D sejati (jalan batu timbul, kanal air cekung berdinding batu, 4 jembatan lengkung batu 3D,
    //   tangga batu naik ke Teras Akademi +2.2m, tebing Air Terjun & Kincir Angin berputar +2.5m, rumah 3D beratap
    //   sirap biru & jendela bercahaya HDR, lapak pasar bergaris 3D, kubah kaca konservatori 3D, bayangan matahari 3D)
    // - Karakter 2D & NPC tegak dengan shader TenseQuest/HD2DSpriteLit yang melempar bayangan 3D nyata
    // - Kamera perspektif 3D Cinemachine 3 + Depth of Field (Bokeh) fokus otomatis ke pemain.
    public static class PembuatDuniaPresent25DDiorama
    {
        public const float LebarDunia = 112f;
        public const float TinggiDunia = 84f;

        private const string ScenePath = "Assets/Scenes/DuniaPresent.unity";
        private const string FolderSpriteHD = "Assets/Sprites/ClockworkTownHD";
        private const string FolderMat3D = "Assets/Materials/ClockworkDiorama3D";
        private const string FolderTex3D = "Assets/Materials/ClockworkDiorama3D/Textures";
        private const string FolderMesh3D = "Assets/Models/ClockworkDiorama3D";
        private const string PathRenderer3D = "Assets/Settings/UniversalRenderer3D.asset";
        private const string PathVolume3D = "Assets/Settings/ClockworkDiorama3DVolumeProfile.asset";

        private static readonly Vector3 PosSpawnPemain = new Vector3(0f, 0.08f, -3.6f);
        private static readonly Vector3 PosAltar3D = new Vector3(0f, 0.06f, 2.8f);
        private static readonly Vector3 PosZonaM1 = new Vector3(-30f, 0.06f, 6.0f);
        private static readonly Vector3 PosZonaM2 = new Vector3(29f, 0.06f, 6.5f);
        private static readonly Vector3 PosZonaM3 = new Vector3(-12.5f, 2.26f, 23.8f);
        private static readonly Vector3 PosZonaM4 = new Vector3(29f, 0.06f, -22.5f);
        private static readonly Vector3 PosAcademy = new Vector3(0f, 2.20f, 29.5f);
        private static readonly Vector3 PosWindmill = new Vector3(-21.2f, 2.50f, 22.8f);
        private static readonly Vector3 PosDepot = new Vector3(-31f, 0.06f, -23.5f);

        private class PaketMaterial
        {
            public Material Cobble;
            public Material Stone;
            public Material Plaster;
            public Material Oak;
            public Material SlateRoof;
            public Material Grass;
            public Material Awning;
            public Material WindowHdr;
            public Material Water;
            public Material Waterfall;
            public Material Brass;
            public Material Iron;
            public Material BannerBlue;
            public Material Glass;
            public Material CrystalHdr;
            public Material LanternHdr;
            public Material AnomalyHdr;
            public Material Foliage;
            public Material FlowerPink;
            public Material FlowerGold;
            public Material HillNear;
            public Material HillFar;
            public Material Skybox;
            public Material SpriteLit;
        }

        private class MeshBuilder
        {
            public readonly List<Vector3> V = new List<Vector3>();
            public readonly List<Vector3> N = new List<Vector3>();
            public readonly List<Vector2> UV = new List<Vector2>();
            public readonly List<int> T = new List<int>();

            public void Quad(Vector3 a, Vector3 b, Vector3 c, Vector3 d, float skalaUv = 0.35f)
            {
                Vector3 normal = Vector3.Cross(b - a, d - a).normalized;
                int i0 = V.Count;
                V.Add(a); V.Add(b); V.Add(c); V.Add(d);
                N.Add(normal); N.Add(normal); N.Add(normal); N.Add(normal);

                float uLen = Vector3.Distance(a, d) * skalaUv;
                float vLen = Vector3.Distance(a, b) * skalaUv;
                UV.Add(new Vector2(0f, 0f));
                UV.Add(new Vector2(0f, vLen));
                UV.Add(new Vector2(uLen, vLen));
                UV.Add(new Vector2(uLen, 0f));

                T.Add(i0); T.Add(i0 + 1); T.Add(i0 + 2);
                T.Add(i0); T.Add(i0 + 2); T.Add(i0 + 3);
            }

            public void QuadCustomUv(Vector3 a, Vector3 b, Vector3 c, Vector3 d, Vector2 uvA, Vector2 uvB, Vector2 uvC, Vector2 uvD)
            {
                Vector3 normal = Vector3.Cross(b - a, d - a).normalized;
                int i0 = V.Count;
                V.Add(a); V.Add(b); V.Add(c); V.Add(d);
                N.Add(normal); N.Add(normal); N.Add(normal); N.Add(normal);
                UV.Add(uvA); UV.Add(uvB); UV.Add(uvC); UV.Add(uvD);
                T.Add(i0); T.Add(i0 + 1); T.Add(i0 + 2);
                T.Add(i0); T.Add(i0 + 2); T.Add(i0 + 3);
            }

            public void Tri(Vector3 a, Vector3 b, Vector3 c, float skalaUv = 0.35f)
            {
                Vector3 normal = Vector3.Cross(b - a, c - a).normalized;
                int i0 = V.Count;
                V.Add(a); V.Add(b); V.Add(c);
                N.Add(normal); N.Add(normal); N.Add(normal);
                Vector3 kanan = (c - a).normalized;
                Vector3 atas = Vector3.Cross(kanan, normal).normalized;
                UV.Add(Vector2.zero);
                UV.Add(new Vector2(Vector3.Dot(b - a, kanan) * skalaUv, Vector3.Dot(b - a, atas) * skalaUv));
                UV.Add(new Vector2(Vector3.Dot(c - a, kanan) * skalaUv, 0f));
                T.Add(i0); T.Add(i0 + 1); T.Add(i0 + 2);
            }

            public void Box(Vector3 pusat, Vector3 ukuran, float skalaUv = 0.35f, bool denganBawah = false)
            {
                Vector3 h = ukuran * 0.5f;
                Vector3 p000 = pusat + new Vector3(-h.x, -h.y, -h.z);
                Vector3 p001 = pusat + new Vector3(-h.x, -h.y,  h.z);
                Vector3 p010 = pusat + new Vector3(-h.x,  h.y, -h.z);
                Vector3 p011 = pusat + new Vector3(-h.x,  h.y,  h.z);
                Vector3 p100 = pusat + new Vector3( h.x, -h.y, -h.z);
                Vector3 p101 = pusat + new Vector3( h.x, -h.y,  h.z);
                Vector3 p110 = pusat + new Vector3( h.x,  h.y, -h.z);
                Vector3 p111 = pusat + new Vector3( h.x,  h.y,  h.z);

                // Depan (-Z), Belakang (+Z), Kiri (-X), Kanan (+X), Atas (+Y)
                Quad(p000, p010, p110, p100, skalaUv);
                Quad(p101, p111, p011, p001, skalaUv);
                Quad(p001, p011, p010, p000, skalaUv);
                Quad(p100, p110, p111, p101, skalaUv);
                Quad(p010, p011, p111, p110, skalaUv);
                if (denganBawah)
                {
                    Quad(p001, p000, p100, p101, skalaUv);
                }
            }

            public void PrismaSilinder(Vector3 pusatBawah, float rBawah, float rAtas, float tinggi, int sisi, float skalaUv = 0.35f, bool tutupAtas = true)
            {
                Vector3 pusatAtas = pusatBawah + Vector3.up * tinggi;
                for (int i = 0; i < sisi; i++)
                {
                    float a0 = (i / (float)sisi) * Mathf.PI * 2f;
                    float a1 = ((i + 1) / (float)sisi) * Mathf.PI * 2f;
                    Vector3 d0 = new Vector3(Mathf.Cos(a0), 0f, Mathf.Sin(a0));
                    Vector3 d1 = new Vector3(Mathf.Cos(a1), 0f, Mathf.Sin(a1));

                    Vector3 b0 = pusatBawah + d0 * rBawah;
                    Vector3 b1 = pusatBawah + d1 * rBawah;
                    Vector3 t0 = pusatAtas + d0 * rAtas;
                    Vector3 t1 = pusatAtas + d1 * rAtas;

                    if (rAtas > 0.001f)
                    {
                        Quad(b1, t1, t0, b0, skalaUv);
                        if (tutupAtas)
                        {
                            Tri(pusatAtas, t0, t1, skalaUv);
                        }
                    }
                    else
                    {
                        Tri(b1, pusatAtas, b0, skalaUv);
                    }
                }
            }

            public Mesh Simpan(string namaAset)
            {
                Directory.CreateDirectory(FolderMesh3D);
                string path = $"{FolderMesh3D}/{namaAset}.asset";
                Mesh mesh = AssetDatabase.LoadAssetAtPath<Mesh>(path);
                if (mesh == null)
                {
                    mesh = new Mesh { name = namaAset };
                    AssetDatabase.CreateAsset(mesh, path);
                }
                else
                {
                    mesh.Clear();
                    mesh.name = namaAset;
                }

                if (V.Count > 65000)
                {
                    mesh.indexFormat = IndexFormat.UInt32;
                }

                mesh.SetVertices(V);
                mesh.SetNormals(N);
                mesh.SetUVs(0, UV);
                mesh.SetTriangles(T, 0);
                mesh.RecalculateBounds();
                mesh.RecalculateTangents();
                EditorUtility.SetDirty(mesh);
                return mesh;
            }
        }

        [MenuItem("TenseQuest/Bangun Dunia Present 2.5D HD-2D Diorama (3D World + 2D Characters)")]
        public static string Bangun()
        {
            Directory.CreateDirectory(FolderMat3D);
            Directory.CreateDirectory(FolderMesh3D);

            int indeksRenderer3D = SiapkanRenderer3DDiUrp();
            VolumeProfile profilVolume = SiapkanVolumeProfile3D();
            SiapkanImporTekstur3D();
            PaketMaterial mat = SiapkanMaterial3D();

            var scene = EditorSceneManager.OpenScene(ScenePath);

            // Hapus objek dunia 2D lama maupun diorama 3D sebelumnya agar 100% idempoten
            foreach (string namaLama in new[]
            {
                "Grid",
                "Latar",
                "Dekorasi",
                "DistrikKotaHD",
                "InteraksiDuniaHD",
                "WorldCameraBounds",
                "CM_PlayerFollowCamera",
                "CameraFollowProxy3D",
                "DioramaEnvironment3D",
                "DioramaBuildings3D",
                "DioramaProps3D",
                "DioramaFoliage3D",
                "DioramaHorizon3D",
                "Directional Sun Light",
                "Global Light 2D"
            })
            {
                GameObject goLama = GameObject.Find(namaLama);
                if (goLama != null)
                {
                    Object.DestroyImmediate(goLama);
                }
            }

            SiapkanPencahayaanMatahariDanLangit(mat.Skybox, profilVolume);

            var envRoot = new GameObject("DioramaEnvironment3D").transform;
            var bldRoot = new GameObject("DioramaBuildings3D").transform;
            var propRoot = new GameObject("DioramaProps3D").transform;
            var folRoot = new GameObject("DioramaFoliage3D").transform;
            var horRoot = new GameObject("DioramaHorizon3D").transform;
            var infoRoot = new GameObject("InteraksiDuniaHD").transform;

            var daftarTerlarangPohon = new List<Rect>();

            BangunMedanKanalDanTeras3D(envRoot, mat, daftarTerlarangPohon);
            BangunEmpatJembatanBatu3D(envRoot, mat, daftarTerlarangPohon);
            BangunAirMancurAltarPusat3D(bldRoot, mat, daftarTerlarangPohon);
            BangunSeluruhBangunanDistrik3D(bldRoot, mat, daftarTerlarangPohon);
            KonversiEmpatZonaAnomaliKe3D(mat);
            BangunLenteraBangkuDanPagar3D(propRoot, mat, daftarTerlarangPohon);
            BangunRambuDanWargaKota3D(infoRoot, mat, daftarTerlarangPohon);
            BangunPepohonanDanBukitHorizon3D(folRoot, horRoot, mat, daftarTerlarangPohon);

            GameObject pemain = GameObject.Find("Pemain");
            SiapkanPemainDiorama3D(pemain, mat.SpriteLit);
            Volume volGlobal = Object.FindAnyObjectByType<Volume>();
            SiapkanKameraPerspektifCinemachine3D(pemain, indeksRenderer3D, volGlobal);
            SiapkanBootstrapDanInteraksi(pemain);

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            AssetDatabase.SaveAssets();

            return "DuniaPresent selesai dibangun dalam mode 2.5D HD-2D Diorama (3D URP + 2D Shadow-Casting Characters + Cinemachine 3).";
        }

        private static int SiapkanRenderer3DDiUrp()
        {
            var urp = AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>("Assets/Settings/UniversalRP.asset");
            if (urp == null)
            {
                urp = UniversalRenderPipeline.asset;
            }

            ScriptableRendererData renderer3D = AssetDatabase.LoadAssetAtPath<ScriptableRendererData>(PathRenderer3D);
            if (renderer3D == null)
            {
                MethodInfo mi = typeof(UniversalRenderPipelineAsset).GetMethod(
                    "CreateRendererAsset",
                    BindingFlags.NonPublic | BindingFlags.Static);
                if (mi != null)
                {
                    renderer3D = mi.Invoke(null, new object[]
                    {
                        PathRenderer3D,
                        RendererType.UniversalRenderer,
                        false,
                        "Renderer"
                    }) as ScriptableRendererData;
                }

                if (renderer3D == null)
                {
                    var urd = ScriptableObject.CreateInstance<UniversalRendererData>();
                    AssetDatabase.CreateAsset(urd, PathRenderer3D);
                    renderer3D = urd;
                }
            }

            // Pastikan PostProcessData terisi pada UniversalRenderer3D dari Renderer2D yang sudah ada
            var renderer2D = AssetDatabase.LoadAssetAtPath<ScriptableRendererData>("Assets/Settings/Renderer2D.asset");
            if (renderer2D != null)
            {
                var so2D = new SerializedObject(renderer2D);
                var so3D = new SerializedObject(renderer3D);
                SerializedProperty pp2D = so2D.FindProperty("m_PostProcessData");
                SerializedProperty pp3D = so3D.FindProperty("postProcessData") ?? so3D.FindProperty("m_PostProcessData");
                if (pp2D != null && pp3D != null && pp3D.objectReferenceValue == null)
                {
                    pp3D.objectReferenceValue = pp2D.objectReferenceValue;
                }

                SerializedProperty shadowTransp = so3D.FindProperty("m_TransparentLayerMask");
                so3D.ApplyModifiedPropertiesWithoutUndo();
                EditorUtility.SetDirty(renderer3D);
            }

            var soUrp = new SerializedObject(urp);
            soUrp.FindProperty("m_SupportsHDR").boolValue = true;
            soUrp.FindProperty("m_MainLightShadowsSupported").boolValue = true;
            soUrp.FindProperty("m_MainLightShadowmapResolution").intValue = 2048;
            soUrp.FindProperty("m_ShadowDistance").floatValue = 90f;
            soUrp.FindProperty("m_SoftShadowsSupported").boolValue = true;
            soUrp.FindProperty("m_AdditionalLightsRenderingMode").intValue = 1; // PerPixel
            soUrp.FindProperty("m_AdditionalLightsPerObjectLimit").intValue = 8;

            SerializedProperty list = soUrp.FindProperty("m_RendererDataList");
            int idx3D = -1;
            for (int i = 0; i < list.arraySize; i++)
            {
                if (list.GetArrayElementAtIndex(i).objectReferenceValue == renderer3D)
                {
                    idx3D = i;
                    break;
                }
            }

            if (idx3D < 0)
            {
                idx3D = list.arraySize;
                list.InsertArrayElementAtIndex(idx3D);
                list.GetArrayElementAtIndex(idx3D).objectReferenceValue = renderer3D;
            }

            soUrp.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(urp);

            // Segarkan instans runtime renderer URP agar index baru langsung aktif tanpa restart Editor
            MethodInfo createRenderers = typeof(UniversalRenderPipelineAsset).GetMethod(
                "CreateRenderers",
                BindingFlags.NonPublic | BindingFlags.Instance);
            MethodInfo destroyRenderers = typeof(UniversalRenderPipelineAsset).GetMethod(
                "DestroyRenderers",
                BindingFlags.NonPublic | BindingFlags.Instance);
            destroyRenderers?.Invoke(urp, null);
            createRenderers?.Invoke(urp, null);

            return idx3D;
        }

        private static VolumeProfile SiapkanVolumeProfile3D()
        {
            var profil = AssetDatabase.LoadAssetAtPath<VolumeProfile>(PathVolume3D);
            if (profil == null)
            {
                profil = ScriptableObject.CreateInstance<VolumeProfile>();
                AssetDatabase.CreateAsset(profil, PathVolume3D);
            }

            profil.components.RemoveAll(c => c == null);

            Tonemapping tone = AmbilAtauTambahOverride<Tonemapping>(profil);
            tone.mode.overrideState = true;
            tone.mode.value = TonemappingMode.ACES;
            EditorUtility.SetDirty(tone);

            Bloom bloom = AmbilAtauTambahOverride<Bloom>(profil);
            bloom.threshold.overrideState = true;
            bloom.threshold.value = 1.05f;
            bloom.intensity.overrideState = true;
            bloom.intensity.value = 0.36f;
            bloom.scatter.overrideState = true;
            bloom.scatter.value = 0.68f;
            EditorUtility.SetDirty(bloom);

            ColorAdjustments col = AmbilAtauTambahOverride<ColorAdjustments>(profil);
            col.postExposure.overrideState = true;
            col.postExposure.value = 0.16f;
            col.contrast.overrideState = true;
            col.contrast.value = 9f;
            col.saturation.overrideState = true;
            col.saturation.value = 10f;
            EditorUtility.SetDirty(col);

            Vignette vig = AmbilAtauTambahOverride<Vignette>(profil);
            vig.intensity.overrideState = true;
            vig.intensity.value = 0.21f;
            vig.smoothness.overrideState = true;
            vig.smoothness.value = 0.44f;
            vig.color.overrideState = true;
            vig.color.value = new Color(0.08f, 0.09f, 0.15f, 1f);
            EditorUtility.SetDirty(vig);

            DepthOfField dof = AmbilAtauTambahOverride<DepthOfField>(profil);
            dof.mode.overrideState = true;
            dof.mode.value = DepthOfFieldMode.Bokeh;
            dof.focusDistance.overrideState = true;
            dof.focusDistance.value = 17.5f;
            dof.focalLength.overrideState = true;
            dof.focalLength.value = 38f;
            dof.aperture.overrideState = true;
            dof.aperture.value = 6.2f;
            EditorUtility.SetDirty(dof);

            EditorUtility.SetDirty(profil);
            AssetDatabase.SaveAssets();
            return profil;
        }

        private static T AmbilAtauTambahOverride<T>(VolumeProfile profil) where T : VolumeComponent
        {
            if (!profil.TryGet(out T comp) || comp == null)
            {
                profil.components.RemoveAll(c => c == null || c is T);
                comp = profil.Add<T>(true);
            }

            comp.active = true;
            comp.hideFlags = HideFlags.HideInInspector | HideFlags.HideInHierarchy;
            if (!EditorUtility.IsPersistent(comp))
            {
                AssetDatabase.AddObjectToAsset(comp, profil);
            }

            return comp;
        }

        private static void SiapkanImporTekstur3D()
        {
            if (!Directory.Exists(FolderTex3D)) return;
            foreach (string file in Directory.GetFiles(FolderTex3D, "*.png"))
            {
                string path = file.Replace('\\', '/');
                var imp = AssetImporter.GetAtPath(path) as TextureImporter;
                if (imp == null)
                {
                    AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
                    imp = AssetImporter.GetAtPath(path) as TextureImporter;
                }

                if (imp == null) continue;
                bool normal = path.EndsWith("_Normal.png");
                TextureImporterType targetType = normal ? TextureImporterType.NormalMap : TextureImporterType.Default;
                bool srgb = !normal;

                if (imp.textureType != targetType ||
                    imp.sRGBTexture != srgb ||
                    imp.wrapMode != TextureWrapMode.Repeat ||
                    imp.filterMode != FilterMode.Trilinear ||
                    imp.anisoLevel != 8)
                {
                    imp.textureType = targetType;
                    imp.sRGBTexture = srgb;
                    imp.wrapMode = TextureWrapMode.Repeat;
                    imp.filterMode = FilterMode.Trilinear;
                    imp.mipmapEnabled = true;
                    imp.anisoLevel = 8;
                    imp.textureCompression = TextureImporterCompression.Uncompressed;
                    imp.SaveAndReimport();
                }
            }
        }

        private static PaketMaterial SiapkanMaterial3D()
        {
            Shader lit = Shader.Find("Universal Render Pipeline/Lit");
            Shader skyShader = Shader.Find("Skybox/Procedural");
            Shader spriteLitShader = Shader.Find("TenseQuest/HD2DSpriteLit");
            if (spriteLitShader == null)
            {
                spriteLitShader = Shader.Find("Universal Render Pipeline/Simple Lit");
            }

            var p = new PaketMaterial
            {
                Cobble = BuatMatLit("Mat3D_Cobblestone", lit, ClockworkDioramaPalette.CobblestoneTint, "Tex3D_Cobblestone", 0.24f, 0f, 1.15f),
                Stone = BuatMatLit("Mat3D_StoneMasonry", lit, ClockworkDioramaPalette.StoneMasonryTint, "Tex3D_StoneMasonry", 0.18f, 0f, 1.15f),
                Plaster = BuatMatLit("Mat3D_CreamPlaster", lit, ClockworkDioramaPalette.CreamPlasterTint, "Tex3D_CreamPlaster", 0.10f, 0f, 0.85f),
                Oak = BuatMatLit("Mat3D_DarkOakWood", lit, ClockworkDioramaPalette.DarkOakTint, "Tex3D_DarkOakWood", 0.20f, 0f, 1.0f),
                SlateRoof = BuatMatLit("Mat3D_BlueSlateRoof", lit, ClockworkDioramaPalette.BlueSlateRoofTint, "Tex3D_BlueSlateRoof", 0.28f, 0f, 1.2f),
                Grass = BuatMatLit("Mat3D_MeadowGrass", lit, ClockworkDioramaPalette.MeadowGrassTint, "Tex3D_MeadowGrass", 0.08f, 0f, 0.9f),
                Awning = BuatMatLit("Mat3D_StripedAwning", lit, Color.white, "Tex3D_StripedAwning", 0.12f, 0f, 0f),
                Brass = BuatMatPolos("Mat3D_BrassGold", lit, ClockworkDioramaPalette.BrassGold, 0.68f, 0.65f),
                Iron = BuatMatPolos("Mat3D_IronDark", lit, ClockworkDioramaPalette.IronDark, 0.42f, 0.55f),
                BannerBlue = BuatMatPolos("Mat3D_RoyalBanner", lit, ClockworkDioramaPalette.RoyalBannerBlue, 0.16f, 0f),
                Foliage = BuatMatPolos("Mat3D_FoliageBush", lit, ClockworkDioramaPalette.MeadowGrassTint * 0.88f, 0.12f, 0f),
                FlowerPink = BuatMatPolos("Mat3D_FlowerPink", lit, new Color(0.92f, 0.46f, 0.62f), 0.18f, 0f),
                FlowerGold = BuatMatPolos("Mat3D_FlowerGold", lit, new Color(0.98f, 0.80f, 0.28f), 0.18f, 0f),
                HillNear = BuatMatPolos("Mat3D_DistantHillNear", lit, ClockworkDioramaPalette.DistantHillNear, 0.05f, 0f),
                HillFar = BuatMatPolos("Mat3D_DistantHillFar", lit, ClockworkDioramaPalette.DistantHillFar, 0.04f, 0f),
                CrystalHdr = BuatMatEmisi("Mat3D_CrystalHdr", lit, ClockworkDioramaPalette.CrystalCyanLight, ClockworkDioramaPalette.CrystalCyanHdr, 0.85f),
                LanternHdr = BuatMatEmisi("Mat3D_LanternHdr", lit, ClockworkDioramaPalette.LanternAmberLight, ClockworkDioramaPalette.LanternBulbHdr, 0.65f),
                AnomalyHdr = BuatMatEmisi("Mat3D_AnomalyHdr", lit, ClockworkDioramaPalette.AnomalyPurpleLight, ClockworkDioramaPalette.AnomalyPurpleHdr, 0.55f)
            };

            // Jendela hangat beremisi HDR
            p.WindowHdr = BuatMatLit("Mat3D_WarmWindow", lit, Color.white, "Tex3D_WarmWindow", 0.55f, 0f, 0f);
            Texture2D texWinEmis = AssetDatabase.LoadAssetAtPath<Texture2D>($"{FolderTex3D}/Tex3D_WarmWindow_Emission.png");
            p.WindowHdr.EnableKeyword("_EMISSION");
            p.WindowHdr.SetTexture("_EmissionMap", texWinEmis);
            p.WindowHdr.SetColor("_EmissionColor", ClockworkDioramaPalette.WindowAmberHdr);
            EditorUtility.SetDirty(p.WindowHdr);

            // Air kanal & air terjun transparan berkilau matahari
            p.Water = BuatMatTransparan("Mat3D_CanalWater", lit, ClockworkDioramaPalette.CanalWaterShallow, "Tex3D_CanalWater", 0.88f);
            p.Waterfall = BuatMatTransparan("Mat3D_WaterfallFoam", lit, ClockworkDioramaPalette.WaterfallFoam, "Tex3D_CanalWater", 0.65f);
            p.Glass = BuatMatTransparan("Mat3D_GlassConservatory", lit, ClockworkDioramaPalette.GlassConservatory, null, 0.90f);

            // Skybox golden hour
            string skyPath = $"{FolderMat3D}/Mat_GoldenHourSkybox.mat";
            p.Skybox = AssetDatabase.LoadAssetAtPath<Material>(skyPath);
            if (p.Skybox == null)
            {
                p.Skybox = new Material(skyShader);
                AssetDatabase.CreateAsset(p.Skybox, skyPath);
            }
            else
            {
                p.Skybox.shader = skyShader;
            }

            p.Skybox.SetFloat("_SunSize", 0.045f);
            p.Skybox.SetFloat("_SunSizeConvergence", 6f);
            p.Skybox.SetFloat("_AtmosphereThickness", 1.38f);
            p.Skybox.SetColor("_SkyTint", ClockworkDioramaPalette.SkyTint);
            p.Skybox.SetColor("_GroundColor", ClockworkDioramaPalette.SkyGround);
            p.Skybox.SetFloat("_Exposure", 1.12f);
            EditorUtility.SetDirty(p.Skybox);

            // Material Sprite 2.5D Lit + ShadowCaster
            string sprMatPath = $"{FolderMat3D}/Mat_HD2DSpriteLit.mat";
            p.SpriteLit = AssetDatabase.LoadAssetAtPath<Material>(sprMatPath);
            if (p.SpriteLit == null)
            {
                p.SpriteLit = new Material(spriteLitShader);
                AssetDatabase.CreateAsset(p.SpriteLit, sprMatPath);
            }
            else
            {
                p.SpriteLit.shader = spriteLitShader;
            }

            p.SpriteLit.SetColor("_BaseColor", Color.white);
            p.SpriteLit.SetFloat("_Cutoff", 0.35f);
            EditorUtility.SetDirty(p.SpriteLit);

            return p;
        }

        private static Material BuatMatLit(string nama, Shader s, Color tint, string prefixTex, float smooth, float metal, float bumpScale)
        {
            string path = $"{FolderMat3D}/{nama}.mat";
            var m = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (m == null)
            {
                m = new Material(s);
                AssetDatabase.CreateAsset(m, path);
            }
            else
            {
                m.shader = s;
            }

            var albedo = AssetDatabase.LoadAssetAtPath<Texture2D>($"{FolderTex3D}/{prefixTex}_Albedo.png");
            var normal = AssetDatabase.LoadAssetAtPath<Texture2D>($"{FolderTex3D}/{prefixTex}_Normal.png");

            m.SetColor("_BaseColor", tint);
            m.SetTexture("_BaseMap", albedo);
            m.SetFloat("_Smoothness", smooth);
            m.SetFloat("_Metallic", metal);
            if (normal != null && bumpScale > 0.01f)
            {
                m.EnableKeyword("_NORMALMAP");
                m.SetTexture("_BumpMap", normal);
                m.SetFloat("_BumpScale", bumpScale);
            }

            EditorUtility.SetDirty(m);
            return m;
        }

        private static Material BuatMatPolos(string nama, Shader s, Color warna, float smooth, float metal)
        {
            string path = $"{FolderMat3D}/{nama}.mat";
            var m = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (m == null)
            {
                m = new Material(s);
                AssetDatabase.CreateAsset(m, path);
            }
            else
            {
                m.shader = s;
            }

            m.SetColor("_BaseColor", warna);
            m.SetTexture("_BaseMap", null);
            m.SetFloat("_Smoothness", smooth);
            m.SetFloat("_Metallic", metal);
            EditorUtility.SetDirty(m);
            return m;
        }

        private static Material BuatMatEmisi(string nama, Shader s, Color dasar, Color emisiHdr, float smooth)
        {
            Material m = BuatMatPolos(nama, s, dasar, smooth, 0.1f);
            m.EnableKeyword("_EMISSION");
            m.SetColor("_EmissionColor", emisiHdr);
            EditorUtility.SetDirty(m);
            return m;
        }

        private static Material BuatMatTransparan(string nama, Shader s, Color warna, string prefixTex, float smooth)
        {
            string path = $"{FolderMat3D}/{nama}.mat";
            var m = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (m == null)
            {
                m = new Material(s);
                AssetDatabase.CreateAsset(m, path);
            }
            else
            {
                m.shader = s;
            }

            m.SetFloat("_Surface", 1f); // Transparent
            m.SetFloat("_Blend", 0f);   // Alpha
            m.SetInt("_SrcBlend", (int)BlendMode.SrcAlpha);
            m.SetInt("_DstBlend", (int)BlendMode.OneMinusSrcAlpha);
            m.SetInt("_ZWrite", 0);
            m.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            m.renderQueue = (int)RenderQueue.Transparent;
            m.SetColor("_BaseColor", warna);
            m.SetFloat("_Smoothness", smooth);
            m.SetFloat("_Metallic", 0.05f);

            if (!string.IsNullOrEmpty(prefixTex))
            {
                var albedo = AssetDatabase.LoadAssetAtPath<Texture2D>($"{FolderTex3D}/{prefixTex}_Albedo.png");
                var normal = AssetDatabase.LoadAssetAtPath<Texture2D>($"{FolderTex3D}/{prefixTex}_Normal.png");
                m.SetTexture("_BaseMap", albedo);
                if (normal != null)
                {
                    m.EnableKeyword("_NORMALMAP");
                    m.SetTexture("_BumpMap", normal);
                    m.SetFloat("_BumpScale", 0.75f);
                }
            }

            EditorUtility.SetDirty(m);
            return m;
        }

        private static void SiapkanPencahayaanMatahariDanLangit(Material skybox, VolumeProfile profilVolume)
        {
            RenderSettings.skybox = skybox;
            RenderSettings.ambientMode = AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = ClockworkDioramaPalette.AmbientSkyCool;
            RenderSettings.ambientEquatorColor = ClockworkDioramaPalette.AmbientEquator;
            RenderSettings.ambientGroundColor = ClockworkDioramaPalette.AmbientGroundWarm;

            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.Linear;
            RenderSettings.fogColor = ClockworkDioramaPalette.HorizonFogWarm;
            RenderSettings.fogStartDistance = 44f;
            RenderSettings.fogEndDistance = 112f;

            // Matahari sore hangat 38° menyerong agar bangunan, pohon, jembatan, dan karakter melempar bayangan diagonal indah
            var sunGo = new GameObject("Directional Sun Light");
            sunGo.transform.rotation = Quaternion.Euler(38f, -36f, 0f);
            var sun = sunGo.AddComponent<Light>();
            sun.type = LightType.Directional;
            sun.color = ClockworkDioramaPalette.SunKeyWarm;
            sun.intensity = 1.38f;
            sun.shadows = LightShadows.Soft;
            sun.shadowStrength = 0.86f;
            sun.shadowBias = 0.04f;
            sun.shadowNormalBias = 0.35f;

            RenderSettings.sun = sun;

            var volGo = GameObject.Find("Global Volume");
            if (volGo == null)
            {
                volGo = new GameObject("Global Volume");
            }

            var vol = AmbilAtauTambah<Volume>(volGo);
            vol.isGlobal = true;
            vol.sharedProfile = profilVolume;
        }

        // ==================== MEDAN MULTI-LEVEL, KANAL AIR CEKUNG, TANGGA & AIR TERJUN ====================

        private static void BangunMedanKanalDanTeras3D(Transform induk, PaketMaterial mat, List<Rect> terlarang)
        {
            // 1. Padang rumput utama (dipotong tepat di sekitar parit kanal selatan Z=-11.6..-7.4 dan anak sungai barat X=-20.6..-17.0)
            var mbRumput = new MeshBuilder();
            // Rumput Utara kanal (Kiri sungai barat: X=-62..-20.6, Z=-7.4..48; Kanan sungai barat: X=-17.0..62, Z=-7.4..48)
            mbRumput.Box(new Vector3(-41.3f, -0.5f, 20.3f), new Vector3(41.4f, 1.0f, 55.4f), 0.25f);
            mbRumput.Box(new Vector3(22.5f, -0.5f, 20.3f), new Vector3(79.0f, 1.0f, 55.4f), 0.25f);
            // Rumput Selatan kanal (X=-62..62, Z=-48..-11.6)
            mbRumput.Box(new Vector3(0f, -0.5f, -29.8f), new Vector3(124f, 1.0f, 36.4f), 0.25f);
            // Teras Rumput Tinggi Utara (Chronos Academy Terrace Y=+2.20m, X=-17..28, Z=16.6..44)
            mbRumput.Box(new Vector3(5.5f, 1.10f, 30.3f), new Vector3(45f, 2.20f, 27.4f), 0.25f);
            // Tebing Rumput Tinggi Barat Laut (Windmill Cliff Y=+2.50m, X=-52..-20.6, Z=16.6..44)
            mbRumput.Box(new Vector3(-36.3f, 1.25f, 30.3f), new Vector3(31.4f, 2.50f, 27.4f), 0.25f);
            PasangMesh(induk, "MeadowGround_Main", mbRumput.Simpan("Mesh_MeadowGround"), mat.Grass, true);

            // 2. Dinding batu penahan kanal, tebing teras utara, tangga batu monumental, dan pembatas tepi dunia
            var mbBatu = new MeshBuilder();
            // Dasar parit kanal & dinding batu kanan-kiri kanal selatan (Z=-11.6..-7.4)
            mbBatu.Box(new Vector3(0f, -1.55f, -9.5f), new Vector3(120f, 0.3f, 5.2f), 0.35f);
            mbBatu.Box(new Vector3(-39.1f, -0.65f, -7.35f), new Vector3(37.0f, 1.65f, 0.45f), 0.45f);
            mbBatu.Box(new Vector3(20.7f, -0.65f, -7.35f), new Vector3(75.4f, 1.65f, 0.45f), 0.45f);
            mbBatu.Box(new Vector3(0f, -0.65f, -11.65f), new Vector3(120f, 1.65f, 0.45f), 0.45f);

            // Bibir batu (coping ledge) tepi kanal selatan (disisakan celah di 3 jembatan X=0, X=28.5, X=-28.5)
            TambahBibirKanal(mbBatu, -54f, -31.0f, -7.25f);
            TambahBibirKanal(mbBatu, -26.0f, -20.6f, -7.25f);
            TambahBibirKanal(mbBatu, -17.0f, -2.5f, -7.25f);
            TambahBibirKanal(mbBatu, 2.5f, 26.0f, -7.25f);
            TambahBibirKanal(mbBatu, 31.0f, 54f, -7.25f);

            TambahBibirKanal(mbBatu, -54f, -31.0f, -11.75f);
            TambahBibirKanal(mbBatu, -26.0f, -2.5f, -11.75f);
            TambahBibirKanal(mbBatu, 2.5f, 26.0f, -11.75f);
            TambahBibirKanal(mbBatu, 31.0f, 54f, -11.75f);

            // Parit & dinding batu Anak Sungai Barat (X=-20.6..-17.0, Z=-7.4..16.8)
            mbBatu.Box(new Vector3(-18.8f, -1.55f, 5.0f), new Vector3(4.6f, 0.3f, 26f), 0.35f);
            mbBatu.Box(new Vector3(-20.7f, -0.65f, 4.7f), new Vector3(0.45f, 1.65f, 24.4f), 0.45f);
            mbBatu.Box(new Vector3(-16.9f, -0.65f, 4.7f), new Vector3(0.45f, 1.65f, 24.4f), 0.45f);

            // Dinding Tebing Batu Teras Akademi Utara (Z=16.5, Y=0..2.35m) dengan celah Tangga Agung di X=-4.0..+4.0
            mbBatu.Box(new Vector3(-10.5f, 1.18f, 16.5f), new Vector3(13.0f, 2.40f, 0.7f), 0.42f);
            mbBatu.Box(new Vector3(16.0f, 1.18f, 16.5f), new Vector3(24.0f, 2.40f, 0.7f), 0.42f);
            // Pilar penopang (buttresses) dinding teras Akademi
            foreach (float bx in new[] { -16.5f, -10.5f, -4.3f, 4.3f, 11.0f, 18.0f, 25.0f })
            {
                mbBatu.Box(new Vector3(bx, 1.25f, 16.15f), new Vector3(0.95f, 2.55f, 0.95f), 0.45f);
            }

            // Dinding Tebing Air Terjun & Kincir Angin Barat Laut (X=-52..-17, Z=16.5, celah tangga barat di X=-39..-34)
            mbBatu.Box(new Vector3(-25.5f, 1.32f, 16.5f), new Vector3(17.0f, 2.68f, 0.7f), 0.42f);
            mbBatu.Box(new Vector3(-45.5f, 1.32f, 16.5f), new Vector3(13.0f, 2.68f, 0.7f), 0.42f);

            // Tangga Batu Agung 10 Anak Tangga menuju Grand Chronos Academy (X=-3.8..3.8, Z=12.1..16.6, Y=0 -> 2.20m)
            for (int s = 0; s < 10; s++)
            {
                float hStep = (s + 1) * 0.22f;
                float zStep = 12.25f + s * 0.45f;
                mbBatu.Box(new Vector3(0f, hStep * 0.5f, zStep), new Vector3(7.6f, hStep, 0.48f), 0.42f);
            }

            // Pipi tangga batu (banisters) kiri & kanan Tangga Agung
            for (int s = 0; s < 5; s++)
            {
                float hRail = 0.65f + s * 0.44f;
                float zRail = 12.4f + s * 0.95f;
                mbBatu.Box(new Vector3(-4.15f, hRail * 0.5f, zRail), new Vector3(0.72f, hRail + 0.35f, 1.0f), 0.45f);
                mbBatu.Box(new Vector3(4.15f, hRail * 0.5f, zRail), new Vector3(0.72f, hRail + 0.35f, 1.0f), 0.45f);
            }

            // Tangga Batu Barat menuju Kincir Angin (X=-36.5, Z=12.0..16.6, Y=0 -> 2.50m)
            for (int s = 0; s < 10; s++)
            {
                float hStep = (s + 1) * 0.25f;
                float zStep = 12.25f + s * 0.45f;
                mbBatu.Box(new Vector3(-36.5f, hStep * 0.5f, zStep), new Vector3(4.6f, hStep, 0.48f), 0.42f);
            }

            // Pagar batu rendah batas dunia 112x84 (agar horizon perbukitan & langit tetap terbuka, dengan BoxCollider tak terlihat)
            float hw = LebarDunia * 0.5f;
            float hh = TinggiDunia * 0.5f;
            mbBatu.Box(new Vector3(0f, 2.75f, hh), new Vector3(LebarDunia + 2f, 1.15f, 1.1f), 0.35f);
            mbBatu.Box(new Vector3(0f, 0.55f, -hh), new Vector3(LebarDunia + 2f, 1.15f, 1.1f), 0.35f);
            mbBatu.Box(new Vector3(-hw, 1.4f, 0f), new Vector3(1.1f, 2.9f, TinggiDunia + 2f), 0.35f);
            mbBatu.Box(new Vector3(hw, 1.4f, 0f), new Vector3(1.1f, 2.9f, TinggiDunia + 2f), 0.35f);

            GameObject dindingGo = PasangMesh(induk, "StoneWallsAndStairs_3D", mbBatu.Simpan("Mesh_StoneWallsAndStairs"), mat.Stone, true);
            foreach ((Vector3 c, Vector3 s) batas in new[]
            {
                (new Vector3(0f, 4f, hh), new Vector3(LebarDunia + 4f, 10f, 1.6f)),
                (new Vector3(0f, 4f, -hh), new Vector3(LebarDunia + 4f, 10f, 1.6f)),
                (new Vector3(-hw, 4f, 0f), new Vector3(1.6f, 10f, TinggiDunia + 4f)),
                (new Vector3(hw, 4f, 0f), new Vector3(1.6f, 10f, TinggiDunia + 4f))
            })
            {
                var bc = dindingGo.AddComponent<BoxCollider>();
                bc.center = batas.c;
                bc.size = batas.s;
            }

            // 3. Jalan Raya & Pelataran Batu Cobblestone 3D (timbul tipis +0.05m di atas rumput dengan skala UV batu halus)
            var mbJalan = new MeshBuilder();
            // Plaza Kristal Pusat & Boulevard Utama
            mbJalan.Box(new Vector3(0f, 0.03f, 2.6f), new Vector3(15.2f, 0.07f, 18.8f), 0.58f);
            // Boulevard Timur-Barat (Artisans <-> Central Plaza <-> Marketplace)
            mbJalan.Box(new Vector3(-29.5f, 0.03f, 6.0f), new Vector3(22.0f, 0.07f, 5.4f), 0.58f);
            mbJalan.Box(new Vector3(-12.2f, 0.03f, 6.0f), new Vector3(9.0f, 0.07f, 4.8f), 0.58f);
            mbJalan.Box(new Vector3(22.5f, 0.03f, 6.2f), new Vector3(32.0f, 0.07f, 5.4f), 0.58f);
            // Pelataran Distrik 1 (West Artisans Workshop) & Jalur ke Tangga Kincir
            mbJalan.Box(new Vector3(-30.5f, 0.03f, 6.0f), new Vector3(15.0f, 0.07f, 11.5f), 0.58f);
            mbJalan.Box(new Vector3(-36.5f, 0.03f, 9.8f), new Vector3(4.6f, 0.07f, 5.5f), 0.58f);
            mbJalan.Box(new Vector3(-31.0f, 2.53f, 22.0f), new Vector3(15.5f, 0.07f, 10.5f), 0.58f);
            // Pelataran Distrik 2 (East Market Square & Bakery)
            mbJalan.Box(new Vector3(30.5f, 0.03f, 8.0f), new Vector3(19.0f, 0.07f, 14.0f), 0.58f);
            // Pelataran Distrik 3 (North Elevated Academy & Archive Courtyard Y=+2.20m)
            mbJalan.Box(new Vector3(0f, 2.23f, 23.8f), new Vector3(36.0f, 0.07f, 14.2f), 0.58f);
            // Jalur Hutan Timur Laut di atas teras
            mbJalan.Box(new Vector3(30.0f, 2.23f, 24.5f), new Vector3(24.0f, 0.07f, 4.0f), 0.58f);
            // Promenade Selatan Kanal & Koridor Jembatan Selatan
            mbJalan.Box(new Vector3(0f, 0.03f, -14.8f), new Vector3(64.0f, 0.07f, 4.8f), 0.58f);
            mbJalan.Box(new Vector3(0f, 0.03f, -19.5f), new Vector3(5.6f, 0.07f, 6.0f), 0.58f);
            mbJalan.Box(new Vector3(28.5f, 0.03f, -2.5f), new Vector3(4.8f, 0.07f, 9.8f), 0.58f);
            mbJalan.Box(new Vector3(28.5f, 0.03f, -17.5f), new Vector3(4.8f, 0.07f, 9.5f), 0.58f);
            mbJalan.Box(new Vector3(-28.5f, 0.03f, -2.5f), new Vector3(4.8f, 0.07f, 9.8f), 0.58f);
            mbJalan.Box(new Vector3(-28.5f, 0.03f, -18.0f), new Vector3(4.8f, 0.07f, 9.5f), 0.58f);
            // Pelataran Distrik 4 (Southeast Botanical Conservatory) & Southwest Steam Depot
            mbJalan.Box(new Vector3(29.5f, 0.03f, -23.0f), new Vector3(19.0f, 0.07f, 12.5f), 0.58f);
            mbJalan.Box(new Vector3(-31.0f, 0.03f, -23.8f), new Vector3(17.5f, 0.07f, 10.5f), 0.58f);

            PasangMesh(induk, "CobbleRoadsAndPlazas_3D", mbJalan.Simpan("Mesh_CobbleRoads"), mat.Cobble, true);

            // 4. Permukaan Air Kanal Mengalir & Air Terjun Barat Laut!
            var mbAir = new MeshBuilder();
            mbAir.Quad(
                new Vector3(-56f, -0.45f, -11.5f),
                new Vector3(-56f, -0.45f, -7.5f),
                new Vector3(56f, -0.45f, -7.5f),
                new Vector3(56f, -0.45f, -11.5f),
                0.28f);
            mbAir.Quad(
                new Vector3(-20.5f, -0.45f, -7.5f),
                new Vector3(-20.5f, -0.45f, 16.6f),
                new Vector3(-17.1f, -0.45f, 16.6f),
                new Vector3(-17.1f, -0.45f, -7.5f),
                0.28f);
            // Hulu sungai di atas tebing
            mbAir.Quad(
                new Vector3(-20.4f, 2.42f, 16.6f),
                new Vector3(-20.4f, 2.42f, 39.0f),
                new Vector3(-17.2f, 2.42f, 39.0f),
                new Vector3(-17.2f, 2.42f, 16.6f),
                0.28f);

            GameObject airGo = PasangMesh(induk, "CanalWater_Surface", mbAir.Simpan("Mesh_CanalWater"), mat.Water, false);
            airGo.GetComponent<MeshRenderer>().shadowCastingMode = ShadowCastingMode.Off;
            var alir = airGo.AddComponent<DioramaBillboard3DView>();
            alir.AturAliranAir(new Vector2(0.035f, -0.015f), new Vector2(1f, 1f));

            // Tirai Air Terjun Berbuih (X=-18.8, Z=16.3, Y=-0.45..+2.45m)
            var mbTerjun = new MeshBuilder();
            mbTerjun.Quad(
                new Vector3(-20.3f, -0.45f, 16.12f),
                new Vector3(-20.3f, 2.45f, 16.45f),
                new Vector3(-17.3f, 2.45f, 16.45f),
                new Vector3(-17.3f, -0.45f, 16.12f),
                0.45f);
            GameObject terjunGo = PasangMesh(induk, "Waterfall_Cascade", mbTerjun.Simpan("Mesh_Waterfall"), mat.Waterfall, false);
            terjunGo.GetComponent<MeshRenderer>().shadowCastingMode = ShadowCastingMode.Off;
            var alirTerjun = terjunGo.AddComponent<DioramaBillboard3DView>();
            alirTerjun.AturAliranAir(new Vector2(0.0f, -0.55f), new Vector2(1f, 1f));
            BuatPartikelKabutAirTerjun(terjunGo.transform, new Vector3(-18.8f, -0.25f, 15.9f));

            // Zona bebas pohon untuk tangga & air terjun
            TambahTerlarang(terlarang, new Vector2(0f, 14.5f), 11f, 8f);
            TambahTerlarang(terlarang, new Vector2(-36.5f, 14.5f), 8f, 8f);
            TambahTerlarang(terlarang, new Vector2(-18.8f, 16.5f), 7f, 7f);
        }

        private static void TambahBibirKanal(MeshBuilder mb, float xMin, float xMax, float z)
        {
            float lebar = xMax - xMin;
            if (lebar <= 0.5f) return;
            mb.Box(new Vector3((xMin + xMax) * 0.5f, 0.14f, z), new Vector3(lebar, 0.28f, 0.62f), 0.45f);
        }

        // ==================== 4 JEMBATAN BATU MELENGKUNG 3D SEJATI ====================

        private static void BangunEmpatJembatanBatu3D(Transform induk, PaketMaterial mat, List<Rect> terlarang)
        {
            // 3 Jembatan Utara-Selatan melintasi Kanal Selatan (Central X=0, East X=28.5, Southwest X=-28.5)
            BuatJembatanLengkung3D(induk, "StoneBridge3D_Central", new Vector3(0f, 0f, -9.5f), false, mat, terlarang);
            BuatJembatanLengkung3D(induk, "StoneBridge3D_EastGarden", new Vector3(28.5f, 0f, -9.5f), false, mat, terlarang);
            BuatJembatanLengkung3D(induk, "StoneBridge3D_Southwest", new Vector3(-28.5f, 0f, -9.5f), false, mat, terlarang);

            // 1 Jembatan Timur-Barat melintasi Anak Sungai Barat menuju Clockmaker's Workshop (X=-18.8, Z=6.0)
            BuatJembatanLengkung3D(induk, "StoneBridge3D_WestCreek", new Vector3(-18.8f, 0f, 6.0f), true, mat, terlarang);
        }

        private static void BuatJembatanLengkung3D(
            Transform induk,
            string nama,
            Vector3 pusat,
            bool arahTimurBarat,
            PaketMaterial mat,
            List<Rect> terlarang)
        {
            var akar = new GameObject(nama).transform;
            akar.SetParent(induk, false);
            akar.position = pusat;
            if (arahTimurBarat)
            {
                akar.rotation = Quaternion.Euler(0f, 90f, 0f);
            }

            const int Segmen = 8;
            const float Panjang = 5.6f;
            const float LebarJalan = 4.2f;
            const float PuncakLengkung = 0.34f;

            var mbDek = new MeshBuilder();
            var mbParapet = new MeshBuilder();

            for (int i = 0; i < Segmen; i++)
            {
                float t0 = i / (float)Segmen;
                float t1 = (i + 1) / (float)Segmen;
                float z0 = Mathf.Lerp(-Panjang * 0.5f, Panjang * 0.5f, t0);
                float z1 = Mathf.Lerp(-Panjang * 0.5f, Panjang * 0.5f, t1);
                float y0 = Mathf.Sin(t0 * Mathf.PI) * PuncakLengkung + 0.05f;
                float y1 = Mathf.Sin(t1 * Mathf.PI) * PuncakLengkung + 0.05f;

                float hw = LebarJalan * 0.5f;
                // Permukaan jalan batu jembatan
                mbDek.Quad(
                    new Vector3(-hw, y0, z0),
                    new Vector3(-hw, y1, z1),
                    new Vector3(hw, y1, z1),
                    new Vector3(hw, y0, z0),
                    0.38f);

                // Pelengkung batu di bawah dek & pagar parapet batu di kiri-kanan
                float yMid = (y0 + y1) * 0.5f;
                float zMid = (z0 + z1) * 0.5f;
                float dz = (z1 - z0) + 0.04f;
                mbParapet.Box(new Vector3(0f, yMid - 0.24f, zMid), new Vector3(LebarJalan + 0.7f, 0.42f, dz), 0.45f, true);
                mbParapet.Box(new Vector3(-hw - 0.25f, yMid + 0.36f, zMid), new Vector3(0.48f, 0.72f, dz), 0.48f);
                mbParapet.Box(new Vector3(hw + 0.25f, yMid + 0.36f, zMid), new Vector3(0.48f, 0.72f, dz), 0.48f);
            }

            // 4 Pilar sudut jembatan
            foreach (float sx in new[] { -1f, 1f })
            {
                foreach (float sz in new[] { -1f, 1f })
                {
                    mbParapet.Box(
                        new Vector3(sx * (LebarJalan * 0.5f + 0.26f), 0.52f, sz * (Panjang * 0.5f - 0.1f)),
                        new Vector3(0.68f, 1.05f, 0.68f),
                        0.48f);
                }
            }

            PasangMesh(akar, "BridgeCobbleDeck", mbDek.Simpan("Mesh_" + nama + "_Deck"), mat.Cobble, true);
            PasangMesh(akar, "BridgeStoneArch", mbParapet.Simpan("Mesh_" + nama + "_Arch"), mat.Stone, true);
            TambahTerlarang(terlarang, new Vector2(pusat.x, pusat.z), 8f, 8f);
        }

        // ==================== AIR MANCUR KRISTAL PUSAT & ALTAR 3D ====================

        private static void BangunAirMancurAltarPusat3D(Transform induk, PaketMaterial mat, List<Rect> terlarang)
        {
            // Buat ulang objek Altar_Kristal yang dibaca SceneBootstrap & AltarWorldView sebagai struktur 3D murni tanpa sisa komponen 2D
            GameObject altarLama = GameObject.Find("Altar_Kristal");
            if (altarLama != null)
            {
                Object.DestroyImmediate(altarLama);
            }

            var altarGo = new GameObject("Altar_Kristal");
            altarGo.SetActive(false);
            altarGo.transform.position = PosAltar3D;
            altarGo.transform.rotation = Quaternion.identity;
            altarGo.transform.localScale = Vector3.one;

            var col = altarGo.AddComponent<BoxCollider>();
            col.size = new Vector3(4.8f, 2.4f, 4.8f);
            col.center = new Vector3(0f, 1.2f, 0f);

            // Kolam batu 16-sisi bertingkat + cincin bunga mengelilingi kolam (persis gambar referensi!)
            var mbKolam = new MeshBuilder();
            mbKolam.PrismaSilinder(Vector3.zero, 2.85f, 2.85f, 0.24f, 16, 0.38f);
            mbKolam.PrismaSilinder(new Vector3(0f, 0.24f, 0f), 2.35f, 2.35f, 0.44f, 16, 0.42f);
            mbKolam.PrismaSilinder(new Vector3(0f, 0.24f, 0f), 0.72f, 0.56f, 1.15f, 12, 0.45f);
            PasangMesh(altarGo.transform, "FountainStoneBasin", mbKolam.Simpan("Mesh_CentralFountainBasin"), mat.Stone, false);

            var mbAirKolam = new MeshBuilder();
            mbAirKolam.PrismaSilinder(new Vector3(0f, 0.56f, 0f), 2.12f, 2.12f, 0.06f, 16, 0.4f);
            GameObject airKolam = PasangMesh(altarGo.transform, "FountainWaterPool", mbAirKolam.Simpan("Mesh_CentralFountainWater"), mat.Water, false);
            airKolam.GetComponent<MeshRenderer>().shadowCastingMode = ShadowCastingMode.Off;

            // Cincin semak bunga mengelilingi dasar air mancur
            var mbSemak = new MeshBuilder();
            var mbBunga = new MeshBuilder();
            for (int i = 0; i < 16; i++)
            {
                float a = (i / 16f) * Mathf.PI * 2f;
                Vector3 p = new Vector3(Mathf.Cos(a) * 2.58f, 0.30f, Mathf.Sin(a) * 2.58f);
                mbSemak.PrismaSilinder(p - Vector3.up * 0.1f, 0.36f, 0.26f, 0.28f, 7, 0.5f);
                mbBunga.PrismaSilinder(p + Vector3.up * 0.16f, 0.16f, 0.12f, 0.12f, 6, 0.5f);
            }

            PasangMesh(altarGo.transform, "FountainHedgeRing", mbSemak.Simpan("Mesh_FountainHedgeRing"), mat.Foliage, false);
            PasangMesh(altarGo.transform, "FountainFlowers", mbBunga.Simpan("Mesh_FountainFlowers"), mat.FlowerGold, false);

            // Kristal Waktu Biru 3D Berfaset (Octahedron) melayang & berputar lembut di atas air mancur
            var mbKristal = new MeshBuilder();
            TambahOktahedron(mbKristal, Vector3.zero, 0.62f, 1.25f);
            GameObject kristalGo = PasangMesh(altarGo.transform, "PresentTimeCrystal3D", mbKristal.Simpan("Mesh_PresentCrystal3D"), mat.CrystalHdr, false);
            kristalGo.transform.localPosition = new Vector3(0f, 2.15f, 0f);
            var putar = kristalGo.AddComponent<DioramaBillboard3DView>();
            putar.AturPutaran(new Vector3(0f, 34f, 0f));
            var ayun = kristalGo.AddComponent<WorldIdleMotionView>();
            var soAyun = new SerializedObject(ayun);
            soAyun.FindProperty("amplitudoNapasSkala").floatValue = 0.03f;
            soAyun.FindProperty("amplitudoMelayangY").floatValue = 0.16f;
            soAyun.ApplyModifiedPropertiesWithoutUndo();

            // Cahaya 3D Cyan dari Kristal
            var lightGo = new GameObject("AltarPointLight3D");
            lightGo.transform.SetParent(altarGo.transform, false);
            lightGo.transform.localPosition = new Vector3(0f, 2.2f, 0f);
            var l3d = lightGo.AddComponent<Light>();
            l3d.type = LightType.Point;
            l3d.color = ClockworkDioramaPalette.CrystalCyanLight;
            l3d.intensity = 5.5f;
            l3d.range = 10.5f;

            // Tanda Tekan E menghadap kamera
            GameObject tanda = BuatTandaTekanE3D(altarGo.transform, "Press E: Crystal Altar", new Vector3(0f, 3.35f, 0f));
            var inter = AmbilAtauTambah<InteractableView>(altarGo);
            inter.Siapkan(JenisInteraksi.Altar, tanda);
            altarGo.SetActive(true);

            TambahTerlarang(terlarang, new Vector2(PosAltar3D.x, PosAltar3D.z), 10f, 10f);
        }

        private static void TambahOktahedron(MeshBuilder mb, Vector3 c, float r, float halfH)
        {
            Vector3 atas = c + Vector3.up * halfH;
            Vector3 bawah = c - Vector3.up * halfH;
            const int Sisi = 6;
            for (int i = 0; i < Sisi; i++)
            {
                float a0 = (i / (float)Sisi) * Mathf.PI * 2f;
                float a1 = ((i + 1) / (float)Sisi) * Mathf.PI * 2f;
                Vector3 p0 = c + new Vector3(Mathf.Cos(a0) * r, 0f, Mathf.Sin(a0) * r);
                Vector3 p1 = c + new Vector3(Mathf.Cos(a1) * r, 0f, Mathf.Sin(a1) * r);
                mb.Tri(p1, atas, p0, 0.5f);
                mb.Tri(p0, bawah, p1, 0.5f);
            }
        }

        // ==================== BANGUNAN 3D BERATAP SIRAP BIRU, AKADEMI, KINCIR, KONSERVATORI, LAPAK ====================

        private static void BangunSeluruhBangunanDistrik3D(Transform induk, PaketMaterial mat, List<Rect> terlarang)
        {
            // 1. GRAND CHRONOS ACADEMY PALACE di puncak Teras Utara (0, 2.20, 30.8) — terlihat megah dari Plaza Pusat!
            BangunGrandAcademy3D(induk, PosAcademy, mat, terlarang);

            // 2. KINCIR ANGIN CLOCKWORK 3D dengan baling-baling berputar di Tebing Barat Laut (-25.5, 2.50, 24.5)
            BangunWindmill3D(induk, PosWindmill, mat, terlarang);

            // 3. KUBAH KACA BOTANICAL PAVILION di tepi kanan Plaza Pusat (persis foto referensi!) & KONSERVATORI BESAR M4
            BangunKubahKaca3D(induk, "PlazaGlassPavilion_3D", new Vector3(11.8f, 0f, -1.2f), 2.75f, 3.1f, mat, terlarang);
            BangunKubahKaca3D(induk, "GrandBotanicalConservatory_M4", PosZonaM4 + new Vector3(0f, 0f, 2.4f), 4.1f, 4.4f, mat, terlarang);

            // 4. Bangunan Utama M1 (Clockmaker's Workshop), M2 (Village Bakery), M3 (Archive Library)
            GameObject workshop = BangunRumahGable3D(
                induk,
                "ClockmakerWorkshop_M1",
                PosZonaM1 + new Vector3(0f, 0f, 3.2f),
                new Vector3(5.6f, 3.2f, 4.4f),
                2.1f,
                0f,
                true,
                mat,
                terlarang);
            PasangRodaGigiBerputar(workshop.transform, new Vector3(0f, 4.0f, -2.32f), 0.72f, mat.Brass);

            BangunRumahGable3D(
                induk,
                "VillageBakery_EastMarket",
                new Vector3(36.2f, 0f, 13.0f),
                new Vector3(5.4f, 3.1f, 4.4f),
                2.0f,
                -15f,
                true,
                mat,
                terlarang);

            BangunRumahGable3D(
                induk,
                "ArchiveLibrary_M3",
                PosZonaM3 + new Vector3(0f, 0f, 3.2f),
                new Vector3(6.2f, 3.4f, 4.6f),
                2.2f,
                0f,
                true,
                mat,
                terlarang);

            // Air mancur batu di tengah Market Square M2 & lokomotif di Steam Depot
            BangunKolamAirMancurKecil3D(induk, "MarketFountain_M2", PosZonaM2 + new Vector3(0f, 0f, 1.8f), mat, terlarang);
            BangunStasiunKeretaUap3D(induk, PosDepot + new Vector3(-1.0f, 0f, 2.5f), mat, terlarang);

            // 5. Rumah-rumah Cottage penduduk berjendela hangat yang membingkai Plaza Pusat & jalanan kota
            (string nama, Vector3 pos, Vector3 ukuran, float yaw)[] daftarRumah =
            {
                ("Cottage_PlazaWestFront", new Vector3(-11.4f, 0f, -1.8f), new Vector3(4.8f, 2.9f, 4.2f), 12f),
                ("Cottage_PlazaWestUpper", new Vector3(-9.8f, 0f, 7.6f), new Vector3(4.5f, 3.0f, 4.0f), 6f),
                ("Cottage_PlazaEastUpper", new Vector3(12.2f, 0f, 9.2f), new Vector3(4.6f, 3.0f, 4.0f), -10f),
                ("Cottage_ArtisanNorth", new Vector3(-37.8f, 0f, 11.2f), new Vector3(4.8f, 2.9f, 4.0f), 8f),
                ("Cottage_ArtisanSouth", new Vector3(-24.0f, 0f, -1.2f), new Vector3(4.5f, 2.8f, 3.9f), -8f),
                ("Cottage_AcademyEast", new Vector3(15.0f, 2.20f, 26.8f), new Vector3(5.2f, 3.2f, 4.2f), -12f),
                ("Cottage_MarketSouth", new Vector3(21.5f, 0f, -0.5f), new Vector3(4.6f, 2.9f, 4.0f), 10f),
                ("Cottage_CanalSouth", new Vector3(11.5f, 0f, -19.5f), new Vector3(4.8f, 2.9f, 4.0f), -6f)
            };

            foreach (var (nama, pos, ukuran, yaw) in daftarRumah)
            {
                BangunRumahGable3D(induk, nama, pos, ukuran, 1.85f, yaw, true, mat, terlarang);
            }

            // 6. Lapak-lapak Pasar Beratap Kain Merah-Putih 3D
            (string nama, Vector3 pos, float yaw)[] daftarLapak =
            {
                ("MarketStall3D_PlazaLeft", new Vector3(-8.0f, 0f, -2.4f), 8f),
                ("MarketStall3D_PlazaRight1", new Vector3(7.6f, 0f, 7.6f), -6f),
                ("MarketStall3D_PlazaRight2", new Vector3(11.2f, 0f, 7.2f), -12f),
                ("MarketStall3D_East1", new Vector3(23.5f, 0f, 11.8f), 0f),
                ("MarketStall3D_East2", new Vector3(28.2f, 0f, 12.4f), 0f),
                ("MarketStall3D_East3", new Vector3(36.0f, 0f, 4.8f), -25f)
            };

            foreach (var (nama, pos, yaw) in daftarLapak)
            {
                BangunLapakPasar3D(induk, nama, pos, yaw, mat, terlarang);
            }
        }

        private static GameObject BangunRumahGable3D(
            Transform induk,
            string nama,
            Vector3 posisi,
            Vector3 ukuranBadan,
            float tinggiAtap,
            float rotasiY,
            bool denganCerobong,
            PaketMaterial mat,
            List<Rect> terlarang)
        {
            var akar = new GameObject(nama).transform;
            akar.SetParent(induk, false);
            akar.localPosition = posisi;
            akar.localRotation = Quaternion.Euler(0f, rotasiY, 0f);

            float w = ukuranBadan.x;
            float h = ukuranBadan.y;
            float d = ukuranBadan.z;
            float hFondasi = 0.58f;

            var mbBatu = new MeshBuilder();
            var mbPlaster = new MeshBuilder();
            var mbKayu = new MeshBuilder();
            var mbAtap = new MeshBuilder();
            var mbJendela = new MeshBuilder();

            // Fondasi batu & anak tangga pintu depan (-Z menghadap ke selatan / kamera!)
            mbBatu.Box(new Vector3(0f, hFondasi * 0.5f, 0f), new Vector3(w + 0.24f, hFondasi, d + 0.24f), 0.45f);
            mbBatu.Box(new Vector3(0f, 0.16f, -d * 0.5f - 0.32f), new Vector3(1.45f, 0.32f, 0.65f), 0.5f);
            if (denganCerobong)
            {
                mbBatu.Box(new Vector3(w * 0.34f, hFondasi + h + tinggiAtap * 0.45f, 0.15f), new Vector3(0.75f, tinggiAtap + 1.1f, 0.75f), 0.48f);
            }

            // Dinding plester krem + segitiga gable depan & belakang
            float yDindingBawah = hFondasi;
            float yDindingAtas = hFondasi + h;
            float yPuncak = yDindingAtas + tinggiAtap;
            mbPlaster.Box(new Vector3(0f, yDindingBawah + h * 0.5f, 0f), new Vector3(w, h, d), 0.36f);

            float hw = w * 0.5f;
            float hd = d * 0.5f;
            mbPlaster.Tri(new Vector3(-hw, yDindingAtas, -hd), new Vector3(0f, yPuncak, -hd), new Vector3(hw, yDindingAtas, -hd), 0.36f);
            mbPlaster.Tri(new Vector3(hw, yDindingAtas, hd), new Vector3(0f, yPuncak, hd), new Vector3(-hw, yDindingAtas, hd), 0.36f);

            // Rangka balok kayu ek gelap (tiang sudut, sabuk horizontal, pintu depan, bingkai atap)
            foreach (float sx in new[] { -1f, 1f })
            {
                foreach (float sz in new[] { -1f, 1f })
                {
                    mbKayu.Box(new Vector3(sx * hw, yDindingBawah + h * 0.5f, sz * hd), new Vector3(0.22f, h + 0.05f, 0.22f), 0.5f);
                }
            }

            mbKayu.Box(new Vector3(0f, yDindingAtas, 0f), new Vector3(w + 0.18f, 0.20f, d + 0.18f), 0.5f);
            // Pintu kayu depan
            mbKayu.Box(new Vector3(0f, yDindingBawah + 0.95f, -hd - 0.06f), new Vector3(1.12f, 1.90f, 0.14f), 0.5f);
            // Balok bubungan puncak atap
            mbKayu.Box(new Vector3(0f, yPuncak + 0.06f, 0f), new Vector3(0.24f, 0.24f, d + 0.85f), 0.5f);

            // Atap sirap biru miring kiri & kanan dengan tritisan (overhang 0.42m)
            float ovX = 0.44f;
            float ovZ = 0.42f;
            float dropY = (tinggiAtap / hw) * ovX;
            Vector3 pPeakF = new Vector3(0f, yPuncak + 0.08f, -hd - ovZ);
            Vector3 pPeakB = new Vector3(0f, yPuncak + 0.08f, hd + ovZ);
            Vector3 pLeftF = new Vector3(-hw - ovX, yDindingAtas - dropY + 0.08f, -hd - ovZ);
            Vector3 pLeftB = new Vector3(-hw - ovX, yDindingAtas - dropY + 0.08f, hd + ovZ);
            Vector3 pRightF = new Vector3(hw + ovX, yDindingAtas - dropY + 0.08f, -hd - ovZ);
            Vector3 pRightB = new Vector3(hw + ovX, yDindingAtas - dropY + 0.08f, hd + ovZ);

            // Sisi atap kiri & kanan + ketebalan tepi bawah
            TambahLembarAtapTebal(mbAtap, pLeftF, pPeakF, pPeakB, pLeftB, 0.16f, 0.38f);
            TambahLembarAtapTebal(mbAtap, pPeakF, pRightF, pRightB, pPeakB, 0.16f, 0.38f);

            var mbBunga = new MeshBuilder();
            // Jendela kaca hangat beremisi HDR di depan (-Z) kiri-kanan pintu, loteng gable, dan dinding samping
            float wWin = 0.90f, hWin = 1.10f;
            if (w >= 4.2f)
            {
                Vector3 pWinL = new Vector3(-w * 0.30f, yDindingBawah + h * 0.52f, -hd - 0.09f);
                Vector3 pWinR = new Vector3(w * 0.30f, yDindingBawah + h * 0.52f, -hd - 0.09f);
                TambahPanelJendela(mbJendela, pWinL, wWin, hWin, Vector3.back);
                TambahPanelJendela(mbJendela, pWinR, wWin, hWin, Vector3.back);
                // Bingkai kayu di belakang kaca jendela + kotak bunga mekar di bawah jendela depan
                mbKayu.Box(new Vector3(-w * 0.30f, yDindingBawah + h * 0.52f, -hd - 0.04f), new Vector3(wWin + 0.18f, hWin + 0.18f, 0.07f), 0.5f);
                mbKayu.Box(new Vector3(w * 0.30f, yDindingBawah + h * 0.52f, -hd - 0.04f), new Vector3(wWin + 0.18f, hWin + 0.18f, 0.07f), 0.5f);
                mbKayu.Box(new Vector3(-w * 0.30f, yDindingBawah + h * 0.52f - 0.66f, -hd - 0.18f), new Vector3(1.04f, 0.22f, 0.32f), 0.5f);
                mbKayu.Box(new Vector3(w * 0.30f, yDindingBawah + h * 0.52f - 0.66f, -hd - 0.18f), new Vector3(1.04f, 0.22f, 0.32f), 0.5f);
                mbBunga.PrismaSilinder(new Vector3(-w * 0.30f, yDindingBawah + h * 0.52f - 0.53f, -hd - 0.18f), 0.36f, 0.26f, 0.16f, 7, 0.5f);
                mbBunga.PrismaSilinder(new Vector3(w * 0.30f, yDindingBawah + h * 0.52f - 0.53f, -hd - 0.18f), 0.36f, 0.26f, 0.16f, 7, 0.5f);
            }

            Vector3 pWinAttic = new Vector3(0f, yDindingAtas + tinggiAtap * 0.42f, -hd - 0.09f);
            TambahPanelJendela(mbJendela, pWinAttic, 0.74f, 0.80f, Vector3.back);
            mbKayu.Box(new Vector3(0f, yDindingAtas + tinggiAtap * 0.42f, -hd - 0.04f), new Vector3(0.92f, 0.98f, 0.07f), 0.5f);
            TambahPanelJendela(mbJendela, new Vector3(-hw - 0.05f, yDindingBawah + h * 0.52f, 0f), wWin, hWin, Vector3.left);
            TambahPanelJendela(mbJendela, new Vector3(hw + 0.05f, yDindingBawah + h * 0.52f, 0f), wWin, hWin, Vector3.right);

            PasangMesh(akar, nama + "_Stone", mbBatu.Simpan("Mesh_" + nama + "_Stone"), mat.Stone, false);
            PasangMesh(akar, nama + "_Plaster", mbPlaster.Simpan("Mesh_" + nama + "_Plaster"), mat.Plaster, false);
            PasangMesh(akar, nama + "_Oak", mbKayu.Simpan("Mesh_" + nama + "_Oak"), mat.Oak, false);
            PasangMesh(akar, nama + "_SlateRoof", mbAtap.Simpan("Mesh_" + nama + "_Roof"), mat.SlateRoof, false);
            PasangMesh(akar, nama + "_Windows", mbJendela.Simpan("Mesh_" + nama + "_Win"), mat.WindowHdr, false);
            if (mbBunga.V.Count > 0)
            {
                PasangMesh(akar, nama + "_WindowFlowers", mbBunga.Simpan("Mesh_" + nama + "_Flw"), mat.FlowerPink, false);
            }

            var col = akar.gameObject.AddComponent<BoxCollider>();
            col.center = new Vector3(0f, (hFondasi + h) * 0.5f, 0f);
            col.size = new Vector3(w + 0.35f, hFondasi + h + 1f, d + 0.45f);

            Vector3 posDunia = akar.position;
            TambahTerlarang(terlarang, new Vector2(posDunia.x, posDunia.z), w + 3.5f, d + 3.8f);
            return akar.gameObject;
        }

        private static void BangunGrandAcademy3D(Transform induk, Vector3 posisi, PaketMaterial mat, List<Rect> terlarang)
        {
            var akar = new GameObject("GrandChronosAcademy_3D").transform;
            akar.SetParent(induk, false);
            akar.position = posisi;

            // Sayap Tengah Agung + Sayap Barat & Timur
            BangunRumahGable3D(akar, "Academy_CenterHall", Vector3.zero, new Vector3(9.4f, 6.2f, 6.4f), 3.1f, 0f, false, mat, terlarang);
            BangunRumahGable3D(akar, "Academy_WestWing", new Vector3(-7.6f, 0f, 0.4f), new Vector3(6.4f, 4.8f, 5.4f), 2.3f, 0f, true, mat, terlarang);
            BangunRumahGable3D(akar, "Academy_EastWing", new Vector3(7.6f, 0f, 0.4f), new Vector3(6.4f, 4.8f, 5.4f), 2.3f, 0f, true, mat, terlarang);

            // Dua Menara Turret Segi-Delapan Kembar beratap kerucut sirap biru & puncak emas (persis kastil Akademi di foto referensi!)
            var mbMenaraBatu = new MeshBuilder();
            var mbMenaraAtap = new MeshBuilder();
            var mbEmas = new MeshBuilder();
            var mbPanji = new MeshBuilder();

            foreach (float sx in new[] { -1f, 1f })
            {
                Vector3 pTurret = new Vector3(sx * 5.2f, 0f, -3.1f);
                mbMenaraBatu.PrismaSilinder(pTurret, 1.65f, 1.55f, 7.2f, 8, 0.42f);
                mbMenaraAtap.PrismaSilinder(pTurret + Vector3.up * 7.1f, 1.95f, 0.0f, 3.6f, 8, 0.42f);
                mbEmas.PrismaSilinder(pTurret + Vector3.up * 10.6f, 0.14f, 0.02f, 1.1f, 6, 0.5f);

                // Panji biru kerajaan vertikal mengapit pintu utama Akademi (tanpa menutupi jendela)
                mbPanji.Box(new Vector3(sx * 1.48f, 3.8f, -3.32f), new Vector3(0.62f, 3.1f, 0.08f), 0.5f);
            }

            // Bingkai jam emas raksasa di gable tengah Akademi
            mbEmas.PrismaSilinder(new Vector3(0f, 7.35f, -3.30f), 1.35f, 1.35f, 0.18f, 16, 0.5f);

            PasangMesh(akar, "Academy_TurretStone", mbMenaraBatu.Simpan("Mesh_AcademyTurretStone"), mat.Stone, true);
            PasangMesh(akar, "Academy_TurretSpire", mbMenaraAtap.Simpan("Mesh_AcademyTurretSpire"), mat.SlateRoof, false);

            // Putar piringan jam menghadap depan (-Z)
            var mbJam = new MeshBuilder();
            mbJam.Box(Vector3.zero, new Vector3(2.2f, 2.2f, 0.16f), 0.5f);
            PasangMesh(akar, "Academy_TurretFinials", mbEmas.Simpan("Mesh_AcademyFinials"), mat.Brass, false);
            PasangMesh(akar, "Academy_RoyalBanners", mbPanji.Simpan("Mesh_AcademyBanners"), mat.BannerBlue, false);
            PasangRodaGigiBerputar(akar, new Vector3(0f, 7.4f, -3.36f), 1.25f, mat.Brass);

            TambahTerlarang(terlarang, new Vector2(posisi.x, posisi.z), 26f, 12f);
        }

        private static void BangunWindmill3D(Transform induk, Vector3 posisi, PaketMaterial mat, List<Rect> terlarang)
        {
            var akar = new GameObject("ClockworkWindmill_3D").transform;
            akar.SetParent(induk, false);
            akar.position = posisi;

            var mbMenara = new MeshBuilder();
            mbMenara.PrismaSilinder(Vector3.zero, 2.2f, 1.55f, 5.6f, 12, 0.38f);
            PasangMesh(akar, "Windmill_StoneTower", mbMenara.Simpan("Mesh_WindmillTower"), mat.Stone, true);

            var mbAtap = new MeshBuilder();
            mbAtap.PrismaSilinder(new Vector3(0f, 5.5f, 0f), 1.88f, 0.0f, 2.5f, 12, 0.40f);
            PasangMesh(akar, "Windmill_Roof", mbAtap.Simpan("Mesh_WindmillRoof"), mat.SlateRoof, false);

            // 4 Baling-baling kayu & layar kain krem berputar nyata di depan menara (-Z)
            var poros = new GameObject("WindmillSails_Rotor").transform;
            poros.SetParent(akar, false);
            poros.localPosition = new Vector3(0f, 5.1f, -1.78f);

            var mbKayuBaling = new MeshBuilder();
            var mbLayarBaling = new MeshBuilder();
            mbKayuBaling.Box(Vector3.zero, new Vector3(0.45f, 0.45f, 0.65f), 0.5f, true);
            for (int i = 0; i < 4; i++)
            {
                float sudut = i * 90f * Mathf.Deg2Rad;
                Vector3 arah = new Vector3(Mathf.Cos(sudut), Mathf.Sin(sudut), 0f);
                Vector3 tegak = new Vector3(-arah.y, arah.x, 0f);

                Vector3 p0 = arah * 0.3f;
                Vector3 p1 = arah * 3.8f;
                mbKayuBaling.Quad(p0 - tegak * 0.08f, p1 - tegak * 0.08f, p1 + tegak * 0.08f, p0 + tegak * 0.08f, 0.5f);

                Vector3 s0 = arah * 0.85f + tegak * 0.10f;
                Vector3 s1 = arah * 3.65f + tegak * 0.10f;
                Vector3 s2 = arah * 3.65f + tegak * 0.72f;
                Vector3 s3 = arah * 0.85f + tegak * 0.72f;
                mbLayarBaling.Quad(s0, s1, s2, s3, 0.5f);
                mbLayarBaling.Quad(s3, s2, s1, s0, 0.5f);
            }

            PasangMesh(poros, "Sails_Spars", mbKayuBaling.Simpan("Mesh_WindmillSpars"), mat.Oak, false);
            PasangMesh(poros, "Sails_Canvas", mbLayarBaling.Simpan("Mesh_WindmillCanvas"), mat.Plaster, false);
            var rotor = poros.gameObject.AddComponent<DioramaBillboard3DView>();
            rotor.AturPutaran(new Vector3(0f, 0f, -20f));

            TambahTerlarang(terlarang, new Vector2(posisi.x, posisi.z), 10f, 10f);
        }

        private static void BangunKubahKaca3D(
            Transform induk,
            string nama,
            Vector3 posisi,
            float radius,
            float tinggiDinding,
            PaketMaterial mat,
            List<Rect> terlarang)
        {
            var akar = new GameObject(nama).transform;
            akar.SetParent(induk, false);
            akar.position = posisi;

            const int Sisi = 10;
            var mbBatu = new MeshBuilder();
            var mbKuningan = new MeshBuilder();
            var mbKaca = new MeshBuilder();

            mbBatu.PrismaSilinder(Vector3.zero, radius + 0.18f, radius + 0.14f, 0.65f, Sisi, 0.42f);
            mbKaca.PrismaSilinder(new Vector3(0f, 0.65f, 0f), radius, radius * 0.96f, tinggiDinding, Sisi, 0.35f, false);
            // Kubah kaca bertingkat
            mbKaca.PrismaSilinder(new Vector3(0f, 0.65f + tinggiDinding, 0f), radius * 0.96f, radius * 0.52f, radius * 0.52f, Sisi, 0.35f, false);
            mbKaca.PrismaSilinder(new Vector3(0f, 0.65f + tinggiDinding + radius * 0.52f, 0f), radius * 0.52f, 0.05f, radius * 0.32f, Sisi, 0.35f, true);

            // Tulang rusuk kuningan di tiap sudut & cincin sabuk
            for (int i = 0; i < Sisi; i++)
            {
                float a = (i / (float)Sisi) * Mathf.PI * 2f;
                Vector3 dir = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a));
                mbKuningan.Box(dir * radius + Vector3.up * (0.65f + tinggiDinding * 0.5f), new Vector3(0.14f, tinggiDinding, 0.14f), 0.5f);
            }

            mbKuningan.PrismaSilinder(new Vector3(0f, 0.65f + tinggiDinding, 0f), radius + 0.08f, radius + 0.08f, 0.16f, Sisi, 0.5f);

            PasangMesh(akar, nama + "_Base", mbBatu.Simpan("Mesh_" + nama + "_Base"), mat.Stone, false);
            PasangMesh(akar, nama + "_Brass", mbKuningan.Simpan("Mesh_" + nama + "_Brass"), mat.Brass, false);
            PasangMesh(akar, nama + "_Glass", mbKaca.Simpan("Mesh_" + nama + "_Glass"), mat.Glass, false);

            var cahaya = new GameObject("ConservatoryWarmGlow").AddComponent<Light>();
            cahaya.transform.SetParent(akar, false);
            cahaya.transform.localPosition = new Vector3(0f, 1.8f, 0f);
            cahaya.type = LightType.Point;
            cahaya.color = ClockworkDioramaPalette.LanternAmberLight;
            cahaya.intensity = 3.8f;
            cahaya.range = radius * 2.8f;

            var col = akar.gameObject.AddComponent<SphereCollider>();
            col.center = new Vector3(0f, 1.6f, 0f);
            col.radius = radius + 0.15f;

            TambahTerlarang(terlarang, new Vector2(posisi.x, posisi.z), radius * 2.8f, radius * 2.8f);
        }

        private static void BangunLapakPasar3D(
            Transform induk,
            string nama,
            Vector3 posisi,
            float rotasiY,
            PaketMaterial mat,
            List<Rect> terlarang)
        {
            var akar = new GameObject(nama).transform;
            akar.SetParent(induk, false);
            akar.localPosition = posisi;
            akar.localRotation = Quaternion.Euler(0f, rotasiY, 0f);

            var mbKayu = new MeshBuilder();
            var mbKain = new MeshBuilder();
            var mbIsi = new MeshBuilder();

            // Meja konter & 4 tiang kayu
            mbKayu.Box(new Vector3(0f, 0.52f, -0.35f), new Vector3(2.9f, 1.04f, 1.05f), 0.5f);
            mbKayu.Box(new Vector3(-1.35f, 1.35f, -0.82f), new Vector3(0.16f, 2.7f, 0.16f), 0.5f);
            mbKayu.Box(new Vector3(1.35f, 1.35f, -0.82f), new Vector3(0.16f, 2.7f, 0.16f), 0.5f);
            mbKayu.Box(new Vector3(-1.35f, 1.55f, 0.82f), new Vector3(0.16f, 3.1f, 0.16f), 0.5f);
            mbKayu.Box(new Vector3(1.35f, 1.55f, 0.82f), new Vector3(0.16f, 3.1f, 0.16f), 0.5f);
            // Peti barang di samping
            mbKayu.Box(new Vector3(1.78f, 0.35f, -0.2f), new Vector3(0.68f, 0.7f, 0.68f), 0.5f);

            // Kanopi kain bergaris merah-putih miring ke depan
            TambahLembarAtapTebal(
                mbKain,
                new Vector3(-1.58f, 2.38f, -1.12f),
                new Vector3(-1.58f, 3.05f, 0.98f),
                new Vector3(1.58f, 3.05f, 0.98f),
                new Vector3(1.58f, 2.38f, -1.12f),
                0.09f,
                0.42f);

            // Keranjang roti/buah di atas meja
            mbIsi.PrismaSilinder(new Vector3(-0.75f, 1.04f, -0.35f), 0.34f, 0.28f, 0.24f, 8, 0.5f);
            mbIsi.PrismaSilinder(new Vector3(0.05f, 1.04f, -0.35f), 0.34f, 0.28f, 0.24f, 8, 0.5f);
            mbIsi.PrismaSilinder(new Vector3(0.82f, 1.04f, -0.35f), 0.34f, 0.28f, 0.24f, 8, 0.5f);

            PasangMesh(akar, nama + "_Wood", mbKayu.Simpan("Mesh_" + nama + "_Wood"), mat.Oak, false);
            PasangMesh(akar, nama + "_Awning", mbKain.Simpan("Mesh_" + nama + "_Awning"), mat.Awning, false);
            PasangMesh(akar, nama + "_Goods", mbIsi.Simpan("Mesh_" + nama + "_Goods"), mat.FlowerGold, false);

            var col = akar.gameObject.AddComponent<BoxCollider>();
            col.center = new Vector3(0f, 1.2f, 0f);
            col.size = new Vector3(3.3f, 2.4f, 2.1f);

            TambahTerlarang(terlarang, new Vector2(posisi.x, posisi.z), 5.2f, 4.4f);
        }

        private static void BangunKolamAirMancurKecil3D(Transform induk, string nama, Vector3 posisi, PaketMaterial mat, List<Rect> terlarang)
        {
            var akar = new GameObject(nama).transform;
            akar.SetParent(induk, false);
            akar.position = posisi;

            var mb = new MeshBuilder();
            mb.PrismaSilinder(Vector3.zero, 1.9f, 1.9f, 0.52f, 12, 0.42f);
            mb.PrismaSilinder(new Vector3(0f, 0.5f, 0f), 0.45f, 0.35f, 1.15f, 10, 0.45f);
            mb.PrismaSilinder(new Vector3(0f, 1.55f, 0f), 0.85f, 0.72f, 0.22f, 10, 0.45f);
            PasangMesh(akar, nama + "_Stone", mb.Simpan("Mesh_" + nama + "_Stone"), mat.Stone, false);

            var mbAir = new MeshBuilder();
            mbAir.PrismaSilinder(new Vector3(0f, 0.46f, 0f), 1.68f, 1.68f, 0.05f, 12, 0.4f);
            PasangMesh(akar, nama + "_Water", mbAir.Simpan("Mesh_" + nama + "_Water"), mat.Water, false);

            var col = akar.gameObject.AddComponent<SphereCollider>();
            col.center = new Vector3(0f, 0.8f, 0f);
            col.radius = 1.95f;
            TambahTerlarang(terlarang, new Vector2(posisi.x, posisi.z), 5.5f, 5.5f);
        }

        private static void BangunStasiunKeretaUap3D(Transform induk, Vector3 posisi, PaketMaterial mat, List<Rect> terlarang)
        {
            var akar = new GameObject("SteamTrainDepot_3D").transform;
            akar.SetParent(induk, false);
            akar.position = posisi;

            var mbBatu = new MeshBuilder();
            mbBatu.Box(new Vector3(0f, 0.22f, 0f), new Vector3(9.5f, 0.44f, 4.2f), 0.4f);
            PasangMesh(akar, "Depot_Platform", mbBatu.Simpan("Mesh_DepotPlatform"), mat.Stone, true);

            // Lokomotif uap bergaya diorama
            var mbBesi = new MeshBuilder();
            var mbEmas = new MeshBuilder();
            mbBesi.Box(new Vector3(0f, 1.05f, -2.6f), new Vector3(5.6f, 0.45f, 1.7f), 0.5f);
            mbBesi.Box(new Vector3(1.65f, 2.05f, -2.6f), new Vector3(1.9f, 1.75f, 1.65f), 0.5f);
            mbBesi.PrismaSilinder(new Vector3(-1.8f, 2.2f, -2.6f), 0.32f, 0.44f, 0.95f, 10, 0.5f);
            mbEmas.Box(new Vector3(-0.6f, 1.72f, -2.6f), new Vector3(2.5f, 1.05f, 1.25f), 0.5f);

            PasangMesh(akar, "Locomotive_Iron", mbBesi.Simpan("Mesh_LocoIron"), mat.Iron, true);
            PasangMesh(akar, "Locomotive_Brass", mbEmas.Simpan("Mesh_LocoBrass"), mat.Brass, false);

            TambahTerlarang(terlarang, new Vector2(posisi.x, posisi.z - 1f), 12f, 9f);
        }

        private static void PasangRodaGigiBerputar(Transform induk, Vector3 posisiLokal, float radius, Material matBrass)
        {
            var go = new GameObject("SpinningClockGear").transform;
            go.SetParent(induk, false);
            go.localPosition = posisiLokal;

            var mb = new MeshBuilder();
            mb.Box(Vector3.zero, new Vector3(radius * 1.4f, radius * 0.26f, 0.14f), 0.5f, true);
            mb.Box(Vector3.zero, new Vector3(radius * 0.26f, radius * 1.4f, 0.14f), 0.5f, true);
            for (int i = 0; i < 8; i++)
            {
                float a = (i / 8f) * Mathf.PI * 2f;
                Vector3 p = new Vector3(Mathf.Cos(a) * radius, Mathf.Sin(a) * radius, 0f);
                mb.Box(p, new Vector3(radius * 0.34f, radius * 0.34f, 0.16f), 0.5f, true);
            }

            PasangMesh(go, "GearMesh", mb.Simpan("Mesh_ClockGear_" + Mathf.RoundToInt(radius * 100f)), matBrass, false);
            var putar = go.gameObject.AddComponent<DioramaBillboard3DView>();
            putar.AturPutaran(new Vector3(0f, 0f, -28f));
        }

        private static void TambahLembarAtapTebal(MeshBuilder mb, Vector3 a, Vector3 b, Vector3 c, Vector3 d, float tebal, float skalaUv)
        {
            Vector3 turunan = Vector3.down * tebal;
            mb.Quad(a, b, c, d, skalaUv);
            mb.Quad(d + turunan, c + turunan, b + turunan, a + turunan, skalaUv);
            mb.Quad(a + turunan, a, d, d + turunan, skalaUv);
            mb.Quad(b + turunan, b, a, a + turunan, skalaUv);
            mb.Quad(c + turunan, c, b, b + turunan, skalaUv);
            mb.Quad(d + turunan, d, c, c + turunan, skalaUv);
        }

        private static void TambahPanelJendela(MeshBuilder mb, Vector3 pusat, float lebar, float tinggi, Vector3 arahLuar)
        {
            Vector3 kanan = Vector3.Cross(arahLuar, Vector3.up).normalized * (lebar * 0.5f);
            Vector3 atas = Vector3.up * (tinggi * 0.5f);
            Vector3 a = pusat - kanan - atas;
            Vector3 b = pusat - kanan + atas;
            Vector3 c = pusat + kanan + atas;
            Vector3 d = pusat + kanan - atas;
            mb.QuadCustomUv(a, b, c, d, Vector2.zero, Vector2.up, Vector2.one, Vector2.right);
        }

        // ==================== KONVERSI 4 ZONA ANOMALI, PETUNJUK, & NPC KE 3D ====================

        private static void KonversiEmpatZonaAnomaliKe3D(PaketMaterial mat)
        {
            (string namaZona, Vector3 posZona, string p1, string p2, string npc)[] daftar =
            {
                ("Zona_PRESENT_M1", PosZonaM1, "Petunjuk_Papan", "Petunjuk_Lonceng", "NPC_MasterHendra"),
                ("Zona_PRESENT_M2", PosZonaM2, "Petunjuk_Papan_M2", "Petunjuk_Lonceng_M2", "NPC_MasterHendra_M2"),
                ("Zona_PRESENT_M3", PosZonaM3, "Petunjuk_Papan_M3", "Petunjuk_Lonceng_M3", "NPC_MasterHendra_M3"),
                ("Zona_PRESENT_M4", PosZonaM4, "Petunjuk_Papan_M4", "Petunjuk_Lonceng_M4", "NPC_MasterHendra_M4")
            };

            var mbCincin = new MeshBuilder();
            for (int i = 0; i < 16; i++)
            {
                float a0 = (i / 16f) * Mathf.PI * 2f;
                float a1 = ((i + 1) / 16f) * Mathf.PI * 2f;
                Vector3 d0 = new Vector3(Mathf.Cos(a0), 0f, Mathf.Sin(a0));
                Vector3 d1 = new Vector3(Mathf.Cos(a1), 0f, Mathf.Sin(a1));
                mbCincin.Quad(d1 * 4.4f, d1 * 4.75f, d0 * 4.75f, d0 * 4.4f, 0.5f);
            }

            Mesh meshAura = mbCincin.Simpan("Mesh_AnomalyZoneAuraRing3D");

            foreach (var (namaZona, posZona, p1, p2, npc) in daftar)
            {
                GameObject zGo = GameObject.Find(namaZona);
                if (zGo != null)
                {
                    zGo.transform.position = posZona;

                    // Matikan sprite pelataran/monumen 2D lama agar digantikan bangunan 3D nyata + cincin aura 3D + lampu 3D
                    foreach (string sub2D in new[] { "BingkaiPelataran", "MonumenZona", "LampuZona" })
                    {
                        Transform tSub = zGo.transform.Find(sub2D);
                        if (tSub != null) tSub.gameObject.SetActive(false);
                    }

                    Transform lamaAura = zGo.transform.Find("AuraCincin3D");
                    if (lamaAura != null) Object.DestroyImmediate(lamaAura.gameObject);
                    GameObject auraGo = PasangMesh(zGo.transform, "AuraCincin3D", meshAura, mat.AnomalyHdr, false);
                    auraGo.transform.localPosition = new Vector3(0f, 0.06f, 0f);
                    auraGo.GetComponent<MeshRenderer>().shadowCastingMode = ShadowCastingMode.Off;

                    Transform lamaLampu3D = zGo.transform.Find("LampuZona3D");
                    if (lamaLampu3D != null) Object.DestroyImmediate(lamaLampu3D.gameObject);
                    var lampuGo = new GameObject("LampuZona3D");
                    lampuGo.transform.SetParent(zGo.transform, false);
                    lampuGo.transform.localPosition = new Vector3(0f, 2.5f, -1.6f);
                    var l3d = lampuGo.AddComponent<Light>();
                    l3d.type = LightType.Point;
                    l3d.color = ClockworkDioramaPalette.AnomalyPurpleLight;
                    l3d.intensity = 2.35f;
                    l3d.range = 8.5f;

                    var zv = zGo.GetComponent<ZonaAnomaliView>();
                    if (zv != null)
                    {
                        var soZ = new SerializedObject(zv);
                        soZ.FindProperty("modeVisualHD").boolValue = true;
                        soZ.FindProperty("lampuZona3D").objectReferenceValue = l3d;
                        soZ.FindProperty("cincinAura3D").objectReferenceValue = auraGo.GetComponent<Renderer>();
                        soZ.ApplyModifiedPropertiesWithoutUndo();
                    }
                }

                SiapkanObjekInteraksi25D(GameObject.Find(p1), posZona + new Vector3(-3.3f, 0f, -0.6f), mat.SpriteLit);
                SiapkanObjekInteraksi25D(GameObject.Find(p2), posZona + new Vector3(-1.4f, 0f, -2.2f), mat.SpriteLit);
                SiapkanObjekInteraksi25D(GameObject.Find(npc), posZona + new Vector3(2.8f, 0f, -1.2f), mat.SpriteLit);
            }
        }

        private static void SiapkanObjekInteraksi25D(GameObject go, Vector3 posisi3D, Material matSpriteLit)
        {
            if (go == null) return;
            go.transform.position = posisi3D;
            go.transform.rotation = Quaternion.identity;

            foreach (Rigidbody2D rb2 in go.GetComponents<Rigidbody2D>())
            {
                Object.DestroyImmediate(rb2);
            }

            foreach (Collider2D c2 in go.GetComponents<Collider2D>())
            {
                Object.DestroyImmediate(c2);
            }

            var col = AmbilAtauTambah<BoxCollider>(go);
            col.center = new Vector3(0f, 0.85f, 0f);
            col.size = new Vector3(1.05f, 1.7f, 1.05f);

            var bb = AmbilAtauTambah<DioramaBillboard3DView>(go);
            bb.AturBillboard(false);

            Transform bayangan = go.transform.Find("Shadow");
            if (bayangan != null)
            {
                // Bayangan 3D nyata kini dilempar langsung oleh ShadowCaster shader HD2DSpriteLit!
                bayangan.gameObject.SetActive(false);
            }

            Transform gambar = go.transform.Find("Gambar");
            if (gambar != null)
            {
                var ysort = gambar.GetComponent<YSortOrderView>();
                if (ysort != null) Object.DestroyImmediate(ysort);

                var sr = gambar.GetComponent<SpriteRenderer>();
                if (sr != null)
                {
                    sr.sharedMaterial = matSpriteLit;
                    sr.shadowCastingMode = ShadowCastingMode.TwoSided;
                    sr.receiveShadows = true;
                }
            }

            Transform tekanE = go.transform.Find("TekanE");
            if (tekanE != null)
            {
                tekanE.localPosition = new Vector3(0f, 2.48f, -0.08f);
            }

            Transform namaObj = go.transform.Find("NamaObjek");
            if (namaObj != null)
            {
                namaObj.localPosition = new Vector3(0f, 0.08f, -0.42f);
            }
        }

        // ==================== LENTERA JALAN BERPANJI BIRU 3D, BANGKU 3D, & PAGAR KAYU 3D ====================

        private static void BangunLenteraBangkuDanPagar3D(Transform induk, PaketMaterial mat, List<Rect> terlarang)
        {
            // Buat mesh bersama untuk Lentera Jalan Berpanji, Bangku Taman, dan Pagar Kayu 3D
            var mbTiang = new MeshBuilder();
            mbTiang.PrismaSilinder(Vector3.zero, 0.22f, 0.15f, 0.55f, 8, 0.5f);
            mbTiang.PrismaSilinder(new Vector3(0f, 0.55f, 0f), 0.09f, 0.07f, 2.35f, 8, 0.5f);
            mbTiang.Box(new Vector3(0.32f, 2.45f, 0f), new Vector3(0.65f, 0.08f, 0.08f), 0.5f, true);
            mbTiang.PrismaSilinder(new Vector3(0f, 3.22f, 0f), 0.30f, 0.03f, 0.28f, 6, 0.5f);
            Mesh meshTiang = mbTiang.Simpan("Mesh_StreetlampPost3D");

            var mbKacaLampu = new MeshBuilder();
            mbKacaLampu.PrismaSilinder(new Vector3(0f, 2.86f, 0f), 0.16f, 0.22f, 0.38f, 6, 0.5f);
            Mesh meshBohlam = mbKacaLampu.Simpan("Mesh_StreetlampBulb3D");

            var mbPanji = new MeshBuilder();
            mbPanji.Box(new Vector3(0.36f, 1.92f, 0f), new Vector3(0.50f, 1.02f, 0.04f), 0.5f, true);
            Mesh meshPanji = mbPanji.Simpan("Mesh_StreetlampBanner3D");

            (Vector3 pos, bool denganPanji, bool denganCahaya)[] daftarLampu =
            {
                // 4 Lentera Berpanji Biru mengelilingi Plaza Kristal Pusat (persis foto referensi!)
                (new Vector3(-4.4f, 0.05f, -1.8f), true, true),
                (new Vector3(4.4f, 0.05f, -1.8f), true, true),
                (new Vector3(-4.4f, 0.05f, 7.6f), true, true),
                (new Vector3(4.4f, 0.05f, 7.6f), true, true),
                // Tangga Agung & Teras Akademi
                (new Vector3(-4.3f, 2.25f, 17.5f), true, true),
                (new Vector3(4.3f, 2.25f, 17.5f), true, true),
                (new Vector3(-4.8f, 2.25f, 25.5f), true, false),
                (new Vector3(4.8f, 2.25f, 25.5f), true, false),
                // Jembatan & Distrik
                (new Vector3(-3.0f, 0.05f, -6.6f), false, true),
                (new Vector3(-14.0f, 0.05f, 8.4f), false, false),
                (new Vector3(-24.5f, 0.05f, 8.4f), false, true),
                (new Vector3(14.5f, 0.05f, 8.6f), false, false),
                (new Vector3(24.5f, 0.05f, 9.2f), false, true),
                (new Vector3(25.5f, 0.05f, -18.5f), false, true),
                (new Vector3(-25.5f, 0.05f, -19.5f), false, true)
            };

            for (int i = 0; i < daftarLampu.Length; i++)
            {
                var (pos, panji, cahaya) = daftarLampu[i];
                var lGo = new GameObject($"Streetlamp3D_{i + 1}").transform;
                lGo.SetParent(induk, false);
                lGo.position = pos;
                if (pos.x > 0.5f) lGo.rotation = Quaternion.Euler(0f, 180f, 0f);

                PasangMesh(lGo, "Post", meshTiang, mat.Iron, false);
                PasangMesh(lGo, "LanternGlass", meshBohlam, mat.LanternHdr, false);
                if (panji)
                {
                    PasangMesh(lGo, "RoyalBanner", meshPanji, mat.BannerBlue, false);
                    // Pot semak bunga bundar mengelilingi kaki lentera plaza seperti foto referensi
                    var mbPot = new MeshBuilder();
                    mbPot.PrismaSilinder(Vector3.zero, 0.56f, 0.48f, 0.28f, 8, 0.5f);
                    PasangMesh(lGo, "LampFlowerBush", mbPot.Simpan("Mesh_LampFlowerBush3D"), mat.Foliage, false);
                    var mbMahkota = new MeshBuilder();
                    mbMahkota.PrismaSilinder(new Vector3(0f, 0.24f, 0f), 0.36f, 0.24f, 0.14f, 7, 0.5f);
                    PasangMesh(lGo, "LampFlowerBlossom", mbMahkota.Simpan("Mesh_LampFlowerBlossom3D"), mat.FlowerGold, false);
                }

                if (cahaya)
                {
                    var pl = new GameObject("WarmLampLight").AddComponent<Light>();
                    pl.transform.SetParent(lGo, false);
                    pl.transform.localPosition = new Vector3(0f, 2.95f, 0f);
                    pl.type = LightType.Point;
                    pl.color = ClockworkDioramaPalette.LanternAmberLight;
                    pl.intensity = 2.8f;
                    pl.range = 8.5f;
                }

                var col = lGo.gameObject.AddComponent<CapsuleCollider>();
                col.center = new Vector3(0f, 1.4f, 0f);
                col.radius = 0.25f;
                col.height = 2.8f;
                TambahTerlarang(terlarang, new Vector2(pos.x, pos.z), 2.4f, 2.4f);
            }

            // Bangku Taman Kayu & Besi 3D
            var mbBangkuKayu = new MeshBuilder();
            mbBangkuKayu.Box(new Vector3(0f, 0.46f, 0f), new Vector3(1.85f, 0.10f, 0.56f), 0.5f, true);
            mbBangkuKayu.Box(new Vector3(0f, 0.82f, 0.24f), new Vector3(1.85f, 0.44f, 0.09f), 0.5f, true);
            Mesh meshBangkuKayu = mbBangkuKayu.Simpan("Mesh_ParkBenchWood3D");

            var mbBangkuBesi = new MeshBuilder();
            mbBangkuBesi.Box(new Vector3(-0.76f, 0.42f, 0f), new Vector3(0.12f, 0.84f, 0.54f), 0.5f, true);
            mbBangkuBesi.Box(new Vector3(0.76f, 0.42f, 0f), new Vector3(0.12f, 0.84f, 0.54f), 0.5f, true);
            Mesh meshBangkuBesi = mbBangkuBesi.Simpan("Mesh_ParkBenchIron3D");

            (Vector3 pos, float yaw)[] daftarBangku =
            {
                (new Vector3(-3.3f, 0.06f, 5.2f), -25f),
                (new Vector3(3.3f, 0.06f, 5.2f), 25f),
                (new Vector3(-5.8f, 0.06f, -3.6f), -90f),
                (new Vector3(5.8f, 0.06f, -3.6f), 90f),
                (new Vector3(11.5f, 2.26f, 21.5f), 0f),
                (new Vector3(33.5f, 0.06f, 10.5f), 0f),
                (new Vector3(33.5f, 0.06f, -26.5f), 180f),
                (new Vector3(6.5f, 0.06f, -13.6f), 180f)
            };

            for (int i = 0; i < daftarBangku.Length; i++)
            {
                var (pos, yaw) = daftarBangku[i];
                var bGo = new GameObject($"ParkBench3D_{i + 1}").transform;
                bGo.SetParent(induk, false);
                bGo.position = pos;
                bGo.rotation = Quaternion.Euler(0f, yaw, 0f);
                PasangMesh(bGo, "Wood", meshBangkuKayu, mat.Oak, false);
                PasangMesh(bGo, "Legs", meshBangkuBesi, mat.Iron, false);
                var col = bGo.gameObject.AddComponent<BoxCollider>();
                col.center = new Vector3(0f, 0.5f, 0f);
                col.size = new Vector3(1.9f, 1.0f, 0.65f);
                TambahTerlarang(terlarang, new Vector2(pos.x, pos.z), 2.8f, 2.4f);
            }

            // Pagar Kayu Berbunga & Pilar Batu 3D di sepanjang tepi kanal & taman
            var mbPagarBatu = new MeshBuilder();
            mbPagarBatu.Box(new Vector3(-1.45f, 0.26f, 0f), new Vector3(0.42f, 0.52f, 0.42f), 0.5f);
            mbPagarBatu.Box(new Vector3(0f, 0.26f, 0f), new Vector3(0.42f, 0.52f, 0.42f), 0.5f);
            mbPagarBatu.Box(new Vector3(1.45f, 0.26f, 0f), new Vector3(0.42f, 0.52f, 0.42f), 0.5f);
            Mesh meshPagarBatu = mbPagarBatu.Simpan("Mesh_FenceStoneBases3D");

            var mbPagarKayu = new MeshBuilder();
            mbPagarKayu.Box(new Vector3(-1.45f, 0.80f, 0f), new Vector3(0.24f, 0.62f, 0.24f), 0.5f);
            mbPagarKayu.Box(new Vector3(0f, 0.80f, 0f), new Vector3(0.24f, 0.62f, 0.24f), 0.5f);
            mbPagarKayu.Box(new Vector3(1.45f, 0.80f, 0f), new Vector3(0.24f, 0.62f, 0.24f), 0.5f);
            mbPagarKayu.Box(new Vector3(0f, 0.92f, 0f), new Vector3(2.9f, 0.14f, 0.10f), 0.5f, true);
            mbPagarKayu.Box(new Vector3(0f, 0.64f, 0f), new Vector3(2.9f, 0.14f, 0.10f), 0.5f, true);
            Mesh meshPagarKayu = mbPagarKayu.Simpan("Mesh_FenceRails3D");

            var mbPagarSemak = new MeshBuilder();
            mbPagarSemak.PrismaSilinder(new Vector3(-0.75f, 0.05f, -0.14f), 0.44f, 0.32f, 0.45f, 7, 0.5f);
            mbPagarSemak.PrismaSilinder(new Vector3(0.75f, 0.05f, -0.14f), 0.44f, 0.32f, 0.45f, 7, 0.5f);
            Mesh meshPagarSemak = mbPagarSemak.Simpan("Mesh_FenceBushes3D");

            Vector3[] daftarPagar =
            {
                new Vector3(-6.2f, 0f, -6.6f), new Vector3(-9.6f, 0f, -6.6f), new Vector3(-13.0f, 0f, -6.6f),
                new Vector3(6.2f, 0f, -6.6f), new Vector3(9.6f, 0f, -6.6f), new Vector3(13.0f, 0f, -6.6f),
                new Vector3(22.5f, 0f, -16.8f), new Vector3(34.5f, 0f, -16.8f),
                new Vector3(-31.5f, 2.50f, 17.5f), new Vector3(-27.5f, 2.50f, 17.5f)
            };

            for (int i = 0; i < daftarPagar.Length; i++)
            {
                var fGo = new GameObject($"WoodenFence3D_{i + 1}").transform;
                fGo.SetParent(induk, false);
                fGo.position = daftarPagar[i];
                PasangMesh(fGo, "StoneBases", meshPagarBatu, mat.Stone, false);
                PasangMesh(fGo, "WoodRails", meshPagarKayu, mat.Oak, false);
                PasangMesh(fGo, "FlowerBush", meshPagarSemak, mat.Foliage, false);
                var col = fGo.gameObject.AddComponent<BoxCollider>();
                col.center = new Vector3(0f, 0.6f, 0f);
                col.size = new Vector3(3.1f, 1.2f, 0.5f);
                TambahTerlarang(terlarang, new Vector2(daftarPagar[i].x, daftarPagar[i].z), 3.8f, 2.2f);
            }
        }

        // ==================== RAMBU PENUNJUK ARAH 3D & WARGA KOTA 2.5D ====================

        private static void BangunRambuDanWargaKota3D(Transform induk, PaketMaterial mat, List<Rect> terlarang)
        {
            // Mesh rambu kayu 3D sejati
            var mbRambu = new MeshBuilder();
            mbRambu.PrismaSilinder(Vector3.zero, 0.42f, 0.36f, 0.16f, 8, 0.5f);
            mbRambu.Box(new Vector3(0f, 0.85f, 0f), new Vector3(0.18f, 1.65f, 0.18f), 0.5f);
            mbRambu.Box(new Vector3(-0.32f, 1.38f, 0f), new Vector3(0.85f, 0.24f, 0.08f), 0.5f, true);
            mbRambu.Box(new Vector3(0.32f, 1.14f, 0f), new Vector3(0.85f, 0.24f, 0.08f), 0.5f, true);
            Mesh meshRambu = mbRambu.Simpan("Mesh_WoodenSignpost3D");

            BuatRambu3D(
                induk,
                "Signpost3D_CentralPlaza",
                meshRambu,
                mat.Oak,
                new Vector3(3.4f, 0.05f, -5.8f),
                "Signpost",
                "Clockwork Town Crossroads",
                "NORTH STAIRS: Grand Chronos Academy & Archive Library\nWEST BRIDGE: Artisans Quarter & Windmill Waterfall\nEAST AVENUE: Market Square & Village Bakery\nSOUTH CANAL: Botanical Conservatory & Steam Depot",
                "TANGGA UTARA: Grand Chronos Academy & Perpustakaan Arsip\nJEMBATAN BARAT: Bengkel Jam & Air Terjun Kincir Angin\nJALAN TIMUR: Alun-Alun Pasar & Toko Roti\nKANAL SELATAN: Rumah Kaca Botani & Stasiun Kereta Uap",
                terlarang);

            BuatRambu3D(
                induk,
                "Signpost3D_WestCreek",
                meshRambu,
                mat.Oak,
                new Vector3(-22.2f, 0.05f, 3.6f),
                "Signpost",
                "West Creek & Windmill Trail",
                "WEST: Master Hendra's Clockmaker Workshop\nNORTH STAIRS: Windmill Cliff & Waterfall Overlook\nSOUTH: Steam Train Depot",
                "BARAT: Bengkel Jam Master Hendra\nTANGGA UTARA: Tebing Kincir Angin & Air Terjun\nSELATAN: Stasiun Kereta Uap",
                terlarang);

            BuatRambu3D(
                induk,
                "Signpost3D_AcademyGate",
                meshRambu,
                mat.Oak,
                new Vector3(3.6f, 2.25f, 21.8f),
                "Academy Crest",
                "Grand Chronos Academy",
                "\"Here the Keepers of Time study Past, Present, and Future. Stabilize all four Present anomalies to awaken Wizard Lyra's trial at the Central Crystal Fountain!\"",
                "\"Di sinilah para Penjaga Waktu mempelajari Masa Lalu, Masa Kini, dan Masa Depan. Pulihkan keempat anomali Present untuk membangkitkan ujian Wizard Lyra di Air Mancur Kristal Pusat!\"",
                terlarang);

            // Warga kota hidup 2.5D dengan bayangan 3D nyata
            BuatWarga25D(
                induk,
                "NPC_BakerRina_3D",
                "HD_BakerRina",
                new Vector3(34.0f, 0.06f, 10.2f),
                "Baker Rina",
                "Baker Rina",
                "\"Welcome to East Market! Fresh bread is out of the oven, though Madam Selin's market square right next door is still caught in a time loop!\"",
                "\"Selamat datang di Pasar Timur! Roti hangat baru keluar dari tungku, meski alun-alun pasar Madam Selin di sebelah masih terjebak putaran waktu!\"",
                mat.SpriteLit,
                terlarang);

            BuatWarga25D(
                induk,
                "NPC_ConductorBima_3D",
                "HD_ConductorBima",
                PosDepot + new Vector3(2.8f, 0f, -0.5f),
                "Conductor Bima",
                "Conductor Bima",
                "\"This express locomotive departs toward the Future Timeline once the Chronos Core is stabilized!\"",
                "\"Lokomotif ekspres ini berangkat menuju Lini Waktu Masa Depan setelah Chronos Core berhasil dipulihkan!\"",
                mat.SpriteLit,
                terlarang);

            BuatWarga25D(
                induk,
                "NPC_Clara_3D",
                "HD_Clara",
                new Vector3(-2.6f, 0.06f, -2.4f),
                "Clara",
                "Clara",
                "\"Look up the stone stairs at the Grand Academy, and see the waterfall by the Windmill! Time fractures made the crystal fountain glow brighter than ever.\"",
                "\"Lihatlah ke puncak tangga batu Grand Academy, dan air terjun di dekat Kincir Angin! Retakan waktu membuat air mancur kristal bersinar begitu terang.\"",
                mat.SpriteLit,
                terlarang);
        }

        private static void BuatRambu3D(
            Transform induk,
            string nama,
            Mesh meshRambu,
            Material matKayu,
            Vector3 posisi,
            string label,
            string judul,
            string infoEn,
            string infoId,
            List<Rect> terlarang)
        {
            var go = new GameObject(nama);
            go.SetActive(false);
            go.transform.SetParent(induk, false);
            go.transform.position = posisi;

            PasangMesh(go.transform, "SignMesh", meshRambu, matKayu, false);

            var col = go.AddComponent<BoxCollider>();
            col.center = new Vector3(0f, 0.9f, 0f);
            col.size = new Vector3(1.1f, 1.8f, 0.8f);

            GameObject tanda = BuatTandaTekanE3D(go.transform, $"Press E: {label}", new Vector3(0f, 2.05f, 0f));
            var inter = go.AddComponent<InteractableView>();
            inter.SiapkanInfo(tanda, judul, infoEn, infoId);
            go.SetActive(true);

            TambahTerlarang(terlarang, new Vector2(posisi.x, posisi.z), 3.0f, 3.0f);
        }

        private static void BuatWarga25D(
            Transform induk,
            string nama,
            string namaSprite,
            Vector3 posisi,
            string label,
            string judul,
            string infoEn,
            string infoId,
            Material matSpriteLit,
            List<Rect> terlarang)
        {
            var go = new GameObject(nama);
            go.SetActive(false);
            go.transform.SetParent(induk, false);
            go.transform.position = posisi;

            var col = go.AddComponent<BoxCollider>();
            col.center = new Vector3(0f, 0.85f, 0f);
            col.size = new Vector3(0.95f, 1.7f, 0.95f);

            var bb = go.AddComponent<DioramaBillboard3DView>();
            bb.AturBillboard(false);

            var gambar = new GameObject("Gambar");
            gambar.transform.SetParent(go.transform, false);
            var sr = gambar.AddComponent<SpriteRenderer>();
            sr.sprite = AssetDatabase.LoadAssetAtPath<Sprite>($"{FolderSpriteHD}/{namaSprite}.png");
            sr.sharedMaterial = matSpriteLit;
            sr.shadowCastingMode = ShadowCastingMode.TwoSided;
            sr.receiveShadows = true;
            gambar.AddComponent<WorldIdleMotionView>();

            GameObject tanda = BuatTandaTekanE3D(go.transform, $"Press E: {label}", new Vector3(0f, 2.0f, -0.05f));
            var inter = go.AddComponent<InteractableView>();
            inter.SiapkanInfo(tanda, judul, infoEn, infoId);
            go.SetActive(true);

            TambahTerlarang(terlarang, new Vector2(posisi.x, posisi.z), 3.0f, 3.0f);
        }

        private static GameObject BuatTandaTekanE3D(Transform induk, string teksIsi, Vector3 posisiLokal)
        {
            var tanda = new GameObject("TekanE");
            tanda.transform.SetParent(induk, false);
            tanda.transform.localPosition = posisiLokal;
            var tmp = tanda.AddComponent<TextMeshPro>();
            tmp.text = teksIsi;
            tmp.fontSize = 2.6f;
            tmp.alignment = TextAlignmentOptions.Center;
            tmp.textWrappingMode = TextWrappingModes.NoWrap;
            var bb = tanda.AddComponent<DioramaBillboard3DView>();
            bb.AturBillboard(false);
            return tanda;
        }

        // ==================== PEPOHONAN 2.5D BERBAYANGAN 3D & BUKIT HORIZON JAUH ====================

        private static void BangunPepohonanDanBukitHorizon3D(
            Transform folRoot,
            Transform horRoot,
            PaketMaterial mat,
            List<Rect> terlarang)
        {
            Sprite sprPohon = AssetDatabase.LoadAssetAtPath<Sprite>($"{FolderSpriteHD}/HD_Tree.png");
            var mbBatang = new MeshBuilder();
            mbBatang.PrismaSilinder(Vector3.zero, 0.34f, 0.24f, 1.35f, 7, 0.5f);
            Mesh meshBatang = mbBatang.Simpan("Mesh_TreeTrunk3D");

            // Pohon peneduh pilihan yang membingkai Plaza Pusat, Tangga Akademi, Kanal, & Kincir Angin (seperti foto referensi!)
            Vector3[] pohonUtama =
            {
                new Vector3(-7.6f, 0f, 3.2f), new Vector3(7.6f, 0f, 2.4f),
                new Vector3(-13.2f, 0f, -4.8f), new Vector3(14.2f, 0f, -4.2f),
                new Vector3(-10.4f, 0f, -6.2f), new Vector3(9.8f, 0f, -6.0f),
                new Vector3(-6.8f, 0f, 13.4f), new Vector3(6.8f, 0f, 13.4f),
                new Vector3(-14.6f, 0f, 12.6f), new Vector3(15.2f, 0f, 13.2f),
                new Vector3(-19.5f, 2.50f, 20.5f), new Vector3(-30.5f, 2.50f, 28.0f),
                new Vector3(-15.5f, 2.20f, 29.5f), new Vector3(15.5f, 2.20f, 29.5f)
            };

            int idx = 1;
            foreach (Vector3 p in pohonUtama)
            {
                BuatPohonDiorama(folRoot, $"HeroTree_{idx++}", p, 1.08f, sprPohon, meshBatang, mat);
                TambahTerlarang(terlarang, new Vector2(p.x, p.z), 3.6f, 3.6f);
            }

            // Sebaran pohon taman & sabuk hutan tepi peta 112x84
            for (int x = -52; x <= 52; x += 5)
            {
                for (int z = -38; z <= 38; z += 5)
                {
                    bool tepi = x <= -46 || x >= 46 || z <= -34 || z >= 35;
                    uint h = Hash(x, z);
                    if (!tepi && (h % 100) >= 24) continue;

                    float px = x + ((h & 0xff) / 255f - 0.5f) * 2.2f;
                    float pz = z + (((h >> 8) & 0xff) / 255f - 0.5f) * 2.2f;

                    if (DiAtasJalanAtauAir(px, pz) || DalamAreaTerlarang(terlarang, new Vector2(px, pz)))
                    {
                        continue;
                    }

                    float py = TinggiPermukaanTanah(px, pz);
                    float skala = 0.92f + (((h >> 16) & 0xff) / 255f) * 0.30f;
                    BuatPohonDiorama(folRoot, $"TownTree3D_{idx++}", new Vector3(px, py, pz), skala, sprPohon, meshBatang, mat);
                }
            }

            // Perbukitan & Pegunungan Latar Jauh di utara, barat, & timur (Z=+44..+82) agar horizon kamera perspektif 3D indah!
            var mbBukitDekat = new MeshBuilder();
            var mbBukitJauh = new MeshBuilder();
            (Vector3 pos, float r, float h, bool jauh)[] bukit =
            {
                (new Vector3(-42f, 0f, 52f), 18f, 11f, false),
                (new Vector3(-18f, 0f, 55f), 20f, 13f, false),
                (new Vector3(14f, 0f, 54f), 22f, 12f, false),
                (new Vector3(42f, 0f, 50f), 18f, 10f, false),
                (new Vector3(-32f, 0f, 74f), 28f, 21f, true),
                (new Vector3(6f, 0f, 78f), 32f, 24f, true),
                (new Vector3(38f, 0f, 72f), 26f, 19f, true)
            };

            foreach (var (pos, r, h, jauh) in bukit)
            {
                MeshBuilder target = jauh ? mbBukitJauh : mbBukitDekat;
                target.PrismaSilinder(pos, r, r * 0.35f, h, 10, 0.1f);
            }

            PasangMesh(horRoot, "DistantRollingHills", mbBukitDekat.Simpan("Mesh_DistantHillsNear"), mat.HillNear, false);
            PasangMesh(horRoot, "DistantMountainRange", mbBukitJauh.Simpan("Mesh_DistantHillsFar"), mat.HillFar, false);
        }

        private static void BuatPohonDiorama(
            Transform induk,
            string nama,
            Vector3 posisi,
            float skala,
            Sprite sprPohon,
            Mesh meshBatang,
            PaketMaterial mat)
        {
            var go = new GameObject(nama).transform;
            go.SetParent(induk, false);
            go.position = posisi;
            go.localScale = Vector3.one * skala;

            PasangMesh(go, "Trunk3D", meshBatang, mat.Oak, false);

            var tajuk = new GameObject("FoliageCanopy");
            tajuk.transform.SetParent(go, false);
            tajuk.transform.localPosition = Vector3.zero;
            var sr = tajuk.AddComponent<SpriteRenderer>();
            sr.sprite = sprPohon;
            sr.sharedMaterial = mat.SpriteLit;
            sr.shadowCastingMode = ShadowCastingMode.TwoSided;
            sr.receiveShadows = true;
            var bb = tajuk.AddComponent<DioramaBillboard3DView>();
            bb.AturBillboard(true);

            var col = go.gameObject.AddComponent<CapsuleCollider>();
            col.center = new Vector3(0f, 1.1f, 0f);
            col.radius = 0.45f;
            col.height = 2.2f;
        }

        private static float TinggiPermukaanTanah(float x, float z)
        {
            if (z >= 16.6f)
            {
                return x < -20.0f ? 2.50f : 2.20f;
            }

            return 0f;
        }

        private static bool DiAtasJalanAtauAir(float x, float z)
        {
            // Kanal selatan & sungai barat
            if (z >= -12.6f && z <= -6.2f) return true;
            if (x >= -21.8f && x <= -15.8f && z >= -12f && z <= 40f) return true;
            // Plaza pusat & boulevard
            if (Mathf.Abs(x) <= 9.5f && z >= -24f && z <= 35f) return true;
            if (z >= 2.2f && z <= 9.8f && Mathf.Abs(x) <= 42f) return true;
            if (z >= 18.0f && z <= 32.0f && x >= -20f && x <= 22f) return true;
            if (z >= -18.0f && z <= -12.0f && Mathf.Abs(x) <= 36f) return true;
            if (x >= 19f && x <= 40f && z >= -30f && z <= 16f) return true;
            if (x >= -40f && x <= -21f && z >= -30f && z <= 13f) return true;
            return false;
        }

        private static void BuatPartikelKabutAirTerjun(Transform induk, Vector3 posisi)
        {
            var go = new GameObject("WaterfallMistParticles");
            go.transform.SetParent(induk, false);
            go.transform.position = posisi;
            var ps = go.AddComponent<ParticleSystem>();
            var main = ps.main;
            main.startLifetime = 1.8f;
            main.startSpeed = 1.1f;
            main.startSize = new ParticleSystem.MinMaxCurve(0.45f, 0.95f);
            main.startColor = new Color(0.92f, 0.98f, 1f, 0.42f);
            main.maxParticles = 40;
            var emis = ps.emission;
            emis.rateOverTime = 16f;
            var shape = ps.shape;
            shape.shapeType = ParticleSystemShapeType.Box;
            shape.scale = new Vector3(2.8f, 0.4f, 0.6f);

            var psr = go.GetComponent<ParticleSystemRenderer>();
            Shader partShader = Shader.Find("Universal Render Pipeline/Particles/Unlit");
            string mistMatPath = $"{FolderMat3D}/Mat3D_WaterfallMist.mat";
            Material mistMat = AssetDatabase.LoadAssetAtPath<Material>(mistMatPath);
            if (mistMat == null && partShader != null)
            {
                mistMat = new Material(partShader);
                mistMat.SetColor("_BaseColor", new Color(0.92f, 0.98f, 1f, 0.45f));
                AssetDatabase.CreateAsset(mistMat, mistMatPath);
            }

            if (mistMat != null)
            {
                psr.sharedMaterial = mistMat;
            }
        }

        // ==================== PEMAIN 2.5D (CHARACTER CONTROLLER 3D) & KAMERA CINEMACHINE 3 ====================

        private static void SiapkanPemainDiorama3D(GameObject pemain, Material matSpriteLit)
        {
            if (pemain == null) return;

            foreach (Rigidbody2D rb2 in pemain.GetComponents<Rigidbody2D>()) Object.DestroyImmediate(rb2);
            foreach (Collider2D c2 in pemain.GetComponents<Collider2D>()) Object.DestroyImmediate(c2);

            pemain.transform.position = PosSpawnPemain;
            pemain.transform.rotation = Quaternion.identity;
            pemain.transform.localScale = Vector3.one;

            // Matikan SpriteRenderer cadangan di root Pemain jika ada
            var srRoot = pemain.GetComponent<SpriteRenderer>();
            if (srRoot != null) srRoot.enabled = false;

            var cc = AmbilAtauTambah<CharacterController>(pemain);
            cc.radius = 0.36f;
            cc.height = 1.48f;
            cc.center = new Vector3(0f, 0.76f, 0f);
            cc.stepOffset = 0.36f; // Naik-turun anak tangga batu 0.22m..0.25m secara mulus!
            cc.slopeLimit = 52f;
            cc.skinWidth = 0.04f;

            Transform bayangan = pemain.transform.Find("Shadow");
            if (bayangan != null) bayangan.gameObject.SetActive(false);

            Transform lentera2D = pemain.transform.Find("PocketWatchGlow");
            if (lentera2D != null) lentera2D.gameObject.SetActive(false);

            // Bungkus anak Visual dalam BillboardPivot agar menghadap kamera sementara animasi loncat/miring tetap berjalan
            Transform pivot = pemain.transform.Find("BillboardPivot");
            if (pivot == null)
            {
                pivot = new GameObject("BillboardPivot").transform;
                pivot.SetParent(pemain.transform, false);
                pivot.localPosition = Vector3.zero;
            }

            var bb = AmbilAtauTambah<DioramaBillboard3DView>(pivot.gameObject);
            bb.AturBillboard(false);

            Transform visual = pemain.transform.Find("Visual");
            if (visual == null)
            {
                visual = pivot.Find("Visual");
            }
            Sprite depan = AssetDatabase.LoadAssetAtPath<Sprite>($"{FolderSpriteHD}/HD_Traveler.png");
            Sprite belakang = AssetDatabase.LoadAssetAtPath<Sprite>($"{FolderSpriteHD}/HD_Traveler_Back.png");
            Sprite samping = AssetDatabase.LoadAssetAtPath<Sprite>($"{FolderSpriteHD}/HD_Traveler_Side.png");

            SpriteRenderer srVisual = null;
            if (visual != null)
            {
                visual.SetParent(pivot, false);
                visual.localPosition = Vector3.zero;
                visual.localRotation = Quaternion.identity;
                var ysort = visual.GetComponent<YSortOrderView>();
                if (ysort != null) Object.DestroyImmediate(ysort);

                srVisual = visual.GetComponent<SpriteRenderer>();
                if (srVisual != null)
                {
                    srVisual.sprite = belakang;
                    srVisual.flipX = false;
                    srVisual.sharedMaterial = matSpriteLit;
                    srVisual.shadowCastingMode = ShadowCastingMode.TwoSided;
                    srVisual.receiveShadows = true;
                }
            }

            // Lentera saku hangat 3D pada pemain
            Transform glow3D = pemain.transform.Find("PocketWatchLight3D");
            if (glow3D == null)
            {
                glow3D = new GameObject("PocketWatchLight3D").transform;
                glow3D.SetParent(pemain.transform, false);
                glow3D.localPosition = new Vector3(0f, 1.05f, -0.25f);
            }

            var pl = AmbilAtauTambah<Light>(glow3D.gameObject);
            pl.type = LightType.Point;
            pl.color = new Color(1f, 0.85f, 0.58f);
            pl.intensity = 1.15f;
            pl.range = 4.5f;

            var view = pemain.GetComponent<TopDownPlayerView>();
            if (view != null)
            {
                var so = new SerializedObject(view);
                so.FindProperty("modeDunia3D").boolValue = true;
                so.FindProperty("batasiKeLayarKamera").boolValue = false;
                so.FindProperty("kecepatanGerak").floatValue = 6.2f;
                so.FindProperty("pengaliLari").floatValue = 1.55f;
                so.FindProperty("visualKarakter").objectReferenceValue = visual;
                so.FindProperty("spriteKarakterHD").objectReferenceValue = srVisual;
                so.FindProperty("spriteDepanHD").objectReferenceValue = depan;
                so.FindProperty("spriteBelakangHD").objectReferenceValue = belakang;
                so.FindProperty("spriteSampingHD").objectReferenceValue = samping;
                so.FindProperty("hadapBelakangSaatMulai").boolValue = true;
                so.ApplyModifiedPropertiesWithoutUndo();
            }
        }

        private static void SiapkanKameraPerspektifCinemachine3D(GameObject pemain, int indeksRenderer3D, Volume volumeGlobal)
        {
            Camera cam = Camera.main;
            if (cam == null) return;

            var ppc = cam.GetComponent<PixelPerfectCamera>();
            if (ppc != null) Object.DestroyImmediate(ppc);
            var ikut2D = cam.GetComponent<KameraIkutView>();
            if (ikut2D != null) Object.DestroyImmediate(ikut2D);

            // Matikan partikel 2D lama pada kamera jika memakai shader 2D
            Transform motes = cam.transform.Find("AmbientTimeMotes");
            if (motes != null) motes.gameObject.SetActive(false);

            Vector3 offsetKamera = new Vector3(0f, 8.9f, -20.2f);
            Quaternion rotasiKamera = Quaternion.Euler(16.2f, 0f, 0f);

            cam.orthographic = false;
            cam.fieldOfView = 40.5f;
            cam.nearClipPlane = 0.3f;
            cam.farClipPlane = 200f;
            cam.clearFlags = CameraClearFlags.Skybox;
            cam.transform.SetPositionAndRotation(PosSpawnPemain + offsetKamera, rotasiKamera);

            var uacd = AmbilAtauTambah<UniversalAdditionalCameraData>(cam.gameObject);
            uacd.renderPostProcessing = true;
            uacd.SetRenderer(indeksRenderer3D);

            var brain = AmbilAtauTambah<CinemachineBrain>(cam.gameObject);
            brain.UpdateMethod = CinemachineBrain.UpdateMethods.LateUpdate;

            // Fokus Depth-of-Field otomatis ke jarak pemain
            var dofFocus = AmbilAtauTambah<DioramaBillboard3DView>(cam.gameObject);
            if (pemain != null)
            {
                dofFocus.AturFokusDof(pemain.transform, volumeGlobal);
            }

            // Proxy target kamera terbatas agar kamera perspektif tetap di dalam batas 112x84
            var proxyGo = new GameObject("CameraFollowProxy3D");
            proxyGo.transform.position = PosSpawnPemain;
            var proxyClamp = proxyGo.AddComponent<DioramaBillboard3DView>();
            if (pemain != null)
            {
                proxyClamp.AturProxyKamera(pemain.transform, new Vector2(-40f, 40f), new Vector2(-28f, 25f));
            }

            // CinemachineCamera 3D Perspektif
            var cmGo = new GameObject("CM_PlayerFollowCamera");
            cmGo.transform.SetPositionAndRotation(PosSpawnPemain + offsetKamera, rotasiKamera);

            var cmCam = cmGo.AddComponent<CinemachineCamera>();
            cmCam.Follow = proxyGo.transform;
            var lens = cmCam.Lens;
            lens.FieldOfView = 40.5f;
            lens.NearClipPlane = 0.3f;
            lens.FarClipPlane = 200f;
            cmCam.Lens = lens;
            cmCam.Priority.Value = 10;

            var follow = cmGo.AddComponent<CinemachineFollow>();
            follow.FollowOffset = offsetKamera;
            var ts = follow.TrackerSettings;
            ts.BindingMode = BindingMode.WorldSpace;
            ts.PositionDamping = new Vector3(0.35f, 0.35f, 0.35f);
            follow.TrackerSettings = ts;
        }

        private static void SiapkanBootstrapDanInteraksi(GameObject pemain)
        {
            var boot = Object.FindAnyObjectByType<SceneBootstrap>();
            if (boot != null)
            {
                var soBoot = new SerializedObject(boot);
                soBoot.FindProperty("idMisi").stringValue = "PRESENT_M1";
                soBoot.FindProperty("posisiAltar").vector2Value = new Vector2(PosAltar3D.x, PosAltar3D.z);
                soBoot.FindProperty("ambangAltar").intValue = 100;
                soBoot.FindProperty("ukuranDunia").vector2Value = new Vector2(LebarDunia, TinggiDunia);
                soBoot.ApplyModifiedPropertiesWithoutUndo();
            }

            if (pemain == null) return;
            var interPemain = pemain.GetComponent<PemainInteraksiView>();
            if (interPemain == null) return;

            var semua = Object.FindObjectsByType<InteractableView>(FindObjectsInactive.Include);
            var daftarNonAltar = new List<InteractableView>();
            foreach (InteractableView item in semua)
            {
                if (item != null && item.Jenis != JenisInteraksi.Altar)
                {
                    daftarNonAltar.Add(item);
                }
            }

            var soInter = new SerializedObject(interPemain);
            soInter.FindProperty("jarakMaksimum").floatValue = 2.15f;
            SerializedProperty propDaftar = soInter.FindProperty("objek");
            propDaftar.arraySize = daftarNonAltar.Count;
            for (int i = 0; i < daftarNonAltar.Count; i++)
            {
                propDaftar.GetArrayElementAtIndex(i).objectReferenceValue = daftarNonAltar[i];
            }

            soInter.ApplyModifiedPropertiesWithoutUndo();
        }

        private static T AmbilAtauTambah<T>(GameObject go) where T : Component
        {
            T comp = go.GetComponent<T>();
            if (comp == null)
            {
                comp = go.AddComponent<T>();
            }

            return comp;
        }

        private static GameObject PasangMesh(Transform induk, string nama, Mesh mesh, Material mat, bool pasangMeshCollider)
        {
            var go = new GameObject(nama);
            go.transform.SetParent(induk, false);
            var mf = go.AddComponent<MeshFilter>();
            mf.sharedMesh = mesh;
            var mr = go.AddComponent<MeshRenderer>();
            mr.sharedMaterial = mat;
            mr.shadowCastingMode = ShadowCastingMode.On;
            mr.receiveShadows = true;
            if (pasangMeshCollider)
            {
                var mc = go.AddComponent<MeshCollider>();
                mc.sharedMesh = mesh;
            }

            return go;
        }

        private static void TambahTerlarang(List<Rect> daftar, Vector2 pusatXZ, float lebar, float panjang)
        {
            daftar.Add(new Rect(pusatXZ.x - lebar * 0.5f, pusatXZ.y - panjang * 0.5f, lebar, panjang));
        }

        private static bool DalamAreaTerlarang(List<Rect> daftar, Vector2 titikXZ)
        {
            for (int i = 0; i < daftar.Count; i++)
            {
                if (daftar[i].Contains(titikXZ)) return true;
            }

            return false;
        }

        private static uint Hash(int x, int z)
        {
            unchecked
            {
                uint h = (uint)(x * 374761393 + z * 668265263 + 982451653);
                h = (h ^ (h >> 13)) * 1274126177;
                return h ^ (h >> 16);
            }
        }
    }
}
#endif
