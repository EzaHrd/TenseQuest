using System;
using System.IO;
using NUnit.Framework;
using TenseQuest.Model;
using UnityEngine;

namespace TenseQuest.Tests
{
    // Memastikan semua klip audio ada dan loudness-nya seimbang (musik sama keras, SFX sama keras, tidak clipping).
    public class LoudnessAudioTests
    {
        private static (float rms, float puncak, double detik) Ukur(string path)
        {
            byte[] d = File.ReadAllBytes(path);
            int n = (d.Length - 44) / 2;
            double jumlah = 0;
            int aktif = 0;
            float puncak = 0;
            for (int i = 0; i < n; i++)
            {
                float x = BitConverter.ToInt16(d, 44 + i * 2) / 32768f;
                puncak = Math.Max(puncak, Math.Abs(x));
                if (Math.Abs(x) > 0.01f) { jumlah += x * x; aktif++; }
            }

            int rate = BitConverter.ToInt32(d, 24);
            return (aktif > 0 ? (float)Math.Sqrt(jumlah / aktif) : 0f, puncak, (double)n / rate);
        }

        private static string Path(string kelompok, string nama) =>
            System.IO.Path.Combine(Application.dataPath, "Resources", "Audio", kelompok, nama + ".wav");

        [Test]
        public void SemuaSfx_Ada_TidakClipping_DanSeimbang()
        {
            foreach (JenisSfx s in Enum.GetValues(typeof(JenisSfx)))
            {
                string p = Path("Sfx", s.ToString());
                Assert.IsTrue(File.Exists(p), "SFX hilang: " + s);
                var u = Ukur(p);
                Assert.LessOrEqual(u.puncak, 0.92f, s + " clipping");
                Assert.That(u.rms, Is.InRange(0.10f, 0.26f), s + " tidak seimbang (rms " + u.rms + ")");
                Assert.Less(u.detik, 3.0, s + " terlalu panjang untuk SFX");
            }
        }

        [Test]
        public void SemuaMusik_Ada_TidakClipping_DanSetaraKerasnya()
        {
            foreach (JenisMusik m in Enum.GetValues(typeof(JenisMusik)))
            {
                if (m == JenisMusik.Tidak) continue;
                string p = Path("Musik", m.ToString());
                Assert.IsTrue(File.Exists(p), "Musik hilang: " + m);
                var u = Ukur(p);
                Assert.LessOrEqual(u.puncak, 0.92f, m + " clipping");
                Assert.That(u.rms, Is.InRange(0.07f, 0.13f), m + " tidak seimbang (rms " + u.rms + ")");
                Assert.Greater(u.detik, 4.0, m + " terlalu pendek");
            }
        }

        [Test]
        public void MusikLebihPelanDariSfx_RataRata()
        {
            double musik = 0, sfx = 0;
            int nm = 0, ns = 0;
            foreach (JenisMusik m in Enum.GetValues(typeof(JenisMusik))) if (m != JenisMusik.Tidak) { musik += Ukur(Path("Musik", m.ToString())).rms; nm++; }
            foreach (JenisSfx s in Enum.GetValues(typeof(JenisSfx))) { sfx += Ukur(Path("Sfx", s.ToString())).rms; ns++; }

            Assert.Less(musik / nm, sfx / ns, "SFX harus terdengar di atas musik");
        }
    }
}
