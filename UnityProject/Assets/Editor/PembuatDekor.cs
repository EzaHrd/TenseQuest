using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace TenseQuest.EditorTools
{
    // Resep semua benda 3D dunia. Depan benda menghadap -Z (ke arah kamera). Ukuran mengikuti KatalogDekor.
    public static class PembuatDekor
    {
        private static readonly Dictionary<string, Action<PerakitModel>> resep = new Dictionary<string, Action<PerakitModel>>();

        private static void R(string kunci, Action<PerakitModel> isi) => resep[kunci] = isi;

        private static char Dunia(string kunci)
        {
            string s = kunci.Substring(kunci.IndexOf('/') + 1);
            return s.StartsWith("Past") ? 'A' : s.StartsWith("Future") || kunci.StartsWith("Latar") ? 'F' : s.StartsWith("Lost") ? 'L' : 'P';
        }

        [MenuItem("TenseQuest/HD/2 Benda dunia")]
        public static void BuatSemua() => Debug.Log(Buat(""));

        public static string Buat(string awalan)
        {
            PembuatMaterialHD.Kosongkan();
            resep.Clear();
            Daftar();
            int n = 0;
            AssetDatabase.StartAssetEditing();
            try
            {
                foreach (KeyValuePair<string, Action<PerakitModel>> k in resep)
                {
                    if (awalan != "" && !k.Key.Contains(awalan)) continue;
                    var b = new PerakitModel(Dunia(k.Key));
                    k.Value(b);
                    b.Simpan(k.Key);
                    n++;
                }
            }
            finally
            {
                AssetDatabase.StopAssetEditing();
            }

            AssetDatabase.SaveAssets();
            string kurang = "";
            foreach (string k in Model.KatalogDekor.SemuaKunci) if (!resep.ContainsKey(k)) kurang += k + " ";
            return n + " benda dibuat. Belum ada resep: " + kurang;
        }

        // ---------- Bangunan bergaya desa ----------
        private static void Lantai(PerakitModel b, string gaya, int w, int d, float y, bool pintu, bool daunJendela, int buang = 0)
        {
            string jendela = gaya == "Plaster" ? "Window_Wide_Round" : "Window_Wide_Round";
            void Sisi(int banyak, float jauh, float putar, bool depan, bool polos)
            {
                Quaternion q = Quaternion.Euler(0f, putar, 0f);
                for (int i = 0; i < banyak; i++)
                {
                    Vector3 p = q * new Vector3((i - (banyak - 1) / 2f) * 2f, 0f, jauh);
                    if (buang > 0 && (i * 7 + (int)putar / 90 * 3 + buang) % 3 == 0) continue;
                    if (depan && pintu && i == banyak / 2)
                    {
                        b.P($"Desa/Wall_{gaya}_Door_Round", p.x, y, p.z, putar);
                        b.P("Desa/DoorFrame_Round_Brick", p.x, y, p.z, putar);
                        Vector3 e = q * new Vector3(0.55f, 0f, 0f);
                        b.P("Desa/Door_1_Round", p.x + e.x, y, p.z + e.z, putar);
                    }
                    else if (polos || i % 2 == 1 && !depan) b.P(gaya == "Plaster" && i % 2 == 0 ? "Desa/Wall_Plaster_WoodGrid" : $"Desa/Wall_{gaya}_Straight", p.x, y, p.z, putar);
                    else
                    {
                        b.P($"Desa/Wall_{gaya}_{jendela}", p.x, y, p.z, putar);
                        b.P("Desa/Window_Wide_Round1", p.x, y, p.z, putar);
                        if (daunJendela && depan) b.P("Desa/WindowShutters_Wide_Round_Open", p.x, y, p.z, putar);
                    }
                }
            }

            Sisi(w / 2, d / 2f, 180f, true, false);
            Sisi(w / 2, d / 2f, 0f, false, true);
            Sisi(d / 2, w / 2f, 90f, false, false);
            Sisi(d / 2, w / 2f, -90f, false, false);
            if (buang > 0) return;
            string sudut = gaya == "Plaster" ? "Desa/Corner_Exterior_Wood" : "Desa/Corner_Exterior_Brick";
            b.P(sudut, w / 2f, y, d / 2f, 0f);
            b.P(sudut, -w / 2f, y, d / 2f, -90f);
            b.P(sudut, w / 2f, y, -d / 2f, 90f);
            b.P(sudut, -w / 2f, y, -d / 2f, 180f);
        }

        private static void Atap(PerakitModel b, int w, int d, float y, int cerobong)
        {
            b.P($"Desa/Roof_RoundTiles_{w}x{d}", 0f, y, 0f);
            b.P($"Desa/Roof_Front_Brick{w}", 0f, y, -d / 2f, 180f);
            b.P($"Desa/Roof_Front_Brick{w}", 0f, y, d / 2f, 0f);
            if (cerobong == 1) b.P("Desa/Prop_Chimney", w * 0.27f, y + 0.4f, d * 0.12f);
            if (cerobong == 2) b.P("Desa/Prop_Chimney2", -w * 0.27f, y + 0.4f, d * 0.12f);
        }

        private static void Pondasi(PerakitModel b, float w, float d) => b.Kotak("Batu", 0f, -0.32f, 0f, w + 0.36f, 0.9f, d + 0.36f);

        private static void Rumah(PerakitModel b, string gaya, int lantai, int cerobong, bool sulur)
        {
            Pondasi(b, 4f, 4f);
            for (int i = 0; i < lantai; i++) Lantai(b, gaya, 4, 4, 0.1f + i * 3f, i == 0, gaya == "Plaster");
            Atap(b, 4, 4, 0.1f + lantai * 3f, cerobong);
            b.P("Perabot/Lantern_Wall", -0.1f, 1.5f, -2.05f, 180f, 0.55f);
            if (sulur)
            {
                b.P("Desa/Prop_Vine1", -1.9f, 3f, -2.12f, 180f);
                b.P("Desa/Prop_Vine2", 1.9f, 3f, -2.12f, 180f);
            }

            b.Lampu(-0.1f, 2.2f, -2.8f);
        }

        private static void Pohon(PerakitModel b, string nama, float skala, float putar = 0f) => b.P("Alam/" + nama, 0f, 0f, 0f, putar, skala);

        private static void Obor(PerakitModel b, float x, float y, float z, float s = 1f)
        {
            b.Putar("Api", x, y, z, 8, true, Vector3.zero, 0f, 0f, 0.13f * s, 0.12f * s, 0.09f * s, 0.3f * s, 0f, 0.55f * s);
        }

        private static void Tiang(PerakitModel b, string bahan, float tinggi)
        {
            b.Putar(bahan, 0f, 0f, 0f, 8, true, Vector3.zero, 0.24f, -0.3f, 0.24f, 0.12f, 0.16f, 0.2f, 0.09f, 0.45f, 0.06f, tinggi);
        }

        private static void Gundukan(PerakitModel b, string bahan, float r, float tinggi, float x = 0f, float z = 0f) =>
            b.Putar(bahan, x, -0.15f, z, 16, true, Vector3.zero, r, 0f, r * 0.86f, tinggi * 0.5f, r * 0.45f, tinggi, 0f, tinggi * 1.05f);

        private static void Daftar()
        {
            // ===== PRESENT =====
            R("Bangunan/Present_Rumah", b => Rumah(b, "Plaster", 1, 1, true));
            R("Bangunan/Present_RumahTinggi", b =>
            {
                b.Geser(0, 0, 0, 0, 0.78f);
                Rumah(b, "Plaster", 2, 2, false);
                b.P("Desa/Balcony_Simple_Straight", -1f, 3.1f, 0f, 180f);
                b.P("Desa/Balcony_Simple_Straight", 1f, 3.1f, 0f, 180f);
            });
            R("Bangunan/Present_Lapak", b => Lapak(b, "Merah"));
            R("Bangunan/Present_RumahKaca", RumahKaca);
            R("Prop/Present_Pohon", b => Pohon(b, "CommonTree_5", 0.8f));
            R("Prop/Present_Pohon2", b => Pohon(b, "CommonTree_3", 0.65f));
            R("Prop/Present_Pinus", b => Pohon(b, "Pine_5", 0.75f));
            R("Prop/Present_Semak", b => b.P("Alam/Bush_Common", 0f, 0f, 0f, 0f, 0.85f));
            R("Prop/Present_Bunga", b =>
            {
                b.P("Alam/Bush_Common_Flowers", 0f, 0f, 0f, 0f, 0.7f);
                b.P("Alam/Flower_4_Group", 0.7f, 0f, -0.35f, 40f, 0.42f);
                b.P("Alam/Flower_3_Group", -0.7f, 0f, -0.3f, 0f, 0.45f);
            });
            R("Prop/Present_Batu", b => Batu(b));
            R("Prop/Present_Pagar", b => Pagar(b));
            R("Prop/Present_Lampu", b =>
            {
                Tiang(b, "Besi", 2.7f);
                b.Putar("Besi", 0f, 2.7f, 0f, 6, false, Vector3.zero, 0.08f, 0f, 0.2f, 0.06f, 0.2f, 0.1f);
                b.Putar("Pijar", 0f, 2.8f, 0f, 6, false, Vector3.zero, 0.15f, 0f, 0.19f, 0.42f);
                b.Putar("Besi", 0f, 3.2f, 0f, 6, false, Vector3.zero, 0f, 0f, 0.27f, 0f, 0.27f, 0.05f, 0.1f, 0.22f, 0.03f, 0.36f, 0f, 0.42f);
                b.Lampu(0f, 3f, -0.1f);
            });
            R("Prop/Present_Bangku", b => Bangku(b));
            R("Prop/Present_Penunjuk", b =>
            {
                Tiang(b, "Kayu", 2.1f);
                b.Kotak("Kayu", 0.3f, 1.75f, -0.08f, 1.05f, 0.3f, 0.09f, new Vector3(0f, 8f, 3f));
                b.Kotak("Kayu", -0.28f, 1.35f, -0.08f, 0.95f, 0.28f, 0.09f, new Vector3(0f, -10f, -4f));
            });
            R("Prop/Present_AirMancur", AirMancur);
            R("Prop/Present_Kristal", b => Kristal(b, 1f));
            R("Prop/Present_Gerobak", b => { b.P("Desa/Prop_Wagon", 0f, 0f, 0.75f, 0f, 0.8f); b.P("Perabot/Barrel", 0.1f, 0.6f, 0.9f, 0f, 0.75f); });
            R("Prop/Present_Tong", b => Tong(b, "Barrel_Apples"));
            R("Prop/Present_Kebun", b =>
            {
                for (int i = 0; i < 3; i++)
                {
                    b.Kotak("Tanah", 0f, 0.05f, (i - 1) * 0.75f, 3.2f, 0.3f, 0.5f);
                    for (int k = 0; k < 4; k++) b.P(i == 1 ? "Alam/Plant_1" : "Alam/Clover_1", -1.2f + k * 0.8f, 0.18f, (i - 1) * 0.75f, k * 77f, i == 1 ? 0.62f : 0.55f);
                }
            });
            R("Prop/Present_Jerami", b =>
            {
                b.Putar("Jerami", -0.55f, 0.55f, 0f, 14, true, new Vector3(90f, 0f, 0f), 0f, -0.6f, 0.55f, -0.6f, 0.6f, -0.5f, 0.6f, 0.5f, 0.55f, 0.6f, 0f, 0.6f);
                b.Putar("Jerami", 0.6f, 0.5f, 0.1f, 14, true, new Vector3(90f, 30f, 0f), 0f, -0.5f, 0.45f, -0.5f, 0.52f, -0.4f, 0.52f, 0.4f, 0.45f, 0.5f, 0f, 0.5f);
            });
            R("Prop/Present_Kereta", b => { b.Geser(0f, 0f, 0f, 0f, 0.95f); Lokomotif(b); });

            // ===== PAST =====
            R("Bangunan/Past_Rumah", b => Rumah(b, "UnevenBrick", 1, 2, true));
            R("Bangunan/Past_Runtuh", b =>
            {
                b.Kotak("Batu", 0f, -0.35f, 0f, 5f, 0.9f, 4.6f);
                Lantai(b, "UnevenBrick", 4, 4, 0.1f, false, false, 1);
                b.P("Desa/Corner_Exterior_Brick", -2f, 0f, 2f, -90f);
                b.P("Alam/Rock_Medium_2", 1.5f, 0.1f, -1.6f, 40f, 0.55f);
                b.P("Alam/Rock_Medium_1", -0.4f, 0.1f, 0.4f, 200f, 0.5f);
                for (int i = 0; i < 9; i++) b.P("Desa/Prop_Brick" + (1 + i % 3), Mathf.Sin(i * 2.3f) * 2f, 0.2f, Mathf.Cos(i * 3.1f) * 1.9f, i * 40f, 1.5f);
                b.P("Desa/Prop_Vine1", -1f, 3f, 1.85f, 180f);
            });
            R("Bangunan/Past_Lapak", b => Lapak(b, "Kayu"));
            R("Bangunan/Past_Menara", b => { b.Geser(0, 0, 0, 0, 0.8f); MenaraDesa(b, "UnevenBrick", 2); });
            R("Bangunan/Past_Mercusuar", b =>
            {
                b.Putar("BatuAlam", 0f, -0.3f, 0f, 16, true, Vector3.zero, 2.4f, 0f, 2.2f, 1f, 2f, 1f);
                b.Putar("Batu", 0f, 0.7f, 0f, 18, true, Vector3.zero, 1.85f, 0f, 1.2f, 9.8f);
                foreach (float y in new[] { 3f, 6.4f }) b.Cincin("Merah", 0f, y + 0.7f, 0f, Mathf.Lerp(1.85f, 1.2f, y / 9.8f) - 0.02f, 0.16f);
                b.Putar("Batu", 0f, 10.4f, 0f, 18, true, Vector3.zero, 1.2f, 0f, 1.75f, 0.35f, 1.75f, 0.6f, 0f, 0.6f);
                for (int i = 0; i < 8; i++) b.Silinder("Besi", Mathf.Cos(i * 0.785f) * 1.62f, 11f, Mathf.Sin(i * 0.785f) * 1.62f, 0.04f, 0.04f, 0.7f, 6);
                b.Cincin("Besi", 0f, 11.7f, 0f, 1.62f, 0.04f);
                b.Putar("Kaca", 0f, 11f, 0f, 8, false, Vector3.zero, 0.95f, 0f, 0.95f, 1.8f);
                b.Bola("Api", 0f, 11.9f, 0f, 0.42f);
                b.Putar("Merah", 0f, 12.8f, 0f, 16, true, Vector3.zero, 0f, 0f, 1.35f, 0f, 1.35f, 0.12f, 0.9f, 0.8f, 0.12f, 1.4f, 0f, 1.9f);
                b.P("Desa/DoorFrame_Round_Brick", 0f, 0.7f, -1.72f, 180f);
                b.P("Desa/Door_1_Round", -0.55f, 0.7f, -1.78f, 180f);
                b.Lampu(0f, 11.9f, -1.4f);
            });
            R("Bangunan/Past_Gerbang", b =>
            {
                foreach (float x in new[] { -4f, 4f })
                {
                    b.Geser(x, 0f, 0f, 0f, 0.66f);
                    MenaraDesa(b, "UnevenBrick", 2);
                }

                b.Geser(0f, 0f, 0f);
                b.Kotak("Batu", 0f, 4.6f, 0f, 5.6f, 1.3f, 1.8f);
                for (int i = 0; i < 5; i++) b.Kotak("Batu", -2.2f + i * 1.1f, 5.5f, -0.6f, 0.6f, 0.6f, 0.5f);
                b.Putar("Batu", -2.5f, 4.05f, 0f, 3, false, new Vector3(90f, 0f, 0f), 0f, -0.9f, 1f, -0.9f, 1f, 0.9f, 0f, 0.9f);
                b.Putar("Batu", 2.5f, 4.05f, 0f, 3, false, new Vector3(90f, 180f, 0f), 0f, -0.9f, 1f, -0.9f, 1f, 0.9f, 0f, 0.9f);
                b.P("Perabot/Banner_1", 0.8f, 4.6f, -1f, 0f, 1f);
                b.Lampu(0f, 3.4f, -1.4f);
            });
            R("Bangunan/Past_Arsip", b =>
            {
                Pondasi(b, 6f, 6f);
                Lantai(b, "UnevenBrick", 6, 6, 0.1f, true, false);
                Atap(b, 6, 6, 3.1f, 2);
                b.Lampu(0f, 2.4f, -3.4f);
            });
            R("Prop/Past_Pohon", b => Pohon(b, "CommonTree_4", 0.7f));
            R("Prop/Past_PohonMati", b => Pohon(b, "DeadTree_1", 0.62f));
            R("Prop/Past_Semak", b => { b.P("Alam/Bush_Common", 0f, 0f, 0f, 60f, 0.8f); b.P("Alam/Plant_1", 0.7f, 0f, -0.4f, 0f, 0.8f); });
            R("Prop/Past_Tong", b => Tong(b, "Barrel"));
            R("Prop/Past_Peti", b => { b.P("Perabot/Crate_Wooden", -0.3f, 0.08f, 0f, 8f, 1.05f); b.P("Perabot/Crate_Wooden", -0.2f, 1.1f, 0.05f, -14f, 0.75f); b.P("Perabot/Pouch_Large", 0.55f, 0f, -0.2f, 20f, 2.2f); });
            R("Prop/Past_Gerobak", b => { b.P("Desa/Prop_Wagon", 0f, 0f, 0.75f, 0f, 0.8f); b.P("Perabot/Crate_Wooden", 0f, 0.65f, 0.9f, 12f, 0.7f); });
            R("Prop/Past_Sumur", Sumur);
            R("Prop/Past_Patung", b => Patung(b));
            R("Prop/Past_Lengkung", b =>
            {
                foreach (float x in new[] { -1.7f, 1.7f }) b.P("Desa/Corner_Exterior_Brick", x, 0f, 0f, 0f, 1f);
                foreach (float x in new[] { -1.7f, 1.7f }) b.Kotak("Batu", x, 1.5f, 0f, 0.85f, 3f, 0.85f);
                b.Kotak("Batu", -0.35f, 3.35f, 0f, 3.6f, 0.7f, 0.95f, new Vector3(0f, 0f, 1.5f));
                b.P("Desa/Prop_Vine1", -0.8f, 3.4f, -0.5f, 180f, 0.9f);
                b.P("Alam/Rock_Medium_1", 1.9f, 0f, -0.8f, 60f, 0.3f);
            });
            R("Prop/Past_Panji", b =>
            {
                Tiang(b, "Kayu", 3.8f);
                b.P("Perabot/Banner_1", 0.02f, 3f, 0f, 180f, 1.05f);
                b.Kristal("Emas", 0f, 3.75f, 0f, 0.1f, 0.35f);
            });
            R("Prop/Past_Obor", b =>
            {
                Tiang(b, "Kayu", 1.7f);
                b.Putar("Besi", 0f, 1.65f, 0f, 8, true, Vector3.zero, 0.06f, 0f, 0.2f, 0.18f, 0.22f, 0.34f, 0.18f, 0.34f);
                Obor(b, 0f, 1.85f, 0f, 1.3f);
                b.Lampu(0f, 2.2f, -0.2f);
            });
            R("Prop/Past_Rak", b => { b.P("Perabot/Bookcase_2", 0f, 0f, 0f, 180f); for (int i = 0; i < 6; i++) b.P("Perabot/Book_Stack_1", -0.4f + i % 3 * 0.4f, i < 3 ? 0.62f : 1.42f, -0.05f, i * 30f, 1.25f); });
            R("Prop/Past_Kolom", b => Kolom(b, 3.2f, true));
            R("Prop/Past_Batu", b => Batu(b));
            R("Prop/Past_Pagar", b => Pagar(b));

            // ===== FUTURE =====
            R("Bangunan/Future_Rumah", b =>
            {
                b.Geser(0, 0, 0, 0, 0.68f);
                Kubus(b, "WallAstra_Corner_Round_Outer", 0f);
                b.Putar("Putih", 0f, 2.95f, 0f, 24, true, Vector3.zero, 4.1f, 0f, 4.2f, 0.25f, 3.9f, 0.5f, 3f, 0.55f);
                b.Kubah("Kaca", 0f, 3.4f, 0f, 3f, 0.8f);
                b.Cincin("Pijar", 0f, 3.45f, 0f, 3.05f, 0.09f);
                b.P("SciFi/Door_Frame_A", 0f, 0f, -4.15f, 180f, 0.55f);
                b.P("SciFi/Door_Simple", 0.58f, 0f, -4.15f, 180f, 0.55f);
                b.Lampu(0f, 2.6f, -5f);
            });
            R("Bangunan/Future_Kios", b =>
            {
                b.Kotak("Putih", 0f, 0.5f, 0.2f, 3.2f, 1f, 1.8f);
                b.Kotak("Panel", 0f, 0.55f, -0.72f, 2.8f, 0.6f, 0.06f);
                foreach (float x in new[] { -1.45f, 1.45f }) b.Kotak("Besi", x, 1.7f, 0.8f, 0.14f, 1.6f, 0.14f);
                b.Kotak("Putih", 0f, 2.6f, 0f, 3.6f, 0.22f, 2.5f, new Vector3(-7f, 0f, 0f));
                b.Kotak("Pijar", 0f, 2.42f, -1.24f, 3.4f, 0.07f, 0.07f);
                b.P("SciFi/Prop_Computer", 0.8f, 1f, 0.3f, 180f, 0.6f);
                b.P("SciFi/Prop_Crate3", -0.8f, 1.28f, 0.2f, 15f, 0.5f);
                b.Lampu(0f, 2.2f, -1.2f);
            });
            R("Bangunan/Future_RumahKaca", b =>
            {
                b.Putar("Putih", 0f, -0.3f, 0f, 24, true, Vector3.zero, 2.65f, 0f, 2.65f, 0.75f, 2.4f, 0.9f, 0f, 0.9f);
                b.Kubah("Kaca", 0f, 0.6f, 0f, 2.4f, 1.3f);
                foreach (float a in new[] { 0f, 60f, 120f }) b.Cincin("Putih", 0f, 0.6f, 0f, 2.42f, 0.05f, new Vector3(90f, a, 0f));
                b.Cincin("Pijar", 0f, 0.62f, 0f, 2.45f, 0.06f);
                b.P("Alam/Plant_1_Big", -1.9f, 0.4f, -2f, 0f, 0.35f);
                b.Lampu(0f, 1.6f, -2.8f);
            });
            R("Bangunan/Future_Stasiun", b =>
            {
                b.Kotak("Putih", 0f, 0.1f, 0f, 10.6f, 0.8f, 4.6f);
                foreach (float x in new[] { -4.6f, 0f, 4.6f }) b.P("SciFi/Column_Round", x, 0.4f, 1.3f, 0f, 0.72f);
                b.Putar("Putih", 0f, 2.2f, 0.4f, 28, true, new Vector3(0f, 0f, 90f), 2.3f, -5.3f, 2.45f, -5.3f, 2.45f, 5.3f, 2.3f, 5.3f);
                b.Kotak("Pijar", 0f, 0.52f, -2.2f, 10.2f, 0.06f, 0.1f);
                b.Kotak("Panel", 0f, 3.4f, -1.75f, 3.4f, 0.8f, 0.12f);
                b.P("SciFi/Prop_Computer", -2.4f, 0.5f, -1.2f, 180f);
                b.P("SciFi/Prop_Computer", 2.4f, 0.5f, -1.2f, 180f);
                b.Lampu(0f, 2.6f, -2f);
            });
            R("Bangunan/Future_Pembangkit", b =>
            {
                b.Geser(0f, 0f, 0.4f, 0f, 0.62f);
                Kubus(b, "WallAstra_Corner_Square_Outer", 0f);
                Atas(b, "TopCables_Straight", 0f);
                b.Geser(0f, 0f, 0.4f);
                b.Kotak("Putih", 0f, 3.1f, 0f, 5.1f, 0.3f, 5.1f);
                foreach (float x in new[] { -1.3f, 1.3f })
                {
                    b.Putar("Putih", x, 3.2f, 0.4f, 18, true, Vector3.zero, 1.05f, 0f, 0.7f, 1.8f, 0.8f, 3.2f, 0.7f, 3.2f);
                    b.Cincin("Pijar", x, 5.6f, 0.4f, 0.78f, 0.07f);
                }

                b.P("SciFi/Column_Pipes", -3.3f, 0f, -1.4f, 0f, 0.7f);
                b.P("SciFi/Column_Pipes", 3.3f, 0f, -1.4f, 0f, 0.7f);
                b.Lampu(0f, 2.8f, -3.2f);
            });
            R("Bangunan/Future_Gedung", b => Gedung(b, 4.4f, 17.5f, 3));
            R("Bangunan/Future_Gedung2", b => Gedung(b, 4f, 12.5f, 8));
            R("Bangunan/Future_MenaraSurya", b =>
            {
                b.Putar("Putih", 0f, -0.3f, 0f, 24, true, Vector3.zero, 2.4f, 0f, 2.3f, 0.8f, 1.6f, 1.2f, 0.95f, 2.6f, 0.6f, 7f, 0.75f, 9.6f, 1.7f, 10.6f, 1.7f, 10.8f, 0f, 10.8f);
                foreach (float y in new[] { 1.05f, 5f, 8.4f }) b.Cincin("Pijar", 0f, y, 0f, y < 2f ? 1.75f : 0.74f, 0.08f);
                for (int i = 0; i < 6; i++)
                {
                    Quaternion q = Quaternion.Euler(0f, i * 60f, 0f);
                    Vector3 p = q * new Vector3(0f, 0f, -2.1f);
                    b.Kotak("Panel", p.x, 11.3f, p.z, 1.7f, 2.3f, 0.1f, new Vector3(-38f, i * 60f, 0f));
                }

                b.Bola("Pijar", 0f, 11.4f, 0f, 0.6f);
                b.Lampu(0f, 11.4f, -2f);
            });
            R("Prop/Future_Pohon", b =>
            {
                b.Putar("Putih", 0f, -0.3f, 0f, 20, true, Vector3.zero, 1.05f, 0f, 1.15f, 0.75f, 0.98f, 0.8f, 0.95f, 0.6f, 0f, 0.6f);
                b.Cincin("Pijar", 0f, 0.36f, 0f, 1.13f, 0.045f);
                b.P("Alam/CommonTree_5", 0f, 0.3f, 0f, 0f, 0.6f);
            });
            R("Prop/Future_Semak", b =>
            {
                b.Kotak("Putih", 0f, 0.12f, 0f, 1.8f, 0.55f, 0.9f);
                b.Kotak("Pijar", 0f, 0.12f, -0.46f, 1.5f, 0.06f, 0.04f);
                b.P("Alam/Bush_Common", -0.4f, 0.3f, 0f, 0f, 0.45f);
                b.P("Alam/Bush_Common", 0.4f, 0.3f, 0f, 120f, 0.5f);
            });
            R("Prop/Future_Mesin", b => { b.P("SciFi/Prop_Computer", 0f, 0f, 0f, 180f, 1.05f); b.P("SciFi/Prop_Barrel_Large", 0.62f, 0f, 0.1f, 0f, 0.8f); });
            R("Prop/Future_Panel", b =>
            {
                b.Silinder("Besi", 0f, -0.2f, 0.1f, 0.12f, 0.09f, 1.2f);
                b.Kotak("Putih", 0f, 1.25f, 0f, 2.6f, 0.12f, 1.55f, new Vector3(-32f, 0f, 0f));
                b.Kotak("Panel", 0f, 1.33f, -0.04f, 2.46f, 0.08f, 1.42f, new Vector3(-32f, 0f, 0f), 0.5f);
            });
            R("Prop/Future_Hologram", b =>
            {
                b.Putar("Putih", 0f, -0.2f, 0f, 16, true, Vector3.zero, 0.5f, 0f, 0.5f, 0.35f, 0.38f, 0.5f, 0f, 0.5f);
                b.Cincin("Pijar", 0f, 0.3f, 0f, 0.4f, 0.04f);
                b.Kristal("Kristal", 0f, 0.9f, 0f, 0.32f, 1.15f, default, 4);
                b.Cincin("Pijar", 0f, 1.45f, 0f, 0.48f, 0.025f, new Vector3(18f, 0f, 12f));
                b.Lampu(0f, 1.4f, -0.4f);
            });
            R("Prop/Future_Pagar", b =>
            {
                foreach (float x in new[] { -1.9f, 0f, 1.9f }) b.Kotak("Putih", x, 0.4f, 0f, 0.12f, 1.1f, 0.14f);
                b.Kotak("Pijar", 0f, 0.88f, 0f, 3.8f, 0.05f, 0.05f);
                b.Kotak("Besi", 0f, 0.5f, 0f, 3.8f, 0.05f, 0.04f);
            });
            R("Prop/Future_Kristal", b => Kristal(b, 1f));
            R("Prop/Future_Baterai", b =>
            {
                b.Putar("Putih", 0f, -0.2f, 0f, 18, true, Vector3.zero, 0.8f, 0f, 0.8f, 0.7f, 0.62f, 0.85f, 0f, 0.85f);
                b.Putar("Putih", 0f, 2.45f, 0f, 18, true, Vector3.zero, 0f, 0f, 0.62f, 0f, 0.75f, 0.12f, 0.75f, 0.42f, 0.3f, 0.5f, 0.3f, 0.7f, 0f, 0.7f);
                for (int i = 0; i < 4; i++) b.Silinder("Besi", Mathf.Cos(i * 1.571f + 0.785f) * 0.64f, 0.6f, Mathf.Sin(i * 1.571f + 0.785f) * 0.64f, 0.05f, 0.05f, 1.9f, 6);
            });
            R("Prop/Future_Lampu", b =>
            {
                b.Putar("Putih", 0f, -0.2f, 0f, 10, true, Vector3.zero, 0.24f, 0f, 0.2f, 0.4f, 0.08f, 0.8f, 0.06f, 3.6f);
                b.Cincin("Pijar", 0f, 3.5f, 0f, 0.34f, 0.055f, new Vector3(90f, 0f, 0f));
                b.Bola("Putih", 0f, 3.5f, 0f, 0.13f);
                b.Lampu(0f, 3.4f, -0.3f);
            });
            R("Prop/Future_Bangku", b => { b.Kotak("Putih", 0f, 0.42f, 0f, 2.1f, 0.14f, 0.62f); foreach (float x in new[] { -0.8f, 0.8f }) b.Kotak("Besi", x, 0.12f, 0f, 0.18f, 0.6f, 0.5f); b.Kotak("Pijar", 0f, 0.32f, -0.28f, 1.8f, 0.04f, 0.04f); });
            R("Prop/Future_Kontainer", b => { b.P("SciFi/Prop_Crate4", -0.6f, 0.6f, 0.1f, 0f, 1f); b.P("SciFi/Prop_Crate4", 0.72f, 0.5f, 0f, 14f, 0.82f); b.P("SciFi/Prop_Crate3", -0.4f, 1.5f, 0.1f, 25f, 0.6f); });
            R("Prop/Future_Trem", Trem);

            // ===== LOST =====
            R("Bangunan/Lost_Pondok", b =>
            {
                b.Geser(0f, 0.15f, 0f, 3f);
                Rumah(b, "Plaster", 1, 1, true);
                b.Geser(0f, 0f, 0f);
                b.Kristal("Kristal", 2.5f, -0.2f, -1.9f, 0.25f, 1.3f, new Vector3(0f, 0f, -18f));
            });
            R("Bangunan/Lost_Cermin", b =>
            {
                b.Putar("Emas", 0f, 2.6f, 0f, 32, true, new Vector3(90f, 0f, 0f), 1.35f, -0.16f, 1.72f, -0.16f, 1.72f, 0.16f, 1.35f, 0.16f, 1.35f, -0.16f);
                b.Putar("Cermin", 0f, 2.6f, 0.02f, 32, true, new Vector3(-90f, 0f, 0f), 1.4f, 0.05f, 0f, 0.05f);
                b.Kotak("Batu", 0f, 0.35f, 0f, 2.6f, 1.1f, 1.2f);
                b.Kristal("Kristal", -1.5f, 0f, -0.2f, 0.26f, 1.5f, new Vector3(0f, 0f, 14f));
                b.Kristal("Kristal", 1.5f, 0f, -0.2f, 0.2f, 1.1f, new Vector3(0f, 0f, -16f));
                b.Lampu(0f, 2.6f, -1.2f);
            });
            R("Bangunan/Lost_Kapel", b =>
            {
                Pondasi(b, 4f, 6f);
                Lantai(b, "Plaster", 4, 6, 0.1f, true, false);
                Atap(b, 4, 6, 3.1f, 0);
                b.Geser(0f, 0f, 1.6f, 0f, 0.74f);
                MenaraDesa(b, "Plaster", 3);
                b.Lampu(0f, 3f, -7f);
            });
            R("Bangunan/Lost_MenaraJam", b =>
            {
                b.Geser(0f, 0f, 0f, 0f, 0.8f);
                MenaraDesa(b, "UnevenBrick", 3);
                b.Putar("Emas", 0f, 7.6f, -2.12f, 24, true, new Vector3(-90f, 0f, 0f), 0.95f, 0f, 1.15f, 0f, 1.15f, 0.2f, 0.95f, 0.2f);
                b.Putar("Pijar", 0f, 7.6f, -2.12f, 24, true, new Vector3(-90f, 0f, 0f), 0.96f, 0.1f, 0f, 0.1f);
                b.Kotak("Besi", 0.05f, 7.9f, -2.3f, 0.12f, 0.75f, 0.06f, new Vector3(0f, 0f, 12f));
                b.Kotak("Besi", 0.25f, 7.55f, -2.3f, 0.1f, 0.6f, 0.06f, new Vector3(0f, 0f, 78f));
                b.Lampu(0f, 7.6f, -3f);
            });
            R("Bangunan/Lost_Panggung", b =>
            {
                b.Kotak("Batu", 0f, 0.05f, 0f, 9f, 0.7f, 4.6f);
                b.Kotak("Kayu", 0f, 0.45f, 0f, 8.4f, 0.14f, 4.1f);
                foreach (float x in new[] { -4f, 4f }) Silang(b, x);
                b.Kotak("Biru", 0f, 4.5f, 1.7f, 8.4f, 0.7f, 0.3f);
                for (int i = 0; i < 7; i++) b.Putar("Merah", -3.6f + i * 1.2f, 0.5f, 1.9f, 8, true, Vector3.zero, 0.66f, 0f, 0.6f, 2f, 0.62f, 4f);
                b.Lampu(0f, 3.4f, -1f);
            });
            R("Bangunan/Lost_Pulau", b =>
            {
                b.Putar("BatuAlam", 0f, 0f, 0f, 9, false, Vector3.zero, 0f, -4f, 0.9f, -3f, 1.9f, -1.6f, 3f, -0.4f, 3.1f, 0f);
                b.Putar("Rumput", 0f, 0f, 0f, 18, true, Vector3.zero, 3.15f, -0.25f, 3.15f, 0.05f, 2.5f, 0.3f, 0f, 0.42f);
                b.P("Alam/CommonTree_5", 0.7f, 0.3f, 0.4f, 0f, 0.42f);
                b.P("Alam/Mushroom_Common", -1.4f, 0.3f, -1.2f, 0f, 1.6f);
                b.Kristal("Kristal", -1.7f, 0.1f, 0.5f, 0.22f, 1.2f, new Vector3(0f, 0f, 14f));
            });
            R("Prop/Lost_Pohon", b => b.P("Alam/TwistedTree_5", 0.35f, 0f, 0.4f, 0f, 0.42f));
            R("Prop/Lost_PohonMati", b => Pohon(b, "DeadTree_4", 0.48f));
            R("Prop/Lost_Jamur", b => { b.P("Alam/Mushroom_Common", -0.2f, 0f, 0f, 0f, 3.8f); b.P("Alam/Mushroom_Common", 0.6f, 0f, -0.3f, 130f, 2.2f); });
            R("Prop/Lost_Kristal", b => { Kristal(b, 1f); b.Lampu(0f, 1.2f, -0.8f); });
            R("Prop/Lost_Jam", b =>
            {
                b.Putar("Emas", 0f, 0.9f, 0f, 28, true, new Vector3(-80f, 0f, 12f), 0.82f, -0.12f, 1.02f, -0.12f, 1.02f, 0.14f, 0.82f, 0.14f);
                b.Putar("Kertas", 0f, 0.9f, 0f, 28, true, new Vector3(-80f, 0f, 12f), 0.84f, 0.02f, 0f, 0.02f);
                b.Kotak("Besi", 0.08f, 1.12f, -0.12f, 0.08f, 0.55f, 0.05f, new Vector3(10f, 0f, 20f));
                b.Kotak("Besi", -0.15f, 0.95f, -0.1f, 0.08f, 0.38f, 0.05f, new Vector3(10f, 0f, -75f));
                b.P("Alam/Rock_Medium_2", 0.3f, -0.1f, 0.35f, 30f, 0.4f);
            });
            R("Prop/Lost_Pilar", b => Kolom(b, 3.6f, false));
            R("Prop/Lost_Surat", b =>
            {
                for (int i = 0; i < 5; i++) b.Kotak("Kertas", Mathf.Sin(i * 2f) * 0.4f, 0.25f + i * 0.3f, Mathf.Cos(i * 3f) * 0.2f, 0.62f, 0.42f, 0.02f, new Vector3(i * 23f - 40f, i * 41f, i * 17f - 30f));
                b.Kotak("Kertas", 0.2f, 0.03f, -0.2f, 0.6f, 0.03f, 0.4f, new Vector3(0f, 25f, 0f));
            });
            R("Prop/Lost_Patung", b => Patung(b));
            R("Prop/Lost_Lampu", b =>
            {
                Tiang(b, "Emas", 2.3f);
                b.Cincin("Emas", 0f, 2.65f, 0f, 0.34f, 0.04f, new Vector3(90f, 0f, 0f));
                b.Kristal("Pijar", 0f, 2.4f, 0f, 0.14f, 0.5f);
                b.Lampu(0f, 2.65f, -0.2f);
            });
            R("Prop/Lost_Bangku", b => Bangku(b));
            R("Prop/Lost_Batu", b => Batu(b));
            R("Prop/Lost_Jembatan", b => { for (int i = 0; i < 4; i++) b.Kotak("Kayu", -0.75f + i * 0.5f, 0f, 0f, 0.44f, 0.14f, 2.3f, new Vector3(0f, i % 2 * 3f - 1.5f, 0f)); b.Kotak("Emas", 0f, -0.08f, -0.95f, 2f, 0.1f, 0.1f); b.Kotak("Emas", 0f, -0.08f, 0.95f, 2f, 0.1f, 0.1f); });

            // ===== Umum =====
            R("Prop/Altar", b =>
            {
                b.Putar("Batu", 0f, -0.3f, 0f, 8, false, new Vector3(0f, 22.5f, 0f), 2f, 0f, 2f, 0.6f, 1.6f, 0.6f, 1.6f, 0.95f, 0f, 0.95f);
                b.Cincin("Emas", 0f, 0.66f, 0f, 1.45f, 0.06f);
                b.Putar("Batu", 0f, 0.6f, 0f, 8, false, new Vector3(0f, 22.5f, 0f), 0.75f, 0f, 0.5f, 0.3f, 0.45f, 0.9f, 0.8f, 1.15f, 0.8f, 1.3f, 0f, 1.3f);
                b.Cincin("Emas", 0f, 1.85f, 0f, 0.78f, 0.05f);
                for (int i = 0; i < 4; i++) b.Kristal("Kristal", Mathf.Cos(i * 1.571f + 0.785f) * 1.5f, 0.55f, Mathf.Sin(i * 1.571f + 0.785f) * 1.5f, 0.17f, 0.9f);
            });
            R("Prop/Oven", b =>
            {
                b.Putar("Batu", 0f, -0.2f, 0f, 16, true, Vector3.zero, 1.2f, 0f, 1.2f, 1f, 1.1f, 1.05f);
                b.Kubah("Batu", 0f, 0.84f, 0f, 1.15f, 0.9f);
                b.Putar("Api", 0f, 0.98f, -0.92f, 12, true, new Vector3(-90f, 0f, 0f), 0.42f, 0.2f, 0f, 0.2f);
                b.Putar("Batu", 0f, 0.98f, -0.92f, 12, true, new Vector3(-90f, 0f, 0f), 0.42f, 0f, 0.6f, 0f, 0.6f, 0.26f, 0.42f, 0.26f, 0.42f, 0f);
                b.P("Desa/Prop_Chimney", 0f, 1.2f, 0.5f, 0f, 0.62f);
            });
            R("Prop/Tiang", b =>
            {
                foreach (float x in new[] { -0.85f, 0.85f }) b.Kotak("Kayu", x, 1.45f, 0f, 0.2f, 3.2f, 0.2f);
                b.Kotak("Kayu", 0f, 3f, 0f, 2.2f, 0.24f, 0.28f);
                b.Kotak("Kayu", -0.6f, 2.65f, 0f, 0.12f, 0.75f, 0.12f, new Vector3(0f, 0f, -45f));
                b.Kotak("Kayu", 0.6f, 2.65f, 0f, 0.12f, 0.75f, 0.12f, new Vector3(0f, 0f, 45f));
            });
            for (int i = 1; i <= 3; i++)
            {
                int n = i;
                R("Latar/Gedung" + i, b =>
                {
                    float t = 14f + n * 7f, r = 5f - n * 0.7f;
                    if (n == 2) b.Kotak("Biru", 0f, t / 2f, 0f, r * 1.5f, t, r * 1.5f);
                    else b.Putar("Biru", 0f, -1f, 0f, n == 1 ? 6 : 16, n != 1, Vector3.zero, r, 0f, r * 0.9f, t * 0.6f, r * 0.55f, t * 0.62f, r * 0.45f, t, 0f, t + (n == 3 ? 6f : 1f));
                    for (int k = 1; k < 7; k++)
                    {
                        float y = k * t / 8f;
                        if (n == 2) b.Kotak("Pijar", 0f, y, 0f, r * 1.53f, 0.22f, r * 1.53f);
                        else b.Cincin("Pijar", 0f, y, 0f, y < t * 0.6f ? r * Mathf.Lerp(1f, 0.9f, y / (t * 0.6f)) : r * 0.5f, 0.11f, default, 16);
                    }
                });
            }
        }

        private static void Silang(PerakitModel b, float x)
        {
            b.Putar("Emas", x, 0.4f, -1.6f, 10, true, Vector3.zero, 0.3f, 0f, 0.3f, 0.2f, 0.14f, 0.35f, 0.12f, 3.8f, 0.28f, 4f, 0.28f, 4.2f, 0f, 4.2f);
            b.Bola("Pijar", x, 4.75f, -1.6f, 0.22f);
        }

        private static void MenaraDesa(PerakitModel b, string gaya, int lantai)
        {
            Pondasi(b, 4f, 4f);
            for (int i = 0; i < lantai; i++) Lantai(b, gaya, 4, 4, 0.1f + i * 3f, i == 0, false);
            b.P("Desa/Roof_Tower_RoundTiles", 0f, 0.5f + lantai * 3f, 0f, 0f, 0.98f);
        }

        // Empat sudut kit Astra membentuk ruang 8 x 8.
        private static void Kubus(PerakitModel b, string sudut, float y)
        {
            for (int i = 0; i < 4; i++) b.P("SciFi/" + sudut, 0f, y, 0f, i * 90f);
        }

        private static void Atas(PerakitModel b, string potong, float y)
        {
            for (int i = 0; i < 4; i++)
            {
                for (int k = -1; k <= 1; k += 2)
                {
                    Vector3 p = Quaternion.Euler(0f, i * 90f, 0f) * new Vector3(2f, 0f, k * 2f);
                    b.P("SciFi/" + potong, p.x, y, p.z, i * 90f);
                }
            }
        }

        private static void Lapak(PerakitModel b, string kain)
        {
            foreach (float x in new[] { -1.5f, 1.5f })
            {
                b.Kotak("Kayu", x, 1.15f, -0.85f, 0.12f, 2.6f, 0.12f);
                b.Kotak("Kayu", x, 1.4f, 0.85f, 0.12f, 3.1f, 0.12f);
            }

            b.Kotak("Kayu", 0f, 0.85f, -0.55f, 3f, 0.1f, 0.85f);
            b.Kotak("Kayu", 0f, 0.4f, -0.9f, 3f, 0.8f, 0.07f);
            for (int i = 0; i < 6; i++) b.Kotak(i % 2 == 0 ? kain : "Kertas", -1.45f + i * 0.58f, 2.68f, 0f, 0.575f, 0.07f, 2.35f, new Vector3(-13f, 0f, 0f));
            for (int i = 0; i < 6; i++) b.Kotak(i % 2 == 0 ? kain : "Kertas", -1.45f + i * 0.58f, 2.3f, -1.14f, 0.575f, 0.26f, 0.05f);
            b.P("Perabot/FarmCrate_Apple", -0.95f, 0.9f, -0.55f, 0f, 1.05f);
            b.P("Perabot/FarmCrate_Carrot", 0f, 0.9f, -0.5f, 0f, 1.05f);
            b.P("Perabot/Vase_2", 0.8f, 0.9f, -0.6f, 0f, 0.8f);
            b.P("Perabot/Vase_4", 1.2f, 0.9f, -0.4f, 0f, 0.8f);
            b.P("Perabot/Barrel", 1.35f, 0f, 0.4f, 0f, 1f);
        }

        // Gedung kota malam: badan meruncing bertingkat, garis neon, dan jendela yang menyala acak tetapi tetap.
        private static void Gedung(PerakitModel b, float lebar, float tinggi, int benih)
        {
            var acak = new System.Random(benih);
            float y = 0f, w = lebar;
            b.Kotak("Putih", 0f, 0.35f, 0f, lebar + 0.5f, 0.9f, lebar + 0.5f);
            for (int tingkat = 0; tingkat < 3; tingkat++)
            {
                float h = tinggi * (tingkat == 0 ? 0.5f : tingkat == 1 ? 0.32f : 0.18f);
                b.Kotak("Besi", 0f, y + h / 2f, 0f, w, h, w);
                b.Kotak("Pijar", 0f, y + h, 0f, w + 0.12f, 0.1f, w + 0.12f);
                for (float jy = y + 1.5f; jy < y + h - 0.6f; jy += 1.05f)
                {
                    for (float jx = -w / 2f + 0.55f; jx <= w / 2f - 0.5f; jx += 0.82f)
                    {
                        double p = acak.NextDouble();
                        if (p < 0.6) b.Kotak(p < 0.38 ? "Jendela" : "Cermin", jx, jy, -w / 2f - 0.02f, 0.5f, 0.62f, 0.05f);
                        if (acak.NextDouble() < 0.45) b.Kotak("Jendela", (acak.Next(2) * 2 - 1) * (w / 2f + 0.02f), jy, jx, 0.05f, 0.62f, 0.5f);
                    }
                }

                y += h;
                w *= 0.76f;
            }

            b.Kotak("Putih", 0f, y + 0.9f, 0f, 0.12f, 1.8f, 0.12f);
            b.Bola("Pijar", 0f, y + 1.8f, 0f, 0.16f, 0.16f);
            b.Kotak("Panel", 0f, 1.3f, -lebar / 2f - 0.06f, 1.5f, 1.7f, 0.1f);
            b.Lampu(0f, 1.8f, -lebar / 2f - 1f);
        }

        private static void RumahKaca(PerakitModel b)
        {
            b.Kotak("Batu", 0f, 0f, 0f, 4.8f, 0.9f, 3.8f);
            b.Kotak("Kaca", 0f, 1.5f, 0f, 4.5f, 2.1f, 3.5f);
            foreach (float x in new[] { -2.27f, -1.14f, 0f, 1.14f, 2.27f }) foreach (float z in new[] { -1.77f, 1.77f }) b.Kotak("Putih", x, 1.5f, z, 0.1f, 2.2f, 0.1f);
            foreach (float z in new[] { -0.9f, 0.9f }) b.Kotak("Kaca", 0f, 3.05f, z, 4.7f, 0.08f, 2.1f, new Vector3(z < 0f ? -26f : 26f, 0f, 0f));
            b.Kotak("Putih", 0f, 3.52f, 0f, 4.8f, 0.12f, 0.12f);
            b.Kotak("Putih", 0f, 2.58f, -1.8f, 4.7f, 0.1f, 0.1f);
            b.Kotak("Putih", 0f, 2.58f, 1.8f, 4.7f, 0.1f, 0.1f);
            b.P("Alam/Bush_Common_Flowers", -1.7f, 0f, -2.1f, 0f, 0.45f);
            b.P("Alam/Bush_Common_Flowers", 1.7f, 0f, -2.1f, 70f, 0.45f);
            b.Lampu(0f, 1.8f, -2.5f);
        }

        private static void Batu(PerakitModel b)
        {
            b.P("Alam/Rock_Medium_1", 0f, 0f, 0f, 0f, 0.68f);
            b.P("Alam/Rock_Medium_2", 0.95f, 0f, -0.35f, 80f, 0.32f);
        }

        private static void Pagar(PerakitModel b)
        {
            b.P("Desa/Prop_WoodenFence_Single", -0.95f, 0f, 0f);
            b.P("Desa/Prop_WoodenFence_Single", 0.95f, 0f, 0f);
        }

        private static void Bangku(PerakitModel b)
        {
            for (int i = 0; i < 3; i++) b.Kotak("Kayu", 0f, 0.5f, -0.2f + i * 0.2f, 1.9f, 0.07f, 0.17f);
            for (int i = 0; i < 2; i++) b.Kotak("Kayu", 0f, 0.75f + i * 0.2f, 0.32f, 1.9f, 0.16f, 0.06f, new Vector3(12f, 0f, 0f));
            foreach (float x in new[] { -0.8f, 0.8f }) { b.Kotak("Besi", x, 0.22f, 0f, 0.08f, 0.55f, 0.55f); b.Kotak("Besi", x, 0.72f, 0.36f, 0.08f, 0.6f, 0.06f, new Vector3(12f, 0f, 0f)); }
        }

        private static void Tong(PerakitModel b, string atas)
        {
            b.P("Perabot/" + atas, -0.45f, 0f, 0f, 0f, 1.1f);
            b.P("Perabot/Barrel", 0.35f, 0f, 0.1f, 50f, 1.05f);
            b.P("Perabot/Bucket_Wooden_1", 0.1f, 0f, -0.4f, 0f, 1.1f);
        }

        private static void Kristal(PerakitModel b, float s)
        {
            Gundukan(b, "BatuAlam", 0.85f * s, 0.35f);
            b.Kristal("Kristal", 0f, 0f, 0f, 0.36f * s, 2.5f * s, new Vector3(0f, 0f, 4f));
            b.Kristal("Kristal", -0.42f, 0f, -0.1f, 0.24f * s, 1.5f * s, new Vector3(0f, 0f, 24f));
            b.Kristal("Kristal", 0.42f, 0f, 0.05f, 0.26f * s, 1.7f * s, new Vector3(6f, 0f, -22f));
            b.Kristal("Kristal", 0.15f, 0f, -0.4f, 0.18f * s, 1f * s, new Vector3(-26f, 0f, -8f));
            b.Lampu(0f, 1.2f, -0.9f);
        }

        private static void Kolom(PerakitModel b, float tinggi, bool patah)
        {
            b.Kotak("Batu", 0f, 0f, 0f, 1.25f, 0.6f, 1.25f);
            b.Putar("Batu", 0f, 0.3f, 0f, 14, false, Vector3.zero, 0.52f, 0f, 0.52f, 0.15f, 0.42f, 0.25f, 0.37f, tinggi - 0.5f, patah ? 0.1f : 0.52f, tinggi - 0.25f, 0f, tinggi - 0.2f);
            if (!patah) { b.Kotak("Batu", 0f, tinggi + 0.15f, 0f, 1.15f, 0.25f, 1.15f); return; }
            b.Putar("Batu", 0.75f, 0.3f, -0.4f, 14, false, new Vector3(90f, 35f, 0f), 0f, -0.45f, 0.36f, -0.45f, 0.36f, 0.45f, 0f, 0.5f);
        }

        private static void Patung(PerakitModel b)
        {
            b.Kotak("Batu", 0f, 0.25f, 0f, 1.3f, 1.1f, 1.3f);
            b.Kotak("Batu", 0f, 0.9f, 0f, 1.05f, 0.25f, 1.05f);
            b.Putar("Batu", 0f, 1f, 0f, 12, true, Vector3.zero, 0.42f, 0f, 0.34f, 0.5f, 0.24f, 0.95f, 0.36f, 1.3f, 0.3f, 1.5f, 0.1f, 1.58f);
            b.Bola("Batu", 0f, 2.78f, 0f, 0.21f);
            b.Kotak("Batu", 0.3f, 2.2f, -0.2f, 0.13f, 0.13f, 0.65f, new Vector3(-30f, 20f, 0f));
            b.Putar("Emas", 0.4f, 2.45f, -0.5f, 14, true, new Vector3(-90f, 0f, 0f), 0f, 0f, 0.2f, 0f, 0.2f, 0.06f, 0f, 0.06f);
        }

        private static void Sumur(PerakitModel b)
        {
            b.Putar("Batu", 0f, -0.2f, 0f, 14, true, Vector3.zero, 0.98f, 0f, 0.98f, 1f, 0.74f, 1f, 0.74f, 0.7f);
            b.Putar("Air", 0f, 0.6f, 0f, 14, true, Vector3.zero, 0.76f, 0f, 0f, 0f);
            foreach (float x in new[] { -0.85f, 0.85f }) b.Kotak("Kayu", x, 1.35f, 0f, 0.13f, 1.8f, 0.13f);
            b.P("Desa/Roof_Wooden_2x1", 0f, 1.9f, 0f, 180f, 0.95f);
            b.P("Desa/Roof_Wooden_2x1", 0f, 1.9f, 0f, 0f, 0.95f);
            b.P("Perabot/Bucket_Wooden_1", 0f, 1.25f, 0f, 0f, 1f);
        }

        private static void AirMancur(PerakitModel b)
        {
            b.Putar("Batu", 0f, -0.25f, 0f, 20, true, Vector3.zero, 1.95f, 0f, 1.95f, 0.75f, 1.62f, 0.75f, 1.62f, 0.4f);
            b.Putar("Air", 0f, 0.36f, 0f, 20, true, Vector3.zero, 1.64f, 0f, 0f, 0f);
            b.Putar("Batu", 0f, 0.1f, 0f, 14, true, Vector3.zero, 0.5f, 0f, 0.26f, 0.4f, 0.22f, 1.2f, 0.95f, 1.5f, 1f, 1.68f, 0.86f, 1.62f);
            b.Putar("Air", 0f, 1.68f, 0f, 16, true, Vector3.zero, 0.88f, 0f, 0f, 0f);
            b.Putar("Emas", 0f, 1.6f, 0f, 12, true, Vector3.zero, 0.16f, 0f, 0.1f, 0.5f, 0.2f, 0.7f, 0f, 0.95f);
        }

        // Lokomotif uap menghadap +X.
        private static void Lokomotif(PerakitModel b)
        {
            b.Kotak("Besi", 0f, 0.75f, 0f, 5.2f, 0.3f, 1.5f);
            b.Putar("Biru", -0.5f, 1.65f, 0f, 18, true, new Vector3(0f, 0f, -90f), 0f, -0.2f, 0.72f, -0.2f, 0.75f, 0f, 0.75f, 2.7f, 0.68f, 2.85f, 0f, 2.9f);
            foreach (float x in new[] { 0.1f, 1f, 1.9f }) b.Cincin("Emas", x, 1.65f, 0f, 0.75f, 0.045f, new Vector3(0f, 0f, 90f));
            b.Kotak("Biru", -1.6f, 1.9f, 0f, 1.7f, 2.1f, 1.7f);
            b.Kotak("Merah", -1.6f, 3.05f, 0f, 2.1f, 0.18f, 2f);
            b.Kotak("Pijar", -1.6f, 2.35f, 0f, 1f, 0.6f, 1.74f);
            b.Putar("Besi", 1.75f, 2.25f, 0f, 12, true, Vector3.zero, 0.2f, 0f, 0.2f, 0.7f, 0.36f, 1f, 0.3f, 1.05f);
            b.Putar("Emas", 0.6f, 2.3f, 0f, 12, true, Vector3.zero, 0.26f, 0f, 0.26f, 0.2f, 0f, 0.42f);
            b.Bola("Pijar", 2.48f, 1.75f, 0f, 0.2f);
            foreach (float z in new[] { -0.78f, 0.78f })
            {
                foreach (float x in new[] { -1.7f, -0.5f, 0.7f, 1.8f })
                {
                    b.Putar("Merah", x, 0.5f, z, 16, true, new Vector3(90f, 0f, 0f), 0f, -0.08f, 0.3f, -0.08f, 0.5f, -0.1f, 0.5f, 0.1f, 0.3f, 0.08f, 0f, 0.08f);
                    b.Bola("Emas", x, 0.5f, z * 1.12f, 0.09f);
                }

                b.Kotak("Emas", 0.05f, 0.42f, z * 1.2f, 3.6f, 0.09f, 0.06f);
            }

            b.Kotak("Merah", 2.75f, 0.45f, 0f, 0.5f, 0.55f, 1.5f, new Vector3(0f, 0f, 24f));
        }

        private static void Trem(PerakitModel b)
        {
            b.Kotak("Besi", 0f, 0.35f, 0f, 5.4f, 0.35f, 1.7f);
            b.Kotak("Putih", 0f, 1.05f, 0f, 5.2f, 1.1f, 2.1f);
            b.Kotak("Kaca", 0f, 1.95f, 0f, 5.1f, 0.85f, 2f);
            b.Kotak("Putih", 0f, 2.55f, 0f, 5.3f, 0.4f, 2.1f);
            foreach (float s in new[] { -1f, 1f })
            {
                b.Bola("Putih", s * 2.55f, 1.15f, 0f, 0.9f, 0.75f);
                b.Bola("Kaca", s * 2.5f, 1.85f, 0f, 0.8f, 0.75f);
                b.Kotak("Pijar", 0f, 1.35f, s * 1.06f, 5f, 0.08f, 0.04f);
                b.Kotak("Pijar", s * 3.3f, 1f, 0f, 0.1f, 0.12f, 0.8f);
            }

            foreach (float x in new[] { -1.7f, -0.55f, 0.6f, 1.75f }) b.Kotak("Putih", x, 1.95f, 0f, 0.14f, 0.9f, 2.08f);
            b.Cincin("Pijar", -1.7f, 0.2f, 0f, 0.6f, 0.08f);
            b.Cincin("Pijar", 1.7f, 0.2f, 0f, 0.6f, 0.08f);
        }
    }
}
