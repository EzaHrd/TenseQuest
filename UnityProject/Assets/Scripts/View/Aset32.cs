using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace TenseQuest.View
{
    // Satu pintu untuk semua gambar 32 px (Resources/Art32), font raster, dan material sprite.
    internal static class Aset32
    {
        public const int Ppu = 32;

        private static readonly Dictionary<string, Sprite> cache = new Dictionary<string, Sprite>();
        private static TMP_FontAsset baca;
        private static TMP_FontAsset judul;
        private static Material lit;
        private static Material unlit;

        public static Sprite Gambar(string path)
        {
            if (!cache.TryGetValue(path, out Sprite s) || s == null)
            {
                s = Resources.Load<Sprite>("Art32/" + path);
                if (s == null) Debug.LogError("Gambar tidak ada: Art32/" + path);
                cache[path] = s;
            }

            return s;
        }

        public static Sprite Coba(string path)
        {
            if (cache.TryGetValue(path, out Sprite s) && s != null) return s;
            s = Resources.Load<Sprite>("Art32/" + path);
            if (s != null) cache[path] = s;
            return s;
        }

        public static Sprite Putih => Gambar("UI/Putih");

        public static TMP_FontAsset FontBaca => baca != null ? baca : baca = Resources.Load<TMP_FontAsset>("Font32/TenseQuestBaca");
        public static TMP_FontAsset FontJudul => judul != null ? judul : judul = Resources.Load<TMP_FontAsset>("Font32/TenseQuestJam");

        // Material disimpan di Resources agar shader-nya ikut di dalam build.
        public static Material Lit => lit != null ? lit : lit = Resources.Load<Material>("Material32/SpriteLit");
        public static Material Unlit => unlit != null ? unlit : unlit = Resources.Load<Material>("Material32/SpriteUnlit");
    }
}
