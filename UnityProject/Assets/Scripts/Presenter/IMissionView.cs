using System.Collections.Generic;
using TenseQuest.Model;

namespace TenseQuest.Presenter
{
    public interface IMissionView
    {
        void TampilkanPetunjuk(string teks, int terkumpul, int total);
        void TampilkanPesan(string pesan);
        void TampilkanDialog(string namaNpc, string teks, bool bahasaIndonesia);
        void TampilkanKartu(MisiData misi);
        void TampilkanSoal(SoalData soal, int nomor, int total, IReadOnlyList<string> opsiTampil);
        void PerbaruiSusunKata(IReadOnlyList<string> opsiTampil, IReadOnlyList<int> indeksTerpilih);
        void TampilkanBantuan(string teksBantuan);
        void TampilkanUmpanBalikSalah(string penjelasanId);
        void TampilkanMisiSelesai(MisiData misi);
        void TutupPanel();
        void KunciGerak(bool terkunci);
    }
}
