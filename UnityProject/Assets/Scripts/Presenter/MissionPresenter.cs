using System;
using System.Collections.Generic;
using TenseQuest.Model;

namespace TenseQuest.Presenter
{
    // Aturan misi: 2 petunjuk -> dialog NPC [EN/ID] -> kartu Chronos Tuner -> 3 soal -> pemulihan zona (+25% & Codex).
    public class MissionPresenter
    {
        public const string PesanPetunjukBelumLengkap = "Periksa 2 petunjuk dulu.";
        public const string PesanCodexBelumTerbuka = "Belum ada kartu Chronos Codex yang terbuka. Pulihkan zona anomali terlebih dahulu.";
        public const int JumlahSoal = 3;

        private readonly IMissionView view;
        private readonly MissionModel model;
        private readonly Random acak;
        private readonly WorldProgressModel progres;

        public MissionPresenter(
            IMissionView view,
            MissionModel model,
            Random acak = null,
            WorldProgressModel progres = null)
        {
            this.view = view ?? throw new ArgumentNullException(nameof(view));
            this.model = model ?? throw new ArgumentNullException(nameof(model));
            this.acak = acak ?? new Random();
            this.progres = progres ?? new WorldProgressModel();

            if (this.progres.ApakahMisiPulih(model.Misi.IdMisi))
            {
                model.MisiSelesai = true;
            }
        }

        public bool PanelTerbuka => model.PanelAktif != PanelMisi.TidakAda;
        public bool MisiSelesai => model.MisiSelesai || progres.ApakahMisiPulih(model.Misi.IdMisi);
        public int StabilitasDunia => progres.AmbilStabilitas(KodeDuniaMisi);
        public IReadOnlyList<MisiData> KartuCodexTerbuka => progres.KartuCodexTerbuka;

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

        private string KodeDuniaMisi =>
            string.IsNullOrEmpty(model.Misi.IdDunia) ? "PRESENT" : model.Misi.IdDunia;

        private bool PetunjukLengkap => PetunjukTerkumpul == model.PetunjukDiperiksa.Length;

        public void SinkronkanAwal()
        {
            view.AturVisualZonaPulih(MisiSelesai);
            view.PerbaruiHudProgres(StabilitasDunia, KartuCodexTerbuka.Count);
        }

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

            // Misi yang sudah pulih tidak diulang dan tidak menambah Timeline Stability dua kali.
            if (MisiSelesai)
            {
                Buka(PanelMisi.Selesai);
                view.TampilkanMisiSelesai(model.Misi, StabilitasDunia, baruPulih: false);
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

            model.PanelAktif = PanelMisi.Kartu;
            view.TampilkanKartu(model.Misi);
        }

        public void MulaiStabilisasi()
        {
            if (model.PanelAktif != PanelMisi.Kartu || model.DaftarSoal.Count == 0 || MisiSelesai)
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

        public void ToggleCodex()
        {
            if (model.PanelAktif == PanelMisi.Codex)
            {
                Tutup();
                return;
            }

            if (PanelTerbuka)
            {
                return;
            }

            if (KartuCodexTerbuka.Count == 0)
            {
                Buka(PanelMisi.Pesan);
                view.TampilkanPesan(PesanCodexBelumTerbuka);
                return;
            }

            model.IndeksCodexAktif = KartuCodexTerbuka.Count - 1;
            Buka(PanelMisi.Codex);
            view.TampilkanCodex(KartuCodexTerbuka, model.IndeksCodexAktif);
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

                bool baruPulih = progres.TandaiMisiPulih(model.Misi);
                model.MisiSelesai = true;
                model.PanelAktif = PanelMisi.Selesai;
                view.AturVisualZonaPulih(true);
                view.PerbaruiHudProgres(StabilitasDunia, KartuCodexTerbuka.Count);
                view.TampilkanMisiSelesai(model.Misi, StabilitasDunia, baruPulih);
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
