namespace TenseQuest.Model
{
    public enum PanelMisi
    {
        TidakAda,
        Petunjuk,
        Pesan,
        Dialog,
        Kartu,
        Soal
    }

    // Keadaan satu misi yang sedang dimainkan. Hanya menyimpan data.
    public class MissionModel
    {
        public MisiData Misi { get; }
        public bool[] PetunjukDiperiksa { get; } = new bool[2];
        public PanelMisi PanelAktif { get; set; } = PanelMisi.TidakAda;
        public bool BahasaIndonesia { get; set; }

        public MissionModel(MisiData misi)
        {
            Misi = misi;
        }
    }
}
