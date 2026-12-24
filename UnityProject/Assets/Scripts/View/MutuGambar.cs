using UnityEngine;

namespace TenseQuest.View
{
    // Dua mutu gambar. "Ringan" untuk komputer tanpa kartu grafis terpisah: resolusi gambar 3D, bayangan, rumput, lampu, dan partikel dikurangi.
    public static class MutuGambar
    {
        public const string Tinggi = "Tinggi", Rendah = "Ringan";

        public static bool Ringan => SesiGame.Pengaturan != null && SesiGame.Pengaturan.GrafisRingan;

        public static void Terapkan()
        {
            int i = System.Array.IndexOf(QualitySettings.names, Ringan ? Rendah : Tinggi);
            if (i < 0)
            {
                Debug.LogWarning("Tingkat mutu gambar belum ada di Project Settings > Quality.");
                return;
            }

            if (QualitySettings.GetQualityLevel() != i) QualitySettings.SetQualityLevel(i, true);
        }
    }
}
