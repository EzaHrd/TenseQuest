namespace TenseQuest.Presenter
{
    public interface IKalibrasiView
    {
        // nomor 1-based, pilihan = 4 teks.
        void TampilkanSoal(int nomor, int total, bool postTest, string kalimat, string[] pilihan);

        // Dipanggil sesudah semua soal dijawab. Tidak membocorkan kunci jawaban.
        void TampilkanSelesai(bool postTest, int skor, int total);
    }
}
