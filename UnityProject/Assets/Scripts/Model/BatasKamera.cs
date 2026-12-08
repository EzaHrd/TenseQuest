using System;

namespace TenseQuest.Model
{
    // Aturan batas kamera follow: kamera tidak boleh memperlihatkan area di luar peta. Core murni (tanpa Unity).
    public static class BatasKamera
    {
        // Mengembalikan posisi kamera sepanjang satu sumbu. Bila tampilan lebih besar dari peta, kamera dikunci di tengah peta.
        public static float Batasi(float fokus, float setengahTampilan, float ukuranPeta, float pusatPeta)
        {
            float rentang = Math.Max(0f, ukuranPeta * 0.5f - setengahTampilan);
            return Math.Max(pusatPeta - rentang, Math.Min(pusatPeta + rentang, fokus));
        }
    }
}
