using TenseQuest.Model;

namespace TenseQuest.Presenter
{
    public interface IWizardDuelView
    {
        void TampilkanLangkah(MoveAndChangeStep langkah, int nomorLangkah, int totalLangkah, int sisaKesempatan, int comboSaatIni);
        void TampilkanMantraBenar(string kalimatBaru, int comboSaatIni);
        void TampilkanCobaLagi(int sisaKesempatan);
        void TampilkanPenyelamatanOliver(string kalimatStabil, string tipsOliverId);
        void TampilkanDuelSelesai(int langkahBenarMandiri, int totalLangkah, int maxCombo);
    }
}
