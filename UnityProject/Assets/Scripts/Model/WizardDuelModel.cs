using System;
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
        public bool KristalDuniaDiraih { get; set; }
        public string[] RuneAktif { get; set; } = Array.Empty<string>();
        public List<int> IndeksRuneTerpilih { get; } = new List<int>();

        public WizardDuelModel(IReadOnlyList<MoveAndChangeStep> daftarLangkah)
        {
            DaftarLangkah = daftarLangkah ?? Array.Empty<MoveAndChangeStep>();
        }

        public MoveAndChangeStep LangkahAktif =>
            DaftarLangkah != null && IndeksLangkahAktif >= 0 && IndeksLangkahAktif < DaftarLangkah.Count
                ? DaftarLangkah[IndeksLangkahAktif]
                : null;
    }
}
