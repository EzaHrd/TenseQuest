using System;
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
        Selesai,
        Codex
    }

    // Keadaan satu misi yang sedang dimainkan. Hanya menyimpan data.
    public class MissionModel
    {
        public MisiData Misi { get; }
        public IReadOnlyList<SoalData> DaftarSoal { get; }
        public bool[] PetunjukDiperiksa { get; } = new bool[2];
        public PanelMisi PanelAktif { get; set; } = PanelMisi.TidakAda;
        public bool BahasaIndonesia { get; set; }
        public int IndeksSoalAktif { get; set; }
        public string[] OpsiAktif { get; set; } = Array.Empty<string>();
        public List<int> IndeksSlotTerpilih { get; } = new List<int>();
        public bool BantuanTerbuka { get; set; }
        public string UmpanBalikSalah { get; set; }
        public bool MisiSelesai { get; set; }
        public int IndeksCodexAktif { get; set; }

        public SoalData SoalAktif =>
            DaftarSoal != null && IndeksSoalAktif >= 0 && IndeksSoalAktif < DaftarSoal.Count
                ? DaftarSoal[IndeksSoalAktif]
                : null;

        public MissionModel(MisiData misi, IReadOnlyList<SoalData> daftarSoal = null)
        {
            Misi = misi ?? throw new ArgumentNullException(nameof(misi));
            DaftarSoal = daftarSoal ?? Array.Empty<SoalData>();
        }
    }
}
