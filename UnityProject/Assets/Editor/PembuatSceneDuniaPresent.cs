#if UNITY_EDITOR
using System.IO;
using TenseQuest.View;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Tilemaps;

namespace TenseQuest.EditorTools
{
    // Membangun scene DuniaPresent (Clockwork Town, 40x30 ubin): lantai, dinding berkolisi, dekor, empat zona anomali,
    // altar di tengah, dan kamera follow. Bahan awal: scene Misi (UI, pemain, bootstrap). Aman dijalankan ulang.
    public static class PembuatSceneDuniaPresent
    {
        public const int Lebar = 40, Tinggi = 30;
        // Konfigurasi dunia yang sedang dibangun (Present atau Past). Builder yang sama dipakai keduanya.
        private static string ScenePath = "Assets/Scenes/DuniaPresent.unity";
        private static string FolderUbin = "Assets/Art/Present/Tiles";
        private static string kodeDunia = "PRESENT";
        private static int nomorMisiAwal = 1;
        private static Color warnaLantai = Color.white;
        private static Color warnaDinding = Color.white;
        private static Color warnaLatar = Color.white;
        private static Color[] warnaNpcDunia = { Color.white, new Color(1f, 0.8f, 0.85f), new Color(0.8f, 0.9f, 1f), new Color(0.85f, 1f, 0.8f) };

        private static string IdMisi(int indeks) => $"{kodeDunia}_M{nomorMisiAwal + indeks}";

        private static readonly Vector2[] PusatZona =
        {
            new Vector2(-10f, 7f), new Vector2(10f, 7f), new Vector2(-10f, -7f), new Vector2(10f, -7f)
        };

        private static Sprite Muat(string nama) =>
            AssetDatabase.LoadAssetAtPath<Sprite>($"{PembuatAsetPiksel.Folder}/{nama}.png");

        [MenuItem("TenseQuest/Buat Scene Dunia Present")]
        public static void Buat()
        {
            ScenePath = "Assets/Scenes/DuniaPresent.unity";
            FolderUbin = "Assets/Art/Present/Tiles";
            kodeDunia = "PRESENT";
            nomorMisiAwal = 1;
            warnaLantai = warnaDinding = warnaLatar = Color.white;
            warnaNpcDunia = new[] { Color.white, new Color(1f, 0.8f, 0.85f), new Color(0.8f, 0.9f, 1f), new Color(0.85f, 1f, 0.8f) };
            Bangun();
        }

        // Past World (Ancient Stone Citadel): tata letak sama, palet batu pasir dan nama zona/misi PAST_M5..M8.
        [MenuItem("TenseQuest/Buat Scene Dunia Past")]
        public static void BuatPast()
        {
            ScenePath = "Assets/Scenes/DuniaPast.unity";
            FolderUbin = "Assets/Art/Past/Tiles";
            kodeDunia = "PAST";
            nomorMisiAwal = 5;
            warnaLantai = new Color(1f, 0.62f, 0.4f);
            warnaDinding = new Color(0.62f, 0.6f, 0.72f);
            warnaLatar = new Color(0.45f, 0.38f, 0.32f);
            warnaNpcDunia = new[] { new Color(0.8f, 0.85f, 1f), new Color(1f, 0.85f, 0.6f), new Color(0.85f, 0.75f, 1f), new Color(0.9f, 0.9f, 0.75f) };
            Bangun();
        }

        private static void Bangun()
        {
            PembuatAsetPiksel.Buat();
            Directory.CreateDirectory(FolderUbin);
            AssetDatabase.Refresh();
            // Mulai dari scene Misi dan simpan ke DuniaPresent (menimpa placeholder, GUID .meta tetap).
            var asal = EditorSceneManager.OpenScene("Assets/Scenes/Misi.unity");
            EditorSceneManager.SaveScene(asal, ScenePath, true);
            var scene = EditorSceneManager.OpenScene(ScenePath);

            // Ubin dibuat setelah scene dibuka: membuka scene membuang aset yang tidak terpakai sehingga referensi lama jadi null.
            Tile[] rumput = { BuatUbin("Rumput_A"), BuatUbin("Rumput_B"), BuatUbin("Rumput_C") };
            Tile batu = BuatUbin("Batu");
            Tile dinding = BuatUbin("Dinding");

            foreach (string nama in new[] { "Lantai", "Dinding", "Penghalang", "Dekorasi" })
            {
                var lama = GameObject.Find(nama);
                if (lama != null) Object.DestroyImmediate(lama);
            }

            var latar = GameObject.Find("Latar");
            latar.transform.position = Vector3.zero;
            latar.transform.localScale = new Vector3(Lebar + 40f, Tinggi + 40f, 1f);
            var srLatar = latar.GetComponent<SpriteRenderer>();
            if (srLatar != null) srLatar.color = warnaLatar;

            BuatTilemap(rumput, batu, dinding);
            BuatDekor();
            PasangZona();

            var pemain = GameObject.Find("Pemain");
            pemain.transform.position = new Vector3(0f, -3.5f, 0f);
            var soPemain = new SerializedObject(pemain.GetComponent<TopDownPlayerView>());
            soPemain.FindProperty("batasiKeLayarKamera").boolValue = false;
            soPemain.ApplyModifiedPropertiesWithoutUndo();

            var boot = Object.FindFirstObjectByType<SceneBootstrap>();
            var soBoot = new SerializedObject(boot);
            soBoot.FindProperty("idMisi").stringValue = IdMisi(0);
            soBoot.FindProperty("posisiAltar").vector2Value = new Vector2(0f, 0.5f);
            soBoot.FindProperty("ambangAltar").intValue = 100;
            soBoot.ApplyModifiedPropertiesWithoutUndo();

            var kamera = Camera.main;
            kamera.transform.position = new Vector3(pemain.transform.position.x, pemain.transform.position.y, -10f);
            var ikut = kamera.GetComponent<KameraIkutView>() ?? kamera.gameObject.AddComponent<KameraIkutView>();
            ikut.Atur(pemain.transform, new Vector2(Lebar, Tinggi), Vector2.zero);

            if (Object.FindFirstObjectByType<ResetCepatView>() == null)
            {
                var alur = new GameObject("Alur");
                alur.AddComponent<ResetCepatView>();
                alur.AddComponent<KeluarDuniaView>();
            }

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            Debug.Log($"Scene {kodeDunia} dibuat.");
        }

        private static Tile BuatUbin(string nama)
        {
            string path = $"{FolderUbin}/{nama}.asset";
            var ubin = AssetDatabase.LoadAssetAtPath<Tile>(path);
            if (ubin == null)
            {
                ubin = ScriptableObject.CreateInstance<Tile>();
                AssetDatabase.CreateAsset(ubin, path);
            }

            ubin.sprite = Muat("Tile_" + nama);
            ubin.colliderType = nama == "Dinding" ? Tile.ColliderType.Grid : Tile.ColliderType.None;
            EditorUtility.SetDirty(ubin);
            return ubin;
        }

        private static void BuatTilemap(Tile[] rumput, Tile batu, Tile dinding)
        {
            var grid = new GameObject("Grid", typeof(Grid));
            var lantai = new GameObject("Lantai", typeof(Tilemap), typeof(TilemapRenderer));
            lantai.transform.SetParent(grid.transform, false);
            lantai.GetComponent<TilemapRenderer>().sortingOrder = -5;
            var tmLantai = lantai.GetComponent<Tilemap>();
            tmLantai.color = warnaLantai;

            var tembok = new GameObject("Dinding", typeof(Tilemap), typeof(TilemapRenderer), typeof(TilemapCollider2D));
            tembok.transform.SetParent(grid.transform, false);
            tembok.GetComponent<TilemapRenderer>().sortingOrder = -3;
            var tmDinding = tembok.GetComponent<Tilemap>();
            tmDinding.color = warnaDinding;

            int x0 = -Lebar / 2, y0 = -Tinggi / 2;
            for (int x = x0; x < x0 + Lebar; x++)
                for (int y = y0; y < y0 + Tinggi; y++)
                {
                    bool jalan = (y >= -1 && y <= 1) || (x >= -1 && x <= 1);
                    bool plaza = x >= -5 && x < 5 && y >= -5 && y < 5;
                    bool padZona = false;
                    foreach (Vector2 p in PusatZona)
                        if (Mathf.Abs(x + 0.5f - p.x) <= 4f && Mathf.Abs(y + 0.5f - p.y) <= 2.5f) padZona = true;

                    Tile t = jalan || plaza || padZona ? batu : rumput[Acak(x, y) % 3];
                    tmLantai.SetTile(new Vector3Int(x, y, 0), t);

                    bool tepi = x == x0 || y == y0 || x == x0 + Lebar - 1 || y == y0 + Tinggi - 1;
                    if (tepi)
                    {
                        tmDinding.SetTile(new Vector3Int(x, y, 0), dinding);
                    }
                }
        }

        private static int Acak(int x, int y)
        {
            unchecked
            {
                uint h = (uint)(x * 73856093) ^ (uint)(y * 19349663);
                h ^= h >> 13;
                h *= 0x5bd1e995;
                return (int)((h >> 8) & 0x7fff);
            }
        }

        private static void BuatDekor()
        {
            var induk = new GameObject("Dekorasi");
            // Pohon di sela zona dan dekat tepi; semak dan peti di pinggir zona. Semua berkolisi di bagian bawah.
            Vector2[] pohon =
            {
                new Vector2(-17f, 12f), new Vector2(-4f, 12.5f), new Vector2(4f, 12.5f), new Vector2(17f, 12f),
                new Vector2(-17f, -12f), new Vector2(-4f, -12.5f), new Vector2(4f, -12.5f), new Vector2(17f, -12f),
                new Vector2(-17f, 0.5f), new Vector2(17f, 0.5f), new Vector2(-6.5f, 3.5f), new Vector2(6.5f, -3.5f),
                new Vector2(-6.5f, -3.5f), new Vector2(6.5f, 3.5f)
            };
            for (int i = 0; i < pohon.Length; i++)
                Dekor(induk, "Pohon_" + i, "Pohon", pohon[i], new Vector2(0.9f, 0.5f), new Vector2(0f, -0.9f));

            Vector2[] semak = { new Vector2(-14f, 3f), new Vector2(14f, 3f), new Vector2(-14f, -3.4f), new Vector2(14f, -3.4f), new Vector2(-2.5f, 8f), new Vector2(2.5f, -8f) };
            for (int i = 0; i < semak.Length; i++)
                Dekor(induk, "Semak_" + i, "Semak", semak[i], new Vector2(0.8f, 0.5f), new Vector2(0f, -0.2f));
        }

        private static void PasangZona()
        {
            // Zona 1 (PRESENT_M1) memakai objek interaksi dari scene Misi; geser ke pusat zona.
            Vector2 p1 = PusatZona[0];
            Geser("Petunjuk_Papan", new Vector2(p1.x - 2.5f, p1.y + 2f));
            Geser("Petunjuk_Lonceng", new Vector2(p1.x + 2.5f, p1.y + 2f));
            Geser("NPC_MasterHendra", new Vector2(p1.x, p1.y - 1.5f));

            for (int i = 0; i < 4; i++)
            {
                var zona = new GameObject($"Zona_{IdMisi(i)}");
                zona.transform.position = PusatZona[i];
                var view = zona.AddComponent<ZonaAnomaliView>();
                view.Atur(IdMisi(i), new Vector2(12f, 9f));

                if (i == 0)
                {
                    foreach (string nama in new[] { "Petunjuk_Papan", "Petunjuk_Lonceng", "NPC_MasterHendra" })
                    {
                        var go = GameObject.Find(nama);
                        var soObj = new SerializedObject(go.GetComponent<InteractableView>());
                        soObj.FindProperty("idMisi").stringValue = IdMisi(0);
                        soObj.ApplyModifiedPropertiesWithoutUndo();
                    }

                    var so = new SerializedObject(Object.FindFirstObjectByType<AnomalyZoneView>());
                    so.FindProperty("zonaLokal").objectReferenceValue = view;
                    so.ApplyModifiedPropertiesWithoutUndo();
                }
                else
                {
                    PasangObjekMisi(i, PusatZona[i]);
                }
            }

            // Semua objek interaksi (kecuali altar, dibuat saat runtime) didaftarkan ke pemain.
            var semua = Object.FindObjectsByType<InteractableView>(FindObjectsInactive.Include);
            var pemain = Object.FindFirstObjectByType<PemainInteraksiView>();
            var soPemain = new SerializedObject(pemain);
            var daftar = soPemain.FindProperty("objek");
            daftar.arraySize = semua.Length;
            for (int k = 0; k < semua.Length; k++)
                daftar.GetArrayElementAtIndex(k).objectReferenceValue = semua[k];
            soPemain.ApplyModifiedPropertiesWithoutUndo();
        }

        // Menggandakan objek interaksi zona 1 (2 petunjuk + NPC) ke zona lain, dengan id misi dan warna NPC berbeda.
        private static void PasangObjekMisi(int indeksZona, Vector2 pusat)
        {
            string id = IdMisi(indeksZona);
            Color[] warnaNpc = warnaNpcDunia;
            (string asal, Vector2 geser)[] objek =
            {
                ("Petunjuk_Papan", new Vector2(-2.5f, 2f)),
                ("Petunjuk_Lonceng", new Vector2(2.5f, 2f)),
                ("NPC_MasterHendra", new Vector2(0f, -1.5f))
            };
            foreach (var (asal, geser) in objek)
            {
                var sumber = GameObject.Find(asal);
                var salinan = Object.Instantiate(sumber);
                salinan.name = asal + "_M" + (indeksZona + 1);
                salinan.transform.position = pusat + geser;
                var so = new SerializedObject(salinan.GetComponent<InteractableView>());
                so.FindProperty("idMisi").stringValue = id;
                so.ApplyModifiedPropertiesWithoutUndo();
                if (asal.StartsWith("NPC"))
                    salinan.transform.Find("Gambar").GetComponent<SpriteRenderer>().color = warnaNpc[indeksZona];
            }
        }

        private static void Geser(string nama, Vector2 posisi)
        {
            var go = GameObject.Find(nama);
            if (go != null) go.transform.position = posisi;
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
