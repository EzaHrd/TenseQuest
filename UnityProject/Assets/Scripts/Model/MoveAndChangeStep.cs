namespace TenseQuest.Model
{
    public enum WizardCommandType
    {
        Move,
        Change,
        MoveAndChange
    }

    // Satu langkah transformasi kalimat pada duel Time Wizard ("Move & Change").
    public class MoveAndChangeStep
    {
        public string IdLangkah { get; }
        public string IdDunia { get; }
        public int Urutan { get; }
        public string NamaBoss { get; }
        public string KalimatAwal { get; }
        public string LabelAwal { get; }
        public WizardCommandType JenisPerintah { get; }
        public string InstruksiTarget { get; }
        public string[] KumpulanRune { get; }
        public string[] JawabanToken { get; }
        public string TipsOliverId { get; }

        // MOVE+CHANGE sekaligus (Overdrive): perubahan tense dan pola dalam satu mantra.
        public bool Overdrive => JenisPerintah == WizardCommandType.MoveAndChange;

        public MoveAndChangeStep(
            string idLangkah,
            string idDunia,
            int urutan,
            string namaBoss,
            string kalimatAwal,
            string labelAwal,
            WizardCommandType jenisPerintah,
            string instruksiTarget,
            string[] kumpulanRune,
            string[] jawabanToken,
            string tipsOliverId)
        {
            IdLangkah = idLangkah;
            IdDunia = idDunia;
            Urutan = urutan;
            NamaBoss = namaBoss;
            KalimatAwal = kalimatAwal;
            LabelAwal = labelAwal;
            JenisPerintah = jenisPerintah;
            InstruksiTarget = instruksiTarget;
            KumpulanRune = kumpulanRune;
            JawabanToken = jawabanToken;
            TipsOliverId = tipsOliverId;
        }

        public string GabungkanKalimatBenar()
        {
            if (JawabanToken == null || JawabanToken.Length == 0)
            {
                return string.Empty;
            }

            string hasil = JawabanToken[0];
            for (int i = 1; i < JawabanToken.Length; i++)
            {
                string token = JawabanToken[i];
                bool tandaBacaTempel = token == "." || token == "?" || token == "!" || token == ",";
                hasil += tandaBacaTempel ? token : " " + token;
            }

            return hasil;
        }
    }
}
