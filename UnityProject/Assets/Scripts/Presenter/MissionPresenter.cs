using System;
using TenseQuest.Model;

namespace TenseQuest.Presenter
{
    // Aturan awal misi: 2 petunjuk, lalu dialog NPC, lalu kartu Chronos Tuner, lalu soal.
    public class MissionPresenter
    {
        public const string PesanPetunjukBelumLengkap = "Periksa 2 petunjuk dulu.";
        public const int JumlahSoal = 3;

        private readonly IMissionView view;
        private readonly MissionModel model;

        public MissionPresenter(IMissionView view, MissionModel model)
        {
            this.view = view ?? throw new ArgumentNullException(nameof(view));
            this.model = model ?? throw new ArgumentNullException(nameof(model));
        }

        public bool PanelTerbuka => model.PanelAktif != PanelMisi.TidakAda;

        public int PetunjukTerkumpul
        {
            get
            {
                int jumlah = 0;
                foreach (bool sudah in model.PetunjukDiperiksa)
                {
                    if (sudah)
                    {
                        jumlah++;
                    }
                }

                return jumlah;
            }
        }

        private bool PetunjukLengkap => PetunjukTerkumpul == model.PetunjukDiperiksa.Length;

        // indeks 0 = petunjuk_1, 1 = petunjuk_2
        public void PeriksaPetunjuk(int indeks)
        {
            if (indeks < 0 || indeks >= model.PetunjukDiperiksa.Length)
            {
                throw new ArgumentOutOfRangeException(nameof(indeks));
            }

            if (PanelTerbuka)
            {
                return;
            }

            model.PetunjukDiperiksa[indeks] = true;
            Buka(PanelMisi.Petunjuk);
            string teks = indeks == 0 ? model.Misi.Petunjuk1 : model.Misi.Petunjuk2;
            view.TampilkanPetunjuk(teks, PetunjukTerkumpul, model.PetunjukDiperiksa.Length);
        }

        public void BicaraDenganNpc()
        {
            if (PanelTerbuka)
            {
                return;
            }

            if (!PetunjukLengkap)
            {
                Buka(PanelMisi.Pesan);
                view.TampilkanPesan(PesanPetunjukBelumLengkap);
                return;
            }

            Buka(PanelMisi.Dialog);
            model.BahasaIndonesia = false;
            TampilkanDialog();
        }

        public void GantiBahasa()
        {
            if (model.PanelAktif != PanelMisi.Dialog)
            {
                return;
            }

            model.BahasaIndonesia = !model.BahasaIndonesia;
            TampilkanDialog();
        }

        public void LanjutDariDialog()
        {
            if (model.PanelAktif != PanelMisi.Dialog)
            {
                return;
            }

            // Gerak tetap terkunci selama kartu terbuka.
            model.PanelAktif = PanelMisi.Kartu;
            view.TampilkanKartu(model.Misi);
        }

        public void MulaiStabilisasi()
        {
            if (model.PanelAktif != PanelMisi.Kartu)
            {
                return;
            }

            model.PanelAktif = PanelMisi.Soal;
            view.TampilkanSoalSementara(1, JumlahSoal);
        }

        public void Tutup()
        {
            if (!PanelTerbuka)
            {
                return;
            }

            model.PanelAktif = PanelMisi.TidakAda;
            view.TutupPanel();
            view.KunciGerak(false);
        }

        private void Buka(PanelMisi panel)
        {
            model.PanelAktif = panel;
            view.KunciGerak(true);
        }

        private void TampilkanDialog()
        {
            string teks = model.BahasaIndonesia ? model.Misi.DialogId : model.Misi.DialogEn;
            view.TampilkanDialog(model.Misi.Npc, teks, model.BahasaIndonesia);
        }
    }
}
