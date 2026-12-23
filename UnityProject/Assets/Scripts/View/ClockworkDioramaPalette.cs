using UnityEngine;

namespace TenseQuest.View
{
    // Sumber palet tunggal (Art Bible) untuk mode 2.5D HD-2D Clockwork Town Diorama:
    // Semua material 3D, pencahayaan matahari/ambient, kabut horizon, emisi jendela/lentera, dan air mengacu ke sini.
    public static class ClockworkDioramaPalette
    {
        public static readonly Color CobblestoneTint = Hex("#D6CCC4");
        public static readonly Color StoneMasonryTint = Hex("#E5DDD0");
        public static readonly Color CreamPlasterTint = Hex("#F5EAD6");
        public static readonly Color DarkOakTint = Hex("#7A4F30");
        public static readonly Color BlueSlateRoofTint = Hex("#6D89B5");
        public static readonly Color MeadowGrassTint = Hex("#76B85B");
        public static readonly Color CanalWaterShallow = new Color(0.16f, 0.66f, 0.82f, 0.88f);
        public static readonly Color WaterfallFoam = new Color(0.88f, 0.97f, 1.00f, 0.92f);
        public static readonly Color BrassGold = Hex("#D9A441");
        public static readonly Color IronDark = Hex("#2B2E3B");
        public static readonly Color RoyalBannerBlue = Hex("#2E4D88");
        public static readonly Color GlassConservatory = new Color(0.62f, 0.88f, 0.92f, 0.46f);

        // Pencahayaan utama & suasana (Scene Lighting Floor)
        public static readonly Color SunKeyWarm = Hex("#FFE3B8");
        public static readonly Color AmbientSkyCool = Hex("#6F95CE");
        public static readonly Color AmbientEquator = Hex("#ACA098");
        public static readonly Color AmbientGroundWarm = Hex("#584434");
        public static readonly Color HorizonFogWarm = Hex("#DFD2E4");
        public static readonly Color SkyTint = Hex("#7CA8E8");
        public static readonly Color SkyGround = Hex("#695B50");

        // Aksen Emisi HDR (Bloom threshold > 1.05)
        public static readonly Color LanternAmberLight = Hex("#FFB347");
        public static readonly Color WindowAmberHdr = Hex("#FFB84D") * 2.35f;
        public static readonly Color LanternBulbHdr = Hex("#FFC45E") * 2.80f;
        public static readonly Color CrystalCyanLight = Hex("#38F0FF");
        public static readonly Color CrystalCyanHdr = Hex("#38F0FF") * 3.10f;
        public static readonly Color AnomalyPurpleLight = Hex("#C24CFF");
        public static readonly Color AnomalyPurpleHdr = Hex("#B84DFF") * 2.40f;
        public static readonly Color RestoredGoldLight = Hex("#FFD05B");
        public static readonly Color RestoredGoldHdr = Hex("#FFD466") * 2.50f;

        // Bukitan latar jauh (distant horizon hills)
        public static readonly Color DistantHillNear = Hex("#4B7F49");
        public static readonly Color DistantHillFar = Hex("#5D7E8F");

        private static Color Hex(string kode)
        {
            ColorUtility.TryParseHtmlString(kode, out Color c);
            return c;
        }
    }
}
