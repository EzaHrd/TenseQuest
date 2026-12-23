using System;
using System.Collections.Generic;
using TenseQuest.Model;

namespace TenseQuest.Presenter
{
    // Penyimpanan berkas dan penerjemah JSON disediakan View; Core hanya mengatur isi dan penanganan galat.
    public interface IPenyimpananBerkas
    {
        // null bila berkas belum ada.
        string Baca();

        void Tulis(string isi);
    }

    public interface IKodekJson
    {
        string Encode(SaveData data);

        // Mengembalikan null bila teks bukan JSON yang valid.
        SaveData Decode(string json);
    }

    public enum HasilMuatSave
    {
        Berhasil,
        TidakAdaSave,
        Rusak,
        VersiBaru
    }

    // Menyimpan dan memulihkan ProgresKampanyeModel + ProgresDuniaModel. Tidak pernah melempar karena berkas bermasalah.
    public class PenyimpananProgres
    {
        private readonly IPenyimpananBerkas berkas;
        private readonly IKodekJson kodek;

        public PenyimpananProgres(IPenyimpananBerkas berkas, IKodekJson kodek)
        {
            this.berkas = berkas ?? throw new ArgumentNullException(nameof(berkas));
            this.kodek = kodek ?? throw new ArgumentNullException(nameof(kodek));
        }

        // Pengaturan audio dan bahasa dibawa apa adanya (string) agar Core tidak bergantung pada modul lain.
        public string PengaturanAudio { get; set; } = string.Empty;
        public string Bahasa { get; set; } = "ID";

        public void Simpan(ProgresKampanyeModel kampanye, ProgresDuniaModel dunia, IReadOnlyCollection<string> misiSelesai)
        {
            var data = new SaveData
            {
                xp = kampanye.Xp,
                jawabanBenar = kampanye.JawabanBenar,
                benarPertama = kampanye.BenarPercobaanPertama,
                kristal = new List<string>(kampanye.Kristal),
                catatan = kampanye.Catatan.ConvertAll(c => c.KeTeks()),
                pecahan = new List<string>(kampanye.Pecahan),
                tantangan = new List<string>(kampanye.Tantangan),
                teleport = new List<string>(kampanye.Teleport),
                kostum = kampanye.Kostum,
                jejak = kampanye.Jejak,
                introSudah = kampanye.IntroSudah,
                kartuCodex = new List<string>(dunia.KartuCodex),
                misiSelesai = new List<string>(misiSelesai),
                pengaturanAudio = PengaturanAudio ?? string.Empty,
                bahasa = Bahasa ?? "ID"
            };

            try
            {
                berkas.Tulis(kodek.Encode(data));
            }
            catch (Exception)
            {
                // Gagal menulis (disk penuh, izin) tidak boleh menghentikan permainan.
            }
        }

        public HasilMuatSave Muat(ProgresKampanyeModel kampanye, out SaveData data)
        {
            data = null;
            string teks;
            try
            {
                teks = berkas.Baca();
            }
            catch (Exception)
            {
                return HasilMuatSave.Rusak;
            }

            if (string.IsNullOrWhiteSpace(teks))
            {
                return teks == null ? HasilMuatSave.TidakAdaSave : HasilMuatSave.Rusak;
            }

            SaveData baca;
            try
            {
                baca = kodek.Decode(teks);
            }
            catch (Exception)
            {
                baca = null;
            }

            if (baca == null)
            {
                return HasilMuatSave.Rusak;
            }

            if (baca.versiSkema > SaveData.VersiSkemaSaatIni)
            {
                return HasilMuatSave.VersiBaru;
            }

            // JSON yang diedit tangan bisa menghasilkan daftar null; normalkan agar pemanggil aman.
            baca.misiSelesai = baca.misiSelesai ?? new List<string>();
            baca.kartuCodex = baca.kartuCodex ?? new List<string>();
            baca.kristal = baca.kristal ?? new List<string>();
            kampanye.Pulihkan(baca.xp, baca.jawabanBenar, baca.benarPertama, baca.kristal);
            kampanye.Catatan.Clear();
            foreach (string teksCatatan in baca.catatan ?? new List<string>())
            {
                if (CatatanLatihan.DariTeks(teksCatatan, out CatatanLatihan c)) kampanye.Catatan.Add(c);
            }

            Isi(kampanye.Pecahan, baca.pecahan);
            Isi(kampanye.Tantangan, baca.tantangan);
            Isi(kampanye.Teleport, baca.teleport);
            kampanye.Kostum = Kosmetik.Cari(baca.kostum) != null ? baca.kostum : "biru";
            kampanye.Jejak = Kosmetik.Cari(baca.jejak) != null ? baca.jejak : "cahaya";
            kampanye.IntroSudah = baca.introSudah || baca.misiSelesai.Count > 0;
            PengaturanAudio = baca.pengaturanAudio ?? string.Empty;
            Bahasa = string.IsNullOrEmpty(baca.bahasa) ? "ID" : baca.bahasa;
            data = baca;
            return HasilMuatSave.Berhasil;
        }

        private static void Isi(HashSet<string> tujuan, List<string> asal)
        {
            tujuan.Clear();
            foreach (string s in asal ?? new List<string>())
            {
                if (!string.IsNullOrEmpty(s)) tujuan.Add(s);
            }
        }
    }
}
