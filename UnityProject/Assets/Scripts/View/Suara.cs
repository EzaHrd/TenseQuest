using TenseQuest.Model;

namespace TenseQuest.View
{
    // Pintasan aman untuk memutar suara dari View: tidak melakukan apa-apa bila sesi/audio belum siap (mis. scene dibuka langsung).
    internal static class Suara
    {
        public static void Sfx(JenisSfx sfx) => SesiGame.Audio?.Sfx(sfx);

        public static void Musik(JenisMusik musik) => SesiGame.Audio?.Musik(musik);
    }
}
