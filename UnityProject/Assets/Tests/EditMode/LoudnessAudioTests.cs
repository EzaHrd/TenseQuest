using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using NUnit.Framework;
using TenseQuest.Data;
using TenseQuest.Model;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.TestTools;

namespace TenseQuest.Tests
{
    // Memastikan semua klip audio ada dan kerasnya seimbang (musik sama keras, efek sama keras, tidak ada yang pecah).
    public class LoudnessAudioTests
    {
        private struct Ukuran
        {
            public float Rms, Puncak, Detik;
        }

        private static string Folder(string kelompok) => Path.Combine(Application.dataPath, "Resources", "Audio", kelompok);

        private static Ukuran Ukur(string path)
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

            return new Ukuran { Rms = aktif > 0 ? (float)Math.Sqrt(jumlah / aktif) : 0f, Puncak = puncak, Detik = n / (float)(BitConverter.ToInt32(d, 24) * BitConverter.ToInt16(d, 22)) };
        }

        // Ogg dibuka lewat pembaca Unity, lalu diukur dari contoh gelombangnya.
        private static IEnumerator UkurOgg(string path, Action<Ukuran> hasil)
        {
            using (UnityWebRequest r = UnityWebRequestMultimedia.GetAudioClip(new Uri(path).AbsoluteUri, AudioType.OGGVORBIS))
            {
                r.SendWebRequest();
                while (!r.isDone) yield return null;
                Assert.AreEqual(UnityWebRequest.Result.Success, r.result, path);
                AudioClip k = DownloadHandlerAudioClip.GetContent(r);
                var x = new float[k.samples * k.channels];
                Assert.IsTrue(k.GetData(x, 0), path);
                double jumlah = 0;
                float puncak = 0f;
                foreach (float v in x)
                {
                    jumlah += v * v;
                    puncak = Math.Max(puncak, Math.Abs(v));
                }

                hasil(new Ukuran { Rms = (float)Math.Sqrt(jumlah / x.Length), Puncak = puncak, Detik = k.length });
                UnityEngine.Object.DestroyImmediate(k);
            }
        }

        [Test]
        public void SemuaSfx_Ada_TidakPecah_DanSeimbang()
        {
            foreach (JenisSfx s in Enum.GetValues(typeof(JenisSfx)))
            {
                Assert.IsTrue(File.Exists(Path.Combine(Folder("Sfx"), s + ".wav")), "SFX hilang: " + s);
            }

            foreach (string p in Directory.GetFiles(Folder("Sfx"), "*.wav"))
            {
                string nama = Path.GetFileNameWithoutExtension(p);
                Assert.IsTrue(Enum.TryParse(nama.Split('_')[0], out JenisSfx _), nama + " tidak dikenal game");
                Ukuran u = Ukur(p);
                Assert.LessOrEqual(u.Puncak, 0.92f, nama + " pecah");
                Assert.That(u.Rms, Is.InRange(0.10f, 0.26f), nama + " tidak seimbang");
                Assert.Less(u.Detik, 3f, nama + " terlalu panjang untuk SFX");
            }
        }

        [UnityTest]
        public IEnumerator SemuaMusik_Ada_TidakPecah_DanSetaraKerasnya()
        {
            foreach (JenisMusik m in Enum.GetValues(typeof(JenisMusik)))
            {
                if (m == JenisMusik.Tidak) continue;
                string p = Path.Combine(Folder("Musik"), m + ".ogg");
                Assert.IsTrue(File.Exists(p), "Musik hilang: " + m);
                Ukuran u = default;
                yield return UkurOgg(p, x => u = x);
                Assert.LessOrEqual(u.Puncak, 0.95f, m + " pecah");
                Assert.That(u.Rms, Is.InRange(0.07f, 0.13f), m + " tidak seimbang"); // selalu di bawah efek (0,10 sampai 0,26)
                Assert.Greater(u.Detik, 15f, m + " terlalu pendek");
            }
        }

        // Lapisan pertarungan diputar serempak dengan lagu dasarnya, jadi panjangnya harus sama persis.
        [Test]
        public void LapisanPertarungan_SamaPanjangDenganLaguDasar()
        {
            foreach (string d in new[] { "PRESENT", "PAST", "FUTURE", "LOST" })
            {
                string nama = "Audio/Musik/" + PemetaanSuara.MusikEksplorasi(d);
                var dasar = Resources.Load<AudioClip>(nama);
                var lapis = Resources.Load<AudioClip>(nama + "_Tempur");
                Assert.IsNotNull(lapis, nama);
                Assert.AreEqual(dasar.samples, lapis.samples, nama);
            }
        }

        // Setiap kalimat yang diucapkan tokoh punya rekaman, dan tidak ada rekaman yang tertinggal.
        [Test]
        public void SemuaUcapan_PunyaRekaman()
        {
            HasilMuat h = KontenLoader.Muat(Application.streamingAssetsPath, false);
            var kunci = new HashSet<string>();
            foreach (NaskahSuara.Ucapan u in NaskahSuara.Semua(h.Konten))
            {
                string k = NaskahSuara.Kunci(u.Pembicara, u.Teks);
                Assert.IsTrue(kunci.Add(k), "Kunci kembar: " + u.Teks);
                Assert.IsTrue(File.Exists(Path.Combine(Folder("Bicara"), k + ".ogg")), $"Belum direkam ({u.Pembicara}): {u.Teks}. Jalankan TenseQuest/Suara/Tulis naskah lalu Suara/bicara.py.");
            }

            foreach (string p in Directory.GetFiles(Folder("Bicara"), "*.ogg")) Assert.IsTrue(kunci.Contains(Path.GetFileNameWithoutExtension(p)), "Rekaman tidak dipakai: " + p);
        }

        [Test]
        public void SeranganTiapBoss_BerbedaBunyinya()
        {
            var ada = new HashSet<JenisSfx>();
            foreach (string d in new[] { "PRESENT", "PAST", "FUTURE", "LOST" }) Assert.IsTrue(ada.Add(PemetaanSuara.SeranganBoss(d)));
        }
    }
}
