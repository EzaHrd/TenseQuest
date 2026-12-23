using System.Collections.Generic;
using System.Linq;
using System.Text;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.TextCore.LowLevel;

namespace TenseQuest.EditorTools
{
    // Font TMP dari Google Fonts (lisensi OFL): Risque untuk judul, Andika untuk bacaan karena bentuk hurufnya dibuat untuk pembelajar.
    public static class PembuatFontHD
    {
        private const string Sumber = "Assets/Art/Font/";
        private const string Tujuan = "Assets/Resources/HD/Font/";

        [MenuItem("TenseQuest/Buat Font HD")]
        public static string Buat()
        {
            if (!AssetDatabase.IsValidFolder("Assets/Resources/HD/Font")) AssetDatabase.CreateFolder("Assets/Resources/HD", "Font");
            var huruf = new StringBuilder();
            for (int c = 32; c < 127; c++) huruf.Append((char)c);
            for (int c = 0xA0; c <= 0xFF; c++) huruf.Append((char)c);
            huruf.Append("\u2013\u2014\u2018\u2019\u201C\u201D\u2022\u2026\u2190\u2192\u00D7\u221A\u2265");
            TMP_FontAsset tebal = Satu("Andika-Bold", huruf.ToString(), 60, null);
            TMP_FontAsset baca = Satu("Andika-Regular", huruf.ToString(), 60, null);
            TMP_FontWeightPair[] berat = baca.fontWeightTable;
            berat[7].regularTypeface = tebal;
            EditorUtility.SetDirty(baca);
            TMP_FontAsset judul = Satu("Risque-Regular", huruf.ToString(), 90, baca);

            var pengaturan = AssetDatabase.LoadAssetAtPath<TMP_Settings>("Assets/TextMesh Pro/Resources/TMP Settings.asset");
            var so = new SerializedObject(pengaturan);
            so.FindProperty("m_defaultFontAsset").objectReferenceValue = baca;
            so.ApplyModifiedPropertiesWithoutUndo();
            AssetDatabase.SaveAssets();
            return $"baca={baca.characterTable.Count} tebal={tebal.characterTable.Count} judul={judul.characterTable.Count}";
        }

        private static TMP_FontAsset Satu(string nama, string huruf, int titik, TMP_FontAsset cadangan)
        {
            var font = AssetDatabase.LoadAssetAtPath<Font>(Sumber + nama + ".ttf");
            TMP_FontAsset aset = TMP_FontAsset.CreateFontAsset(font, titik, 8, GlyphRenderMode.SDFAA, 1024, 1024, AtlasPopulationMode.Dynamic, false);
            aset.name = nama;
            aset.TryAddCharacters(new string(huruf.Distinct().ToArray()), out string hilang);
            if (!string.IsNullOrEmpty(hilang)) Debug.Log($"{nama}: tidak punya {string.Join(" ", hilang.Select(c => ((int)c).ToString("X4")))}");
            aset.atlasPopulationMode = AtlasPopulationMode.Static;
            if (cadangan != null) aset.fallbackFontAssetTable = new List<TMP_FontAsset> { cadangan };
            string path = Tujuan + nama + ".asset";
            AssetDatabase.DeleteAsset(path);
            AssetDatabase.CreateAsset(aset, path);
            aset.atlasTexture.name = nama + " Atlas";
            AssetDatabase.AddObjectToAsset(aset.atlasTexture, aset);
            aset.material.name = nama + " Material";
            AssetDatabase.AddObjectToAsset(aset.material, aset);
            EditorUtility.SetDirty(aset);
            AssetDatabase.SaveAssets();
            return AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(path);
        }
    }
}
