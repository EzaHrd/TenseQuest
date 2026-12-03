using TenseQuest.Model;

namespace TenseQuest.Presenter
{
    public interface IMissionView
    {
        void TampilkanPetunjuk(string teks, int terkumpul, int total);
        void TampilkanPesan(string pesan);
        void TampilkanDialog(string namaNpc, string teks, bool bahasaIndonesia);
        void TampilkanKartu(MisiData misi);
        void TampilkanSoalSementara(int nomor, int total);
        void TutupPanel();
        void KunciGerak(bool terkunci);
    }
}
