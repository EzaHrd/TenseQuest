using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace TenseQuest.View
{
    // Satu pintu untuk semua aset ilustrasi HD (Resources/HD): gambar, model benda, font, dan material.
    internal static class AsetHD
    {
        public const float Ppu = 256f;

        private static readonly Dictionary<string, Sprite> gambar = new Dictionary<string, Sprite>();
        private static readonly Dictionary<string, GameObject> model = new Dictionary<string, GameObject>();
        private static readonly Dictionary<string, Material> bahan = new Dictionary<string, Material>();
        private static TMP_FontAsset baca;
        private static TMP_FontAsset judul;

        public static Sprite Gambar(string path)
        {
            Sprite s = Coba(path);
            if (s == null) Debug.LogError("Gambar tidak ada: HD/" + path);
            return s;
        }

        public static Sprite Coba(string path)
        {
            if (gambar.TryGetValue(path, out Sprite s) && s != null) return s;
            s = Resources.Load<Sprite>("HD/" + path);
            if (s != null) gambar[path] = s;
            return s;
        }

        public static GameObject Model(string kunci)
        {
            if (model.TryGetValue(kunci, out GameObject g) && g != null) return g;
            g = Resources.Load<GameObject>("HD/Dekor/" + kunci);
            if (g == null) Debug.LogError("Model tidak ada: HD/Dekor/" + kunci);
            model[kunci] = g;
            return g;
        }

        public static bool AdaModel(string kunci) => Resources.Load<GameObject>("HD/Dekor/" + kunci) != null;

        // Material disimpan di Resources agar shader-nya ikut di dalam build.
        public static Material Bahan(string nama)
        {
            if (bahan.TryGetValue(nama, out Material m) && m != null) return m;
            m = Resources.Load<Material>("HD/Material/" + nama);
            if (m == null) Debug.LogError("Material tidak ada: HD/Material/" + nama);
            bahan[nama] = m;
            return m;
        }

        public static Sprite Putih => Gambar("UI/Putih");
        public static TMP_FontAsset FontBaca => baca != null ? baca : baca = Resources.Load<TMP_FontAsset>("HD/Font/Andika-Regular");
        public static TMP_FontAsset FontJudul => judul != null ? judul : judul = Resources.Load<TMP_FontAsset>("HD/Font/Risque-Regular");
    }
}
