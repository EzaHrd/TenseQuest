#if UNITY_EDITOR
using System.Collections.Generic;
using TenseQuest.View;
using TMPro;
using Unity.Cinemachine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.Tilemaps;

namespace TenseQuest.EditorTools
{
    // Membangun peta luas DuniaPresent (Clockwork Town, 112x84 ubin HD-2D) dengan 6 distrik eksplorasi,
    // kanal air & 4 jembatan batu, bangunan kota, rambu penunjuk arah, warga kota, dan kamera Cinemachine 3.
    public static class PembuatDuniaPresentLuasHD
    {
        public const int Lebar = 112;
        public const int Tinggi = 84;
        private const string ScenePath = "Assets/Scenes/DuniaPresent.unity";
        private const string FolderSpriteHD = "Assets/Sprites/ClockworkTownHD";
        private const string FolderTileHD = "Assets/Tiles/ClockworkTownHD";

        // Pusat distrik utama
        private static readonly Vector2 PosAltar = new Vector2(0f, 1.0f);
        private static readonly Vector2 PosSpawnPemain = new Vector2(0f, -4.5f);
        private static readonly Vector2 PosZonaM1 = new Vector2(-31f, 6.5f);   // West: Clockmaker's Workshop
        private static readonly Vector2 PosZonaM2 = new Vector2(29f, 7.5f);    // East: Market Square
        private static readonly Vector2 PosZonaM3 = new Vector2(-12f, 24.5f);  // North: Archive Library (Academy)
        private static readonly Vector2 PosZonaM4 = new Vector2(29f, -23.5f);  // Southeast: Gardener's Yard
        private static readonly Vector2 PosAcademy = new Vector2(0f, 31.8f);   // North centerpiece
        private static readonly Vector2 PosWindmill = new Vector2(-39f, 28.5f);// Northwest overlook
        private static readonly Vector2 PosDepot = new Vector2(-31f, -24.5f);  // Southwest Steam Train Depot

        [MenuItem("TenseQuest/Bangun Dunia Present Luas (112x84 HD-2D + Cinemachine)")]
        public static string Bangun()
        {
            SiapkanImporSpriteBaru();
            Tile[] ubinAir = SiapkanUbinAir();

            var scene = EditorSceneManager.OpenScene(ScenePath);

            // Muat ubin HD-2D yang sudah ada
            Tile[,] rumput =
            {
                { MuatTile("Tile_HD_Grass_0_0"), MuatTile("Tile_HD_Grass_0_1") },
                { MuatTile("Tile_HD_Grass_1_0"), MuatTile("Tile_HD_Grass_1_1") }
            };
            Tile[,] batu =
            {
                { MuatTile("Tile_HD_Cobble_0_0"), MuatTile("Tile_HD_Cobble_0_1") },
                { MuatTile("Tile_HD_Cobble_1_0"), MuatTile("Tile_HD_Cobble_1_1") }
            };
            Tile[,] air =
            {
                { ubinAir[0], ubinAir[1] },
                { ubinAir[2], ubinAir[3] }
            };
            Tile dinding = MuatTile("Tile_HD_BorderWall");

            // Bersihkan kontainer buatan sebelumnya agar aman dijalankan berulang (idempotent)
            foreach (string namaLama in new[]
            {
                "Dekorasi",
                "DistrikKotaHD",
                "InteraksiDuniaHD",
                "CM_PlayerFollowCamera",
                "WorldCameraBounds"
            })
            {
                var lama = GameObject.Find(namaLama);
                if (lama != null)
                {
                    Object.DestroyImmediate(lama);
                }
            }

            // Perluas latar belakang luar peta
            var latar = GameObject.Find("Latar");
            if (latar != null)
            {
                latar.transform.position = Vector3.zero;
                latar.transform.localScale = new Vector3(Lebar + 60f, Tinggi + 60f, 1f);
            }

            BangunTilemapLuas(rumput, batu, air, dinding);
            AturPosisiEmpatZonaDanAltar();

            var indukDistrik = new GameObject("DistrikKotaHD");
            var indukDekor = new GameObject("Dekorasi");
            var indukInfo = new GameObject("InteraksiDuniaHD");
            var daftarTerlarangPohon = new List<Rect>();

            BangunBangunanDanJembatan(indukDistrik.transform, daftarTerlarangPohon);
            BangunLampuBangkuDanPagar(indukDekor.transform, daftarTerlarangPohon);
            BangunRambuDanWargaKota(indukInfo.transform, daftarTerlarangPohon);
            BangunHutanDanTaman(indukDekor.transform, daftarTerlarangPohon);

            var pemain = GameObject.Find("Pemain");
            SiapkanPemainHD(pemain);
            SiapkanKameraCinemachine(pemain);
            SiapkanBootstrapDanDaftarInteraksi(pemain);

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            AssetDatabase.SaveAssets();

            return $"DuniaPresent diperluas ke {Lebar}x{Tinggi} ubin HD-2D + Cinemachine follow.";
        }

        private static void SiapkanImporSpriteBaru()
        {
            (string nama, float ppu, Vector2 pivot)[] daftar =
            {
                ("HD_Traveler_Back", 294.8387f, new Vector2(0.5f, 0.06f)),
                ("HD_Traveler_Side", 294.8387f, new Vector2(0.5f, 0.06f)),
                ("HD_GrandAcademy", 92f, new Vector2(0.5f, 0.08f)),
                ("HD_VillageCottage", 104f, new Vector2(0.5f, 0.12f)),
                ("HD_MarketStall", 112f, new Vector2(0.5f, 0.12f)),
                ("HD_Windmill", 96f, new Vector2(0.5f, 0.10f)),
                ("HD_StoneBridge", 96f, new Vector2(0.5f, 0.50f)),
                ("HD_Signpost", 150f, new Vector2(0.5f, 0.08f)),
                ("HD_WoodenFence", 115f, new Vector2(0.5f, 0.12f)),
                ("HD_Water_0_0", 256f, new Vector2(0.5f, 0.5f)),
                ("HD_Water_0_1", 256f, new Vector2(0.5f, 0.5f)),
                ("HD_Water_1_0", 256f, new Vector2(0.5f, 0.5f)),
                ("HD_Water_1_1", 256f, new Vector2(0.5f, 0.5f))
            };

            foreach (var (nama, ppu, pivot) in daftar)
            {
                string path = $"{FolderSpriteHD}/{nama}.png";
                var imp = AssetImporter.GetAtPath(path) as TextureImporter;
                if (imp == null)
                {
                    AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
                    imp = AssetImporter.GetAtPath(path) as TextureImporter;
                }

                if (imp == null)
                {
                    Debug.LogWarning("Sprite HD tidak ditemukan: " + path);
                    continue;
                }

                bool ubah = false;
                if (imp.textureType != TextureImporterType.Sprite) { imp.textureType = TextureImporterType.Sprite; ubah = true; }
                if (imp.spriteImportMode != SpriteImportMode.Single) { imp.spriteImportMode = SpriteImportMode.Single; ubah = true; }
                if (Mathf.Abs(imp.spritePixelsPerUnit - ppu) > 0.01f) { imp.spritePixelsPerUnit = ppu; ubah = true; }
                if (imp.filterMode != FilterMode.Bilinear) { imp.filterMode = FilterMode.Bilinear; ubah = true; }
                if (imp.textureCompression != TextureImporterCompression.Uncompressed) { imp.textureCompression = TextureImporterCompression.Uncompressed; ubah = true; }
                if (imp.mipmapEnabled) { imp.mipmapEnabled = false; ubah = true; }
                if (!imp.alphaIsTransparency) { imp.alphaIsTransparency = true; ubah = true; }

                var settings = new TextureImporterSettings();
                imp.ReadTextureSettings(settings);
                if (settings.spriteAlignment != (int)SpriteAlignment.Custom ||
                    Vector2.Distance(settings.spritePivot, pivot) > 0.002f ||
                    settings.spriteMeshType != SpriteMeshType.FullRect)
                {
                    settings.spriteAlignment = (int)SpriteAlignment.Custom;
                    settings.spritePivot = pivot;
                    settings.spriteMeshType = SpriteMeshType.FullRect;
                    imp.SetTextureSettings(settings);
                    ubah = true;
                }

                if (ubah)
                {
                    imp.SaveAndReimport();
                }
            }
        }

        private static Tile[] SiapkanUbinAir()
        {
            string[] nama = { "HD_Water_0_0", "HD_Water_0_1", "HD_Water_1_0", "HD_Water_1_1" };
            var hasil = new Tile[4];
            for (int i = 0; i < 4; i++)
            {
                string tilePath = $"{FolderTileHD}/Tile_{nama[i]}.asset";
                var ubin = AssetDatabase.LoadAssetAtPath<Tile>(tilePath);
                if (ubin == null)
                {
                    ubin = ScriptableObject.CreateInstance<Tile>();
                    AssetDatabase.CreateAsset(ubin, tilePath);
                }

                ubin.sprite = MuatSprite(nama[i]);
                ubin.color = Color.white;
                ubin.colliderType = Tile.ColliderType.Grid;
                EditorUtility.SetDirty(ubin);
                hasil[i] = ubin;
            }

            string palettePath = $"{FolderTileHD}/ClockworkTownHDPalette.prefab";
            if (System.IO.File.Exists(palettePath))
            {
                GameObject isiPalette = PrefabUtility.LoadPrefabContents(palettePath);
                Tilemap tmPalette = isiPalette.GetComponentInChildren<Tilemap>();
                if (tmPalette != null)
                {
                    tmPalette.SetTile(new Vector3Int(8, 0, 0), hasil[0]);
                    tmPalette.SetTile(new Vector3Int(9, 0, 0), hasil[1]);
                    tmPalette.SetTile(new Vector3Int(8, 1, 0), hasil[2]);
                    tmPalette.SetTile(new Vector3Int(9, 1, 0), hasil[3]);
                    PrefabUtility.SaveAsPrefabAsset(isiPalette, palettePath);
                }

                PrefabUtility.UnloadPrefabContents(isiPalette);
            }

            return hasil;
        }

        private static Sprite MuatSprite(string nama) =>
            AssetDatabase.LoadAssetAtPath<Sprite>($"{FolderSpriteHD}/{nama}.png");

        private static Tile MuatTile(string nama) =>
            AssetDatabase.LoadAssetAtPath<Tile>($"{FolderTileHD}/{nama}.asset");

        private static bool DiJembatanSelatan(int x, int y)
        {
            if (y < -13 || y > -8) return false;
            return (x >= -2 && x <= 1) || (x >= 27 && x <= 30) || (x >= -30 && x <= -27);
        }

        private static bool DiJembatanSungaiBarat(int x, int y)
        {
            return x >= -21 && x <= -16 && ((y >= 4 && y <= 8) || (y >= 22 && y <= 25));
        }

        private static bool AdalahAirKanal(int x, int y)
        {
            int x0 = -Lebar / 2, y0 = -Tinggi / 2;
            if (x <= x0 + 1 || x >= x0 + Lebar - 2 || y <= y0 + 1 || y >= y0 + Tinggi - 2)
            {
                return false;
            }

            // Kanal utama Timur-Barat di selatan plaza pusat
            bool kanalSelatan = y >= -12 && y <= -9;
            if (kanalSelatan && !DiJembatanSelatan(x, y))
            {
                return true;
            }

            // Anak sungai Barat yang mengalir dari mata air utara dekat kincir angin ke kanal selatan
            bool sungaiBarat = x >= -20 && x <= -18 && y >= -9 && y <= 35;
            if (sungaiBarat && !DiJembatanSungaiBarat(x, y))
            {
                return true;
            }

            // Kolam air terjun kecil di hulu sungai barat laut
            float dxPool = x + 19f;
            float dyPool = y - 35.5f;
            if (dxPool * dxPool + dyPool * dyPool <= 10.5f)
            {
                return true;
            }

            return false;
        }

        private static bool AdalahJalanAtauPlaza(int x, int y)
        {
            // Plaza Kristal Pusat
            if (x >= -9 && x <= 8 && y >= -7 && y <= 8) return true;

            // Boulevard Raya Utara-Selatan (dari Promenade Selatan melewati jembatan pusat hingga Akademi)
            if (x >= -3 && x <= 2 && y >= -26 && y <= 31) return true;

            // Teras Grand Chronos Academy & Archive Courtyard (Utara)
            if (x >= -19 && x <= 18 && y >= 20 && y <= 30) return true;

            // Jalan Raya Timur-Barat Utama (menghubungkan Artisans Quarter, Plaza Pusat, dan Marketplace)
            if (y >= 4 && y <= 8 && x >= -40 && x <= 40) return true;

            // Pelataran Distrik 1: Clockmaker's Workshop (Barat)
            if (x >= -38 && x <= -24 && y >= 1 && y <= 12) return true;

            // Jalur Barat Laut menuju Kincir Angin & Ladang (melewati jembatan hulu)
            if (x >= -41 && x <= -37 && y >= 8 && y <= 28) return true;
            if (x >= -44 && x <= -34 && y >= 24 && y <= 30) return true;
            if (y >= 23 && y <= 25 && x >= -38 && x <= -12) return true;

            // Pelataran Distrik 2: Market Square & Bakery (Timur)
            if (x >= 21 && x <= 41 && y >= 2 && y <= 15) return true;

            // Jalur Hutan Rahasia Timur Laut menuju Sundial Overlook
            if (y >= 24 && y <= 26 && x >= 18 && x <= 42) return true;
            if (x >= 38 && x <= 44 && y >= 24 && y <= 31) return true;

            // Koridor Timur Selatan melewati Jembatan Timur ke Botanical Conservatory
            if (x >= 27 && x <= 30 && y >= -26 && y <= 3) return true;

            // Pelataran Distrik 4: Botanical Gardens & Conservatory (Tenggara)
            if (x >= 21 && x <= 39 && y >= -29 && y <= -17) return true;
            // Jalur Taman Rahasia Tenggara
            if (y >= -31 && y <= -29 && x >= 35 && x <= 46) return true;

            // Promenade Selatan sepanjang tepi selatan kanal & jalur menuju Steam Train Depot
            if (y >= -17 && y <= -14 && x >= -34 && x <= 29) return true;
            if (x >= -30 && x <= -27 && y >= -26 && y <= -8) return true;

            // Pelataran Steam Train Depot (Barat Daya)
            if (x >= -39 && x <= -23 && y >= -29 && y <= -20) return true;
            // Koridor penghubung Barat antara Artisans Quarter dan Depot Barat Daya
            if (x >= -30 && x <= -27 && y >= -12 && y <= 2) return true;

            return false;
        }

        private static void BangunTilemapLuas(Tile[,] rumput, Tile[,] batu, Tile[,] air, Tile dinding)
        {
            var gridGo = GameObject.Find("Grid");
            if (gridGo == null)
            {
                gridGo = new GameObject("Grid", typeof(Grid));
            }

            // Bersihkan anak tilemap lama dan bangun 3 lapisan bersih: Lantai, Air (berkolisi), Dinding (berkolisi)
            var anakLama = new List<GameObject>();
            foreach (Transform ch in gridGo.transform)
            {
                anakLama.Add(ch.gameObject);
            }

            foreach (GameObject go in anakLama)
            {
                Object.DestroyImmediate(go);
            }

            var lantaiGo = new GameObject("Lantai", typeof(Tilemap), typeof(TilemapRenderer));
            lantaiGo.transform.SetParent(gridGo.transform, false);
            lantaiGo.GetComponent<TilemapRenderer>().sortingOrder = -12;
            var tmLantai = lantaiGo.GetComponent<Tilemap>();

            var airGo = new GameObject("Air", typeof(Tilemap), typeof(TilemapRenderer), typeof(TilemapCollider2D));
            airGo.transform.SetParent(gridGo.transform, false);
            airGo.GetComponent<TilemapRenderer>().sortingOrder = -10;
            var tmAir = airGo.GetComponent<Tilemap>();

            var dindingGo = new GameObject("Dinding", typeof(Tilemap), typeof(TilemapRenderer), typeof(TilemapCollider2D));
            dindingGo.transform.SetParent(gridGo.transform, false);
            dindingGo.GetComponent<TilemapRenderer>().sortingOrder = -6;
            var tmDinding = dindingGo.GetComponent<Tilemap>();

            int x0 = -Lebar / 2;
            int y0 = -Tinggi / 2;
            for (int x = x0; x < x0 + Lebar; x++)
            {
                int ix = ((x % 2) + 2) % 2;
                for (int y = y0; y < y0 + Tinggi; y++)
                {
                    int iy = ((y % 2) + 2) % 2;
                    var sel = new Vector3Int(x, y, 0);

                    bool tepi = x == x0 || y == y0 || x == x0 + Lebar - 1 || y == y0 + Tinggi - 1;
                    if (tepi)
                    {
                        tmLantai.SetTile(sel, rumput[iy, ix]);
                        tmDinding.SetTile(sel, dinding);
                        continue;
                    }

                    if (AdalahAirKanal(x, y))
                    {
                        tmLantai.SetTile(sel, rumput[iy, ix]);
                        tmAir.SetTile(sel, air[iy, ix]);
                        continue;
                    }

                    bool jalan = AdalahJalanAtauPlaza(x, y);
                    tmLantai.SetTile(sel, jalan ? batu[iy, ix] : rumput[iy, ix]);
                }
            }
        }

        private static void AturPosisiEmpatZonaDanAltar()
        {
            var altar = GameObject.Find("Altar_Kristal");
            if (altar != null)
            {
                altar.transform.position = PosAltar;
            }

            // Zona 1 — Clockmaker's Workshop (West Artisans District)
            Pindah("Zona_PRESENT_M1", PosZonaM1);
            Pindah("Petunjuk_Papan", PosZonaM1 + new Vector2(-3.35f, 1.15f));
            Pindah("Petunjuk_Lonceng", PosZonaM1 + new Vector2(-3.35f, -1.55f));
            Pindah("NPC_MasterHendra", PosZonaM1 + new Vector2(3.15f, -0.95f));

            // Zona 2 — Market Square (East Marketplace District)
            Pindah("Zona_PRESENT_M2", PosZonaM2);
            Pindah("Petunjuk_Papan_M2", PosZonaM2 + new Vector2(-3.25f, 1.15f));
            Pindah("Petunjuk_Lonceng_M2", PosZonaM2 + new Vector2(-3.25f, -1.55f));
            Pindah("NPC_MasterHendra_M2", PosZonaM2 + new Vector2(3.15f, -0.95f));

            // Zona 3 — Archive Library (North Chronos Academy Courtyard)
            Pindah("Zona_PRESENT_M3", PosZonaM3);
            Pindah("Petunjuk_Papan_M3", PosZonaM3 + new Vector2(-3.25f, 1.15f));
            Pindah("Petunjuk_Lonceng_M3", PosZonaM3 + new Vector2(-3.25f, -1.55f));
            Pindah("NPC_MasterHendra_M3", PosZonaM3 + new Vector2(3.15f, -0.95f));

            // Zona 4 — Gardener's Yard (Southeast Botanical Conservatory)
            Pindah("Zona_PRESENT_M4", PosZonaM4);
            Pindah("Petunjuk_Papan_M4", PosZonaM4 + new Vector2(-3.25f, 1.15f));
            Pindah("Petunjuk_Lonceng_M4", PosZonaM4 + new Vector2(-3.25f, -1.55f));
            Pindah("NPC_MasterHendra_M4", PosZonaM4 + new Vector2(3.15f, -0.95f));
        }

        private static void BangunBangunanDanJembatan(Transform induk, List<Rect> terlarang)
        {
            // Zona terlarang pohon di sekitar Altar & 4 Zona Misi
            TambahTerlarang(terlarang, PosAltar, 14f, 12f);
            TambahTerlarang(terlarang, PosZonaM1, 13f, 10f);
            TambahTerlarang(terlarang, PosZonaM2, 13f, 10f);
            TambahTerlarang(terlarang, PosZonaM3, 13f, 10f);
            TambahTerlarang(terlarang, PosZonaM4, 13f, 10f);

            // 1. Grand Chronos Academy di puncak Boulevard Utara
            BuatBangunan(
                induk,
                "GrandChronosAcademy",
                "HD_GrandAcademy",
                PosAcademy,
                new Vector2(8.8f, 3.2f),
                new Vector2(0f, 1.8f),
                terlarang,
                13f,
                10f);

            // 2. Kincir Angin Barat Laut (Windmill Overlook)
            BuatBangunan(
                induk,
                "ClockworkWindmill",
                "HD_Windmill",
                PosWindmill,
                new Vector2(3.6f, 2.2f),
                new Vector2(0f, 1.1f),
                terlarang,
                9f,
                9f);

            // 3. Village Bakery di Marketplace Timur & Steam Train di Depot Barat Daya
            BuatBangunan(
                induk,
                "VillageBakery",
                "HD_Bakery",
                new Vector2(37.5f, 13.8f),
                new Vector2(3.8f, 2.1f),
                new Vector2(0f, 1.1f),
                terlarang,
                8f,
                7f);

            BuatBangunan(
                induk,
                "SteamTrainLocomotive",
                "HD_SteamTrain",
                PosDepot + new Vector2(-1.5f, 1.6f),
                new Vector2(4.6f, 2.0f),
                new Vector2(0f, 1.0f),
                terlarang,
                10f,
                8f);

            // 4. Rumah-rumah penduduk (Village Cottages) yang membingkai Plaza Pusat & tiap distrik (seperti foto referensi)
            (string nama, Vector2 pos, bool balikX)[] rumah =
            {
                ("Cottage_PlazaWest", new Vector2(-11.2f, 0.8f), false),
                ("Cottage_PlazaEastLower", new Vector2(11.2f, 1.0f), true),
                ("Cottage_PlazaNorthWest", new Vector2(-9.8f, 10.6f), false),
                ("Cottage_PlazaEast", new Vector2(11.4f, 10.6f), true),
                ("Cottage_ArtisanNorth", new Vector2(-37.2f, 12.2f), false),
                ("Cottage_ArtisanSouth", new Vector2(-24.2f, -0.8f), true),
                ("Cottage_AcademyEast", new Vector2(15.2f, 27.6f), true),
                ("Cottage_MarketSouth", new Vector2(21.5f, -0.5f), false),
                ("Cottage_CanalPromenade", new Vector2(11.5f, -19.5f), true),
                ("Cottage_DepotEast", new Vector2(-21.0f, -21.5f), false)
            };

            foreach (var (nama, pos, balik) in rumah)
            {
                var go = BuatBangunan(
                    induk,
                    nama,
                    "HD_VillageCottage",
                    pos,
                    new Vector2(3.9f, 2.1f),
                    new Vector2(0f, 1.1f),
                    terlarang,
                    7.5f,
                    6.5f);
                if (balik)
                {
                    go.GetComponent<SpriteRenderer>().flipX = true;
                }
            }

            // 5. Lapak-lapak Pasar (Red & White Striped Market Stalls) di Plaza & Market Square
            (string nama, Vector2 pos, bool balikX)[] lapak =
            {
                ("MarketStall_PlazaWest", new Vector2(-8.4f, -0.8f), false),
                ("MarketStall_PlazaEastLower", new Vector2(8.4f, -0.8f), true),
                ("MarketStall_PlazaNorthEast", new Vector2(7.8f, 8.8f), true),
                ("MarketStall_East1", new Vector2(22.5f, 12.2f), false),
                ("MarketStall_East2", new Vector2(27.0f, 13.4f), false),
                ("MarketStall_East3", new Vector2(36.8f, 5.2f), true),
                ("MarketStall_AcademyCourtyard", new Vector2(9.2f, 22.0f), true)
            };

            foreach (var (nama, pos, balik) in lapak)
            {
                var go = BuatBangunan(
                    induk,
                    nama,
                    "HD_MarketStall",
                    pos,
                    new Vector2(3.0f, 1.6f),
                    new Vector2(0f, 0.85f),
                    terlarang,
                    6f,
                    5.5f);
                if (balik)
                {
                    go.GetComponent<SpriteRenderer>().flipX = true;
                }
            }

            // 6. Air Mancur Taman Tambahan di Academy Courtyard, Botanical Garden, & Sundial Overlook
            (string nama, Vector2 pos)[] airMancur =
            {
                ("CourtyardFountain_AcademyEast", new Vector2(13.5f, 23.5f)),
                ("GardenFountain_Southeast", new Vector2(38.5f, -23.5f)),
                ("SundialFountain_Northeast", new Vector2(41.0f, 28.0f))
            };

            foreach (var (nama, pos) in airMancur)
            {
                BuatBangunan(
                    induk,
                    nama,
                    "HD_Fountain",
                    pos,
                    new Vector2(2.6f, 1.6f),
                    new Vector2(0f, 0.7f),
                    terlarang,
                    6f,
                    5.5f);
            }

            // 7. Tiga Jembatan Batu Melengkung Utara-Selatan melintasi Kanal Selatan
            BuatJembatanUtaraSelatan(induk, "StoneBridge_CentralPlaza", new Vector2(-0.5f, -10.5f), terlarang);
            BuatJembatanUtaraSelatan(induk, "StoneBridge_EastGarden", new Vector2(28.5f, -10.5f), terlarang);
            BuatJembatanUtaraSelatan(induk, "StoneBridge_SouthwestDepot", new Vector2(-28.5f, -10.5f), terlarang);
        }

        private static void BuatJembatanUtaraSelatan(Transform induk, string nama, Vector2 posisi, List<Rect> terlarang)
        {
            var go = new GameObject(nama);
            go.transform.SetParent(induk, false);
            go.transform.position = posisi;

            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = MuatSprite("HD_StoneBridge");
            sr.sortingOrder = -9; // Tepat di atas air (-10) namun di bawah kaki karakter

            // Pagar batu kiri & kanan jembatan menahan pemain agar tidak jatuh ke air
            var pagarKiri = new GameObject("ParapetLeft");
            pagarKiri.transform.SetParent(go.transform, false);
            var colKiri = pagarKiri.AddComponent<BoxCollider2D>();
            colKiri.offset = new Vector2(-1.55f, 0f);
            colKiri.size = new Vector2(0.45f, 5.2f);

            var pagarKanan = new GameObject("ParapetRight");
            pagarKanan.transform.SetParent(go.transform, false);
            var colKanan = pagarKanan.AddComponent<BoxCollider2D>();
            colKanan.offset = new Vector2(1.55f, 0f);
            colKanan.size = new Vector2(0.45f, 5.2f);

            TambahTerlarang(terlarang, posisi, 7f, 8f);
        }

        private static void BangunLampuBangkuDanPagar(Transform induk, List<Rect> terlarang)
        {
            // Lentera jalan bercahaya hangat di sepanjang boulevard utama & distrik
            Vector2[] posisiLampu =
            {
                // Central Plaza & Boulevard
                new Vector2(-4.2f, -3.6f), new Vector2(3.8f, -3.6f),
                new Vector2(-4.2f, 4.2f), new Vector2(3.8f, 4.2f),
                new Vector2(-3.8f, 11.5f), new Vector2(3.4f, 11.5f),
                new Vector2(-3.8f, 18.5f), new Vector2(3.4f, 18.5f),
                new Vector2(-4.8f, 27.5f), new Vector2(4.8f, 27.5f),
                // West Boulevard & Artisans
                new Vector2(-14.5f, 8.8f), new Vector2(-22.5f, 8.8f),
                new Vector2(-35.5f, 9.5f), new Vector2(-36.0f, 21.0f),
                // East Boulevard & Market
                new Vector2(14.5f, 8.8f), new Vector2(22.5f, 8.8f),
                new Vector2(34.5f, 10.5f),
                // South Canal Bridges, Botanical Gardens & Steam Depot
                new Vector2(-3.2f, -7.8f), new Vector2(25.5f, -7.8f),
                new Vector2(25.5f, -18.5f), new Vector2(34.0f, -18.5f),
                new Vector2(-25.5f, -18.5f), new Vector2(-35.0f, -21.5f)
            };

            for (int i = 0; i < posisiLampu.Length; i++)
            {
                BuatLenteraJalan(induk, $"Streetlamp_{i + 1}", posisiLampu[i]);
                TambahTerlarang(terlarang, posisiLampu[i], 2.4f, 2.4f);
            }

            // Bangku taman & pot bunga
            Vector2[] posisiBangku =
            {
                new Vector2(-3.4f, 1.4f), new Vector2(3.4f, 1.4f),
                new Vector2(-5.6f, -5.2f), new Vector2(5.6f, -5.2f),
                new Vector2(13.5f, 26.2f),
                new Vector2(33.5f, 12.2f), new Vector2(34.5f, -26.5f),
                new Vector2(-26.5f, -25.5f), new Vector2(6.5f, -14.2f)
            };

            for (int i = 0; i < posisiBangku.Length; i++)
            {
                BuatPropBerkolisi(induk, $"ParkBench_{i + 1}", "HD_Bench", posisiBangku[i], new Vector2(1.5f, 0.55f), new Vector2(0f, 0.25f));
                TambahTerlarang(terlarang, posisiBangku[i], 3f, 2.5f);
            }

            Vector2[] posisiPot =
            {
                new Vector2(-5.4f, 2.2f), new Vector2(5.2f, 2.2f),
                new Vector2(-5.4f, -1.2f), new Vector2(5.2f, -1.2f),
                new Vector2(-4.5f, 29.2f), new Vector2(4.5f, 29.2f),
                new Vector2(23.5f, -19.5f), new Vector2(34.5f, -19.5f),
                new Vector2(23.5f, -27.2f), new Vector2(34.5f, -27.2f),
                new Vector2(24.0f, 10.8f), new Vector2(34.5f, 3.2f)
            };

            for (int i = 0; i < posisiPot.Length; i++)
            {
                BuatPropBerkolisi(induk, $"FlowerPlanter_{i + 1}", "HD_Planter", posisiPot[i], new Vector2(1.1f, 0.6f), new Vector2(0f, 0.28f));
                TambahTerlarang(terlarang, posisiPot[i], 2.4f, 2.2f);
            }

            // Pagar kayu berbunga di tepi kanal & kebun (persis nuansa gambar referensi)
            Vector2[] posisiPagar =
            {
                new Vector2(-7.5f, -8.0f), new Vector2(-11.0f, -8.0f),
                new Vector2(6.2f, -8.0f), new Vector2(9.7f, -8.0f),
                new Vector2(15.5f, -8.0f), new Vector2(19.0f, -8.0f),
                new Vector2(22.5f, -17.0f), new Vector2(34.5f, -17.0f),
                new Vector2(-42.0f, 24.0f), new Vector2(-34.5f, 24.0f)
            };

            for (int i = 0; i < posisiPagar.Length; i++)
            {
                BuatPropBerkolisi(induk, $"WoodenFence_{i + 1}", "HD_WoodenFence", posisiPagar[i], new Vector2(2.8f, 0.55f), new Vector2(0f, 0.25f));
                TambahTerlarang(terlarang, posisiPagar[i], 3.8f, 2.4f);
            }
            // Pohon peneduh khusus di kiri-kanan Plaza Pusat agar komposisi kamera awal rimbun seperti referensi
            Vector2[] pohonPlaza =
            {
                new Vector2(-10.8f, -4.6f), new Vector2(10.8f, -4.6f),
                new Vector2(-12.2f, 5.2f), new Vector2(12.2f, 5.2f)
            };
            for (int p = 0; p < pohonPlaza.Length; p++)
            {
                BuatPropBerkolisi(induk, $"PlazaTree_{p + 1}", "HD_Tree", pohonPlaza[p], new Vector2(1.05f, 0.65f), new Vector2(0f, 0.35f));
                TambahTerlarang(terlarang, pohonPlaza[p], 3.2f, 3.2f);
            }
        }

        private static void BangunRambuDanWargaKota(Transform induk, List<Rect> terlarang)
        {
            // Rambu kayu penunjuk arah di persimpangan utama
            BuatObjekInfo(
                induk,
                "Signpost_CentralPlaza",
                "HD_Signpost",
                new Vector2(3.4f, -7.4f),
                "Signpost",
                "Clockwork Town Crossroads",
                "NORTH: Grand Chronos Academy & Archive Library\nWEST: Artisans Quarter & Windmill Overlook\nEAST: Market Square & Village Bakery\nSOUTH: Stone Canal Bridges, Botanical Conservatory & Steam Depot",
                "UTARA: Grand Chronos Academy & Perpustakaan Arsip\nBARAT: Distrik Pengrajin Jam & Kincir Angin\nTIMUR: Alun-Alun Pasar & Toko Roti\nSELATAN: Jembatan Kanal, Rumah Kaca Botani & Stasiun Kereta Uap",
                false,
                terlarang);

            BuatObjekInfo(
                induk,
                "Signpost_WestBridge",
                "HD_Signpost",
                new Vector2(-22.5f, 3.4f),
                "Signpost",
                "West Creek Crossing",
                "WEST: Master Hendra's Clockmaker Workshop\nNORTHWEST TRAIL: Old Clockwork Windmill & Waterfall Headwaters\nSOUTH: Steam Train Depot",
                "BARAT: Bengkel Jam Master Hendra\nJALUR BARAT LAUT: Kincir Angin Tua & Hulu Air Terjun\nSELATAN: Stasiun Kereta Uap",
                false,
                terlarang);

            BuatObjekInfo(
                induk,
                "Signpost_EastMarket",
                "HD_Signpost",
                new Vector2(25.2f, 2.8f),
                "Signpost",
                "East Market & Garden Gate",
                "EAST: Market Square & Rina's Bakery\nSOUTH BRIDGE: Gardener Maya's Botanical Conservatory",
                "TIMUR: Alun-Alun Pasar & Toko Roti Rina\nJEMBATAN SELATAN: Rumah Kaca Botani Maya",
                false,
                terlarang);

            BuatObjekInfo(
                induk,
                "Plaque_GrandAcademy",
                "HD_ClueStand",
                new Vector2(0f, 28.8f),
                "Academy Crest",
                "Grand Chronos Academy",
                "\"Here the Keepers of Time study Past, Present, and Future. Restore all four Present anomalies to awaken Wizard Lyra's trial at the Central Crystal Plaza!\"",
                "\"Di sinilah para Penjaga Waktu mempelajari Masa Lalu, Masa Kini, dan Masa Depan. Pulihkan keempat anomali Present untuk membangkitkan ujian Wizard Lyra di Plaza Kristal Pusat!\"",
                false,
                terlarang);

            // Warga kota hidup (ambient NPCs dari aset HD) agar eksplorasi terasa ramai & bermakna
            BuatObjekInfo(
                induk,
                "NPC_BakerRina_Bakery",
                "HD_BakerRina",
                new Vector2(35.2f, 11.4f),
                "Baker Rina",
                "Baker Rina",
                "\"Welcome to East Market! The aroma of warm bread fills the alley again, though Madam Selin's stalls down the square are still stuck in a time loop!\"",
                "\"Selamat datang di Pasar Timur! Aroma roti hangat kembali memenuhi jalan ini, walau lapak Madam Selin di alun-alun bawah masih terjebak putaran waktu!\"",
                true,
                terlarang);

            BuatObjekInfo(
                induk,
                "NPC_ConductorBima_Depot",
                "HD_ConductorBima",
                PosDepot + new Vector2(2.6f, 0.2f),
                "Conductor Bima",
                "Conductor Bima",
                "\"This express locomotive usually departs for the Future Timeline! Until the Chronos Core is stabilized, the outer rail gates remain sealed.\"",
                "\"Lokomotif ekspres ini biasanya berangkat menuju Lini Waktu Masa Depan! Sebelum Chronos Core pulih, gerbang rel luar masih terkunci rapat.\"",
                true,
                terlarang);

            BuatObjekInfo(
                induk,
                "NPC_Clara_CanalPromenade",
                "HD_Clara",
                new Vector2(4.2f, -15.0f),
                "Clara",
                "Clara",
                "\"Look at the canal water under the stone bridge—even the ripples sparkle in slow motion! Have you visited the Windmill up northwest or the hidden Sundial Grove in the northeast woods?\"",
                "\"Lihat air kanal di bawah jembatan batu—riak airnya berkilau perlahan! Sudahkah kamu mengunjungi Kincir Angin di barat laut atau Taman Jam Matahari tersembunyi di hutan timur laut?\"",
                true,
                terlarang);
        }

        private static void BangunHutanDanTaman(Transform induk, List<Rect> terlarang)
        {
            int x0 = -Lebar / 2 + 2;
            int y0 = -Tinggi / 2 + 2;
            int x1 = Lebar / 2 - 3;
            int y1 = Tinggi / 2 - 3;

            int indeks = 1;
            // Sabuk pepohonan rimbun di tepi dunia + gugus pohon taman yang alami di sela distrik
            for (int x = x0; x <= x1; x += 4)
            {
                for (int y = y0; y <= y1; y += 4)
                {
                    bool pinggirDunia = x <= x0 + 4 || x >= x1 - 4 || y <= y0 + 4 || y >= y1 - 4;
                    uint h = Hash(x, y);
                    if (!pinggirDunia && (h % 100) >= 24)
                    {
                        continue;
                    }

                    float jx = ((h & 0xff) / 255f - 0.5f) * 1.6f;
                    float jy = (((h >> 8) & 0xff) / 255f - 0.5f) * 1.6f;
                    Vector2 pos = new Vector2(x + 0.5f + jx, y + 0.5f + jy);

                    int gx = Mathf.FloorToInt(pos.x);
                    int gy = Mathf.FloorToInt(pos.y);

                    if (AdalahJalanAtauPlaza(gx, gy) ||
                        AdalahJalanAtauPlaza(gx - 1, gy) ||
                        AdalahJalanAtauPlaza(gx + 1, gy) ||
                        AdalahJalanAtauPlaza(gx, gy - 1) ||
                        AdalahJalanAtauPlaza(gx, gy + 1))
                    {
                        continue;
                    }

                    if (AdalahAirKanal(gx, gy) ||
                        AdalahAirKanal(gx - 1, gy) ||
                        AdalahAirKanal(gx + 1, gy) ||
                        AdalahAirKanal(gx, gy - 1) ||
                        AdalahAirKanal(gx, gy + 1))
                    {
                        continue;
                    }

                    if (DalamAreaTerlarang(terlarang, pos))
                    {
                        continue;
                    }

                    float skala = 0.90f + (((h >> 16) & 0xff) / 255f) * 0.24f;
                    var pohon = BuatPropBerkolisi(
                        induk,
                        $"TownTree_{indeks++}",
                        "HD_Tree",
                        pos,
                        new Vector2(1.05f, 0.65f),
                        new Vector2(0f, 0.35f));
                    pohon.transform.localScale = new Vector3(skala, skala, 1f);
                }
            }
        }

        private static GameObject BuatBangunan(
            Transform induk,
            string nama,
            string namaSprite,
            Vector2 posisi,
            Vector2 ukuranKolisi,
            Vector2 offsetKolisi,
            List<Rect> terlarang,
            float lebarAman,
            float tinggiAman)
        {
            var go = BuatPropBerkolisi(induk, nama, namaSprite, posisi, ukuranKolisi, offsetKolisi);
            PasangBayanganLembut(go.transform, new Vector2(ukuranKolisi.x * 1.05f, ukuranKolisi.y * 0.9f));
            TambahTerlarang(terlarang, posisi + offsetKolisi, lebarAman, tinggiAman);
            return go;
        }

        private static GameObject BuatPropBerkolisi(
            Transform induk,
            string nama,
            string namaSprite,
            Vector2 posisi,
            Vector2 ukuranKolisi,
            Vector2 offsetKolisi)
        {
            var go = new GameObject(nama);
            go.transform.SetParent(induk, false);
            go.transform.position = posisi;

            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = MuatSprite(namaSprite);

            var sort = go.AddComponent<YSortOrderView>();
            sort.PerbaruiUrutan();

            var box = go.AddComponent<BoxCollider2D>();
            box.size = ukuranKolisi;
            box.offset = offsetKolisi;
            return go;
        }

        private static void BuatLenteraJalan(Transform induk, string nama, Vector2 posisi)
        {
            var go = new GameObject(nama);
            go.transform.SetParent(induk, false);
            go.transform.position = posisi;

            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = MuatSprite("HD_Streetlamp");

            var sort = go.AddComponent<YSortOrderView>();
            sort.PerbaruiUrutan();

            var col = go.AddComponent<CircleCollider2D>();
            col.radius = 0.24f;
            col.offset = new Vector2(0f, 0.18f);

            PasangBayanganLembut(go.transform, new Vector2(0.85f, 0.55f));

            var cahayaGo = new GameObject("LanternLight2D");
            cahayaGo.transform.SetParent(go.transform, false);
            cahayaGo.transform.localPosition = new Vector3(0f, 1.85f, 0f);
            var lampu = cahayaGo.AddComponent<Light2D>();
            lampu.lightType = Light2D.LightType.Point;
            lampu.color = new Color(1f, 0.72f, 0.32f, 1f);
            lampu.intensity = 0.95f;
            lampu.pointLightInnerRadius = 0.4f;
            lampu.pointLightOuterRadius = 4.6f;
            lampu.falloffIntensity = 0.55f;
        }

        private static void BuatObjekInfo(
            Transform induk,
            string nama,
            string namaSprite,
            Vector2 posisi,
            string labelDunia,
            string judulPanel,
            string teksEn,
            string teksId,
            bool hidupBernapas,
            List<Rect> terlarang)
        {
            var go = new GameObject(nama);
            go.SetActive(false);
            go.transform.SetParent(induk, false);
            go.transform.position = posisi;

            var col = go.AddComponent<BoxCollider2D>();
            col.size = new Vector2(0.9f, 0.65f);
            col.offset = new Vector2(0f, 0.3f);

            PasangBayanganLembut(go.transform, new Vector2(0.95f, 0.72f));

            var gambar = new GameObject("Gambar");
            gambar.transform.SetParent(go.transform, false);
            var sr = gambar.AddComponent<SpriteRenderer>();
            sr.sprite = MuatSprite(namaSprite);
            var sort = gambar.AddComponent<YSortOrderView>();
            sort.PerbaruiUrutan();
            if (hidupBernapas)
            {
                gambar.AddComponent<WorldIdleMotionView>();
            }

            var tanda = new GameObject("TekanE");
            tanda.transform.SetParent(go.transform, false);
            tanda.transform.localPosition = new Vector3(0f, hidupBernapas ? 1.85f : 1.75f, 0f);
            var tmpE = tanda.AddComponent<TextMeshPro>();
            tmpE.text = $"Press E: {labelDunia}";
            tmpE.fontSize = 2.6f;
            tmpE.alignment = TextAlignmentOptions.Center;
            tmpE.textWrappingMode = TextWrappingModes.NoWrap;
            tmpE.sortingOrder = 1800;

            var labelGo = new GameObject("NamaObjek");
            labelGo.transform.SetParent(go.transform, false);
            labelGo.transform.localPosition = new Vector3(0f, -0.28f, 0f);
            var tmpNama = labelGo.AddComponent<TextMeshPro>();
            tmpNama.text = labelDunia;
            tmpNama.fontSize = 2.15f;
            tmpNama.fontStyle = FontStyles.Bold;
            tmpNama.color = new Color(0.96f, 0.93f, 0.84f, 0.96f);
            tmpNama.alignment = TextAlignmentOptions.Center;
            tmpNama.textWrappingMode = TextWrappingModes.NoWrap;
            tmpNama.sortingOrder = 1750;

            var inter = go.AddComponent<InteractableView>();
            inter.SiapkanInfo(tanda, judulPanel, teksEn, teksId);
            go.SetActive(true);

            TambahTerlarang(terlarang, posisi, 3.4f, 3.0f);
        }

        private static void PasangBayanganLembut(Transform induk, Vector2 skala)
        {
            Sprite bayangan = MuatSprite("HD_SoftShadow");
            if (bayangan == null) return;

            var go = new GameObject("Shadow");
            go.transform.SetParent(induk, false);
            go.transform.localPosition = new Vector3(0f, 0.05f, 0f);
            go.transform.localScale = new Vector3(skala.x, skala.y, 1f);
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = bayangan;
            sr.color = new Color(0f, 0f, 0f, 0.36f);
            sr.sortingOrder = -7;
        }

        private static void SiapkanPemainHD(GameObject pemain)
        {
            if (pemain == null) return;

            pemain.transform.position = new Vector3(PosSpawnPemain.x, PosSpawnPemain.y, 0f);
            var rb = pemain.GetComponent<Rigidbody2D>();
            if (rb != null)
            {
                rb.interpolation = RigidbodyInterpolation2D.Interpolate;
            }

            var view = pemain.GetComponent<TopDownPlayerView>();
            if (view == null) return;

            Sprite depan = MuatSprite("HD_Traveler");
            Sprite belakang = MuatSprite("HD_Traveler_Back");
            Sprite samping = MuatSprite("HD_Traveler_Side");

            Transform visual = pemain.transform.Find("Visual");
            if (visual != null && belakang != null)
            {
                var sr = visual.GetComponent<SpriteRenderer>();
                if (sr != null)
                {
                    sr.sprite = belakang;
                    sr.flipX = false;
                }
            }

            var so = new SerializedObject(view);
            so.FindProperty("batasiKeLayarKamera").boolValue = false;
            so.FindProperty("kecepatanGerak").floatValue = 5.8f;
            so.FindProperty("pengaliLari").floatValue = 1.55f;
            so.FindProperty("spriteDepanHD").objectReferenceValue = depan;
            so.FindProperty("spriteBelakangHD").objectReferenceValue = belakang;
            so.FindProperty("spriteSampingHD").objectReferenceValue = samping;
            so.FindProperty("hadapBelakangSaatMulai").boolValue = true;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void SiapkanKameraCinemachine(GameObject pemain)
        {
            Camera cam = Camera.main;
            if (cam == null) return;

            // Hapus komponen kamera lama yang mengunci ukuran piksel 320x180 atau kamera follow manual
            var ppc = cam.GetComponent<PixelPerfectCamera>();
            if (ppc != null)
            {
                Object.DestroyImmediate(ppc);
            }

            var ikutLama = cam.GetComponent<KameraIkutView>();
            if (ikutLama != null)
            {
                Object.DestroyImmediate(ikutLama);
            }

            cam.orthographic = true;
            cam.orthographicSize = 6.85f;
            cam.transform.position = new Vector3(PosSpawnPemain.x, PosSpawnPemain.y + 1.85f, -10f);

            var brain = cam.GetComponent<CinemachineBrain>();
            if (brain == null)
            {
                brain = cam.gameObject.AddComponent<CinemachineBrain>();
            }

            brain.UpdateMethod = CinemachineBrain.UpdateMethods.SmartUpdate;

            // Polygon pembatas dunia 112x84 agar Cinemachine tidak pernah menyorot ke luar dinding
            var boundsGo = new GameObject("WorldCameraBounds");
            boundsGo.transform.position = Vector3.zero;
            var poly = boundsGo.AddComponent<PolygonCollider2D>();
            poly.isTrigger = true;
            float hx = Lebar * 0.5f;
            float hy = Tinggi * 0.5f;
            poly.SetPath(0, new[]
            {
                new Vector2(-hx, -hy),
                new Vector2(hx, -hy),
                new Vector2(hx, hy),
                new Vector2(-hx, hy)
            });

            // Cinemachine 3 Follow Camera
            var cmGo = new GameObject("CM_PlayerFollowCamera");
            cmGo.transform.position = new Vector3(PosSpawnPemain.x, PosSpawnPemain.y + 1.85f, -10f);

            var cmCam = cmGo.AddComponent<CinemachineCamera>();
            if (pemain != null)
            {
                cmCam.Follow = pemain.transform;
            }

            var lens = cmCam.Lens;
            lens.OrthographicSize = 6.85f;
            lens.NearClipPlane = 0.1f;
            lens.FarClipPlane = 100f;
            cmCam.Lens = lens;
            cmCam.Priority.Value = 10;

            var composer = cmGo.AddComponent<CinemachinePositionComposer>();
            composer.CameraDistance = 10f;
            composer.TargetOffset = new Vector3(0f, 1.85f, 0f); // Karakter tampil sedikit di bawah tengah layar, memperlihatkan dunia di depan
            composer.Damping = new Vector3(0.42f, 0.42f, 0f);
            composer.CenterOnActivate = true;

            var comp = composer.Composition;
            comp.ScreenPosition = Vector2.zero;
            comp.DeadZone.Enabled = true;
            comp.DeadZone.Size = new Vector2(0.07f, 0.07f);
            composer.Composition = comp;

            var look = composer.Lookahead;
            look.Enabled = true;
            look.Time = 0.20f;
            look.Smoothing = 5f;
            composer.Lookahead = look;

            var confiner = cmGo.AddComponent<CinemachineConfiner2D>();
            confiner.BoundingShape2D = poly;
            confiner.Damping = 0.35f;
            confiner.SlowingDistance = 1.5f;
            confiner.InvalidateBoundingShapeCache();
        }

        private static void SiapkanBootstrapDanDaftarInteraksi(GameObject pemain)
        {
            var boot = Object.FindFirstObjectByType<SceneBootstrap>();
            if (boot != null)
            {
                var soBoot = new SerializedObject(boot);
                soBoot.FindProperty("idMisi").stringValue = "PRESENT_M1";
                soBoot.FindProperty("posisiAltar").vector2Value = PosAltar;
                soBoot.FindProperty("ambangAltar").intValue = 100;
                soBoot.FindProperty("ukuranDunia").vector2Value = new Vector2(Lebar, Tinggi);
                soBoot.ApplyModifiedPropertiesWithoutUndo();
            }

            if (pemain == null) return;
            var interaksiPemain = pemain.GetComponent<PemainInteraksiView>();
            if (interaksiPemain == null) return;

            // Daftarkan semua objek interaksi (petunjuk, NPC misi, rambu, warga) kecuali Altar yang didaftarkan SceneBootstrap saat Start()
            var semua = Object.FindObjectsByType<InteractableView>(FindObjectsInactive.Include);
            var selainAltar = new List<InteractableView>();
            foreach (InteractableView item in semua)
            {
                if (item != null && item.Jenis != JenisInteraksi.Altar)
                {
                    selainAltar.Add(item);
                }
            }

            var soInter = new SerializedObject(interaksiPemain);
            soInter.FindProperty("jarakMaksimum").floatValue = 1.45f;
            var daftar = soInter.FindProperty("objek");
            daftar.arraySize = selainAltar.Count;
            for (int i = 0; i < selainAltar.Count; i++)
            {
                daftar.GetArrayElementAtIndex(i).objectReferenceValue = selainAltar[i];
            }

            soInter.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void Pindah(string nama, Vector2 posisi)
        {
            var go = GameObject.Find(nama);
            if (go != null)
            {
                go.transform.position = new Vector3(posisi.x, posisi.y, 0f);
            }
        }

        private static void TambahTerlarang(List<Rect> daftar, Vector2 pusat, float lebar, float tinggi)
        {
            daftar.Add(new Rect(pusat.x - lebar * 0.5f, pusat.y - tinggi * 0.5f, lebar, tinggi));
        }

        private static bool DalamAreaTerlarang(List<Rect> daftar, Vector2 titik)
        {
            for (int i = 0; i < daftar.Count; i++)
            {
                if (daftar[i].Contains(titik))
                {
                    return true;
                }
            }

            return false;
        }

        private static uint Hash(int x, int y)
        {
            unchecked
            {
                uint h = (uint)(x * 374761393 + y * 668265263 + 1442695041);
                h = (h ^ (h >> 13)) * 1274126177;
                return h ^ (h >> 16);
            }
        }
    }
}
#endif
