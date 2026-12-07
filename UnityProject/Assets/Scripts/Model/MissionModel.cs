using System.Collections.Generic;

namespace TenseQuest.Model
{
    public enum PanelMisi
    {
        TidakAda,
        Petunjuk,
        Pesan,
        Dialog,
        Kartu,
        Soal,
        Selesai
    }

    // Keadaan satu misi yang sedang dimainkan. Hanya menyimpan data.
    public class MissionModel
    {
        public MisiData Misi { get; }
        public IReadOnlyList<SoalData> Soal { get; }
        public bool[] PetunjukDiperiksa { get; } = new bool[2];
        public PanelMisi PanelAktif { get; set; } = PanelMisi.TidakAda;
        public bool BahasaIndonesia { get; set; }

        // Soal aktif (indeks mulai 0) dan urutan opsi/kepingan yang sudah diacak untuk soal itu.
        public int IndeksSoal { get; set; }
        public string[] OpsiTampil { get; set; } = new string[0];

        // Indeks kepingan (di OpsiTampil) yang sudah masuk slot, urut dari slot pertama. Hanya untuk susun_kata.
        public List<int> KepingDiSlot { get; } = new List<int>();
        public bool BantuanTerbuka { get; set; }

        // true setelah soal terakhir dijawab benar; mencegah misi dimainkan dan diselesaikan dua kali.
        public bool MisiSelesai { get; set; }

        public MissionModel(MisiData misi, IReadOnlyList<SoalData> soal = null)
        {
            Misi = misi;
            Soal = soal ?? new List<SoalData>();
        }
    }
}
