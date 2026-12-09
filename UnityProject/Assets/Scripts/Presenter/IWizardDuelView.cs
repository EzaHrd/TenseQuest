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

        // Opsional (implementasi bawaan kosong): fase baru dimulai pada duel dua fase.
        void TampilkanFaseBaru(int fase, int jumlahFase)
        {
        }
    }
}
