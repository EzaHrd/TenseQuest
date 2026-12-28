using UnityEditor;
using UnityEditor.Build;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace TenseQuest.EditorTools
{
    // Dua tingkat mutu gambar beserta aset URP masing-masing. Dijalankan sekali; hasilnya tersimpan di Project Settings > Quality.
    public static class PembuatMutuGambar
    {
        private const string AsetTinggi = "Assets/Settings/UniversalRP.asset", AsetRingan = "Assets/Settings/UniversalRP_Ringan.asset",
            RendererTinggi = "Assets/Settings/UniversalRenderer3D.asset", RendererRingan = "Assets/Settings/UniversalRenderer3D_Ringan.asset", SimbolPantulan = "URP_SCREEN_SPACE_REFLECTION";

        [MenuItem("TenseQuest/HD/5 Mutu Gambar")]
        public static void BuatMenu() => Debug.Log(Buat());

        public static string Buat()
        {
            var tinggi = AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>(AsetTinggi);
            Atur(tinggi, 1f, 4096, 80f, 4, 3, 8);
            if (AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>(AsetRingan) == null) AssetDatabase.CopyAsset(AsetTinggi, AsetRingan);
            var ringan = AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>(AsetRingan);
            Atur(ringan, 0.72f, 1024, 34f, 1, 0, 3);

            // Mutu Ringan memakai renderer sendiri tanpa AO layar dan pantulan layar.
            var rendererTinggi = AssetDatabase.LoadAssetAtPath<UniversalRendererData>(RendererTinggi);
            if (AssetDatabase.LoadAssetAtPath<UniversalRendererData>(RendererRingan) == null)
            {
                if (rendererTinggi.rendererFeatures.Count > 0) return "Renderer Ringan harus disalin sebelum fitur dipasang.";
                AssetDatabase.CopyAsset(RendererTinggi, RendererRingan);
            }

            var daftar = new SerializedObject(ringan);
            daftar.FindProperty("m_RendererDataList").GetArrayElementAtIndex(0).objectReferenceValue = AssetDatabase.LoadAssetAtPath<UniversalRendererData>(RendererRingan);
            daftar.ApplyModifiedPropertiesWithoutUndo();
            string fitur = PasangFitur(rendererTinggi);

            var q = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/QualitySettings.asset")[0]);
            SerializedProperty d = q.FindProperty("m_QualitySettings");
            Tingkat(d, "Tinggi", tinggi, 2, 2f, 4);
            Tingkat(d, "Ringan", ringan, 0, 1.1f, 2);
            int i = Cari(d, "Tinggi");
            q.FindProperty("m_CurrentQuality").intValue = i;
            SerializedProperty bawaan = q.FindProperty("m_PerPlatformDefaultQuality");
            for (int k = 0; k < bawaan.arraySize; k++)
            {
                SerializedProperty e = bawaan.GetArrayElementAtIndex(k);
                if (e.FindPropertyRelative("first").stringValue == "Standalone") e.FindPropertyRelative("second").intValue = i;
            }

            q.ApplyModifiedPropertiesWithoutUndo();
            QualitySettings.SetQualityLevel(i, true);
            AssetDatabase.SaveAssets();
            return fitur + " | " + string.Join(", ", QualitySettings.names) + " | kini " + QualitySettings.names[QualitySettings.GetQualityLevel()];
        }

        // Pantulan layar bawaan URP disembunyikan Unity di balik simbol kompilasi; tanpa simbol ini kelasnya tidak ada.
        private static string PasangFitur(UniversalRendererData r)
        {
            string simbol = PlayerSettings.GetScriptingDefineSymbols(NamedBuildTarget.Standalone);
            if (!simbol.Contains(SimbolPantulan))
            {
                PlayerSettings.SetScriptingDefineSymbols(NamedBuildTarget.Standalone, simbol.Length == 0 ? SimbolPantulan : simbol + ";" + SimbolPantulan);
                return "Simbol pantulan layar baru dipasang; jalankan menu ini sekali lagi setelah kompilasi.";
            }

            var ao = new SerializedObject(Fitur<ScreenSpaceAmbientOcclusion>(r, "AO Layar"));
            SerializedProperty a = ao.FindProperty("m_Settings");
            a.FindPropertyRelative("AOMethod").enumValueIndex = 0;      // Blue Noise
            a.FindPropertyRelative("Downsample").boolValue = true;
            a.FindPropertyRelative("AfterOpaque").boolValue = false;
            a.FindPropertyRelative("Source").enumValueIndex = 1;        // Depth Normals
            a.FindPropertyRelative("Intensity").floatValue = 2.2f;
            a.FindPropertyRelative("DirectLightingStrength").floatValue = 0.2f;
            a.FindPropertyRelative("Radius").floatValue = 0.45f;
            a.FindPropertyRelative("Samples").enumValueIndex = 1;       // Medium
            a.FindPropertyRelative("BlurQuality").enumValueIndex = 0;   // High
            a.FindPropertyRelative("Falloff").floatValue = 70f;
            ao.ApplyModifiedPropertiesWithoutUndo();
#if URP_SCREEN_SPACE_REFLECTION
            var pantul = Fitur<ScreenSpaceReflectionRendererFeature>(r, "Pantulan Layar");
            pantul.afterOpaque = false;
            EditorUtility.SetDirty(pantul);
#endif
            EditorUtility.SetDirty(r);
            return "fitur renderer: " + r.rendererFeatures.Count;
        }

        private static T Fitur<T>(UniversalRendererData r, string nama) where T : ScriptableRendererFeature
        {
            foreach (ScriptableRendererFeature f in r.rendererFeatures) if (f is T sudah) return sudah;
            var baru = ScriptableObject.CreateInstance<T>();
            baru.name = nama;
            AssetDatabase.AddObjectToAsset(baru, r);
            AssetDatabase.TryGetGUIDAndLocalFileIdentifier(baru, out _, out long id);
            var s = new SerializedObject(r);
            SerializedProperty d = s.FindProperty("m_RendererFeatures"), peta = s.FindProperty("m_RendererFeatureMap");
            d.arraySize++;
            d.GetArrayElementAtIndex(d.arraySize - 1).objectReferenceValue = baru;
            peta.arraySize++;
            peta.GetArrayElementAtIndex(peta.arraySize - 1).longValue = id;
            s.ApplyModifiedPropertiesWithoutUndo();
            return baru;
        }

        private static int Cari(SerializedProperty d, string nama)
        {
            for (int i = 0; i < d.arraySize; i++) if (d.GetArrayElementAtIndex(i).FindPropertyRelative("name").stringValue == nama) return i;
            return -1;
        }

        private static void Tingkat(SerializedProperty d, string nama, Object rp, int aniso, float lod, int kulit)
        {
            int i = Cari(d, nama);
            if (i < 0)
            {
                d.InsertArrayElementAtIndex(d.arraySize - 1);
                i = d.arraySize - 1;
            }

            SerializedProperty e = d.GetArrayElementAtIndex(i);
            e.FindPropertyRelative("name").stringValue = nama;
            e.FindPropertyRelative("customRenderPipeline").objectReferenceValue = rp;
            e.FindPropertyRelative("anisotropicTextures").intValue = aniso;
            e.FindPropertyRelative("lodBias").floatValue = lod;
            e.FindPropertyRelative("skinWeights").intValue = kulit;
            e.FindPropertyRelative("vSyncCount").intValue = 1;
        }

        private static void Atur(UniversalRenderPipelineAsset a, float skala, int bayangan, float jauh, int tingkat, int halus, int lampu)
        {
            var s = new SerializedObject(a);
            s.FindProperty("m_RenderScale").floatValue = skala;
            s.FindProperty("m_MainLightShadowmapResolution").intValue = bayangan;
            s.FindProperty("m_ShadowDistance").floatValue = jauh;
            s.FindProperty("m_ShadowCascadeCount").intValue = tingkat;
            s.FindProperty("m_Cascade3Split").vector2Value = new Vector2(0.14f, 0.4f);
            s.FindProperty("m_Cascade4Split").vector3Value = new Vector3(0.07f, 0.2f, 0.47f);
            s.FindProperty("m_SoftShadowsSupported").boolValue = halus > 0;
            if (halus > 0) s.FindProperty("m_SoftShadowQuality").intValue = halus;
            s.FindProperty("m_RequireDepthTexture").boolValue = halus > 0; // dipakai tepi asap yang lembut
            s.FindProperty("m_AdditionalLightsPerObjectLimit").intValue = lampu;
            s.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(a);
        }
    }
}
