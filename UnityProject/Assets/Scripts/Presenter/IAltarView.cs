namespace TenseQuest.Presenter
{
    // Tampilan Altar Kristal: pesan singkat dan panel duel (isi duel lewat IWizardDuelView).
    public interface IAltarView
    {
        void KunciGerak(bool terkunci);
        void TampilkanPesanAltar(string pesan);
        void BukaPanelDuel();
        void TutupPanel();
    }
}
