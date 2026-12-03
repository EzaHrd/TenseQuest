namespace TenseQuest.Model
{
    // Satu baris misi.csv.
    public class MisiData
    {
        public string IdMisi { get; set; }
        public string IdDunia { get; set; }
        public int Urutan { get; set; }
        public string Tense { get; set; }
        public string Zona { get; set; }
        public string Npc { get; set; }
        public string DialogEn { get; set; }
        public string DialogId { get; set; }
        public string Petunjuk1 { get; set; }
        public string Petunjuk2 { get; set; }
        public string JudulKartu { get; set; }
        public string GarisWaktu { get; set; }
        public string PenjelasanId { get; set; }
        public string RumusPositif { get; set; }
        public string RumusNegatif { get; set; }
        public string RumusTanya { get; set; }
    }
}
