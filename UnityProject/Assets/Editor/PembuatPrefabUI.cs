using System.IO;
using TenseQuest.View;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace TenseQuest.EditorTools
{
    // Memanggang UI yang dibangun lewat kode menjadi prefab di Assets/Resources/Prefabs/UI.
    // Prefab ini adalah hasil bake yang bisa diperiksa/disunting di Editor; saat runtime View masih
    // membangun UI lewat kode (aman untuk tes), belum memuat prefab dari Resources.
    // Panel dialog dan kartu Chronos Tuner sudah berupa prefab di Assets/Prefabs/UI.
    public static class PembuatPrefabUI
    {
        private const string Folder = "Assets/Resources/Prefabs/UI";

        [MenuItem("TenseQuest/Bake Prefab UI")]
        public static void Bake()
        {
            Directory.CreateDirectory(Folder);

            var canvasGo = new GameObject("CanvasBake", typeof(Canvas), typeof(CanvasScaler));
            Transform canvas = canvasGo.transform;
            try
            {
                Simpan(SoalView.Buat(canvas).gameObject, "PanelSoal");
                Simpan(WizardDuelView.Buat(canvas, null).gameObject, "PanelDuel");
                Simpan(StabilityHudView.Buat(canvas).gameObject, "HudStability");
            }
            finally
            {
                Object.DestroyImmediate(canvasGo);
            }

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
        }

        private static void Simpan(GameObject go, string nama)
        {
            go.SetActive(true);
            string path = Folder + "/" + nama + ".prefab";
            PrefabUtility.SaveAsPrefabAsset(go, path);
            Debug.Log("Prefab disimpan: " + path);
        }
    }
}
