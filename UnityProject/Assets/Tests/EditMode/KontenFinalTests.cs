using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using NUnit.Framework;
using TenseQuest.Data;
using TenseQuest.Model;
using UnityEngine;

namespace TenseQuest.Tests
{
    // F15: konten final (tanpa [DUMMY]) dan aturan kualitas yang bisa diperiksa mesin.
    // Pemeriksaan bahasa/pedagogi tetap tugas pendidik; tes ini menjaga hal yang pasti.
    public class KontenFinalTests
    {
        // Kata kerja statis (state verbs) tidak cocok untuk duel karena sulit dibentuk continuous.
        private static readonly string[] KataKerjaStatis =
        {
            "know", "knows", "knew", "known", "like", "likes", "love", "loves", "want", "wants", "need", "needs",
            "believe", "believes", "own", "owns", "seem", "seems", "belong", "belongs", "understand", "understands",
            "hate", "hates", "prefer", "prefers", "have", "has", "had", "is", "are", "was", "were", "be", "been"
        };

        private static KontenGame MuatFinal()
        {
            HasilMuat hasil = KontenLoader.Muat(Application.streamingAssetsPath, true);
            Assert.IsTrue(hasil.Berhasil, string.Join("\n", hasil.Galat));
            return hasil.Konten;
        }

        // Pecah teks menjadi kalimat dengan aturan sederhana: titik/!/? diikuti spasi dan huruf besar.
        private static int HitungKalimat(string teks) =>
            Regex.Matches(teks, "(?<=[A-Za-z0-9)\"])[.!]\\s+(?=[A-Z\"])").Count + 1;

        [Test]
        public void KontenAsli_TanpaDummy_LolosValidatorRilis()
        {
            MuatFinal();
        }

        [Test]
        public void JumlahKonten_SesuaiRencana()
        {
            KontenGame k = MuatFinal();
            Assert.AreEqual(8, k.Misi.Count);
            Assert.AreEqual(24, k.Soal.Count);
            Assert.AreEqual(5, k.LangkahBossUntukDunia("PRESENT").Count);
            Assert.AreEqual(8, k.LangkahBossUntukDunia("PAST").Count);
            Assert.AreEqual(8, k.Kalibrasi.Count(c => !c.PostTest));
            Assert.AreEqual(8, k.Kalibrasi.Count(c => c.PostTest));
        }

        [Test]
        public void ValidatorRilis_MenolakDummy_TetapMenerimaDiEditor()
        {
            string folder = Path.Combine(Path.GetTempPath(), "tq-final-" + System.Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(folder);
            try
            {
                foreach (string n in new[] { "dunia", "misi", "soal", "wizard_boss", "kalibrasi_tes" })
                {
                    File.Copy(Path.Combine(Application.streamingAssetsPath, n + ".csv"), Path.Combine(folder, n + ".csv"));
                }

                string soal = Path.Combine(folder, "soal.csv");
                string isi = File.ReadAllText(soal);
                const string jangkar = "PRESENT_M1_Q1,PRESENT_M1,1,pilihan_ganda,simple_present,\"";
                int i = isi.IndexOf(jangkar, System.StringComparison.Ordinal);
                Assert.GreaterOrEqual(i, 0);
                int awal = i + jangkar.Length;
                File.WriteAllText(soal, isi.Substring(0, awal) + "[DUMMY] " + isi.Substring(awal), new UTF8Encoding(false));

                HasilMuat rilis = KontenLoader.Muat(folder, true);
                Assert.IsFalse(rilis.Berhasil);
                Assert.IsTrue(rilis.Galat.Any(g => g.StartsWith("soal.csv") && g.Contains("[DUMMY]")), string.Join("\n", rilis.Galat));

                Assert.IsTrue(KontenLoader.Muat(folder).Berhasil, "di Editor/Development Build label DUMMY masih boleh");
            }
            finally
            {
                Directory.Delete(folder, true);
            }
        }

        [Test]
        public void PenjelasanDanTips_MaksimalDuaKalimat()
        {
            KontenGame k = MuatFinal();
            var teks = new List<(string id, string isi)>();
            teks.AddRange(k.Misi.Select(m => (m.IdMisi, m.PenjelasanId)));
            teks.AddRange(k.Soal.Select(s => (s.IdSoal + " penjelasan", s.PenjelasanId)));
            teks.AddRange(k.Soal.Select(s => (s.IdSoal + " bantuan", s.BantuanId)));
            teks.AddRange(k.Kalibrasi.Select(c => (c.IdTes, c.PenjelasanId)));
            teks.AddRange(k.LangkahBoss.Select(l => (l.IdLangkah, l.TipsOliverId)));
            foreach ((string id, string isi) in teks)
            {
                Assert.LessOrEqual(HitungKalimat(isi), 2, $"{id}: terlalu panjang -> {isi}");
            }
        }

        [Test]
        public void KalimatDuel_HanyaKataKerjaAksi()
        {
            KontenGame k = MuatFinal();
            foreach (MoveAndChangeStep l in k.LangkahBoss)
            {
                IEnumerable<string> kata = l.KalimatAwal.Split(' ').Concat(l.JawabanToken)
                    .Select(x => x.Trim('.', '?', '!').ToLowerInvariant());
                foreach (string kk in kata)
                {
                    // am/is/are/have/has/had/been boleh sebagai kata bantu; yang dilarang kata kerja statis utama.
                    if (new[] { "have", "has", "had", "is", "are", "was", "were", "be", "been", "am" }.Contains(kk))
                    {
                        continue;
                    }

                    Assert.IsFalse(KataKerjaStatis.Contains(kk), $"{l.IdLangkah}: '{kk}' bukan kata kerja aksi");
                }

                Assert.IsTrue(Regex.IsMatch(string.Join(" ", l.JawabanToken), "speak|spoken|walk"), $"{l.IdLangkah}: kata kerja aksi duel tidak ditemukan");
            }
        }

        [Test]
        public void SoalKalibrasi_PilihanUnikDanJawabanDiDalamRentang()
        {
            foreach (KalibrasiData c in MuatFinal().Kalibrasi)
            {
                Assert.AreEqual(4, c.Pilihan.Distinct().Count(), c.IdTes);
                Assert.That(c.JawabanBenar, Is.InRange(1, 4), c.IdTes);
                StringAssert.Contains("___", c.KalimatSoal, c.IdTes);
            }
        }

        [Test]
        public void SemuaTeksKonten_TanpaSpasiGandaAtauUjungSpasi()
        {
            KontenGame k = MuatFinal();
            IEnumerable<string> semua = k.Soal.SelectMany(s => new[] { s.KalimatSoal, s.BantuanId, s.PenjelasanId })
                .Concat(k.Misi.SelectMany(m => new[] { m.DialogEn, m.DialogId, m.Petunjuk1, m.Petunjuk2, m.PenjelasanId }))
                .Concat(k.Kalibrasi.Select(c => c.KalimatSoal));
            foreach (string t in semua)
            {
                Assert.AreEqual(t.Trim(), t);
                Assert.IsFalse(t.Contains("  "), t);
            }
        }
    }
}
