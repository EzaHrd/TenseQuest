namespace TenseQuest.Model
{
    public enum TipeSoal
    {
        PilihanGanda,
        SusunKata
    }

    // Satu baris soal.csv.
    public class SoalData
    {
        public string IdSoal { get; set; }
        public string IdMisi { get; set; }
        public int Urutan { get; set; }
        public TipeSoal Tipe { get; set; }
        public string Tense { get; set; }
        public string KalimatSoal { get; set; }
        public string[] OpsiAtauToken { get; set; }
        public string JawabanBenar { get; set; }
        public string BantuanId { get; set; }
        public string PenjelasanId { get; set; }
    }
}
