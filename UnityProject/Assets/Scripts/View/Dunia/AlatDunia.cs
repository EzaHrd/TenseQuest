using System.Collections.Generic;
using TenseQuest.Model;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace TenseQuest.View
{
    // Pembantu kecil untuk membuat objek dunia lewat kode. 1 unit = 1 tile = 32 piksel seni.
    internal static class AlatDunia
    {
        public const int UrutBayangan = -20000;
        public const int UrutLantai = -19000;
        public const int UrutAtas = 15000;

        // Benda yang lebih rendah di layar digambar di depan.
        public static int Urut(float y) => Mathf.RoundToInt(-y * 32f);

        public static Vector3 Snap(Vector2 p) => new Vector3(Mathf.Round(p.x * 32f) / 32f, Mathf.Round(p.y * 32f) / 32f, 0f);

        public static Vector2 V(Titik t) => new Vector2(t.X, t.Y);

        public static SpriteRenderer Gambar(Transform induk, string nama, string path, Vector2 posisi, int urut, bool terang = false)
        {
            var go = new GameObject(nama);
            go.transform.SetParent(induk, false);
            go.transform.localPosition = Snap(posisi);
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = Aset32.Gambar(path);
            sr.sharedMaterial = terang ? Aset32.Unlit : Aset32.Lit;
            sr.sortingOrder = urut;
            return sr;
        }

        // Kotak satu warna; ukuran dalam piksel seni.
        public static SpriteRenderer Kotak(Transform induk, Vector2 posisi, Vector2 piksel, Color warna, int urut, bool terang = true)
        {
            SpriteRenderer sr = Gambar(induk, "Kotak", "UI/Putih", posisi, urut, terang);
            sr.color = warna;
            sr.transform.localScale = new Vector3(piksel.x / sr.sprite.rect.width, piksel.y / sr.sprite.rect.height, 1f);
            return sr;
        }

        public static void Bayangan(Transform induk, Vector2 posisi) => Gambar(induk, "Bayangan", "Efek/Bayangan", posisi, UrutBayangan);

        public static Light2D Lampu(Transform induk, Vector2 posisi, Color warna, float radius, float kuat)
        {
            var go = new GameObject("Cahaya");
            go.transform.SetParent(induk, false);
            go.transform.localPosition = posisi;
            var l = go.AddComponent<Light2D>();
            l.lightType = Light2D.LightType.Point;
            l.color = warna;
            l.intensity = kuat;
            l.pointLightInnerRadius = radius * 0.15f;
            l.pointLightOuterRadius = radius;
            l.falloffIntensity = 0.7f;
            return l;
        }

        public static string SpriteNpc(string nama)
        {
            switch (nama)
            {
                case "Master Hendra": return "Tokoh/Present_MasterHendra";
                case "Madam Selin": return "Tokoh/Selin";
                case "Baker Rina": return "Tokoh/Present_BakerRina";
                case "Conductor Bima": return "Tokoh/Present_ConductorBima";
                case "Captain Doran": return "Tokoh/Doran";
                case "Keeper Isolde": return "Tokoh/Isolde";
                case "Scribe Corvin": return "Tokoh/Corvin";
                case "Mason Thessaly": return "Tokoh/Thessaly";
                case "Robot Nova": return "Tokoh/Robo";
                case "Conductor Mira": return "Tokoh/Kondektur";
                case "Engineer Arka": return "Tokoh/Insinyur";
                case "Keeper Surya": return "Tokoh/PenjagaSurya";
                case "Sir Alden": return "Tokoh/Kesatria";
                case "Hermit Orlo": return "Tokoh/Pertapa";
                case "Dreamer Ilo": return "Tokoh/Pemimpi";
                case "Maestra Selene": return "Tokoh/Dirigen";
                default: return "Tokoh/Oliver";
            }
        }

        public static string[] SpriteWarga(string idDunia)
        {
            switch (idDunia)
            {
                case "PAST": return new[] { "Tokoh/Petani", "Tokoh/Kesatria", "Tokoh/Anak", "Tokoh/Corvin" };
                case "FUTURE": return new[] { "Tokoh/Robo", "Tokoh/Insinyur", "Tokoh/Anak", "Tokoh/Kondektur" };
                case "LOST": return new[] { "Tokoh/Pemimpi", "Tokoh/Pertapa", "Tokoh/Dirigen", "Tokoh/Anak" };
                default: return new[] { "Tokoh/Petani", "Tokoh/Present_Clara", "Tokoh/Anak", "Tokoh/Present_ArchivistBram", "Tokoh/Present_GardenerMaya" };
            }
        }

        // Jenis hewan per dunia: {diam, langkah A, langkah B, terbang?}.
        public static List<string[]> Hewan(string idDunia)
        {
            var kucing = new[] { "Hewan/Kucing_Duduk", "Hewan/Kucing_A", "Hewan/Kucing_B" };
            var merpati = new[] { "Hewan/Merpati_Diam", "Hewan/Merpati_A", "Hewan/Merpati_B" };
            var robo = new[] { "Hewan/Robo_A", "Hewan/Robo_A", "Hewan/Robo_B" };
            var rubah = new[] { "Hewan/Rubah_A", "Hewan/Rubah_A", "Hewan/Rubah_B" };
            var gagak = new[] { "Hewan/Gagak", "Hewan/Gagak", "Hewan/Gagak" };
            switch (idDunia)
            {
                case "PAST": return new List<string[]> { gagak, kucing, rubah };
                case "FUTURE": return new List<string[]> { robo, robo, kucing };
                case "LOST": return new List<string[]> { rubah, gagak, kucing };
                default: return new List<string[]> { kucing, merpati, merpati, kucing };
            }
        }
    }
}
