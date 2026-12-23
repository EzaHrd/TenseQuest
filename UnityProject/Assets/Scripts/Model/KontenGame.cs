using System.Collections.Generic;

namespace TenseQuest.Model
{
    // Seluruh isi game hasil muat dari CSV. Hanya menyimpan data.
    public class KontenGame
    {
        public List<DuniaData> Dunia { get; } = new List<DuniaData>();
        public List<MisiData> Misi { get; } = new List<MisiData>();
        public List<SoalData> Soal { get; } = new List<SoalData>();
        public List<MoveAndChangeStep> LangkahBoss { get; } = new List<MoveAndChangeStep>();
        public List<MantraData> Mantra { get; } = new List<MantraData>();
        public List<WargaData> Warga { get; } = new List<WargaData>();
        public List<PecahanData> Pecahan { get; } = new List<PecahanData>();

        public List<MisiData> MisiUntukDunia(string idDunia)
        {
            List<MisiData> hasil = Misi.FindAll(m => m.IdDunia == idDunia);
            hasil.Sort((a, b) => a.Urutan.CompareTo(b.Urutan));
            return hasil;
        }

        // Tiga mantra satu misi, urut: dituntun, dengan petunjuk, mandiri.
        public List<MantraData> MantraUntukMisi(string idMisi)
        {
            List<MantraData> hasil = Mantra.FindAll(m => m.IdMisi == idMisi);
            hasil.Sort((a, b) => a.Urutan.CompareTo(b.Urutan));
            return hasil;
        }

        // Mengembalikan null bila id tidak ada.
        public MisiData CariMisi(string idMisi)
        {
            return Misi.Find(m => m.IdMisi == idMisi);
        }

        // Mengembalikan null bila id tidak ada.
        public DuniaData CariDunia(string idDunia)
        {
            return Dunia.Find(d => d.IdDunia == idDunia);
        }

        // Langkah duel boss satu dunia, urut sesuai kolom urutan.
        public List<MoveAndChangeStep> LangkahBossUntukDunia(string idDunia)
        {
            List<MoveAndChangeStep> hasil = LangkahBoss.FindAll(l => l.IdDunia == idDunia);
            hasil.Sort((a, b) => a.Urutan.CompareTo(b.Urutan));
            return hasil;
        }

        // Soal satu misi, urut sesuai kolom urutan.
        public List<SoalData> SoalUntukMisi(string idMisi)
        {
            List<SoalData> hasil = Soal.FindAll(s => s.IdMisi == idMisi);
            hasil.Sort((a, b) => a.Urutan.CompareTo(b.Urutan));
            return hasil;
        }
    }
}
