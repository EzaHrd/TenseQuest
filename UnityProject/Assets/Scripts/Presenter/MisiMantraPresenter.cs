using System;
using System.Collections.Generic;
using TenseQuest.Model;

namespace TenseQuest.Presenter
{
    public interface IMisiMantraView
    {
        void TampilkanDialog(MisiData misi, bool sudahPulih);
        void TampilkanPetunjuk(int nomor, string teks);
        void TampilkanKristal(string kata, int terkumpul, int total);
        void TampilkanPesan(string teks);
        void BukaPapan(MisiData misi, MantraData mantra, int nomor, int total);
        void TampilkanHasil(HasilMantra hasil, int percobaan);
        void TampilkanBantuan(string teks);
        void MisiPulih(MisiData misi);
        void SegarkanTujuan();
    }

    // Aturan satu misi anomali. Urutan petunjuk, dialog, dan kristal bebas; papan mantra terbuka setelah semuanya lengkap.
    // Tidak ada nyawa dan tidak ada pengulangan dari awal.
    public class MisiMantraPresenter
    {
        private readonly IMisiMantraView view;

        public MisiMantraPresenter(IMisiMantraView view, MisiMantraModel model)
        {
            this.view = view ?? throw new ArgumentNullException(nameof(view));
            Model = model ?? throw new ArgumentNullException(nameof(model));
        }

        public MisiMantraModel Model { get; }

        // Dipicu tiap mantra berhasil, untuk XP dan rapor.
        public event Action<CatatanLatihan> MantraBerhasil;
        public event Action<MisiData> Pulih;

        public void Bicara()
        {
            view.TampilkanDialog(Model.Misi, Model.Selesai);
            if (!Model.SudahBicara)
            {
                Model.SudahBicara = true;
                view.SegarkanTujuan();
            }
        }

        public void PeriksaPetunjuk(int i)
        {
            if (i < 0 || i >= MisiMantraModel.JumlahPetunjuk) return;
            view.TampilkanPetunjuk(i + 1, i == 0 ? Model.Misi.Petunjuk1 : Model.Misi.Petunjuk2);
            if (Model.TandaiPetunjuk(i)) view.SegarkanTujuan();
        }

        public void AmbilKristal(int i)
        {
            if (!Model.TandaiKristal(i)) return;
            view.TampilkanKristal(Model.KataKristal(i), Model.KristalDitemukan, MisiMantraModel.JumlahKristal);
            view.SegarkanTujuan();
        }

        public void PeriksaAnomali()
        {
            if (Model.Selesai)
            {
                view.TampilkanPesan("Waktu di sini sudah pulih.");
                return;
            }

            if (!Model.SiapMerapal)
            {
                view.TampilkanPesan(AlasanBelumSiap());
                return;
            }

            BukaPapan();
        }

        public string AlasanBelumSiap()
        {
            if (!Model.SudahBicara) return $"Bicara dulu dengan {Model.Misi.Npc}.";
            if (Model.PetunjukDitemukan < MisiMantraModel.JumlahPetunjuk)
                return $"Cari petunjuk di sekitar sini ({Model.PetunjukDitemukan}/{MisiMantraModel.JumlahPetunjuk}).";
            return $"Kumpulkan kristal kata ({Model.KristalDitemukan}/{MisiMantraModel.JumlahKristal}).";
        }

        public void MintaBantuan()
        {
            if (Model.MantraAktif == null) return;
            Model.BantuanDipakai = true;
            view.TampilkanBantuan(Model.MantraAktif.BantuanId);
        }

        public HasilMantra Rapal(IReadOnlyList<string> token)
        {
            MantraData mantra = Model.MantraAktif;
            if (mantra == null || !Model.SiapMerapal) return null;

            HasilMantra hasil = PenilaiMantra.Nilai(mantra, Model.Misi.Tense, token);
            view.TampilkanHasil(hasil, Model.PercobaanSaatIni);
            if (hasil.Jenis != JenisHasil.Tepat)
            {
                Model.PercobaanSaatIni++;
                return hasil;
            }

            MantraBerhasil?.Invoke(new CatatanLatihan
            {
                Tense = Model.Misi.Tense, Pola = mantra.Pola, Percobaan = Model.PercobaanSaatIni, PakaiBantuan = Model.BantuanDipakai
            });
            Model.IndeksMantra++;
            Model.PercobaanSaatIni = 1;
            Model.BantuanDipakai = false;
            return hasil;
        }

        // Dipanggil View setelah pemain selesai membaca hasil yang tepat.
        public void Lanjut()
        {
            if (Model.Selesai) return;
            if (Model.IndeksMantra < Model.Mantra.Count)
            {
                BukaPapan();
                return;
            }

            Model.Selesai = true;
            view.MisiPulih(Model.Misi);
            Pulih?.Invoke(Model.Misi);
            view.SegarkanTujuan();
        }

        // Misi yang sudah selesai pada save.
        public void PulihkanDariSave()
        {
            Model.SudahBicara = true;
            Model.Selesai = true;
            Model.IndeksMantra = Model.Mantra.Count;
        }

        private void BukaPapan() =>
            view.BukaPapan(Model.Misi, Model.MantraAktif, Model.IndeksMantra + 1, Model.Mantra.Count);
    }
}
