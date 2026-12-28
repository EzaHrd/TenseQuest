using UnityEditor;
using UnityEngine;

namespace TenseQuest.EditorTools
{
    // Rupa Clockwork Town: kota jam Eropa yang hangat, dengan plester krem, kayu tua, genteng batu tulis, jalan batu, dan kuningan.
    // Berkas asli Julfikar di Materials/ClockworkDiorama3D tidak diubah. Untuk kembali ke rupa lama, hapus pemanggilan kelas ini
    // di PembuatMaterialHD.DariKota dan PembuatKota.Buat, lalu jalankan lagi menu "TenseQuest/HD/1 Material" dan "3 Clockwork Town".
    internal static class BahanKota
    {
        private const string FolderFoto = "Assets/Art/Kota/", Folder = "Assets/Materials/DuniaHD/";

        // Null = bahan itu memakai cara umum.
        public static Material Buat(string nama)
        {
            switch (nama)
            {
                case "Mat3D_Cobblestone":
                    Material jalan = PembuatMaterialHD.BahanFoto("Kota_Cobblestone", W("#d2bfa2", 0.52f), FolderFoto + "KotaJalan", 0.52f, 1f);
                    jalan.SetFloat("_Genang", 1f);
                    return jalan;
                case "Mat3D_StoneMasonry": return PembuatMaterialHD.BahanFoto("Kota_StoneMasonry", W("#cdb795", 0.5f), FolderFoto + "KotaTembok", 0.8f, 1f);
                case "Mat3D_CreamPlaster": return PembuatMaterialHD.BahanFoto("Kota_CreamPlaster", W("#f2dfb8", 1.2f), FolderFoto + "KotaPlester", 0.7f, 1f);
                case "Mat3D_BlueSlateRoof": return PembuatMaterialHD.BahanFoto("Kota_BlueSlateRoof", W("#66758c", 0.85f), FolderFoto + "KotaAtap", 0.8f, 0.9f);
                case "Mat3D_DarkOakWood": return PembuatMaterialHD.BahanFoto("Kota_DarkOakWood", W("#7a5438", 0.85f), FolderFoto + "KotaKayu", 0.9f, 1f);
                case "Mat3D_BrassGold": return PembuatMaterialHD.BahanFoto("Kota_BrassGold", W("#dba452", 1f), "Assets/Art/Bahan/Kuningan", 1f, 0.9f, 0.9f);
                default: return null;
            }
        }

        // Bangunan buatan Blender menyimpan warna di titiknya. Di kota, warna itu ditekan supaya atap, dinding, dan kayu menjadi satu keluarga.
        public static void Pasang(GameObject kota)
        {
            Material atap = Turunan("Genteng", "Kota_Atap", W("#6b7a92", 0.9f), 0.14f), dinding = Turunan("Plester", "Kota_Plester", W("#f7e3bb", 1.3f), 0.2f);
            foreach (MeshRenderer r in kota.GetComponentsInChildren<MeshRenderer>(true))
            {
                Material[] isi = r.sharedMaterials;
                bool ubah = false;
                for (int i = 0; i < isi.Length; i++)
                {
                    if (isi[i] == null) continue;
                    Material ganti = isi[i].name == "Genteng" ? atap : isi[i].name == "Plester" ? dinding : null;
                    if (ganti == null) continue;
                    isi[i] = ganti;
                    ubah = true;
                }

                if (ubah) r.sharedMaterials = isi;
            }
        }

        private static Material Turunan(string asal, string nama, Color warna, float warnaTitik)
        {
            var dari = AssetDatabase.LoadAssetAtPath<Material>(PembuatMaterialHD.FolderBenda + asal + ".mat");
            var m = AssetDatabase.LoadAssetAtPath<Material>(Folder + nama + ".mat");
            if (m == null)
            {
                m = new Material(dari);
                AssetDatabase.CreateAsset(m, Folder + nama + ".mat");
            }

            m.CopyPropertiesFromMaterial(dari);
            m.enableInstancing = dari.enableInstancing;
            m.SetColor("_BaseColor", warna);
            m.SetFloat("_WarnaTitik", warnaTitik);
            EditorUtility.SetDirty(m);
            return m;
        }

        private static Color W(string hex, float redup)
        {
            ColorUtility.TryParseHtmlString(hex, out Color c);
            return PembuatMaterialHD.Redup(c, redup);
        }
    }
}
