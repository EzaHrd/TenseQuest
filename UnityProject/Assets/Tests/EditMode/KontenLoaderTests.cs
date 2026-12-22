using System.Collections.Generic;
using System.IO;
using System.Text;
using NUnit.Framework;
using TenseQuest.Data;
using TenseQuest.Model;
using UnityEngine;

namespace TenseQuest.Tests
{
    public class KontenLoaderTests
    {
        private static readonly string[] NamaFile = { "dunia", "misi", "soal", "wizard_boss", "mantra", "mantra_varian", "warga", "pecahan" };
        private string folder;

        // Tiap tes bekerja pada salinan CSV asli di folder sementara.
        [SetUp]
        public void Siapkan()
        {
            folder = Path.Combine(Path.GetTempPath(), "tq-csv-" + System.Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(folder);
            foreach (string n in NamaFile)
            {
                File.Copy(Path.Combine(Application.streamingAssetsPath, n + ".csv"), Path.Combine(folder, n + ".csv"));
            }
        }

        [TearDown]
        public void Bersihkan()
        {
            Directory.Delete(folder, true);
        }

        private void Ubah(string file, string lama, string baru)
        {
            string path = Path.Combine(folder, file);
            string isi = File.ReadAllText(path);
            StringAssert.Contains(lama, isi, "teks uji tidak ada di " + file);
            int i = isi.IndexOf(lama, System.StringComparison.Ordinal);
            File.WriteAllText(path, isi.Substring(0, i) + baru + isi.Substring(i + lama.Length), new UTF8Encoding(false));
        }

        private HasilMuat HarusDitolak(string awalan, string potongan)
        {
            HasilMuat hasil = KontenLoader.Muat(folder);
            Assert.IsFalse(hasil.Berhasil, "seharusnya ditolak");
            Assert.IsNull(hasil.Konten);
            Assert.IsTrue(hasil.Galat.Exists(g => g.StartsWith(awalan) && g.Contains(potongan)),
                "galat tidak sesuai:\n" + string.Join("\n", hasil.Galat));
            return hasil;
        }

        [Test]
        public void CsvContohAsli_Lolos()
        {
            HasilMuat hasil = KontenLoader.Muat(Application.streamingAssetsPath);

            Assert.IsTrue(hasil.Berhasil, string.Join("\n", hasil.Galat));
            Assert.AreEqual(4, hasil.Konten.Dunia.Count);
            Assert.AreEqual(29, hasil.Konten.LangkahBoss.Count); // 5 Lyra + 8 Malakor + 8 Vega + 8 Paradox
            MisiData misi = hasil.Konten.CariMisi("PRESENT_M1");
            Assert.NotNull(misi);
            Assert.AreEqual("Master Hendra", misi.Npc);
            List<SoalData> soal = hasil.Konten.SoalUntukMisi("PRESENT_M1");
            Assert.AreEqual(3, soal.Count);
            Assert.AreEqual(TipeSoal.SusunKata, soal[2].Tipe);
            CollectionAssert.Contains(soal[2].OpsiAtauToken, "the town bell");
        }

        [Test]
        public void Pengurai_MenanganiKomaKutipBomDanDuaJenisAkhirBaris()
        {
            var baris = PembacaCsv.Urai("﻿a,b\r\n\"x, y\",\"dia bilang \"\"hai\"\"\"\n\n,\n\"dua\nbaris\",z");

            Assert.AreEqual(3, baris.Count);
            Assert.AreEqual("a", baris[0].Sel[0]);
            Assert.AreEqual("x, y", baris[1].Sel[0]);
            Assert.AreEqual("dia bilang \"hai\"", baris[1].Sel[1]);
            Assert.AreEqual("dua\nbaris", baris[2].Sel[0]);
            Assert.AreEqual(5, baris[2].NomorBaris);
        }

        [Test]
        public void BomDanCrlf_TetapTerbaca()
        {
            foreach (string n in NamaFile)
            {
                string path = Path.Combine(folder, n + ".csv");
                string isi = File.ReadAllText(path).Replace("\r\n", "\n").Replace("\n", "\r\n");
                File.WriteAllText(path, isi, new UTF8Encoding(true));
            }

            HasilMuat hasil = KontenLoader.Muat(folder);

            Assert.IsTrue(hasil.Berhasil, string.Join("\n", hasil.Galat));
        }

        [Test]
        public void FileHilang_MemberiPesanTanpaCrash()
        {
            File.Delete(Path.Combine(folder, "soal.csv"));

            HasilMuat hasil = HarusDitolak("soal.csv", "tidak ditemukan");

            Assert.AreEqual(1, hasil.Galat.Count, "tidak boleh ada galat berantai");
        }

        [Test]
        public void FolderTidakAda_SatuPesanPerBerkasTanpaCrash()
        {
            HasilMuat hasil = KontenLoader.Muat(Path.Combine(folder, "tidak-ada"));

            Assert.AreEqual(NamaFile.Length, hasil.Galat.Count);
        }

        [Test]
        public void PemisahTitikKoma_Ditolak()
        {
            Ubah("dunia.csv", "id_dunia,urutan", "id_dunia;urutan");
            HarusDitolak("dunia.csv baris 1", "pemisah harus koma");
        }

        [Test]
        public void IdGanda_Ditolak()
        {
            Ubah("soal.csv", "PRESENT_M1_Q2,", "PRESENT_M1_Q1,");
            HarusDitolak("soal.csv baris 3", "lebih dari sekali");
        }

        [Test]
        public void KolomWajibKosong_Ditolak()
        {
            Ubah("misi.csv", ",Master Hendra,", ",,");
            HarusDitolak("misi.csv baris 2", "'npc' wajib diisi");
        }

        [Test]
        public void TenseTidakResmi_Ditolak()
        {
            Ubah("warga.csv", "simple_present", "present_simple");
            HarusDitolak("warga.csv baris 2", "daftar kode resmi");
        }

        [Test]
        public void TenseSoalBedaDenganMisi_Ditolak()
        {
            Ubah("soal.csv", "pilihan_ganda,simple_present", "pilihan_ganda,simple_past");
            HarusDitolak("soal.csv baris 2", "berbeda dengan tense misinya");
        }

        [Test]
        public void JawabanTidakAdaDiPilihan_Ditolak()
        {
            Ubah("soal.csv", ",opens,", ",open,");
            HarusDitolak("soal.csv baris 2", "tidak ada di daftar pilihan");
        }

        [Test]
        public void JawabanSusunKataTidakBisaDisusun_Ditolak()
        {
            Ubah("soal.csv", "Does the town bell ring", "Does the town ring");
            HarusDitolak("soal.csv baris 4", "tidak bisa disusun");
        }

        [Test]
        public void TokenBossTidakAdaDiRune_Ditolak()
        {
            Ubah("wizard_boss.csv", "I|am|speaking|English|.,", "I|was|speaking|English|.,");
            HarusDitolak("wizard_boss.csv baris 2", "'was' tidak ada di kumpulan_rune");
        }

        [Test]
        public void MisiKurangDariTigaSoal_Ditolak()
        {
            string path = Path.Combine(folder, "soal.csv");
            string[] baris = File.ReadAllLines(path);
            File.WriteAllLines(path, new[] { baris[0], baris[1], baris[2] }, new UTF8Encoding(false));

            HarusDitolak("misi.csv baris 2", "tepat 3 soal");
        }

        [Test]
        public void MantraEfekTidakDikenal_Ditolak()
        {
            Ubah("mantra.csv", ",TUNTUN,", ",NGAWUR,");
            HarusDitolak("mantra.csv baris 2", "tahap 'NGAWUR' tidak dikenal");
        }

        [Test]
        public void MisiTanpaTigaMantra_Ditolak()
        {
            string path = Path.Combine(folder, "mantra.csv");
            string[] baris = File.ReadAllLines(path);
            File.WriteAllLines(path, new[] { baris[0], baris[1], baris[2] }, new UTF8Encoding(false));
            HarusDitolak("misi.csv baris 2", "3 mantra berurutan");
        }

        [Test]
        public void KodeDuniaTidakResmi_Ditolak()
        {
            Ubah("dunia.csv", "LOST,4", "HILANG,4");
            HarusDitolak("dunia.csv baris 5", "PRESENT, PAST, FUTURE, atau LOST");
        }

        [Test]
        public void BerkasUtf16_Ditolak()
        {
            string path = Path.Combine(folder, "dunia.csv");
            File.WriteAllText(path, File.ReadAllText(path), Encoding.Unicode);

            HarusDitolak("dunia.csv", "bukan UTF-8");
        }

        [Test]
        public void TeksSetelahKutipPenutup_Ditolak()
        {
            Ubah("dunia.csv", "Present Crystal", "\"Present\" Crystal");
            HarusDitolak("dunia.csv baris 2", "setelah tanda kutip penutup");
        }

        [Test]
        public void SpasiSetelahKutipPenutup_TetapDiterima()
        {
            var baris = PembacaCsv.Urai("a,b\n\"x\"  ,\"y\"\r\n");

            Assert.AreEqual("x", baris[1].Sel[0]);
            Assert.AreEqual("y", baris[1].Sel[1]);
        }

        [Test]
        public void KutipTidakDitutup_Ditolak()
        {
            File.AppendAllText(Path.Combine(folder, "misi.csv"), "\n\"belum ditutup");
            HarusDitolak("misi.csv baris", "kutip tidak ditutup");
        }
    }
}
