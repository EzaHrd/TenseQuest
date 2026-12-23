using System;
using System.Collections.Generic;
using TenseQuest.Model;

namespace TenseQuest.Presenter
{
    // Tantangan sampingan: 3 soal konteks untuk tense yang zonanya sudah pulih. Boleh dicoba berulang tanpa hukuman.
    public class TantanganPresenter
    {
        private readonly IReadOnlyList<SoalData> soal;

        public TantanganPresenter(IReadOnlyList<SoalData> soal)
        {
            this.soal = soal ?? throw new ArgumentNullException(nameof(soal));
        }

        public int Indeks { get; private set; }
        public int Percobaan { get; private set; } = 1;
        public bool BantuanDipakai { get; private set; }
        public int Total => soal.Count;
        public bool Selesai => Indeks >= soal.Count;
        public SoalData Aktif => Selesai ? null : soal[Indeks];

        public event Action<CatatanLatihan> SoalBenar;

        public string Bantuan()
        {
            BantuanDipakai = true;
            return Aktif?.BantuanId ?? string.Empty;
        }

        public bool Jawab(string jawaban)
        {
            SoalData s = Aktif;
            if (s == null) return false;
            if (!string.Equals(jawaban, s.JawabanBenar, StringComparison.Ordinal))
            {
                Percobaan++;
                return false;
            }

            string pola = s.KalimatSoal.Contains("\"") && s.KalimatSoal.TrimEnd('"').EndsWith("?") ? "?"
                : s.JawabanBenar.Contains(" not") ? "-" : "+";
            SoalBenar?.Invoke(new CatatanLatihan { Tense = s.Tense, Pola = pola, Percobaan = Percobaan, PakaiBantuan = BantuanDipakai });
            Indeks++;
            Percobaan = 1;
            BantuanDipakai = false;
            return true;
        }
    }
}
