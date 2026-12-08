using System;
using System.IO;
using TenseQuest.Model;
using UnityEditor;
using UnityEngine;

namespace TenseQuest.EditorTools
{
    // Membuat WAV placeholder (gelombang kotak/segitiga/noise ala chiptune) untuk semua JenisSfx dan JenisMusik.
    // Hasil di Assets/Resources/Audio/{Sfx,Musik}. Menjalankan ulang menimpa file; ganti dengan audio final di F13.
    public static class PembuatAudioSementara
    {
        private const int Rate = 22050;
        private const string Root = "Assets/Resources/Audio";

        [MenuItem("TenseQuest/Buat Audio Sementara")]
        public static void Buat()
        {
            Directory.CreateDirectory(Root + "/Sfx");
            Directory.CreateDirectory(Root + "/Musik");

            foreach (JenisSfx s in Enum.GetValues(typeof(JenisSfx)))
            {
                Tulis(Root + "/Sfx/" + s + ".wav", BuatSfx(s));
            }

            foreach (JenisMusik m in Enum.GetValues(typeof(JenisMusik)))
            {
                if (m != JenisMusik.Tidak)
                {
                    Tulis(Root + "/Musik/" + m + ".wav", BuatMusik(m));
                }
            }

            AssetDatabase.Refresh();
            Debug.Log("Audio sementara dibuat di " + Root);
        }

        // ---- Sintesis ----

        private static float Kotak(double fase, double lebar = 0.5) => (fase % 1.0) < lebar ? 1f : -1f;

        private static float Segitiga(double fase)
        {
            double p = fase % 1.0;
            return (float)(p < 0.5 ? 4 * p - 1 : 3 - 4 * p);
        }

        // Rangkaian nada: (frekuensi Hz, durasi detik). frekuensi 0 = hening.
        private static float[] Nada((double f, double d)[] nada, Func<double, float> gelombang, float vol, double decay)
        {
            double total = 0;
            foreach (var n in nada) total += n.d;
            var buf = new float[(int)(total * Rate)];
            int pos = 0;
            foreach (var n in nada)
            {
                int len = (int)(n.d * Rate);
                for (int i = 0; i < len && pos + i < buf.Length; i++)
                {
                    if (n.f <= 0) continue;
                    double t = (double)i / Rate;
                    double env = Math.Exp(-decay * t / n.d) * Math.Min(1.0, i / 80.0) * Math.Min(1.0, (len - i) / 80.0);
                    buf[pos + i] += (float)(gelombang(n.f * t) * env * vol);
                }

                pos += len;
            }

            return buf;
        }

        private static float[] Noise(double durasi, float vol, double decay, int seed)
        {
            var rnd = new System.Random(seed);
            var buf = new float[(int)(durasi * Rate)];
            for (int i = 0; i < buf.Length; i++)
            {
                double t = (double)i / buf.Length;
                buf[i] = (float)((rnd.NextDouble() * 2 - 1) * Math.Exp(-decay * t) * vol);
            }

            return buf;
        }

        private static float[] BuatSfx(JenisSfx s)
        {
            Func<double, float> k = f => Kotak(f);
            Func<double, float> sg = Segitiga;
            switch (s)
            {
                case JenisSfx.Langkah: return Noise(0.07, 0.25f, 9, 1);
                case JenisSfx.Interaksi: return Nada(new[] { (660.0, 0.06), (880.0, 0.08) }, k, 0.3f, 2);
                case JenisSfx.PanelBuka: return Nada(new[] { (440.0, 0.05), (660.0, 0.07) }, sg, 0.4f, 2);
                case JenisSfx.PanelTutup: return Nada(new[] { (660.0, 0.05), (440.0, 0.07) }, sg, 0.4f, 2);
                case JenisSfx.KlikTombol: return Nada(new[] { (520.0, 0.05) }, k, 0.25f, 4);
                case JenisSfx.JawabanBenar: return Nada(new[] { (523.25, 0.09), (659.25, 0.09), (783.99, 0.18) }, k, 0.28f, 2);
                case JenisSfx.JawabanSalah: return Nada(new[] { (220.0, 0.12), (165.0, 0.22) }, k, 0.28f, 2);
                case JenisSfx.Bantuan: return Nada(new[] { (784.0, 0.08), (988.0, 0.08), (784.0, 0.1) }, sg, 0.4f, 2);
                case JenisSfx.ZonaPulih: return Nada(new[] { (392.0, 0.12), (523.25, 0.12), (659.25, 0.12), (784.0, 0.12), (1046.5, 0.3) }, sg, 0.45f, 1.5);
                case JenisSfx.CodexTerbuka: return Nada(new[] { (880.0, 0.1), (1318.5, 0.1), (1760.0, 0.25) }, sg, 0.4f, 2.5);
                case JenisSfx.RuneKlik: return Nada(new[] { (740.0, 0.04) }, sg, 0.45f, 5);
                case JenisSfx.MantraCast: return Nada(new[] { (330.0, 0.1), (494.0, 0.1), (659.0, 0.1), (988.0, 0.2) }, k, 0.25f, 2);
                case JenisSfx.Combo: return Nada(new[] { (659.25, 0.07), (783.99, 0.07), (987.77, 0.07), (1318.5, 0.2) }, k, 0.25f, 2);
                case JenisSfx.BossHit: return Mix(Noise(0.25, 0.4f, 6, 7), Nada(new[] { (110.0, 0.25) }, k, 0.35f, 5));
                case JenisSfx.OliverSelamat: return Nada(new[] { (392.0, 0.15), (494.0, 0.15), (587.0, 0.15), (784.0, 0.35) }, sg, 0.45f, 1.5);
                case JenisSfx.NaikRank: return Nada(new[] { (523.25, 0.1), (659.25, 0.1), (783.99, 0.1), (1046.5, 0.1), (1318.5, 0.3) }, k, 0.25f, 1.5);
                default: return Nada(new[] { (523.25, 0.15), (659.25, 0.15), (783.99, 0.15), (1046.5, 0.45) }, k, 0.28f, 1.2);
            }
        }

        private static float[] Mix(float[] a, float[] b)
        {
            var r = new float[Math.Max(a.Length, b.Length)];
            for (int i = 0; i < r.Length; i++)
            {
                r[i] = (i < a.Length ? a[i] : 0) + (i < b.Length ? b[i] : 0);
            }

            return r;
        }

        // Musik loop pendek 8 ketukan: melodi + bass. Tempo/skala beda per jenis agar terasa berbeda.
        private static float[] BuatMusik(JenisMusik m)
        {
            double[] melodi;
            double[] bass;
            double ketuk;
            Func<double, float> gel = f => Kotak(f, 0.25);
            switch (m)
            {
                case JenisMusik.MenuUtama:
                    melodi = new[] { 392.0, 0, 494, 0, 587, 494, 440, 0 }; bass = new[] { 98.0, 98, 123, 123, 110, 110, 98, 98 }; ketuk = 0.5; break;
                case JenisMusik.Duel:
                    melodi = new[] { 330.0, 330, 392, 330, 440, 392, 330, 294 }; bass = new[] { 82.0, 82, 82, 82, 98, 98, 73, 73 }; ketuk = 0.25; break;
                case JenisMusik.Kemenangan:
                    melodi = new[] { 523.0, 659, 784, 1046, 784, 1046, 1318, 0 }; bass = new[] { 131.0, 131, 165, 165, 196, 196, 262, 0 }; ketuk = 0.3; break;
                default:
                    melodi = new[] { 262.0, 330, 392, 330, 294, 349, 440, 349 }; bass = new[] { 65.0, 65, 87, 87, 73, 73, 87, 87 }; ketuk = 0.45; break;
            }

            var a = new (double, double)[melodi.Length];
            var b = new (double, double)[bass.Length];
            for (int i = 0; i < melodi.Length; i++)
            {
                a[i] = (melodi[i], ketuk);
                b[i] = (bass[i], ketuk);
            }

            return Mix(Nada(a, gel, 0.14f, 1.2), Nada(b, Segitiga, 0.25f, 0.6));
        }

        // ---- WAV 16-bit mono ----

        private static void Tulis(string path, float[] data)
        {
            using (var fs = new FileStream(path, FileMode.Create))
            using (var w = new BinaryWriter(fs))
            {
                int bytes = data.Length * 2;
                w.Write(new[] { 'R', 'I', 'F', 'F' });
                w.Write(36 + bytes);
                w.Write(new[] { 'W', 'A', 'V', 'E', 'f', 'm', 't', ' ' });
                w.Write(16);
                w.Write((short)1);
                w.Write((short)1);
                w.Write(Rate);
                w.Write(Rate * 2);
                w.Write((short)2);
                w.Write((short)16);
                w.Write(new[] { 'd', 'a', 't', 'a' });
                w.Write(bytes);
                foreach (float f in data)
                {
                    w.Write((short)(Mathf.Clamp(f, -1f, 1f) * 32000));
                }
            }
        }
    }
}
