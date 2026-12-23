using System.Linq;
using System.Text;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.TextCore.LowLevel;

namespace TenseQuest.EditorTools
{
    // Membuat font TMP raster 1 piksel font = 1 piksel atlas, supaya kerapatannya sama dengan gambar 32 px.
    // Kelipatan ukuran yang tajam: teks 33, 66 (11 px per em); judul 78, 156 (26 px per em).
    public static class PembuatFont
    {
        private const string Sumber = "Assets/Art/Font/";
        private const string Tujuan = "Assets/Resources/Font32/";

        [MenuItem("TenseQuest/Buat Font 32")]
        public static string Buat()
        {
            var latin = new StringBuilder();
            for (int c = 32; c < 127; c++) latin.Append((char)c);
            for (int c = 0xA1; c <= 0xFF; c++) latin.Append((char)c);
            latin.Append("\u2013\u2014\u2018\u2019\u201C\u201D\u2022\u2026\u00A0");

            TMP_FontAsset simbol = BuatSatu("TenseQuestSimbol", 11, 128, "─●○►◄→←✓✗★☆◆◇×√≥═▲▼ ", null);
            TMP_FontAsset aksen = BuatSatu("PixelifySans", 11, 256, latin.ToString(), simbol); // hanya untuk huruf beraksen
            var ascii = new StringBuilder("\u2013\u2014\u2018\u2019\u201C\u201D\u2022\u2026\u00A0");
            for (int c = 32; c < 127; c++) if (c != '`') ascii.Append((char)c);
            TMP_FontAsset baca = BuatSatu("TenseQuestBaca", 11, 128, ascii.ToString(), aksen);
            TMP_FontAsset judul = BuatSatu("TenseQuestJam", 26, 512, "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789!?.,:-+/%'&() ", baca);

            var pengaturan = AssetDatabase.LoadAssetAtPath<TMP_Settings>("Assets/TextMesh Pro/Resources/TMP Settings.asset");
            var so = new SerializedObject(pengaturan);
            so.FindProperty("m_defaultFontAsset").objectReferenceValue = baca;
            so.FindProperty("m_defaultFontSize").floatValue = 33f;
            so.ApplyModifiedPropertiesWithoutUndo();
            AssetDatabase.SaveAssets();
            return $"baca={baca.characterTable.Count} simbol={simbol.characterTable.Count} judul={judul.characterTable.Count}";
        }

        private static TMP_FontAsset BuatSatu(string nama, int titik, int atlas, string huruf, TMP_FontAsset cadangan)
        {
            string ttf = Sumber + nama + ".ttf";
            var font = AssetDatabase.LoadAssetAtPath<Font>(ttf);
            TMP_FontAsset aset = TMP_FontAsset.CreateFontAsset(font, titik, 1, GlyphRenderMode.RASTER, atlas, atlas, AtlasPopulationMode.Dynamic, false);
            aset.name = nama;
            aset.TryAddCharacters(new string(huruf.Distinct().ToArray()), out string hilang);
            if (!string.IsNullOrEmpty(hilang))
            {
                Debug.Log($"{nama}: tidak punya {hilang.Length} karakter: {string.Join(" ", hilang.Select(c => ((int)c).ToString("X4")))}");
            }

            aset.atlasPopulationMode = AtlasPopulationMode.Static;
            if (cadangan != null) aset.fallbackFontAssetTable = new System.Collections.Generic.List<TMP_FontAsset> { cadangan };
            string path = Tujuan + nama + ".asset";
            AssetDatabase.DeleteAsset(path);
            AssetDatabase.CreateAsset(aset, path);
            aset.atlasTexture.name = nama + " Atlas";
            aset.atlasTexture.filterMode = FilterMode.Point;
            AssetDatabase.AddObjectToAsset(aset.atlasTexture, aset);
            aset.material.name = nama + " Material";
            AssetDatabase.AddObjectToAsset(aset.material, aset);
            EditorUtility.SetDirty(aset);
            AssetDatabase.SaveAssets();
            return AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(path);
        }
    }
}
