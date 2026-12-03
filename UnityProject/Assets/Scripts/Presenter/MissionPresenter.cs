using System;
using TenseQuest.Model;

namespace TenseQuest.Presenter
{
    // Aturan misi: 2 petunjuk -> dialog NPC [EN/ID] -> kartu Chronos Tuner -> 3 soal kontekstual -> selesai.
    public class MissionPresenter
    {
        public const string PesanPetunjukBelumLengkap = "Periksa 2 petunjuk dulu.";
        public const int JumlahSoal = 3;

        private readonly IMissionView view;
        private readonly MissionModel model;
        private readonly Random acak;

        public MissionPresenter(IMissionView view, MissionModel model, Random acak = null)
        {
            this.view = view ?? throw new ArgumentNullException(nameof(view));
            this.model = model ?? throw new ArgumentNullException(nameof(model));
            this.acak = acak ?? new Random();
        }

        public bool PanelTerbuka => model.PanelAktif != PanelMisi.TidakAda;
        public bool MisiSelesai => model.MisiSelesai;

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
            if (model.PanelAktif != PanelMisi.Kartu || model.DaftarSoal.Count == 0)
            {
                return;
            }

            model.PanelAktif = PanelMisi.Soal;
            BukaSoal(0);
        }

        public void MintaBantuan()
        {
            if (model.PanelAktif != PanelMisi.Soal || model.SoalAktif == null)
            {
                return;
            }

            model.BantuanTerbuka = true;
            view.TampilkanBantuan(model.SoalAktif.BantuanId);
        }

        public void PilihOpsi(int indeksOpsi)
        {
            SoalData soal = model.SoalAktif;
            if (model.PanelAktif != PanelMisi.Soal || soal == null || soal.Tipe != TipeSoal.PilihanGanda)
            {
                return;
            }

            if (indeksOpsi < 0 || indeksOpsi >= model.OpsiAktif.Length)
            {
                throw new ArgumentOutOfRangeException(nameof(indeksOpsi));
            }

            string pilihan = model.OpsiAktif[indeksOpsi];
            PeriksaJawaban(pilihan, soal);
        }

        public void KlikKepinganKata(int indeksOpsi)
        {
            SoalData soal = model.SoalAktif;
            if (model.PanelAktif != PanelMisi.Soal || soal == null || soal.Tipe != TipeSoal.SusunKata)
            {
                return;
            }

            if (indeksOpsi < 0 || indeksOpsi >= model.OpsiAktif.Length)
            {
                throw new ArgumentOutOfRangeException(nameof(indeksOpsi));
            }

            int posisiSlot = model.IndeksSlotTerpilih.IndexOf(indeksOpsi);
            if (posisiSlot >= 0)
            {
                model.IndeksSlotTerpilih.RemoveAt(posisiSlot);
            }
            else
            {
                model.IndeksSlotTerpilih.Add(indeksOpsi);
            }

            view.PerbaruiSusunKata(model.OpsiAktif, model.IndeksSlotTerpilih);
        }

        public void LepasSlotKata(int indeksSlot)
        {
            SoalData soal = model.SoalAktif;
            if (model.PanelAktif != PanelMisi.Soal || soal == null || soal.Tipe != TipeSoal.SusunKata)
            {
                return;
            }

            if (indeksSlot < 0 || indeksSlot >= model.IndeksSlotTerpilih.Count)
            {
                throw new ArgumentOutOfRangeException(nameof(indeksSlot));
            }

            model.IndeksSlotTerpilih.RemoveAt(indeksSlot);
            view.PerbaruiSusunKata(model.OpsiAktif, model.IndeksSlotTerpilih);
        }

        public void ResetSusunKata()
        {
            SoalData soal = model.SoalAktif;
            if (model.PanelAktif != PanelMisi.Soal || soal == null || soal.Tipe != TipeSoal.SusunKata)
            {
                return;
            }

            model.IndeksSlotTerpilih.Clear();
            view.PerbaruiSusunKata(model.OpsiAktif, model.IndeksSlotTerpilih);
        }

        public void KirimSusunKata()
        {
            SoalData soal = model.SoalAktif;
            if (model.PanelAktif != PanelMisi.Soal || soal == null || soal.Tipe != TipeSoal.SusunKata)
            {
                return;
            }

            var susunan = new string[model.IndeksSlotTerpilih.Count];
            for (int i = 0; i < model.IndeksSlotTerpilih.Count; i++)
            {
                susunan[i] = model.OpsiAktif[model.IndeksSlotTerpilih[i]];
            }

            string kalimatJawaban = string.Join(" ", susunan);
            PeriksaJawaban(kalimatJawaban, soal);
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

        private void BukaSoal(int indeks)
        {
            model.IndeksSoalAktif = indeks;
            model.BantuanTerbuka = false;
            model.UmpanBalikSalah = null;
            model.IndeksSlotTerpilih.Clear();

            SoalData soal = model.SoalAktif;
            model.OpsiAktif = AcakSalinan(soal.OpsiAtauToken);
            view.TampilkanSoal(soal, indeks + 1, model.DaftarSoal.Count, model.OpsiAktif);
        }

        private void PeriksaJawaban(string jawabanPemain, SoalData soal)
        {
            if (string.Equals(jawabanPemain, soal.JawabanBenar, StringComparison.Ordinal))
            {
                model.UmpanBalikSalah = null;
                int indeksBerikut = model.IndeksSoalAktif + 1;
                if (indeksBerikut < model.DaftarSoal.Count)
                {
                    BukaSoal(indeksBerikut);
                    return;
                }

                model.MisiSelesai = true;
                model.PanelAktif = PanelMisi.Selesai;
                view.TampilkanMisiSelesai(model.Misi);
                return;
            }

            model.UmpanBalikSalah = soal.PenjelasanId;
            view.TampilkanUmpanBalikSalah(soal.PenjelasanId);
        }

        private string[] AcakSalinan(string[] sumber)
        {
            if (sumber == null || sumber.Length == 0)
            {
                return Array.Empty<string>();
            }

            var salinan = new string[sumber.Length];
            Array.Copy(sumber, salinan, sumber.Length);
            for (int i = salinan.Length - 1; i > 0; i--)
            {
                int j = acak.Next(i + 1);
                string sementara = salinan[i];
                salinan[i] = salinan[j];
                salinan[j] = sementara;
            }

            return salinan;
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
