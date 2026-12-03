namespace TenseQuest.Model
{
    // Satu baris kalibrasi_tes.csv (Pre-Test atau Post-Test).
    public class KalibrasiData
    {
        public string IdTes { get; set; }
        public bool PostTest { get; set; }
        public int Urutan { get; set; }
        public string Tense { get; set; }
        public string KalimatSoal { get; set; }
        public string[] Pilihan { get; set; }
        public int JawabanBenar { get; set; } // 1 sampai 4
        public string PenjelasanId { get; set; }
    }
}
