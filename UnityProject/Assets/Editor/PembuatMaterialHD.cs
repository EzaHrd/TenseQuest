using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace TenseQuest.EditorTools
{
    // Semua material dunia HD dibuat dari kode, supaya satu tabel warna menentukan gaya keempat dunia.
    public static class PembuatMaterialHD
    {
        public const string Folder = "Assets/Materials/DuniaHD/";
        public const string FolderUmum = "Assets/Resources/HD/Material/";
        private const string Tanah = "Assets/Art/Tanah/";
        private static readonly Dictionary<string, Material> ada = new Dictionary<string, Material>();

        // Warna khas tiap dunia: atap, dinding, kayu, batu, dua warna daun, bunga, pijar.
        private class Palet
        {
            public Color Atap, Dinding, Kayu, Batu, Daun, Semak, Pinus, Pijar, Kain;
        }

        private static readonly Dictionary<char, Palet> palet = new Dictionary<char, Palet>
        {
            ['P'] = new Palet { Atap = C("#46609c"), Dinding = C("#fff3dc", 1.35f), Kayu = C("#8a6a58", 1.2f), Batu = C("#ddd3c4", 1.15f), Daun = C("#6fae3d"), Semak = C("#5a9c3a"), Pinus = C("#3f8a52"), Pijar = C("#ffc56b", 2.2f), Kain = Color.white },
            ['A'] = new Palet { Atap = C("#a8583c"), Dinding = C("#d8bd96", 1.15f), Kayu = C("#7d5d48", 1.1f), Batu = C("#cbb497", 1.1f), Daun = C("#cf8a35"), Semak = C("#a88a3c"), Pinus = C("#7c8a45"), Pijar = C("#ff9a45", 2.4f), Kain = C("#e8a07a") },
            ['F'] = new Palet { Atap = C("#3f6d8c"), Dinding = C("#e6f3ff", 1.3f), Kayu = C("#7f93a8", 1.2f), Batu = C("#9fb0c4", 1.1f), Daun = C("#35b59a"), Semak = C("#2f9f98"), Pinus = C("#2b8f8a"), Pijar = C("#58e6ff", 2.4f), Kain = C("#8fd8ff") },
            ['L'] = new Palet { Atap = C("#6d57a8"), Dinding = C("#ded0f2", 1.2f), Kayu = C("#6e5a86", 1.2f), Batu = C("#a99cc9", 1.15f), Daun = C("#d987d0"), Semak = C("#9a7fe0"), Pinus = C("#7a74d6"), Pijar = C("#d9a0ff", 2.4f), Kain = C("#cda8ff") }
        };

        private static Color C(string hex, float kali = 1f)
        {
            ColorUtility.TryParseHtmlString(hex, out Color c);
            return new Color(c.r * kali, c.g * kali, c.b * kali, c.a);
        }

        private static Texture T(string path)
        {
            var t = AssetDatabase.LoadAssetAtPath<Texture>(path);
            if (t == null) Debug.LogError("Tekstur tidak ada: " + path);
            return t;
        }

        private static Material Baru(string folder, string nama, string shader)
        {
            string path = folder + nama + ".mat";
            if (ada.TryGetValue(path, out Material m) && m != null) return m;
            Shader s = Shader.Find(shader);
            m = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (m == null)
            {
                m = new Material(s) { name = nama };
                AssetDatabase.CreateAsset(m, path);
            }
            else m.shader = s;
            m.enableInstancing = shader == "TenseQuest/Dunia";
            EditorUtility.SetDirty(m);
            ada[path] = m;
            return m;
        }

        public static void Kosongkan() => ada.Clear();

        private static Material Benda(string nama, Color warna, string tekstur = null, string normal = null, float kilap = 0.08f, float pudar = 0f)
        {
            Material m = Baru(Folder, nama, "TenseQuest/Dunia");
            m.SetColor("_BaseColor", warna);
            m.SetTexture("_BaseMap", tekstur != null ? T(tekstur) : null);
            m.SetTexture("_BumpMap", normal != null ? T(normal) : null);
            m.SetFloat("_Kilap", kilap);
            m.SetFloat("_Pudar", pudar);
            return m;
        }

        private static Material Pijar(Material m, Color warna, float malam = 0f, string peta = null)
        {
            m.SetColor("_Emisi", warna);
            m.SetFloat("_EmisiMalam", malam);
            m.SetTexture("_EmisiMap", peta != null ? T(peta) : null);
            return m;
        }

        private static Material Kaca(string nama, Color warna, Color malam)
        {
            Material m = Baru(Folder, nama, "TenseQuest/Kaca");
            warna.a = 0.26f;
            m.SetColor("_BaseColor", warna);
            m.SetColor("_Emisi", malam);
            m.renderQueue = -1;
            return m;
        }

        // Material sederhana untuk bentuk buatan sendiri.
        private static Material Sendiri(string nama, char dunia)
        {
            Palet p = palet[dunia];
            string n = "Bentuk_" + nama + "_" + dunia;
            switch (nama)
            {
                case "Batu": return Benda(n, p.Batu * 0.95f, Tanah + "Ubin.png", Tanah + "Ubin_Normal.png");
                case "BatuAlam": return Benda(n, p.Batu * 0.9f, Tanah + "Tebing.png", Tanah + "Tebing_Normal.png");
                case "Kayu": return Benda(n, dunia == 'L' ? C("#75629a") : dunia == 'F' ? C("#8595a8") : C("#7c5236"), null, null, 0.05f);
                case "Emas": return Benda(n, C("#e0a94a"), null, null, 0.7f);
                case "Besi": return Benda(n, C("#3a3f4f"), null, null, 0.5f);
                case "Putih": return Benda(n, C("#eef2f7"), null, null, 0.35f);
                case "Merah": return Benda(n, C("#b5403c"), null, null, 0.4f);
                case "Biru": return Benda(n, C("#35588f"), null, null, 0.4f);
                case "Tanah": return Benda(n, C("#6b4a34"));
                case "Rumput": return Benda(n, p.Semak * 0.9f, Tanah + "Rumput.png");
                case "Jerami": return Benda(n, C("#e2b957"));
                case "Kertas": return Benda(n, C("#f3e6c8"));
                case "Kaca": return Kaca(n, dunia == 'P' ? C("#a5e0e4") : dunia == 'L' ? C("#c3b4ff") : C("#79c8f0"), p.Pijar * 0.5f);
                case "Cermin": return Pijar(Benda(n, C("#b9c8ff"), null, null, 1f), p.Pijar * 0.18f);
                case "Air": return Pijar(Benda(n, C("#4fb7d8"), null, null, 1f), C("#1b5d78", 0.6f));
                case "Kristal": return Pijar(Benda(n, p.Pijar * 0.4f, null, null, 1f), p.Pijar * 0.55f);
                case "Pijar": return Pijar(Benda(n, p.Pijar * 0.45f), p.Pijar * 1.1f);
                case "Jendela": return Pijar(Benda(n, C("#5a4630")), C("#ffb765", 1.15f));
                case "Api": return Pijar(Benda(n, C("#ffb347")), C("#ff8a2a", 3f));
                case "Panel": return Pijar(Benda(n, C("#1d3f7a"), Tanah + "Pelat.png", Tanah + "Pelat_Normal.png", 1f), C("#1e5ad0", 0.25f));
                default: throw new KeyNotFoundException(nama);
            }
        }

        // Menyalin material kota Julfikar (URP/Lit) ke shader dunia.
        public static Material DariKota(Material a)
        {
            string nama = a.name.Replace("Mat3D_", "Kota_");
            switch (a.name)
            {
                case "Mat3D_MeadowGrass": return Umum("Tanah_PRESENT");
                case "Mat3D_CanalWater": return Umum("AirKota");
                case "Mat3D_FoliageBush": return AssetDatabase.LoadAssetAtPath<Material>(FolderBenda + "Daun.mat");
                case "Mat3D_WaterfallFoam":
                    Material terjun = Baru(Folder, "Kota_WaterfallFoam", "TenseQuest/AirTerjun");
                    terjun.SetTexture("_Derau", T("Assets/Resources/HD/Efek/Derau.png"));
                    terjun.SetFloat("_Pekat", 0.78f);
                    return terjun;
                case "Mat3D_GlassConservatory": return Kaca("Kota_Kaca", C("#a5e0e4"), C("#ffb45a", 1.1f));
            }

            if (a.name == "Mat3D_Cobblestone")
            {
                Material j = Benda(nama, C("#e6cfae", 1.15f), Tanah + "Batu.png", Tanah + "Batu_Normal.png", 0.08f);
                j.SetTextureScale("_BaseMap", a.GetTextureScale("_BaseMap"));
                return j;
            }

            Texture tex = a.HasProperty("_BaseMap") ? a.GetTexture("_BaseMap") : null, nrm = a.HasProperty("_BumpMap") ? a.GetTexture("_BumpMap") : null;
            Color c = a.HasProperty("_BaseColor") ? a.GetColor("_BaseColor") : Color.white;
            c.a = 1f;
            Material m = Benda(nama, c * 1.12f, tex != null ? AssetDatabase.GetAssetPath(tex) : null, nrm != null ? AssetDatabase.GetAssetPath(nrm) : null, a.name.Contains("Iron") || a.name.Contains("Brass") || a.name.Contains("Glass") ? 0.6f : 0.06f);
            m.SetTextureScale("_BaseMap", a.HasProperty("_BaseMap") ? a.GetTextureScale("_BaseMap") : Vector2.one);
            if (a.name == "Mat3D_WarmWindow") Pijar(m, C("#ffb45a", 1.8f), 1f, AssetDatabase.GetAssetPath(tex));
            if (a.name == "Mat3D_LanternHdr") Pijar(m, C("#ffb860", 2.4f), 0.75f);
            if (a.name == "Mat3D_CrystalHdr") Pijar(m, C("#58e6ff", 1.4f));
            return m;
        }

        // Material untuk berkas .benda dari Blender. Warna ada di titik mesh, jadi satu material dipakai keempat dunia.
        public const string FolderBenda = "Assets/Materials/Benda3D/";

        private static void BuatBenda3D()
        {
            Directory.CreateDirectory(FolderBenda);
            const string B = "Assets/Art/Bahan/";
            void Padat(string nama, string tekstur, float skala, float kilap, float normal = 1f, float pantul = 0f)
            {
                Material m = Baru(FolderBenda, nama, "TenseQuest/Dunia");
                m.SetColor("_BaseColor", Color.white);
                m.SetTexture("_BaseMap", tekstur != null ? T(B + tekstur + ".png") : null);
                m.SetTexture("_BumpMap", tekstur != null ? T(B + tekstur + "_Normal.png") : null);
                m.SetTextureScale("_BaseMap", Vector2.one * skala);
                m.SetFloat("_Detail", tekstur != null ? 1f : 0f);
                m.SetFloat("_BumpScale", normal);
                m.SetFloat("_Kilap", kilap);
                m.SetFloat("_Pantul", pantul);
            }

            Padat("Kayu", "Kayu", 0.7f, 0.06f, 0.9f);
            Padat("Batu", "Batu", 0.5f, 0.05f, 0.8f);
            Padat("Plester", "Plester", 0.4f, 0.02f, 0.7f);
            Padat("Genteng", "Genteng", 0.8f, 0.14f, 0.6f);
            Padat("Halus", null, 1f, 0.25f);
            Padat("Logam", "Logam", 1f, 0.65f, 0.4f, 0.45f);
            Padat("Kain", "Kain", 1.6f, 0f, 0.7f);
            Padat("Kulit", "Kulit", 0.6f, 0.02f, 1.2f);
            Padat("Jerami", "Jerami", 0.8f, 0.03f, 1f);
            Padat("Panel", null, 1f, 0.9f, 1f, 0.35f);
            Padat("Cermin", null, 1f, 1f, 1f, 0.95f);
            Padat("Jendela", null, 1f, 0.8f, 1f, 0.5f);
            Padat("Kristal", null, 1f, 0.9f, 1f, 0.3f);
            Padat("Pijar", null, 1f, 0f);
            Material K(string n) => AssetDatabase.LoadAssetAtPath<Material>(FolderBenda + n + ".mat");
            K("Kain").SetFloat("_Cull", 0f);
            Pijar(K("Jendela"), C("#ffb45a", 1.5f), 1f);
            Pijar(K("Kristal"), Color.white * 0.55f).SetFloat("_EmisiWarna", 1f);
            Pijar(K("Pijar"), Color.white * 1.5f).SetFloat("_EmisiWarna", 1f);
            foreach (string n in new[] { "Daun", "Pinus" })
            {
                Padat(n, null, 1f, 0f);
                Material m = K(n);
                m.SetTexture("_BaseMap", T(B + n + ".png"));
                m.EnableKeyword("_CUTOUT");
                m.SetFloat("_PakaiAlfa", 1f);
                m.SetFloat("_Cull", 0f);
                m.SetFloat("_Goyang", 0.3f); // hanya penanda daun: gerak sebenarnya diatur UV1
                m.SetFloat("_Cutoff", 0.4f);
            }

            Material kaca = Baru(FolderBenda, "Kaca", "TenseQuest/Kaca");
            kaca.SetColor("_BaseColor", new Color(1f, 1f, 1f, 0.24f));
            kaca.SetColor("_Emisi", C("#ffb45a", 0.7f));
            kaca.SetFloat("_Titik", 1f);
            kaca.SetFloat("_Alir", 0f);
            Texture derau = T("Assets/Resources/HD/Efek/Derau.png");
            Baru(FolderBenda, "Air", "TenseQuest/AirTerjun").SetTexture("_Derau", derau);
            Baru(FolderBenda, "Api", "TenseQuest/Api").SetTexture("_Derau", derau);
        }

        // Sabit tebasan, jejak senjata, laser, dinding kejut, pusaran, dan lingkaran jam.
        public static void BuatTempur()
        {
            Texture derau = T("Assets/Resources/HD/Efek/Derau.png");
            string[] n = { "TebasSabit", "TebasPita", "TebasSinar", "TebasDinding", "TebasPusaran", "TebasInti" };
            for (int i = 0; i < n.Length; i++)
            {
                Material m = Baru(FolderUmum, n[i], "TenseQuest/Tebasan");
                m.SetTexture("_Derau", derau);
                m.SetFloat("_Gaya", i);
                m.SetColor("_Inti", new Color(1.9f, 1.9f, 1.9f, 1f));
                if (i == 5) m.SetColor("_Warna", new Color(0.015f, 0f, 0.03f, 1f));
                if (i == 5) m.SetFloat("_Padat", 1f);
            }

            Baru(FolderUmum, "LingkaranJam", "TenseQuest/LingkaranJam");
        }

        public static Material Umum(string nama) => AssetDatabase.LoadAssetAtPath<Material>(FolderUmum + nama + ".mat");

        [MenuItem("TenseQuest/HD/1 Material")]
        public static void Buat()
        {
            Kosongkan();
            System.IO.Directory.CreateDirectory(Folder);
            System.IO.Directory.CreateDirectory(FolderUmum);
            Texture derau = T("Assets/Resources/HD/Efek/Derau.png"), pendar = T("Assets/Resources/HD/Efek/Pendar.png");

            foreach (string n in new[] { "Sprite", "SpriteTerang" })
            {
                Material m = Baru(FolderUmum, n, "TenseQuest/SpriteHD");
                m.SetTexture("_Derau", derau);
                m.SetFloat("_Pijar", n == "Sprite" ? 0f : 1f);
            }

            Material tokoh = Baru(FolderUmum, "Tokoh3D", "TenseQuest/Tokoh");
            tokoh.SetTexture("_Derau", derau);

            foreach (string n in new[] { "EfekTambah", "EfekBiasa", "EfekDepan" })
            {
                Material m = Baru(FolderUmum, n, "TenseQuest/Efek");
                m.mainTexture = pendar;
                m.SetFloat("_Asal", 5f);
                m.SetFloat("_Tuju", n == "EfekTambah" ? 1f : 10f);
                m.SetFloat("_ZTes", n == "EfekDepan" ? 8f : 4f);
                m.SetColor("_Warna", n == "EfekTambah" ? new Color(1.5f, 1.5f, 1.5f, 1f) : Color.white);
                m.SetFloat("_Geser", 0.12f);
            }

            BuatBenda3D();
            Baru(FolderUmum, "KostumUI", "TenseQuest/KostumUI");
            Material perisai = Baru(FolderUmum, "Perisai", "TenseQuest/Perisai");
            perisai.SetTexture("_Derau", derau);
            BuatTempur();

            foreach (string n in new[] { "Batu", "Kayu", "Emas", "Besi", "Putih", "Merah", "Biru", "Kristal", "Pijar" })
            {
                foreach (char d in "PAFL")
                {
                    Material asal = Sendiri(n, d), m = Baru(FolderUmum, n + "_" + d, "TenseQuest/Dunia");
                    m.CopyPropertiesFromMaterial(asal);
                    AssetDatabase.DeleteAsset(AssetDatabase.GetAssetPath(asal)); // hanya bahan antara
                }
            }

            Medan("PRESENT", "Rumput", "Batu", "Ubin", "#9ec95a", "#6fa845", "#d9a878", "#e8dcc6", "#b9a78f", new Color(0, 0, 0, 0), derau);
            Medan("PAST", "Rumput", "Kerikil", "Ubin", "#c9b06a", "#a4954f", "#c7a076", "#d8c19c", "#b48e67", new Color(0, 0, 0, 0), derau);
            Medan("FUTURE", "Rumput", "Pelat", "Pelat", "#4f9b92", "#3b7f86", "#7d90ad", "#a9bbd4", "#5c6f8c", new Color(0.15f, 0.85f, 1.2f, 1f), derau);
            Medan("LOST", "Rumput", "Batu", "Ubin", "#8f7fd0", "#6b66bd", "#b8a6e0", "#cfc2ee", "#7d6da6", new Color(0, 0, 0, 0), derau);

            Air("PRESENT", "#4fc3cf", "#1c6c98", "#ffffff", Color.black, derau);
            Air("PAST", "#7f9c7a", "#33524f", "#efe2c0", Color.black, derau);
            Air("FUTURE", "#2f8fd0", "#123a78", "#a8f4ff", new Color(0.02f, 0.16f, 0.26f), derau);
            Material kota = Baru(FolderUmum, "AirKota", "TenseQuest/Air");
            kota.CopyPropertiesFromMaterial(Umum("Air_PRESENT"));
            kota.SetTexture("_Tepi", Texture2D.whiteTexture);

            foreach (string d in new[] { "PRESENT", "PAST", "FUTURE", "LOST" })
            {
                char k = d == "PAST" ? 'A' : d[0];
                Material m = Baru(FolderUmum, "Tembok_" + d, "TenseQuest/Dunia");
                m.CopyPropertiesFromMaterial(Umum((d == "FUTURE" ? "Putih_" : "Batu_") + k));
                Material l = Baru(FolderUmum, "Langit_" + d, "TenseQuest/Langit");
                l.SetTexture("_Derau", derau);
            }

            AssetDatabase.SaveAssets();
        }

        private static void Medan(string dunia, string dasar, string jalan, string lantai, string wd, string wd2, string wj, string wl, string wt, Color garis, Texture derau)
        {
            Material m = Baru(FolderUmum, "Tanah_" + dunia, "TenseQuest/Tanah");
            m.SetTexture("_TexDasar", T(Tanah + dasar + ".png"));
            m.SetTexture("_TexJalan", T(Tanah + jalan + ".png"));
            m.SetTexture("_TexLantai", T(Tanah + lantai + ".png"));
            m.SetTexture("_TexTebing", T(Tanah + "Tebing.png"));
            m.SetTexture("_NrmJalan", T(Tanah + jalan + "_Normal.png"));
            m.SetTexture("_NrmLantai", T(Tanah + lantai + "_Normal.png"));
            m.SetTexture("_Derau", derau);
            m.SetColor("_WarnaDasar", C(wd));
            m.SetColor("_WarnaDasar2", C(wd2));
            m.SetColor("_WarnaJalan", C(wj));
            m.SetColor("_WarnaLantai", C(wl));
            m.SetColor("_WarnaTebing", C(wt));
            m.SetColor("_Garis", garis);
            m.SetVector("_Skala", new Vector4(0.22f, jalan == "Pelat" ? 0.25f : 0.17f, lantai == "Pelat" ? 0.25f : 0.2f, 0.16f));
        }

        private static void Air(string dunia, string dangkal, string dalam, string buih, Color pijar, Texture derau)
        {
            Material m = Baru(FolderUmum, "Air_" + dunia, "TenseQuest/Air");
            m.SetTexture("_Derau", derau);
            m.SetColor("_Dangkal", C(dangkal));
            m.SetColor("_Dalam", C(dalam));
            m.SetColor("_Buih", C(buih));
            m.SetColor("_Pijar", pijar);
        }
    }
}
