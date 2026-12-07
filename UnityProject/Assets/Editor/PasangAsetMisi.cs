#if UNITY_EDITOR
using TenseQuest.View;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace TenseQuest.EditorTools
{
    // Memasang sprite hasil PembuatAsetPiksel ke scene Misi (mengganti kotak placeholder). Aman dijalankan berulang.
    public static class PasangAsetMisi
    {
        private const string Scene = "Assets/Scenes/Misi.unity";

        private static Sprite Muat(string nama) =>
            AssetDatabase.LoadAssetAtPath<Sprite>($"{PembuatAsetPiksel.Folder}/{nama}.png");

        [MenuItem("TenseQuest/Pasang Aset ke Scene Misi")]
        public static string Pasang()
        {
            var scene = EditorSceneManager.OpenScene(Scene);
            var pesan = new System.Text.StringBuilder();

            // Latar luar dinding (menutup area ekstra saat layar lebih lebar dari 16:9).
            var latar = GameObject.Find("Latar");
            latar.transform.localScale = new Vector3(60f, 36f, 1f);
            Warnai(latar, new Color(0.07f, 0.06f, 0.12f), -10);

            Atur("Lantai", Muat("Lantai"), Vector3.zero, -5, null);

            // Dinding: tebal 1 satuan, mengelilingi area lantai 18x9.
            AturDinding("Dinding_Atas", Muat("Dinding_Horizontal"), new Vector3(0f, 5f, 0f), new Vector2(20f, 1f));
            AturDinding("Dinding_Bawah", Muat("Dinding_Horizontal"), new Vector3(0f, -5f, 0f), new Vector2(20f, 1f));
            AturDinding("Dinding_Kiri", Muat("Dinding_Vertikal"), new Vector3(-9.5f, 0f, 0f), new Vector2(1f, 9f));
            AturDinding("Dinding_Kanan", Muat("Dinding_Vertikal"), new Vector3(9.5f, 0f, 0f), new Vector2(1f, 9f));

            // Monumen jam di tengah plaza; hanya bagian bawahnya yang menghalangi.
            var penghalang = Atur("Penghalang", Muat("Penghalang_Jam"), Vector3.zero, 0, null);
            var kotakPenghalang = penghalang.GetComponent<BoxCollider2D>();
            kotakPenghalang.size = new Vector2(1.8f, 0.9f);
            kotakPenghalang.offset = new Vector2(0f, -0.55f);

            // Objek interaksi: gambar anak "Gambar" diganti sprite.
            GantiGambar("Petunjuk_Papan", "Papan_Pengumuman");
            GantiGambar("Petunjuk_Lonceng", "Lonceng");
            GantiGambar("NPC_MasterHendra", "NPC_Hendra");

            // Pemain.
            var pemain = GameObject.Find("Pemain");
            pemain.transform.localScale = Vector3.one;
            var sr = pemain.GetComponent<SpriteRenderer>();
            sr.sprite = Muat("Pemain_bawah_0");
            sr.color = Color.white;
            sr.sortingOrder = 0;
            var kotak = pemain.GetComponent<BoxCollider2D>();
            kotak.size = new Vector2(0.55f, 0.35f);
            kotak.offset = new Vector2(0f, -0.4f);
            var view = pemain.GetComponent<TopDownPlayerView>();
            var so = new SerializedObject(view);
            IsiArray(so, "spriteBawah", "bawah");
            IsiArray(so, "spriteAtas", "atas");
            IsiArray(so, "spriteKiri", "kiri");
            IsiArray(so, "spriteKanan", "kanan");
            so.ApplyModifiedPropertiesWithoutUndo();

            // Dekorasi.
            var lama = GameObject.Find("Dekorasi");
            if (lama != null) Object.DestroyImmediate(lama);
            var induk = new GameObject("Dekorasi");
            Dekor(induk, "Pohon_1", "Pohon", new Vector2(-8f, -3.3f), new Vector2(0.9f, 0.5f), new Vector2(0f, -0.9f));
            Dekor(induk, "Pohon_2", "Pohon", new Vector2(8f, 3.4f), new Vector2(0.9f, 0.5f), new Vector2(0f, -0.9f));
            Dekor(induk, "Pohon_3", "Pohon", new Vector2(-8f, 3.6f), new Vector2(0.9f, 0.5f), new Vector2(0f, -0.9f));
            Dekor(induk, "Semak_1", "Semak", new Vector2(-2.5f, -3.5f), new Vector2(0.8f, 0.5f), new Vector2(0f, -0.2f));
            Dekor(induk, "Semak_2", "Semak", new Vector2(2.2f, 3.7f), new Vector2(0.8f, 0.5f), new Vector2(0f, -0.2f));
            Dekor(induk, "Semak_3", "Semak", new Vector2(7.6f, -3.7f), new Vector2(0.8f, 0.5f), new Vector2(0f, -0.2f));
            Dekor(induk, "Peti_1", "Peti", new Vector2(-7.5f, -1.8f), new Vector2(0.9f, 0.7f), new Vector2(0f, -0.1f));
            Dekor(induk, "Peti_2", "Peti", new Vector2(-6.6f, -1.9f), new Vector2(0.9f, 0.7f), new Vector2(0f, -0.1f));

            // Kamera pixel perfect: PPU 16, referensi 320x180 (kelipatan bulat di 1920x1080).
            var kamera = Camera.main;
            kamera.clearFlags = CameraClearFlags.SolidColor;
            kamera.backgroundColor = new Color(0.07f, 0.06f, 0.12f);
            var ppc = kamera.GetComponent<PixelPerfectCamera>();
            if (ppc == null) ppc = kamera.gameObject.AddComponent<PixelPerfectCamera>();
            ppc.assetsPPU = 16;
            ppc.refResolutionX = 320;
            ppc.refResolutionY = 180;
            ppc.cropFrame = PixelPerfectCamera.CropFrame.None;
            ppc.gridSnapping = PixelPerfectCamera.GridSnapping.None;

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            return "Aset terpasang ke " + Scene;
        }

        private static GameObject Atur(string nama, Sprite sprite, Vector3 posisi, int urutan, Vector2? ukuran)
        {
            var go = GameObject.Find(nama);
            go.transform.position = posisi;
            go.transform.localScale = Vector3.one;
            var sr = go.GetComponent<SpriteRenderer>();
            sr.sprite = sprite;
            sr.color = Color.white;
            sr.sortingOrder = urutan;
            return go;
        }

        private static void AturDinding(string nama, Sprite sprite, Vector3 posisi, Vector2 ukuran)
        {
            var go = Atur(nama, sprite, posisi, -3, ukuran);
            var kotak = go.GetComponent<BoxCollider2D>();
            kotak.size = ukuran;
            kotak.offset = Vector2.zero;
        }

        private static void Warnai(GameObject go, Color warna, int urutan)
        {
            var sr = go.GetComponent<SpriteRenderer>();
            sr.color = warna;
            sr.sortingOrder = urutan;
        }

        private static void GantiGambar(string indukNama, string spriteNama)
        {
            var induk = GameObject.Find(indukNama);
            var gambar = induk.transform.Find("Gambar");
            gambar.localScale = Vector3.one;
            gambar.localPosition = Vector3.zero;
            var sr = gambar.GetComponent<SpriteRenderer>();
            sr.sprite = Muat(spriteNama);
            sr.color = Color.white;
            sr.sortingOrder = 0;
        }

        private static void IsiArray(SerializedObject so, string properti, string arah)
        {
            var p = so.FindProperty(properti);
            p.arraySize = 3;
            for (int i = 0; i < 3; i++)
                p.GetArrayElementAtIndex(i).objectReferenceValue = Muat($"Pemain_{arah}_{i}");
        }

        private static void Dekor(GameObject induk, string nama, string sprite, Vector2 posisi, Vector2 ukuranKotak, Vector2 offsetKotak)
        {
            var go = new GameObject(nama);
            go.transform.SetParent(induk.transform, false);
            go.transform.position = posisi;
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = Muat(sprite);
            sr.sortingOrder = 0;
            var kotak = go.AddComponent<BoxCollider2D>();
            kotak.size = ukuranKotak;
            kotak.offset = offsetKotak;
        }
    }
}
#endif
