using System;
using System.Collections.Generic;
using TenseQuest.Model;

namespace TenseQuest.Presenter
{
    // Aturan awal misi: 2 petunjuk, lalu dialog NPC, lalu kartu Chronos Tuner, lalu soal.
    public class MissionPresenter
    {
        public const string PesanPetunjukBelumLengkap = "Periksa 2 petunjuk dulu.";
        public const string PesanSoalKosong = "Soal belum tersedia.";
        public const string PesanMisiSudahSelesai = "Anomali di zona ini sudah distabilkan.";

        private readonly IMissionView view;

        private readonly MissionModel model;
        private readonly Random acak;
        private readonly ProgresDuniaModel progres;

        // Dipanggil sekali saat soal terakhir dijawab benar.
        public event Action MisiSelesai;

        // Dipicu tiap soal terjawab benar; argumen = benar pada percobaan pertama (untuk XP dan rank).
        public event Action<bool> SoalBenar;
        private bool salahDiSoalIni;

        public Func<bool> BahasaBawaanIndonesia { get; set; }

        public MissionPresenter(IMissionView view, MissionModel model, Random acak = null, ProgresDuniaModel progres = null)
        {
            this.view = view ?? throw new ArgumentNullException(nameof(view));
            this.model = model ?? throw new ArgumentNullException(nameof(model));
            this.acak = acak ?? new Random();
            this.progres = progres ?? new ProgresDuniaModel();
        }

        public ProgresDuniaModel Progres => progres;

        // Memberi tahu View keadaan awal (mis. HUD Timeline Stability).
        public void Mulai()
        {
            view.PerbaruiStability(progres.Stability);
        }

        public int NomorSoalAktif => model.IndeksSoal + 1;
        private SoalData SoalAktif => model.Soal[model.IndeksSoal];
        private bool SedangMenjawab => model.PanelAktif == PanelMisi.Soal;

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

            // Misi yang sudah dijawab tuntas tidak diulang; satu-satunya sumber status adalah ProgresDuniaModel.
            if (progres.MisiSudahSelesai(model.Misi.IdMisi))
            {
                Buka(PanelMisi.Pesan);
                view.TampilkanPesan(PesanMisiSudahSelesai);
                return;
            }

            Buka(PanelMisi.Dialog);
            // Bahasa dialog awal mengikuti pengaturan pemain (bawaan: Inggris bila tidak ada pengaturan).
            model.BahasaIndonesia = BahasaBawaanIndonesia != null && BahasaBawaanIndonesia();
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

            if (model.Soal.Count == 0)
            {
                model.PanelAktif = PanelMisi.Pesan;
                view.TampilkanPesan(PesanSoalKosong);
                return;
            }

            model.PanelAktif = PanelMisi.Soal;
            model.IndeksSoal = 0;
            MulaiSoalAktif();
        }

        // Pilihan ganda: memilih opsi langsung menjawab.
        public void PilihOpsi(int indeks)
        {
            if (!SedangMenjawab || SoalAktif.Tipe != TipeSoal.PilihanGanda)
            {
                return;
            }

            if (indeks < 0 || indeks >= model.OpsiTampil.Length)
            {
                throw new ArgumentOutOfRangeException(nameof(indeks));
            }

            NilaiJawaban(model.OpsiTampil[indeks] == SoalAktif.JawabanBenar);
        }

        // Susun kata: memindahkan kepingan (indeks di daftar acak) ke slot berikutnya.
        public void TaruhKeping(int indeksKeping)
        {
            if (!SedangMenjawab || SoalAktif.Tipe != TipeSoal.SusunKata)
            {
                return;
            }

            if (indeksKeping < 0 || indeksKeping >= model.OpsiTampil.Length)
            {
                throw new ArgumentOutOfRangeException(nameof(indeksKeping));
            }

            if (model.KepingDiSlot.Contains(indeksKeping))
            {
                return;
            }

            model.KepingDiSlot.Add(indeksKeping);
            view.PerbaruiSlot(model.OpsiTampil, model.KepingDiSlot);
        }

        // Mengeluarkan kepingan dari slot (posisi slot, mulai 0); kepingan setelahnya bergeser maju.
        public void AmbilKeping(int posisiSlot)
        {
            if (!SedangMenjawab || SoalAktif.Tipe != TipeSoal.SusunKata)
            {
                return;
            }

            if (posisiSlot < 0 || posisiSlot >= model.KepingDiSlot.Count)
            {
                return;
            }

            model.KepingDiSlot.RemoveAt(posisiSlot);
            view.PerbaruiSlot(model.OpsiTampil, model.KepingDiSlot);
        }

        public void KirimJawaban()
        {
            if (!SedangMenjawab || SoalAktif.Tipe != TipeSoal.SusunKata || model.KepingDiSlot.Count == 0)
            {
                return;
            }

            // Dicocokkan per kepingan lalu disambung spasi; satu kepingan boleh berisi beberapa kata.
            var susunan = new List<string>();
            foreach (int indeks in model.KepingDiSlot)
            {
                susunan.Add(model.OpsiTampil[indeks]);
            }

            NilaiJawaban(string.Join(" ", susunan) == SoalAktif.JawabanBenar);
        }

        // Bantuan tanpa penalti dan tidak mengubah susunan opsi.
        public void BukaBantuan()
        {
            if (!SedangMenjawab)
            {
                return;
            }

            model.BantuanTerbuka = true;
            view.TampilkanBantuan(SoalAktif.BantuanId);
        }

        public void TutupBantuan()
        {
            if (!SedangMenjawab || !model.BantuanTerbuka)
            {
                return;
            }

            model.BantuanTerbuka = false;
            view.SembunyikanBantuan();
        }

        private void NilaiJawaban(bool benar)
        {
            if (!benar)
            {
                salahDiSoalIni = true;
                // Soal yang sama diulang: opsi tidak diacak ulang, tidak ada nyawa, tidak kembali ke soal 1.
                model.KepingDiSlot.Clear();
                view.TampilkanUmpanBalikSalah(SoalAktif.PenjelasanId);
                if (SoalAktif.Tipe == TipeSoal.SusunKata)
                {
                    view.PerbaruiSlot(model.OpsiTampil, model.KepingDiSlot);
                }

                return;
            }

            SoalBenar?.Invoke(!salahDiSoalIni);

            if (model.IndeksSoal + 1 >= model.Soal.Count)
            {
                model.PanelAktif = PanelMisi.Selesai;

                // Stability +25% dan kartu Codex hanya dihitung sekali per misi.
                progres.CatatMisiSelesai(model.Misi);
                view.PerbaruiStability(progres.Stability);
                view.TampilkanMisiSelesai(progres.Stability, model.Misi.JudulKartu);
                MisiSelesai?.Invoke();
                return;
            }

            model.IndeksSoal++;
            MulaiSoalAktif();
        }

        private void MulaiSoalAktif()
        {
            SoalData soal = SoalAktif;
            model.KepingDiSlot.Clear();
            model.BantuanTerbuka = false;
            salahDiSoalIni = false;
            model.OpsiTampil = Acak(soal.OpsiAtauToken);

            int total = model.Soal.Count;
            if (soal.Tipe == TipeSoal.PilihanGanda)
            {
                view.TampilkanSoalPilihanGanda(NomorSoalAktif, total, soal.KalimatSoal, model.OpsiTampil);
            }
            else
            {
                view.TampilkanSoalSusunKata(NomorSoalAktif, total, soal.KalimatSoal, model.OpsiTampil);
            }
        }

        // Fisher-Yates pada salinan.
        private string[] Acak(string[] asal)
        {
            var hasil = (string[])asal.Clone();
            for (int i = hasil.Length - 1; i > 0; i--)
            {
                int j = acak.Next(i + 1);
                (hasil[i], hasil[j]) = (hasil[j], hasil[i]);
            }

            return hasil;
        }

        public void Tutup()
        {
            // Selama soal berjalan panel tidak boleh ditutup: menutup lalu membuka lagi akan mengulang dari soal 1.
            if (!PanelTerbuka || SedangMenjawab)
            {
                return;
            }

            bool barusanSelesai = model.PanelAktif == PanelMisi.Selesai;
            model.PanelAktif = PanelMisi.TidakAda;
            view.TutupPanel();
            view.KunciGerak(false);

            // Perubahan rusak -> pulih baru terlihat setelah panel ditutup.
            if (barusanSelesai)
            {
                view.PulihkanZona(model.Misi.JudulKartu);
            }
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
