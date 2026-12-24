using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace TenseQuest.EditorTools
{
    // Dua tingkat mutu gambar beserta aset URP masing-masing. Dijalankan sekali; hasilnya tersimpan di Project Settings > Quality.
    public static class PembuatMutuGambar
    {
        private const string AsetTinggi = "Assets/Settings/UniversalRP.asset", AsetRingan = "Assets/Settings/UniversalRP_Ringan.asset";

        [MenuItem("TenseQuest/HD/5 Mutu Gambar")]
        public static void BuatMenu() => Debug.Log(Buat());

        public static string Buat()
        {
            var tinggi = AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>(AsetTinggi);
            Atur(tinggi, 1f, 4096, 72f, 3, true, 8);
            if (AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>(AsetRingan) == null) AssetDatabase.CopyAsset(AsetTinggi, AsetRingan);
            var ringan = AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>(AsetRingan);
            Atur(ringan, 0.72f, 1024, 34f, 1, false, 3);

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
            return string.Join(", ", QualitySettings.names) + " | kini " + QualitySettings.names[QualitySettings.GetQualityLevel()];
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

        private static void Atur(UniversalRenderPipelineAsset a, float skala, int bayangan, float jauh, int tingkat, bool halus, int lampu)
        {
            var s = new SerializedObject(a);
            s.FindProperty("m_RenderScale").floatValue = skala;
            s.FindProperty("m_MainLightShadowmapResolution").intValue = bayangan;
            s.FindProperty("m_ShadowDistance").floatValue = jauh;
            s.FindProperty("m_ShadowCascadeCount").intValue = tingkat;
            s.FindProperty("m_Cascade3Split").vector2Value = new Vector2(0.14f, 0.4f);
            s.FindProperty("m_SoftShadowsSupported").boolValue = halus;
            s.FindProperty("m_AdditionalLightsPerObjectLimit").intValue = lampu;
            s.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(a);
        }
    }
}
