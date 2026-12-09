using System;
using System.Collections.Generic;
using TenseQuest.Model;

namespace TenseQuest.Presenter
{
    // Menjalankan Pre-Test (Chronos Calibration) atau Post-Test (Final Calibration) dan mencatat hasilnya ke progres.
    public class KalibrasiPresenter
    {
        private readonly IKalibrasiView view;
        private readonly IReadOnlyList<KalibrasiData> soal;
        private readonly HasilKalibrasi hasil;
        private SesiKalibrasi sesi;

        public KalibrasiPresenter(IKalibrasiView view, IReadOnlyList<KalibrasiData> soal, HasilKalibrasi hasil)
        {
            this.view = view ?? throw new ArgumentNullException(nameof(view));
            this.soal = soal ?? throw new ArgumentNullException(nameof(soal));
            this.hasil = hasil ?? throw new ArgumentNullException(nameof(hasil));
        }

        public event Action<bool> TesSelesai; // argumen: postTest

        public bool Berjalan => sesi != null && !sesi.Selesai;

        public void Mulai(bool postTest)
        {
            sesi = new SesiKalibrasi(soal, postTest);
            if (sesi.Jumlah == 0)
            {
                Selesaikan();
                return;
            }

            TampilkanAktif();
        }

        public void Jawab(int pilihan)
        {
            if (!Berjalan)
            {
                return;
            }

            string tense = sesi.Aktif.Tense;
            bool? tepat = sesi.Jawab(pilihan);
            if (tepat == null)
            {
                return;
            }

            hasil.Catat(sesi.PostTest, tense, tepat.Value);
            if (sesi.Selesai)
            {
                Selesaikan();
            }
            else
            {
                TampilkanAktif();
            }
        }

        private void TampilkanAktif()
        {
            KalibrasiData s = sesi.Aktif;
            view.TampilkanSoal(sesi.Indeks + 1, sesi.Jumlah, sesi.PostTest, s.KalimatSoal, s.Pilihan);
        }

        private void Selesaikan()
        {
            if (sesi.PostTest) hasil.PostSelesai = true; else hasil.PreSelesai = true;
            view.TampilkanSelesai(sesi.PostTest, sesi.Skor, sesi.Jumlah);
            TesSelesai?.Invoke(sesi.PostTest);
        }
    }
}
