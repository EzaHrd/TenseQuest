using System.Collections.Generic;

namespace TenseQuest.Model
{
    // Menyimpan keadaan satu pertarungan boss Time Wizard ("Move & Change").
    public class WizardDuelModel
    {
        public const int KesempatanPerLangkah = 2;

        public IReadOnlyList<MoveAndChangeStep> DaftarLangkah { get; }
        public int IndeksLangkahAktif { get; set; }
        public int SisaKesempatan { get; set; } = KesempatanPerLangkah;
        public int SpellCombo { get; set; }
        public int MaxSpellCombo { get; set; }
        public int JumlahLangkahBenarMandiri { get; set; }
        public int JumlahPenyelamatanOliver { get; set; }
        public bool SudahSelesai { get; set; }

        // Duel panjang (8 langkah, mis. Malakor) dibagi dua fase; duel pendek satu fase.
        public const int LangkahMinimalDuaFase = 8;

        public int JumlahFase => DaftarLangkah != null && DaftarLangkah.Count >= LangkahMinimalDuaFase ? 2 : 1;

        public int FaseAktif
        {
            get
            {
                int total = DaftarLangkah == null ? 0 : DaftarLangkah.Count;
                if (total == 0)
                {
                    return 1;
                }

                int indeks = System.Math.Min(IndeksLangkahAktif, total - 1);
                return indeks * JumlahFase / total + 1;
            }
        }

        public WizardDuelModel(IReadOnlyList<MoveAndChangeStep> daftarLangkah)
        {
            DaftarLangkah = daftarLangkah;
        }

        public MoveAndChangeStep LangkahAktif =>
            DaftarLangkah != null && IndeksLangkahAktif >= 0 && IndeksLangkahAktif < DaftarLangkah.Count
                ? DaftarLangkah[IndeksLangkahAktif]
                : null;
    }
}
