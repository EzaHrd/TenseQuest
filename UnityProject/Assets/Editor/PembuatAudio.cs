#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using TenseQuest.Model;
using UnityEditor;
using UnityEngine;

namespace TenseQuest.EditorTools
{
    // Sintesis audio game (milik proyek, tanpa sumber pihak ketiga): musik chiptune 8-bit dengan motif jam berdetak dan
    // SFX per peristiwa. Semua klip dinormalisasi ke target loudness yang sama agar seimbang. Hasil: Assets/Resources/Audio.
    // Menjalankan ulang menimpa berkas (deterministik).
    public static class PembuatAudio
    {
        public const int Rate = 22050;
        public const float TargetRmsMusik = 0.10f;   // sekitar -20 dBFS
        public const float TargetRmsSfx = 0.20f;     // sekitar -14 dBFS (nilai aktif, bukan hening)
        public const float PuncakMaks = 0.89f;       // sekitar -1 dBFS
        private const string Root = "Assets/Resources/Audio";

        private enum Gel { Kotak25, Kotak50, Segitiga, Gergaji, Sinus }

        [MenuItem("TenseQuest/Buat Audio")]
        public static void Buat()
        {
            Directory.CreateDirectory(Root + "/Sfx");
            Directory.CreateDirectory(Root + "/Musik");

            foreach (JenisSfx s in Enum.GetValues(typeof(JenisSfx)))
            {
                Tulis(Root + "/Sfx/" + s + ".wav", Normalisasi(BuatSfx(s), TargetRmsSfx));
            }

            foreach (JenisMusik m in Enum.GetValues(typeof(JenisMusik)))
            {
                if (m != JenisMusik.Tidak)
                {
                    Tulis(Root + "/Musik/" + m + ".wav", Normalisasi(BuatMusik(m), TargetRmsMusik));
                }
            }

            AssetDatabase.Refresh();
            Debug.Log("Audio dibuat di " + Root);
        }

        // ---------- Dasar sintesis ----------

        private static double Hz(double midi) => 440.0 * Math.Pow(2.0, (midi - 69.0) / 12.0);

        private static float Osilator(Gel g, double fase)
        {
            double p = fase - Math.Floor(fase);
            switch (g)
            {
                case Gel.Kotak25: return p < 0.25 ? 1f : -1f;
                case Gel.Kotak50: return p < 0.5 ? 1f : -1f;
                case Gel.Segitiga: return (float)(p < 0.5 ? 4 * p - 1 : 3 - 4 * p);
                case Gel.Gergaji: return (float)(2 * p - 1);
                default: return (float)Math.Sin(2 * Math.PI * p);
            }
        }

        // Satu nada dengan envelope attack-decay-release sederhana dan vibrato opsional.
        private static void Nota(float[] buf, double mulaiDetik, double durDetik, double hz, Gel g, float vol, double peluruh = 3.0, double vibrato = 0)
        {
            if (hz <= 0 || vol <= 0) return;
            int awal = (int)(mulaiDetik * Rate);
            int len = (int)(durDetik * Rate);
            double fase = 0;
            for (int i = 0; i < len; i++)
            {
                int idx = awal + i;
                if (idx < 0 || idx >= buf.Length) continue;
                double t = (double)i / Rate;
                double f = hz * (1.0 + (vibrato > 0 ? 0.006 * Math.Sin(2 * Math.PI * 5.5 * t) * Math.Min(1.0, t * vibrato) : 0));
                fase += f / Rate;
                double env = Math.Exp(-peluruh * t / durDetik) * Math.Min(1.0, i / 120.0) * Math.Min(1.0, (len - i) / 200.0);
                buf[idx] += (float)(Osilator(g, fase) * env * vol);
            }
        }

        private static void Derau(float[] buf, double mulaiDetik, double durDetik, float vol, double peluruh, int seed, bool tinggi = false)
        {
            var rnd = new System.Random(seed);
            int awal = (int)(mulaiDetik * Rate);
            int len = (int)(durDetik * Rate);
            float sebelumnya = 0;
            for (int i = 0; i < len; i++)
            {
                int idx = awal + i;
                if (idx < 0 || idx >= buf.Length) continue;
                float n = (float)(rnd.NextDouble() * 2 - 1);
                float nilai = tinggi ? n - sebelumnya : n; // sederhana: high-pass kasar
                sebelumnya = n;
                double env = Math.Exp(-peluruh * (double)i / len) * Math.Min(1.0, i / 40.0);
                buf[idx] += (float)(nilai * env * vol * (tinggi ? 0.6 : 1.0));
            }
        }

        private static void Gelincir(float[] buf, double mulaiDetik, double durDetik, double hzAwal, double hzAkhir, Gel g, float vol, double peluruh = 2.0)
        {
            int awal = (int)(mulaiDetik * Rate);
            int len = (int)(durDetik * Rate);
            double fase = 0;
            for (int i = 0; i < len; i++)
            {
                int idx = awal + i;
                if (idx < 0 || idx >= buf.Length) continue;
                double k = (double)i / len;
                fase += (hzAwal + (hzAkhir - hzAwal) * k) / Rate;
                double env = Math.Exp(-peluruh * k) * Math.Min(1.0, i / 100.0) * Math.Min(1.0, (len - i) / 200.0);
                buf[idx] += (float)(Osilator(g, fase) * env * vol);
            }
        }

        private static float[] Gema(float[] sumber, double jeda, float umpanBalik, float campur, int ulang = 3)
        {
            int d = (int)(jeda * Rate);
            var hasil = new float[sumber.Length + d * ulang];
            Array.Copy(sumber, hasil, sumber.Length);
            float g = campur;
            for (int r = 1; r <= ulang; r++)
            {
                for (int i = 0; i < sumber.Length; i++) hasil[i + d * r] += sumber[i] * g;
                g *= umpanBalik;
            }

            return hasil;
        }

        // Skala RMS bagian aktif (|x| > ambang) ke target, lalu batasi puncak dengan soft clip.
        public static float[] Normalisasi(float[] data, float targetRms)
        {
            double jumlah = 0;
            int n = 0;
            foreach (float f in data)
            {
                if (Math.Abs(f) > 0.01f) { jumlah += f * f; n++; }
            }

            float rms = n > 0 ? (float)Math.Sqrt(jumlah / n) : 1f;
            float gain = rms > 1e-6f ? targetRms / rms : 1f;
            var hasil = new float[data.Length];
            for (int i = 0; i < data.Length; i++)
            {
                float x = data[i] * gain;
                // soft clip: batas lembut di sekitar PuncakMaks
                hasil[i] = PuncakMaks * (float)Math.Tanh(x / PuncakMaks);
            }

            return hasil;
        }

        // ---------- SFX ----------

        private static float[] Buf(double detik) => new float[(int)(detik * Rate)];

        private static void Arpeggio(float[] b, double mulai, double langkah, double[] midi, Gel g, float vol, double dur, double peluruh = 3.0)
        {
            for (int i = 0; i < midi.Length; i++) Nota(b, mulai + i * langkah, dur, Hz(midi[i]), g, vol, peluruh);
        }

        private static float[] BuatSfx(JenisSfx s)
        {
            float[] b;
            switch (s)
            {
                case JenisSfx.Langkah:
                    b = Buf(0.09); Derau(b, 0, 0.09, 0.5f, 12, 11); Nota(b, 0, 0.06, 130, Gel.Segitiga, 0.5f, 8); return b;
                case JenisSfx.Interaksi:
                    b = Buf(0.2); Arpeggio(b, 0, 0.06, new double[] { 79, 84 }, Gel.Kotak25, 0.4f, 0.1); return b;
                case JenisSfx.PanelBuka:
                    b = Buf(0.2); Gelincir(b, 0, 0.16, 400, 900, Gel.Segitiga, 0.5f, 1.5); return b;
                case JenisSfx.PanelTutup:
                    b = Buf(0.2); Gelincir(b, 0, 0.16, 900, 400, Gel.Segitiga, 0.5f, 1.5); return b;
                case JenisSfx.KlikTombol:
                    b = Buf(0.1); Nota(b, 0, 0.06, 880, Gel.Kotak50, 0.4f, 6); Derau(b, 0, 0.02, 0.2f, 10, 3, true); return b;
                case JenisSfx.JawabanBenar:
                    b = Buf(0.55); Arpeggio(b, 0, 0.09, new double[] { 72, 76, 79, 84 }, Gel.Kotak25, 0.4f, 0.2, 2.5); return Gema(b, 0.12, 0.4f, 0.25f, 2);
                case JenisSfx.JawabanSalah:
                    // lembut dan tidak menghukum: dua nada turun pendek, segitiga
                    b = Buf(0.4); Arpeggio(b, 0, 0.13, new double[] { 62, 57 }, Gel.Segitiga, 0.5f, 0.25, 3); return b;
                case JenisSfx.Bantuan:
                    b = Buf(0.5); Arpeggio(b, 0, 0.1, new double[] { 79, 83, 79 }, Gel.Sinus, 0.5f, 0.2, 2.5); return Gema(b, 0.11, 0.4f, 0.3f, 2);
                case JenisSfx.ZonaPulih:
                    b = Buf(1.6); Arpeggio(b, 0, 0.11, new double[] { 60, 64, 67, 72, 76, 79, 84 }, Gel.Segitiga, 0.45f, 0.5, 2); Nota(b, 0.7, 0.9, Hz(84), Gel.Sinus, 0.4f, 1.5, 3); return Gema(b, 0.16, 0.5f, 0.3f, 3);
                case JenisSfx.CodexTerbuka:
                    b = Buf(0.9); Arpeggio(b, 0, 0.1, new double[] { 81, 88, 93 }, Gel.Sinus, 0.5f, 0.45, 2.5); return Gema(b, 0.14, 0.5f, 0.3f, 2);
                case JenisSfx.RuneKlik:
                    b = Buf(0.12); Nota(b, 0, 0.08, Hz(81), Gel.Sinus, 0.5f, 6); Nota(b, 0, 0.05, Hz(93), Gel.Segitiga, 0.2f, 8); return b;
                case JenisSfx.MantraCast:
                    b = Buf(0.6); Gelincir(b, 0, 0.35, 300, 1200, Gel.Kotak25, 0.3f, 1.2); Arpeggio(b, 0.2, 0.07, new double[] { 76, 83, 88 }, Gel.Segitiga, 0.35f, 0.25, 3); return Gema(b, 0.1, 0.4f, 0.25f, 2);
                case JenisSfx.BossHit:
                    b = Buf(0.5); Derau(b, 0, 0.3, 0.6f, 7, 7); Gelincir(b, 0, 0.35, 160, 55, Gel.Segitiga, 0.7f, 3); return b;
                case JenisSfx.Combo:
                    b = Buf(0.7); Gelincir(b, 0, 0.25, 160, 55, Gel.Segitiga, 0.5f, 3); Arpeggio(b, 0.05, 0.07, new double[] { 76, 79, 83 }, Gel.Kotak25, 0.3f, 0.2, 3); return Gema(b, 0.1, 0.4f, 0.2f, 2);
                case JenisSfx.ComboGreat:
                    b = Buf(0.9); Gelincir(b, 0, 0.3, 170, 50, Gel.Segitiga, 0.6f, 3); Derau(b, 0, 0.2, 0.3f, 8, 8); Arpeggio(b, 0.05, 0.065, new double[] { 76, 79, 83, 88, 91 }, Gel.Kotak25, 0.3f, 0.22, 3); return Gema(b, 0.11, 0.45f, 0.25f, 3);
                case JenisSfx.ComboPerfect:
                    b = Buf(1.4); Gelincir(b, 0, 0.4, 180, 45, Gel.Segitiga, 0.7f, 3); Derau(b, 0, 0.3, 0.4f, 6, 9); Arpeggio(b, 0.05, 0.06, new double[] { 72, 76, 79, 84, 88, 91, 96 }, Gel.Kotak25, 0.28f, 0.25, 2.5); Nota(b, 0.5, 0.8, Hz(96), Gel.Sinus, 0.4f, 1.5, 3); return Gema(b, 0.13, 0.5f, 0.3f, 3);
                case JenisSfx.OliverSelamat:
                    b = Buf(1.2); Arpeggio(b, 0, 0.13, new double[] { 67, 71, 74, 79 }, Gel.Segitiga, 0.5f, 0.45, 2); return Gema(b, 0.17, 0.5f, 0.3f, 2);
                case JenisSfx.NaikRank:
                    b = Buf(1.0); Arpeggio(b, 0, 0.1, new double[] { 72, 76, 79, 84, 88 }, Gel.Kotak25, 0.3f, 0.3, 2); return Gema(b, 0.13, 0.4f, 0.25f, 2);
                case JenisSfx.Gembok:
                    b = Buf(0.5); Derau(b, 0, 0.05, 0.6f, 6, 21); Derau(b, 0.07, 0.05, 0.5f, 6, 22); Derau(b, 0.14, 0.08, 0.5f, 6, 23); Nota(b, 0, 0.3, 90, Gel.Kotak50, 0.3f, 8); return b;
                case JenisSfx.GlitchAcak:
                    b = Buf(0.18); for (int i = 0; i < 6; i++) Nota(b, i * 0.025, 0.02, 200 + (i * 937 % 1300), Gel.Kotak25, 0.4f, 1); Derau(b, 0, 0.18, 0.2f, 3, 31, true); return b;
                case JenisSfx.RetakanMemudar:
                    b = Buf(1.0); Gelincir(b, 0, 0.9, 1400, 180, Gel.Sinus, 0.4f, 1.5); Derau(b, 0, 0.9, 0.15f, 2.5, 41, true); return b;
                case JenisSfx.StabilityNaik:
                    b = Buf(0.6); Arpeggio(b, 0, 0.07, new double[] { 67, 71, 74, 79, 83 }, Gel.Segitiga, 0.4f, 0.18, 3); return Gema(b, 0.1, 0.4f, 0.2f, 2);
                case JenisSfx.KristalDidapat:
                    b = Buf(1.6); Arpeggio(b, 0, 0.09, new double[] { 84, 88, 91, 96, 100, 103 }, Gel.Sinus, 0.4f, 0.5, 2); Nota(b, 0.6, 0.9, Hz(91), Gel.Segitiga, 0.3f, 1.5, 3); return Gema(b, 0.15, 0.55f, 0.35f, 4);
                case JenisSfx.ChronosMenyatu:
                    b = Buf(2.0); foreach (double m in new double[] { 48, 55, 60, 64, 67, 72 }) Nota(b, 0, 1.9, Hz(m), Gel.Segitiga, 0.25f, 0.8, 4); Gelincir(b, 0, 1.8, 200, 1600, Gel.Sinus, 0.2f, 0.8); return Gema(b, 0.2, 0.5f, 0.3f, 3);
                case JenisSfx.ResetCepat:
                    b = Buf(0.35); Gelincir(b, 0, 0.3, 1000, 150, Gel.Kotak25, 0.3f, 2); return b;
                case JenisSfx.Mekar:
                    b = Buf(1.2); Arpeggio(b, 0, 0.08, new double[] { 84, 88, 91, 96, 100 }, Gel.Sinus, 0.4f, 0.4, 3); Derau(b, 0, 0.5, 0.06f, 3, 51, true); return Gema(b, 0.12, 0.5f, 0.3f, 3);
                case JenisSfx.Teleport:
                    b = Buf(0.8); Gelincir(b, 0, 0.35, 250, 1500, Gel.Sinus, 0.4f, 1); Gelincir(b, 0.35, 0.35, 1500, 500, Gel.Segitiga, 0.3f, 1.5); Derau(b, 0.1, 0.5, 0.08f, 3, 61, true); return Gema(b, 0.09, 0.45f, 0.3f, 3);
                case JenisSfx.PecahanWaktu:
                    b = Buf(1.0); Arpeggio(b, 0, 0.12, new double[] { 76, 83, 88, 95 }, Gel.Segitiga, 0.4f, 0.45, 2.2); return Gema(b, 0.18, 0.5f, 0.35f, 3);
                case JenisSfx.PerisaiRetak:
                    b = Buf(0.6); Derau(b, 0, 0.12, 0.6f, 6, 71, true); Derau(b, 0.06, 0.2, 0.4f, 6, 72, true); Arpeggio(b, 0.02, 0.04, new double[] { 98, 93, 89, 84 }, Gel.Sinus, 0.4f, 0.18, 5); return b;
                case JenisSfx.BossSerang:
                    b = Buf(0.7); Gelincir(b, 0, 0.5, 90, 420, Gel.Gergaji, 0.3f, 0.8); Derau(b, 0.35, 0.3, 0.4f, 5, 81); return b;
                case JenisSfx.Lonceng:
                    // Lonceng: parsial tidak harmonis (0.5, 1, 1.2, 1.5, 2, 2.67) dengan peluruhan berbeda.
                    b = Buf(2.2); double[] parsial = { 0.5, 1, 1.2, 1.5, 2, 2.67 }; for (int i = 0; i < parsial.Length; i++) Nota(b, 0, 2.1 / (1 + i * 0.35), 440 * parsial[i], Gel.Sinus, 0.4f / (1 + i * 0.4f), 3); return b;
                case JenisSfx.Air:
                    b = Buf(0.9); Derau(b, 0, 0.85, 0.3f, 1.8, 91); for (int i = 0; i < 9; i++) Gelincir(b, 0.05 + i * 0.08, 0.06, 500 + i * 331 % 700, 900 + i * 331 % 700, Gel.Sinus, 0.3f, 2); return b;
                case JenisSfx.Benturan:
                    b = Buf(0.5); Gelincir(b, 0, 0.3, 120, 40, Gel.Segitiga, 0.8f, 3); Derau(b, 0, 0.35, 0.5f, 7, 95); return b;
                case JenisSfx.Kosmetik:
                    b = Buf(0.5); Arpeggio(b, 0, 0.06, new double[] { 76, 81, 85, 88 }, Gel.Segitiga, 0.4f, 0.2, 2.5); return Gema(b, 0.09, 0.4f, 0.25f, 2);
                default: // Menang
                    b = Buf(1.2); Arpeggio(b, 0, 0.13, new double[] { 72, 76, 79, 84 }, Gel.Kotak25, 0.3f, 0.5, 1.5); return Gema(b, 0.15, 0.4f, 0.25f, 2);
            }
        }

        // ---------- Musik ----------

        private static readonly int[] Mayor = { 0, 2, 4, 5, 7, 9, 11 };
        private static readonly int[] Minor = { 0, 2, 3, 5, 7, 8, 10 };
        private static readonly int[] Dorian = { 0, 2, 3, 5, 7, 9, 10 };
        private const int R = 99; // jeda

        private class Trek
        {
            public int[] Skala; public int Tonik; public double Bpm;
            public int[] AkorDerajat;     // 4 birama: derajat akar akor
            public int[] Melodi;          // 32 langkah (8 per birama), derajat skala (R = jeda), +7 = oktaf atas
            public Gel Lead; public Gel Bass;
            public bool Drum; public bool Tik; public bool Petik; public float VolLead = 0.5f;
        }

        private static double Midi(Trek t, int derajat)
        {
            int oktaf = (int)Math.Floor(derajat / 7.0);
            int idx = ((derajat % 7) + 7) % 7;
            return t.Tonik + t.Skala[idx] + 12 * oktaf;
        }

        private static float[] RenderTrek(Trek t, int ulang)
        {
            double langkah = 60.0 / t.Bpm / 2.0; // delapan-an
            int totalLangkah = 32 * ulang;
            var b = Buf(totalLangkah * langkah);
            for (int i = 0; i < totalLangkah; i++)
            {
                double waktu = i * langkah;
                int biramaIdx = (i / 8) % 4;
                int dalam = i % 8;
                int akar = t.AkorDerajat[biramaIdx];
                int m = t.Melodi[i % 32];
                if (m != R)
                {
                    Nota(b, waktu, langkah * (t.Petik ? 1.6 : 0.95), Hz(Midi(t, m)), t.Lead, t.VolLead, t.Petik ? 5.0 : 2.0, t.Petik ? 0 : 1.5);
                }

                // Bass: akar di ketukan 1 dan 3, kelima di 2 dan 4
                if (dalam % 2 == 0)
                {
                    double bm = Midi(t, akar) - 24 + (dalam == 2 || dalam == 6 ? 7 : 0);
                    Nota(b, waktu, langkah * 1.8, Hz(bm), t.Bass, 0.55f, 1.5);
                }

                // Pad akor: tiga nada di awal birama
                if (dalam == 0)
                {
                    foreach (int d in new[] { akar, akar + 2, akar + 4 })
                        Nota(b, waktu, langkah * 7.5, Hz(Midi(t, d)), Gel.Segitiga, 0.13f, 0.6);
                }

                if (t.Drum)
                {
                    if (dalam % 4 == 0) Gelincir(b, waktu, 0.12, 150, 45, Gel.Segitiga, 0.7f, 4);
                    if (dalam % 4 == 2) Derau(b, waktu, 0.1, 0.35f, 7, 5 + i);
                }

                if (t.Tik) Derau(b, waktu, 0.025, dalam % 2 == 0 ? 0.35f : 0.2f, 5, 100 + i % 4, true); // detak jam
            }

            return b;
        }

        private static float[] BuatMusik(JenisMusik m)
        {
            switch (m)
            {
                case JenisMusik.MenuUtama:
                    return RenderTrek(new Trek { Skala = Mayor, Tonik = 60, Bpm = 100, AkorDerajat = new[] { 0, 5, 3, 4 }, Lead = Gel.Kotak25, Bass = Gel.Segitiga, Tik = true,
                        Melodi = new[] { 7, R, 9, R, 11, 9, 8, R, 9, R, 7, R, 5, 7, 9, R, 10, R, 8, R, 7, 8, 10, R, 11, 10, 9, 8, 7, R, R, R } }, 1);
                case JenisMusik.PetaWaktu:
                    return RenderTrek(new Trek { Skala = Minor, Tonik = 57, Bpm = 72, AkorDerajat = new[] { 0, 5, 2, 6 }, Lead = Gel.Sinus, Bass = Gel.Segitiga, Petik = true, VolLead = 0.5f,
                        Melodi = new[] { 7, R, R, 9, R, R, 11, R, R, 10, R, R, 9, R, 7, R, 8, R, R, 10, R, R, 12, R, R, 11, R, R, 9, R, R, R } }, 1);
                case JenisMusik.Eksplorasi:
                    return RenderTrek(new Trek { Skala = Mayor, Tonik = 62, Bpm = 120, AkorDerajat = new[] { 0, 3, 4, 0 }, Lead = Gel.Kotak25, Bass = Gel.Segitiga, Tik = true, Drum = true,
                        Melodi = new[] { 7, 9, 11, 9, 7, R, 9, R, 8, 10, 12, 10, 8, R, 10, R, 7, 9, 11, 14, 11, 9, 7, R, 9, 8, 7, 9, 11, R, R, R } }, 1);
                case JenisMusik.EksplorasiPast:
                    return RenderTrek(new Trek { Skala = Dorian, Tonik = 62, Bpm = 92, AkorDerajat = new[] { 0, 6, 3, 4 }, Lead = Gel.Segitiga, Bass = Gel.Kotak50, Petik = true, VolLead = 0.7f,
                        Melodi = new[] { 7, 9, R, 11, 9, R, 7, R, 8, 10, R, 12, 10, R, 8, R, 7, R, 9, 10, 11, R, 9, R, 10, 9, 8, R, 7, R, R, R } }, 1);
                case JenisMusik.Duel:
                    return RenderTrek(new Trek { Skala = Minor, Tonik = 64, Bpm = 150, AkorDerajat = new[] { 0, 5, 6, 4 }, Lead = Gel.Kotak25, Bass = Gel.Kotak50, Drum = true, Tik = true,
                        Melodi = new[] { 7, 7, 9, 7, 10, 7, 9, 7, 8, 8, 10, 8, 11, 8, 10, 8, 7, 9, 11, 14, 11, 9, 7, 9, 10, 9, 8, 7, 8, 7, R, R } }, 1);
                case JenisMusik.DuelMalakor:
                    return RenderTrek(new Trek { Skala = Minor, Tonik = 50, Bpm = 128, AkorDerajat = new[] { 0, 5, 3, 4 }, Lead = Gel.Gergaji, Bass = Gel.Kotak50, Drum = true, VolLead = 0.35f,
                        Melodi = new[] { 7, R, 7, 9, R, 10, R, 9, 8, R, 8, 10, R, 11, R, 10, 7, 7, R, 9, 10, 11, 12, R, 11, 10, 9, R, 8, R, 7, R } }, 1);
                case JenisMusik.DuelMalakorFase2:
                    return RenderTrek(new Trek { Skala = Minor, Tonik = 50, Bpm = 168, AkorDerajat = new[] { 0, 6, 5, 4 }, Lead = Gel.Gergaji, Bass = Gel.Kotak50, Drum = true, Tik = true, VolLead = 0.35f,
                        Melodi = new[] { 7, 7, 9, 7, 10, 7, 11, 7, 8, 8, 10, 8, 11, 8, 12, 8, 7, 9, 10, 11, 12, 14, 12, 11, 10, 9, 8, 9, 7, R, 7, R } }, 1);
                case JenisMusik.Ending:
                    return RenderTrek(new Trek { Skala = Mayor, Tonik = 60, Bpm = 76, AkorDerajat = new[] { 0, 4, 5, 3 }, Lead = Gel.Sinus, Bass = Gel.Segitiga, Petik = true, VolLead = 0.55f,
                        Melodi = new[] { 7, R, 9, R, 11, R, 9, R, 8, R, 9, R, 10, R, 8, R, 7, R, 9, R, 11, R, 12, R, 11, R, 9, R, 7, R, R, R } }, 1);
                case JenisMusik.EksplorasiFuture:
                    return RenderTrek(new Trek { Skala = Mayor, Tonik = 65, Bpm = 112, AkorDerajat = new[] { 3, 4, 2, 5 }, Lead = Gel.Kotak50, Bass = Gel.Gergaji, Drum = true, Petik = true, VolLead = 0.4f,
                        Melodi = new[] { 7, R, 11, 9, R, 7, 11, R, 8, R, 12, 10, R, 8, 12, R, 9, R, 13, 11, R, 9, 13, R, 14, 12, 11, R, 9, R, 11, R } }, 1);
                case JenisMusik.EksplorasiLost:
                    return RenderTrek(new Trek { Skala = Minor, Tonik = 59, Bpm = 66, AkorDerajat = new[] { 0, 2, 5, 3 }, Lead = Gel.Sinus, Bass = Gel.Segitiga, Petik = true, Tik = true, VolLead = 0.6f,
                        Melodi = new[] { 11, R, R, 9, R, R, 7, R, 9, R, R, 6, R, R, 4, R, 12, R, R, 9, R, R, 7, R, 10, R, 8, R, 7, R, R, R } }, 1);
                case JenisMusik.DuelVega:
                    return RenderTrek(new Trek { Skala = Dorian, Tonik = 57, Bpm = 156, AkorDerajat = new[] { 0, 3, 5, 4 }, Lead = Gel.Kotak50, Bass = Gel.Gergaji, Drum = true, VolLead = 0.35f,
                        Melodi = new[] { 7, 11, 9, 11, 7, 11, 9, 12, 10, 14, 12, 14, 10, 14, 12, 10, 9, 12, 11, 12, 9, 12, 14, 12, 11, 10, 9, 8, 7, 9, 11, R } }, 1);
                case JenisMusik.DuelParadox:
                    return RenderTrek(new Trek { Skala = Minor, Tonik = 53, Bpm = 144, AkorDerajat = new[] { 0, 1, 5, 4 }, Lead = Gel.Gergaji, Bass = Gel.Kotak50, Drum = true, Tik = true, VolLead = 0.35f,
                        Melodi = new[] { 7, R, 8, 7, 11, R, 10, R, 8, R, 9, 8, 12, R, 11, R, 14, 13, 11, 10, 9, 8, 7, R, 11, 11, R, 8, 8, R, 7, R } }, 1);
                default: // Kemenangan: fanfare pendek
                {
                    var b = Buf(5.0);
                    double[] melodi = { 72, 76, 79, 84, 79, 84, 88, 91 };
                    for (int i = 0; i < melodi.Length; i++) Nota(b, i * 0.2, 0.3, Hz(melodi[i]), Gel.Kotak25, 0.35f, 2);
                    foreach (double n in new double[] { 60, 64, 67, 72 }) Nota(b, 1.6, 3.0, Hz(n), Gel.Segitiga, 0.3f, 1.2, 3);
                    return Gema(b, 0.2, 0.5f, 0.3f, 3);
                }
            }
        }

        // ---------- WAV 16-bit mono ----------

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
                    w.Write((short)(Mathf.Clamp(f, -1f, 1f) * 32767));
                }
            }
        }
    }
}
#endif
