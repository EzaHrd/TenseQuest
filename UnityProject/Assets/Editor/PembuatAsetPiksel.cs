#if UNITY_EDITOR
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace TenseQuest.EditorTools
{
    // Pembuat aset pixel art 16x16 (PPU 16) buatan sendiri lewat kode, jadi bebas masalah lisensi (CC0 / milik tim).
    // Jalankan ulang lewat menu TenseQuest > Buat Aset Piksel. Hasil: Assets/Resources/Art/*.png
    public static class PembuatAsetPiksel
    {
        public const string Folder = "Assets/Resources/Art";

        private const int Bagian = 0, Rambut = 1, Baju = 2, Celana = 3, Jubah = 4, Kulit = 5, Garis = 6;

        private class Kanvas
        {
            public readonly int Lebar, Tinggi;
            public readonly Color32[] Px;
            public readonly int[] Id;

            public Kanvas(int lebar, int tinggi)
            {
                Lebar = lebar;
                Tinggi = tinggi;
                Px = new Color32[lebar * tinggi];
                Id = new int[lebar * tinggi];
            }

            public bool Ada(int x, int y) => x >= 0 && y >= 0 && x < Lebar && y < Tinggi;

            public void T(int x, int y, Color32 c, int bagian = Bagian)
            {
                if (!Ada(x, y)) return;
                Px[y * Lebar + x] = c;
                Id[y * Lebar + x] = bagian;
            }

            public Color32 Ambil(int x, int y) => Ada(x, y) ? Px[y * Lebar + x] : new Color32(0, 0, 0, 0);

            public bool Padat(int x, int y) => Ada(x, y) && Px[y * Lebar + x].a > 128;

            public int IdDi(int x, int y) => Ada(x, y) ? Id[y * Lebar + x] : -1;

            public void Kotak(int x, int y, int w, int h, Color32 c, int bagian = Bagian)
            {
                for (int j = y; j < y + h; j++)
                    for (int i = x; i < x + w; i++)
                        T(i, j, c, bagian);
            }

            public void Lingkaran(float cx, float cy, float r, Color32 c, int bagian = Bagian)
            {
                for (int j = 0; j < Tinggi; j++)
                    for (int i = 0; i < Lebar; i++)
                    {
                        float dx = i + 0.5f - cx, dy = j + 0.5f - cy;
                        if (dx * dx + dy * dy <= r * r) T(i, j, c, bagian);
                    }
            }

            public void Elips(float cx, float cy, float rx, float ry, Color32 c, int bagian = Bagian)
            {
                for (int j = 0; j < Tinggi; j++)
                    for (int i = 0; i < Lebar; i++)
                    {
                        float dx = (i + 0.5f - cx) / rx, dy = (j + 0.5f - cy) / ry;
                        if (dx * dx + dy * dy <= 1f) T(i, j, c, bagian);
                    }
            }

            // Garis tepi 1 piksel di sekeliling bentuk.
            public void Outline(Color32 warna)
            {
                var tambah = new List<Vector2Int>();
                for (int y = 0; y < Tinggi; y++)
                    for (int x = 0; x < Lebar; x++)
                    {
                        if (Padat(x, y)) continue;
                        if (Padat(x - 1, y) || Padat(x + 1, y) || Padat(x, y - 1) || Padat(x, y + 1))
                            tambah.Add(new Vector2Int(x, y));
                    }

                foreach (var p in tambah) T(p.x, p.y, warna, Garis);
            }

            // Bayangan di tepi bawah bagian, sorotan di tepi atas rambut/jubah: memberi kesan volume.
            public void Volume()
            {
                var salinan = (Color32[])Px.Clone();
                for (int y = 0; y < Tinggi; y++)
                    for (int x = 0; x < Lebar; x++)
                    {
                        int id = Id[y * Lebar + x];
                        if (!Padat(x, y) || id == Garis || id == Kulit || id == Bagian) continue;
                        Color32 c = salinan[y * Lebar + x];
                        if (IdDi(x, y + 1) != id) Px[y * Lebar + x] = Skala(c, 0.78f);
                        else if (IdDi(x, y - 1) != id && (id == Rambut || id == Jubah)) Px[y * Lebar + x] = Skala(c, 1.25f);
                    }
            }

            public Texture2D KeTekstur()
            {
                var tex = new Texture2D(Lebar, Tinggi, TextureFormat.RGBA32, false);
                var balik = new Color32[Px.Length];
                for (int y = 0; y < Tinggi; y++)
                    for (int x = 0; x < Lebar; x++)
                        balik[(Tinggi - 1 - y) * Lebar + x] = Px[y * Lebar + x];
                tex.SetPixels32(balik);
                tex.Apply();
                return tex;
            }
        }

        private static Color32 H(string hex)
        {
            ColorUtility.TryParseHtmlString(hex, out Color c);
            return c;
        }

        private static Color32 Skala(Color32 c, float f) =>
            new Color32((byte)Mathf.Clamp(c.r * f, 0, 255), (byte)Mathf.Clamp(c.g * f, 0, 255), (byte)Mathf.Clamp(c.b * f, 0, 255), c.a);

        private static uint Hash(int x, int y, int s)
        {
            unchecked
            {
                uint h = (uint)(x * 374761393 + y * 668265263 + s * 2147483647);
                h = (h ^ (h >> 13)) * 1274126177;
                return h ^ (h >> 16);
            }
        }

        private static float Acak(int x, int y, int s = 0) => (Hash(x, y, s) % 1000) / 1000f;

        // Palet
        private static readonly Color32 Tepi = H("#1d1830");
        private static readonly Color32 KulitC = H("#f2c29b");
        private static readonly Color32 Rumput1 = H("#4f9d3e"), Rumput2 = H("#60b44c"), Rumput3 = H("#3f8434"), RumputGelap = H("#2d6a2e");
        private static readonly Color32 Batu = H("#9b9bab"), BatuTerang = H("#bcbdc9"), BatuGelap = H("#707184"), Adukan = H("#575a6c");
        private static readonly Color32 Bata = H("#8a5240"), BataTerang = H("#a96a54"), BataGelap = H("#5b3430"), AdukanBata = H("#34201f");
        private static readonly Color32 Kayu = H("#8d5b34"), KayuTerang = H("#b27c47"), KayuGelap = H("#5b3a21");
        private static readonly Color32 Emas = H("#f4cb4f"), EmasGelap = H("#c18c20"), EmasTerang = H("#fff0a0");
        private static readonly Color32 Krem = H("#f6efd8");

        [MenuItem("TenseQuest/Buat Aset Piksel")]
        public static void Buat()
        {
            Directory.CreateDirectory(Folder);

            // Karakter pemain (4 arah x 3 bingkai) dan NPC.
            string[] namaArah = { "bawah", "atas", "kiri", "kanan" };
            for (int arah = 0; arah < 4; arah++)
                for (int bingkai = 0; bingkai < 3; bingkai++)
                    Simpan($"Pemain_{namaArah[arah]}_{bingkai}", Karakter(arah, bingkai, false));

            Simpan("NPC_Hendra", Karakter(0, 0, true));

            Simpan("Lantai", BuatLantai());
            Simpan("Dinding_Horizontal", BuatBata(320, 16));
            Simpan("Dinding_Vertikal", BuatBata(16, 144));
            Simpan("Penghalang_Jam", BuatMonumenJam());
            Simpan("Papan_Pengumuman", BuatPapan());
            Simpan("Lonceng", BuatLonceng());
            Simpan("Altar_Kristal", BuatAltar());
            Simpan("Pohon", BuatPohon());
            Simpan("Semak", BuatSemak());
            Simpan("Peti", BuatPeti());
            Simpan("Retakan_Waktu", BuatRetakan());

            // Ubin 16x16 untuk Tilemap dunia (rumput 3 variasi, batu, dinding).
            for (int v = 0; v < 3; v++)
                Simpan("Tile_Rumput_" + (char)('A' + v), BuatTileRumput(v));
            Simpan("Tile_Batu", BuatTileBatu());
            Simpan("Tile_Dinding", BuatBata(16, 16));

            AssetDatabase.Refresh();
            foreach (string file in Directory.GetFiles(Folder, "*.png"))
                AturImpor(file.Replace('\\', '/'));
            AssetDatabase.SaveAssets();
            Debug.Log("Aset piksel selesai dibuat di " + Folder);
        }

        private static void Simpan(string nama, Kanvas k)
        {
            Texture2D tex = k.KeTekstur();
            File.WriteAllBytes($"{Folder}/{nama}.png", tex.EncodeToPNG());
            Object.DestroyImmediate(tex);
        }

        private static void AturImpor(string path)
        {
            AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
            var imp = (TextureImporter)AssetImporter.GetAtPath(path);
            imp.textureType = TextureImporterType.Sprite;
            imp.spriteImportMode = SpriteImportMode.Single;
            imp.spritePixelsPerUnit = 16f;
            imp.filterMode = FilterMode.Point;
            imp.textureCompression = TextureImporterCompression.Uncompressed;
            imp.mipmapEnabled = false;
            imp.alphaIsTransparency = true;
            imp.npotScale = TextureImporterNPOTScale.None;
            var s = new TextureImporterSettings();
            imp.ReadTextureSettings(s);
            s.spriteMeshType = SpriteMeshType.FullRect;
            s.spriteAlignment = (int)SpriteAlignment.Center;
            imp.SetTextureSettings(s);
            imp.SaveAndReimport();
        }

        // arah: 0 bawah, 1 atas, 2 kiri, 3 kanan. bingkai: 0 diam, 1 & 2 melangkah.
        private static Kanvas Karakter(int arah, int bingkai, bool tetua)
        {
            var k = new Kanvas(16, 16);
            Color32 rambut = tetua ? H("#e4e4ec") : H("#5a3320");
            Color32 baju = tetua ? H("#3b4a9c") : H("#f08a28");
            Color32 celana = tetua ? H("#3b4a9c") : H("#4a3a7a");
            Color32 sepatu = H("#3a2418");
            Color32 mata = Tepi;
            Color32 syal = tetua ? Emas : H("#fff1c8");

            bool kanan = arah == 3;
            bool samping = arah == 2 || arah == 3;
            Kanvas gambar = samping ? new Kanvas(16, 16) : k;

            if (!samping)
            {
                // Kepala
                k.Kotak(5, 2, 6, 2, rambut, Rambut);
                if (arah == 0)
                {
                    k.Kotak(5, 4, 1, 1, rambut, Rambut);
                    k.Kotak(10, 4, 1, 1, rambut, Rambut);
                    k.Kotak(6, 4, 4, 3, KulitC, Kulit);
                    k.Kotak(5, 5, 1, 2, KulitC, Kulit);
                    k.Kotak(10, 5, 1, 2, KulitC, Kulit);
                    k.T(6, 5, mata);
                    k.T(9, 5, mata);
                    k.T(7, 6, H("#d98c73"), Kulit);
                    k.T(8, 6, H("#d98c73"), Kulit);
                    if (tetua) k.Kotak(6, 6, 4, 2, rambut, Rambut);
                }
                else
                {
                    k.Kotak(5, 4, 6, 3, rambut, Rambut);
                    k.Kotak(6, 7, 4, 1, KulitC, Kulit);
                    if (tetua) k.Kotak(5, 7, 6, 1, rambut, Rambut);
                }

                // Badan dan lengan
                k.Kotak(5, 8, 6, 4, tetua ? baju : baju, tetua ? Jubah : Baju);
                k.Kotak(4, 8, 1, 3, baju, tetua ? Jubah : Baju);
                k.Kotak(11, 8, 1, 3, baju, tetua ? Jubah : Baju);
                k.T(4, 11, KulitC, Kulit);
                k.T(11, 11, KulitC, Kulit);
                if (arah == 0) k.Kotak(6, 8, 4, 1, syal, Baju);
                if (tetua) k.Kotak(5, 12, 6, 2, baju, Jubah);
                if (tetua && arah == 0) k.Kotak(5, 10, 6, 1, Emas, Bagian);

                // Kaki
                int kiriAtas = bingkai == 1 ? 1 : 0;
                int kananAtas = bingkai == 2 ? 1 : 0;
                if (!tetua)
                {
                    k.Kotak(5, 12, 2, 2 - kiriAtas, celana, Celana);
                    k.Kotak(9, 12, 2, 2 - kananAtas, celana, Celana);
                    k.Kotak(5, 14 - kiriAtas, 2, 1, sepatu, Bagian);
                    k.Kotak(9, 14 - kananAtas, 2, 1, sepatu, Bagian);
                }
                else
                {
                    k.Kotak(5 + kiriAtas, 14, 2, 1, sepatu, Bagian);
                    k.Kotak(9 - kananAtas, 14, 2, 1, sepatu, Bagian);
                }
            }
            else
            {
                // Pandangan samping (digambar menghadap kiri, lalu dibalik untuk kanan).
                var s = gambar;
                s.Kotak(5, 2, 6, 2, rambut, Rambut);
                s.Kotak(7, 4, 4, 3, rambut, Rambut);
                s.Kotak(5, 4, 3, 3, KulitC, Kulit);
                s.T(6, 5, mata);
                s.T(5, 6, H("#d98c73"), Kulit);
                if (tetua) s.Kotak(5, 6, 4, 2, rambut, Rambut);
                s.Kotak(6, 8, 5, 4, baju, tetua ? Jubah : Baju);
                s.Kotak(7, 9, 2, 3, Skala(baju, 0.85f), tetua ? Jubah : Baju);
                s.T(7, 11, KulitC, Kulit);
                if (tetua) s.Kotak(6, 12, 5, 2, baju, Jubah);
                int depan = bingkai == 1 ? 1 : 0;
                int belakang = bingkai == 2 ? 1 : 0;
                if (!tetua)
                {
                    if (bingkai == 0)
                    {
                        s.Kotak(6, 12, 4, 2, celana, Celana);
                        s.Kotak(6, 14, 4, 1, sepatu, Bagian);
                    }
                    else
                    {
                        s.Kotak(5 + belakang * 2, 12, 2, 2 - depan, celana, Celana);
                        s.Kotak(5 + belakang * 2, 14 - depan, 2, 1, sepatu, Bagian);
                        s.Kotak(9 - belakang, 12, 2, 2 - belakang, celana, Celana);
                        s.Kotak(9 - belakang, 14 - belakang, 2, 1, sepatu, Bagian);
                    }
                }
                else
                {
                    s.Kotak(6 + depan, 14, 2, 1, sepatu, Bagian);
                    s.Kotak(8 - belakang, 14, 2, 1, sepatu, Bagian);
                }

                if (kanan)
                {
                    for (int y = 0; y < 16; y++)
                        for (int x = 0; x < 16; x++)
                        {
                            k.Px[y * 16 + (15 - x)] = s.Px[y * 16 + x];
                            k.Id[y * 16 + (15 - x)] = s.Id[y * 16 + x];
                        }
                }
                else
                {
                    System.Array.Copy(s.Px, k.Px, s.Px.Length);
                    System.Array.Copy(s.Id, k.Id, s.Id.Length);
                }
            }

            // Topi penyihir untuk Master Hendra.
            if (tetua)
            {
                Color32 topi = H("#2c3578");
                k.Kotak(4, 3, 8, 1, topi, Jubah);
                k.Kotak(5, 2, 6, 1, topi, Jubah);
                k.Kotak(6, 1, 4, 1, topi, Jubah);
                k.Kotak(7, 0, 2, 1, topi, Jubah);
                if (arah == 0) k.Kotak(6, 3, 4, 1, Emas, Bagian);
            }

            k.Volume();
            k.Outline(Tepi);
            return k;
        }

        private static Kanvas BuatLantai()
        {
            const int W = 288, T = 144;
            var k = new Kanvas(W, T);
            for (int y = 0; y < T; y++)
                for (int x = 0; x < W; x++)
                {
                    float r = Acak(x, y, 1);
                    Color32 c = r < 0.78f ? Rumput1 : r < 0.90f ? Rumput2 : r < 0.97f ? Rumput3 : Rumput1;
                    // Petak kotak halus agar rumput tidak monoton.
                    if (((x / 16) + (y / 16)) % 2 == 0 && r < 0.9f) c = Skala(c, 1.04f);
                    k.T(x, y, c);
                }

            // Jambul rumput dan bunga kecil.
            for (int i = 0; i < 260; i++)
            {
                int x = (int)(Acak(i, 3, 2) * (W - 4)) + 2, y = (int)(Acak(i, 5, 3) * (T - 4)) + 2;
                k.T(x, y, RumputGelap);
                k.T(x - 1, y - 1, RumputGelap);
                k.T(x + 1, y - 1, RumputGelap);
            }

            Color32[] bunga = { H("#ffffff"), H("#ffd84a"), H("#ff8fb8"), H("#a8c8ff") };
            for (int i = 0; i < 90; i++)
            {
                int x = (int)(Acak(i, 7, 4) * (W - 4)) + 2, y = (int)(Acak(i, 9, 5) * (T - 4)) + 2;
                k.T(x, y, bunga[i % 4]);
                k.T(x, y + 1, Rumput3);
            }

            // Jalan batu: utama (horizontal) dan cabang ke papan, lonceng, altar.
            Jalan(k, 0, 56, W, 32);
            Jalan(k, 200, 24, 16, 36);
            Jalan(k, 200, 84, 16, 36);
            Jalan(k, 48, 16, 16, 44);
            // Plaza batu di sekitar monumen jam.
            Jalan(k, 112, 40, 64, 64);

            // Bayangan dinding di tepi lantai.
            for (int y = 0; y < T; y++)
                for (int x = 0; x < W; x++)
                {
                    float f = 1f;
                    if (y < 3) f = 0.62f; else if (y < 5) f = 0.8f;
                    if (x < 2) f = Mathf.Min(f, 0.75f);
                    if (x >= W - 2) f = Mathf.Min(f, 0.75f);
                    if (f < 1f) k.T(x, y, Skala(k.Ambil(x, y), f));
                }

            return k;
        }

        private static Kanvas BuatTileRumput(int variasi)
        {
            var k = new Kanvas(16, 16);
            for (int y = 0; y < 16; y++)
                for (int x = 0; x < 16; x++)
                {
                    float r = Acak(x, y, 40 + variasi);
                    k.T(x, y, r < 0.78f ? Rumput1 : r < 0.90f ? Rumput2 : r < 0.97f ? Rumput3 : Rumput1);
                }

            // Jambul rumput; variasi menentukan jumlah dan posisinya agar ubin tidak terlihat berulang.
            for (int i = 0; i < 3 + variasi; i++)
            {
                int x = (int)(Acak(i, variasi, 41) * 13) + 1, y = (int)(Acak(i, variasi, 42) * 13) + 1;
                k.T(x, y, RumputGelap);
                k.T(x - 1, y - 1, RumputGelap);
                k.T(x + 1, y - 1, RumputGelap);
            }

            return k;
        }

        private static Kanvas BuatTileBatu()
        {
            var k = new Kanvas(16, 16);
            Jalan(k, 0, 0, 16, 16);
            // Ubin batu harus menyambung tanpa celah: isi piksel tepi yang dilewati oleh Jalan().
            for (int y = 0; y < 16; y++)
                for (int x = 0; x < 16; x++)
                    if (!k.Padat(x, y)) k.T(x, y, Batu);
            return k;
        }

        private static void Jalan(Kanvas k, int x0, int y0, int w, int h)
        {
            for (int y = y0; y < y0 + h; y++)
                for (int x = x0; x < x0 + w; x++)
                {
                    if (!k.Ada(x, y)) continue;
                    int baris = (y - y0) / 5;
                    int cx = (x - x0 + (baris % 2) * 4) % 8;
                    int cy = (y - y0) % 5;
                    Color32 c;
                    if (cx == 0 || cy == 0) c = Adukan;
                    else
                    {
                        float r = Acak(x / 8 + baris * 17, baris, 11);
                        c = r < 0.33f ? Batu : r < 0.66f ? BatuTerang : BatuGelap;
                        if (cx == 1 && cy == 1) c = Skala(c, 1.15f);
                    }

                    // Tepi jalan sedikit tidak rata.
                    bool tepi = x == x0 || y == y0 || x == x0 + w - 1 || y == y0 + h - 1;
                    if (tepi)
                    {
                        if (Acak(x, y, 12) < 0.35f) continue;
                        c = BatuGelap;
                    }

                    k.T(x, y, c);
                }
        }

        private static Kanvas BuatBata(int w, int h)
        {
            var k = new Kanvas(w, h);
            for (int y = 0; y < h; y++)
                for (int x = 0; x < w; x++)
                {
                    int baris = y / 4;
                    int cx = (x + (baris % 2) * 4) % 8;
                    int cy = y % 4;
                    Color32 c;
                    if (cx == 0 || cy == 3) c = AdukanBata;
                    else
                    {
                        float r = Acak(x / 8 + baris * 13, baris, 21);
                        c = r < 0.4f ? Bata : r < 0.75f ? BataTerang : BataGelap;
                    }

                    k.T(x, y, c);
                }

            // Tutup atas lebih terang, bawah lebih gelap (kesan tebal).
            for (int x = 0; x < w; x++)
            {
                k.T(x, 0, BataTerang);
                k.T(x, 1, Skala(BataTerang, 0.9f));
                k.T(x, h - 1, BataGelap);
            }

            return k;
        }

        private static Kanvas BuatMonumenJam()
        {
            var k = new Kanvas(32, 32);
            // Bayangan tanah
            k.Elips(16, 28, 14, 3, H("#00000055"));
            // Alas batu bertingkat
            k.Kotak(3, 22, 26, 7, Batu, Jubah);
            k.Kotak(5, 19, 22, 4, BatuTerang, Jubah);
            k.Kotak(4, 22, 24, 1, BatuTerang, Bagian);
            for (int x = 3; x < 29; x += 5) k.T(x, 26, Adukan);
            // Tiang
            k.Kotak(11, 11, 10, 9, BatuGelap, Jubah);
            k.Kotak(12, 11, 3, 9, Batu, Bagian);
            // Wajah jam
            k.Lingkaran(16, 8, 8, EmasGelap);
            k.Lingkaran(16, 8, 7, Emas);
            k.Lingkaran(16, 8, 5.5f, Krem);
            for (int i = 0; i < 12; i++)
            {
                float a = i * Mathf.PI / 6f;
                k.T(Mathf.RoundToInt(16 + Mathf.Sin(a) * 4.4f - 0.5f), Mathf.RoundToInt(8 - Mathf.Cos(a) * 4.4f - 0.5f), Tepi);
            }

            // Jarum berhenti (rusak) di sekitar 10:10, lengkap dengan retakan.
            for (int i = 0; i <= 3; i++) k.T(16 - i, 8 - i / 2 - (i > 1 ? 1 : 0), Tepi);
            for (int i = 0; i <= 3; i++) k.T(16 + i, 8 - i / 2 - 1, Tepi);
            k.T(16, 8, H("#b02f2f"));
            k.T(13, 4, H("#7a3a2a"));
            k.T(14, 5, H("#7a3a2a"));
            k.T(14, 6, H("#7a3a2a"));
            k.Outline(Tepi);
            return k;
        }

        private static Kanvas BuatPapan()
        {
            var k = new Kanvas(24, 16);
            k.Kotak(3, 9, 2, 6, KayuGelap);
            k.Kotak(19, 9, 2, 6, KayuGelap);
            k.Kotak(1, 1, 22, 10, Kayu);
            k.Kotak(1, 1, 22, 1, KayuTerang);
            k.Kotak(1, 10, 22, 1, KayuGelap);
            // Kertas pengumuman
            k.Kotak(3, 3, 6, 6, Krem);
            k.Kotak(10, 2, 5, 7, H("#fff7e0"));
            k.Kotak(16, 4, 5, 5, H("#e9deb8"));
            for (int y = 4; y < 8; y += 2) { k.Kotak(4, y, 4, 1, H("#9a8f6a")); k.Kotak(11, y, 3, 1, H("#9a8f6a")); }
            k.T(5, 3, H("#c0392b"));
            k.T(12, 2, H("#c0392b"));
            k.T(18, 4, H("#c0392b"));
            k.Lingkaran(18.5f, 7, 1.6f, EmasGelap);
            k.Outline(Tepi);
            return k;
        }

        private static Kanvas BuatLonceng()
        {
            var k = new Kanvas(16, 16);
            k.Kotak(2, 3, 2, 12, Kayu);
            k.Kotak(12, 3, 2, 12, Kayu);
            k.Kotak(1, 2, 14, 2, KayuTerang);
            k.Kotak(1, 3, 14, 1, Kayu);
            // Lonceng emas dengan retak
            k.Kotak(7, 4, 2, 2, EmasGelap);
            k.Elips(8, 9, 4, 4, Emas);
            k.Kotak(4, 11, 8, 2, Emas);
            k.Kotak(3, 13, 10, 1, EmasGelap);
            k.Kotak(5, 7, 1, 4, EmasTerang);
            k.Kotak(8, 8, 1, 1, Tepi);
            k.Kotak(8, 9, 1, 1, Tepi);
            k.Kotak(9, 10, 1, 2, Tepi);
            k.T(8, 14, EmasGelap);
            k.Outline(Tepi);
            return k;
        }

        private static Kanvas BuatAltar()
        {
            var k = new Kanvas(16, 24);
            k.Elips(8, 22, 8, 2, H("#00000044"));
            k.Kotak(1, 16, 14, 5, Batu, Jubah);
            k.Kotak(3, 14, 10, 3, BatuTerang, Jubah);
            k.Kotak(2, 16, 12, 1, BatuTerang);
            for (int x = 2; x < 14; x += 4) k.T(x, 19, Adukan);
            // Rune di alas
            k.T(5, 18, H("#58d6ff"));
            k.T(8, 18, H("#58d6ff"));
            k.T(11, 18, H("#58d6ff"));

            // Kristal biru
            Color32 terang = H("#c9f4ff"), tengah = H("#58d6ff"), gelap = H("#2a7fd0");
            int[] lebarBaris = { 1, 2, 3, 4, 4, 4, 4, 3, 3, 2, 1 };
            for (int i = 0; i < lebarBaris.Length; i++)
            {
                int y = 2 + i;
                int hw = lebarBaris[i];
                for (int dx = -hw; dx < hw; dx++)
                {
                    int x = 8 + dx;
                    Color32 c = dx < -1 ? tengah : dx < 0 ? terang : dx < hw - 1 ? tengah : gelap;
                    if (dx >= 0 && dx >= hw - 2) c = gelap;
                    k.T(x, y, c, Bagian);
                }
            }

            k.T(7, 5, Color.white);
            k.T(7, 6, Color.white);
            k.Outline(Tepi);
            return k;
        }

        private static Kanvas BuatPohon()
        {
            var k = new Kanvas(32, 32);
            k.Elips(16, 29, 10, 2.5f, H("#00000044"));
            k.Kotak(13, 19, 6, 11, Kayu);
            k.Kotak(13, 19, 2, 11, KayuTerang);
            k.Kotak(17, 19, 2, 11, KayuGelap);
            Color32 g1 = H("#2f7d37"), g2 = H("#3d9a44"), g3 = H("#58b857");
            k.Lingkaran(16, 12, 11, g1);
            k.Lingkaran(12, 10, 7.5f, g2);
            k.Lingkaran(20, 14, 6.5f, g1);
            k.Lingkaran(11, 8, 4.2f, g3);
            for (int i = 0; i < 18; i++)
            {
                int x = 6 + (int)(Acak(i, 1, 31) * 20), y = 3 + (int)(Acak(i, 2, 32) * 18);
                if (k.Padat(x, y)) k.T(x, y, i % 3 == 0 ? g3 : H("#256b30"));
            }

            k.Outline(Tepi);
            return k;
        }

        private static Kanvas BuatSemak()
        {
            var k = new Kanvas(16, 16);
            k.Elips(8, 13, 6, 2, H("#00000044"));
            k.Lingkaran(8, 9, 5.5f, H("#2f7d37"));
            k.Lingkaran(6, 8, 3.6f, H("#3d9a44"));
            k.Lingkaran(11, 10, 3.2f, H("#2a6f33"));
            k.T(5, 6, H("#58b857"));
            k.T(6, 6, H("#58b857"));
            k.T(9, 9, H("#e8505b"));
            k.T(11, 8, H("#e8505b"));
            k.T(6, 11, H("#e8505b"));
            k.Outline(Tepi);
            return k;
        }

        // Retakan waktu: garis bergerigi ungu bercahaya, tanda zona anomali.
        private static Kanvas BuatRetakan()
        {
            var k = new Kanvas(32, 32);
            Color32 inti = H("#f0d8ff"), cahaya = H("#a45cf0"), tepi = H("#4a1f7a");
            int x = 16;
            for (int y = 2; y < 30; y++)
            {
                float r = Acak(y, 3, 41);
                x = Mathf.Clamp(x + (r < 0.33f ? -1 : r < 0.66f ? 0 : 1), 4, 27);
                if (y % 9 == 4)
                    for (int b = 1; b < 7; b++)
                    {
                        k.T(x - b, y + b / 2, tepi);
                        k.T(x - b, y + b / 2 - 1, cahaya);
                    }

                k.T(x - 1, y, tepi);
                k.T(x + 1, y, tepi);
                k.T(x, y, y % 3 == 0 ? inti : cahaya);
            }

            return k;
        }

        private static Kanvas BuatPeti()
        {
            var k = new Kanvas(16, 16);
            k.Elips(8, 14, 7, 1.8f, H("#00000044"));
            k.Kotak(2, 4, 12, 10, Kayu);
            k.Kotak(2, 4, 12, 2, KayuTerang);
            k.Kotak(2, 12, 12, 2, KayuGelap);
            k.Kotak(2, 4, 2, 10, KayuGelap);
            k.Kotak(12, 4, 2, 10, KayuGelap);
            k.Kotak(4, 8, 8, 1, KayuGelap);
            k.Kotak(7, 7, 2, 3, Emas);
            k.Outline(Tepi);
            return k;
        }
    }
}
#endif
