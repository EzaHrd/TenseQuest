using TenseQuest.Model;
using UnityEngine;

namespace TenseQuest.View
{
    // Pintasan aman untuk memutar suara dari View: tidak melakukan apa-apa bila sesi/audio belum siap (mis. scene dibuka langsung).
    internal static class Suara
    {
        private static AudioView V => AudioView.Aktif;

        public static void Sfx(JenisSfx sfx) => SesiGame.Audio?.Sfx(sfx);

        public static void Musik(JenisMusik musik) => SesiGame.Audio?.Musik(musik);

        // Efek yang terdengar dari satu tempat di dunia.
        public static void Di(JenisSfx sfx, Vector3 posisi, float keras = 1f, float jangkauan = 24f)
        {
            if (V != null) V.PutarDi(sfx, posisi, keras, jangkauan);
        }

        // Rekaman ucapan. Tidak ada rekaman = diam saja.
        public static void Ucap(string siapa, string teks, bool susul = false)
        {
            if (V != null) V.Ucap(siapa, teks, susul);
        }

        public static void HentiUcap()
        {
            if (V != null) V.Henti();
        }

        public static string Pembicara => V != null ? V.Pembicara : null;
        public static bool AdaUcapan => V != null && V.AdaUcapan;
        public static float Mulut => V != null ? V.Mulut : 0f;
    }
}
