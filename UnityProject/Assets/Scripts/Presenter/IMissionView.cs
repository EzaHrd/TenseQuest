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
        void TutupPanel();
        void KunciGerak(bool terkunci);

        // Soal baru (menghapus umpan balik dan bantuan sebelumnya).
        void TampilkanSoalPilihanGanda(int nomor, int total, string kalimat, string[] opsi);
        void TampilkanSoalSusunKata(int nomor, int total, string kalimat, string[] keping);

        // Slot susun kata berubah: kepingan yang sudah di slot (urut), sisanya tetap di daftar.
        void PerbaruiSlot(string[] keping, IReadOnlyList<int> kepingDiSlot);
        void TampilkanUmpanBalikSalah(string penjelasan);
        void TampilkanBantuan(string bantuan);
        void SembunyikanBantuan();

        // Soal terakhir benar: tampilkan hasil (Stability baru dan kartu Codex yang terbuka). Zona belum berubah.
        void TampilkanMisiSelesai(int stabilityBaru, string namaKartuCodex);

        void PerbaruiStability(int persen);

        // Dipanggil setelah panel hasil ditutup: efek rusak -> pulih dan pemberitahuan kartu Codex.
        void PulihkanZona(string namaKartuCodex);
    }
}
