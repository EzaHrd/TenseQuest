namespace TenseQuest.Presenter
{
    public interface IMissionView
    {
        void TampilkanPetunjuk(string teks, int terkumpul, int total);
        void TampilkanPesan(string pesan);
        void TampilkanDialog(string namaNpc, string teks, bool bahasaIndonesia);
        void TutupPanel();
        void KunciGerak(bool terkunci);
    }
}
