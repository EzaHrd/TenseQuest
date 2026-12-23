#if UNITY_EDITOR
using System.Collections.Generic;
using TenseQuest.Model;
using TenseQuest.View;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace TenseQuest.EditorTools
{
    // Membuat scene kerangka alur (Boot + layar sementara) dan mendaftarkannya di Build Settings.
    // Aman dijalankan ulang: scene yang sudah ada tidak ditimpa.
    public static class PembuatSceneAlur
    {
        private const string Folder = "Assets/Scenes";

        [MenuItem("TenseQuest/Buat Scene Alur")]
        public static string Buat()
        {
            var daftar = new List<string>();
            daftar.Add(BuatScene("Boot", null));
            foreach (TujuanScene tujuan in new[]
            {
                TujuanScene.MenuUtama, TujuanScene.Intro, TujuanScene.PetaWaktu,
                TujuanScene.DuniaPresent, TujuanScene.Ending
            })
            {
                daftar.Add(BuatScene(SceneLoaderView.NamaScene(tujuan), tujuan));
            }

            var pengaturan = new List<EditorBuildSettingsScene>();
            foreach (string path in daftar)
            {
                pengaturan.Add(new EditorBuildSettingsScene(path, true));
            }

            EditorBuildSettings.scenes = pengaturan.ToArray();
            return "Scene alur siap: " + string.Join(", ", daftar);
        }

        // Material sprite disimpan sebagai aset agar shader-nya ikut di dalam build.
        [MenuItem("TenseQuest/Buat Material Sprite")]
        public static string BuatMaterial()
        {
            const string folder = "Assets/Resources/Material32";
            System.IO.Directory.CreateDirectory(folder);
            foreach (string jenis in new[] { "Lit", "Unlit" })
            {
                string path = $"{folder}/Sprite{jenis}.mat";
                if (AssetDatabase.LoadAssetAtPath<Material>(path) != null) continue;
                AssetDatabase.CreateAsset(new Material(Shader.Find($"Universal Render Pipeline/2D/Sprite-{jenis}-Default")), path);
            }

            AssetDatabase.SaveAssets();
            return "Material sprite siap";
        }

        private static string BuatScene(string nama, TujuanScene? tujuan)
        {
            string path = $"{Folder}/{nama}.unity";
            if (System.IO.File.Exists(path))
            {
                return path;
            }

            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var kamera = new GameObject("Main Camera", typeof(Camera), typeof(AudioListener));
            kamera.tag = "MainCamera";
            var cam = kamera.GetComponent<Camera>();
            cam.orthographic = true;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.07f, 0.06f, 0.12f);
            kamera.transform.position = new Vector3(0f, 0f, -10f);

            var penjaga = new GameObject(tujuan.HasValue ? "Layar" : "Boot");
            if (nama == "Dunia")
            {
                penjaga.name = "Dunia";
                penjaga.AddComponent<DuniaView>();
            }
            else if (tujuan.HasValue)
            {
                var layar = penjaga.AddComponent<LayarSementaraView>();
                var so = new SerializedObject(layar);
                so.FindProperty("scene").enumValueIndex = (int)tujuan.Value;
                so.ApplyModifiedPropertiesWithoutUndo();
            }
            else
            {
                penjaga.AddComponent<BootView>();
                penjaga.AddComponent<ResetCepatView>();
            }

            EditorSceneManager.SaveScene(scene, path);
            return path;
        }
    }
}
#endif
