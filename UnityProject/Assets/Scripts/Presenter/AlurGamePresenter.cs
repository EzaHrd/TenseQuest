using System;
using System.Collections.Generic;
using TenseQuest.Model;

namespace TenseQuest.Presenter
{
    // Satu-satunya tempat aturan perpindahan scene. View hanya memuat scene yang diminta presenter.
    // Alur Kampanye: Menu -> Peta Waktu -> Dunia -> Peta Waktu -> ... -> Ending.
    // Alur Expo: Menu -> Intro -> Present -> Past -> Ending (tanpa Peta Waktu).
    public class AlurGamePresenter
    {
        public const string DuniaPresent = "PRESENT";
        public const string DuniaPast = "PAST";
        public const string PesanDuniaTerkunci = "Lini waktu ini belum stabil.";
        public const string PesanDuniaBelumTerbuka = "Selesaikan dunia sebelumnya dulu.";

        private readonly IAlurGameView view;
        private readonly AlurGameModel model;
        private readonly IReadOnlyList<DuniaData> dunia;

        public AlurGamePresenter(IAlurGameView view, AlurGameModel model, IReadOnlyList<DuniaData> dunia)
        {
            this.view = view ?? throw new ArgumentNullException(nameof(view));
            this.model = model ?? throw new ArgumentNullException(nameof(model));
            this.dunia = dunia ?? throw new ArgumentNullException(nameof(dunia));
        }

        public AlurGameModel Model => model;

        // Dipanggil sesudah mode dipilih dan sebelum scene berpindah: View menyiapkan progres/save sesuai AturanMode.
        public event Action<ModePermainan> ModeDipilih;

        // Dipanggil sekali oleh scene Boot setelah konten dimuat.
        public void BootSelesai()
        {
            if (model.SceneSaatIni != TujuanScene.Boot)
            {
                return;
            }

            Pindah(TujuanScene.MenuUtama);
        }

        public void PilihMode(ModePermainan mode)
        {
            if (model.SceneSaatIni != TujuanScene.MenuUtama || mode == ModePermainan.Belum)
            {
                return;
            }

            model.Mode = mode;
            model.DuniaAktif = null;
            model.DuniaSelesai.Clear();
            model.PreTestSelesai = false;
            ModeDipilih?.Invoke(mode);

            // Kampanye: Pre-Test (di scene Intro) dulu, kecuali sudah dikerjakan pada save yang dilanjutkan.
            bool keIntro = mode == ModePermainan.Expo || (AturanMode.PakaiPreDanPostTest(mode) && !model.PreTestSelesai);
            Pindah(keIntro ? TujuanScene.Intro : TujuanScene.PetaWaktu);
        }

        // Pre-Test Kampanye selesai: lanjut ke Peta Waktu.
        public void KalibrasiSelesai()
        {
            if (model.SceneSaatIni != TujuanScene.Intro || !AturanMode.PakaiPreDanPostTest(model.Mode))
            {
                return;
            }

            model.PreTestSelesai = true;
            Pindah(TujuanScene.PetaWaktu);
        }

        // Intro Expo selesai atau dilewati: langsung ke dunia pertama.
        public void IntroSelesai()
        {
            if (model.SceneSaatIni != TujuanScene.Intro || model.Mode != ModePermainan.Expo)
            {
                return;
            }

            MasukDunia(DuniaPresent);
        }

        // Dari Peta Waktu (Kampanye). Dunia terkunci atau yang belum waktunya hanya memberi pesan.
        public void PilihDunia(string idDunia)
        {
            if (model.SceneSaatIni != TujuanScene.PetaWaktu || model.Mode != ModePermainan.Kampanye)
            {
                return;
            }

            DuniaData data = Cari(idDunia);
            if (data == null || !data.BisaDimainkan || PetaWaktuModel.TerkunciPermanenKah(idDunia))
            {
                view.TampilkanPesan(data != null && !string.IsNullOrEmpty(data.PesanTerkunci) ? data.PesanTerkunci : PesanDuniaTerkunci);
                return;
            }

            // Past baru terbuka setelah Present selesai.
            if (idDunia == DuniaPast && !model.DuniaSelesai.Contains(DuniaPresent))
            {
                view.TampilkanPesan(PesanDuniaBelumTerbuka);
                return;
            }

            MasukDunia(idDunia);
        }

        // Dunia yang kristalnya sudah didapat (mis. dari save) dianggap selesai, sehingga dunia berikutnya terbuka.
        public void SelaraskanKristal(IEnumerable<string> kristal)
        {
            if (kristal == null)
            {
                return;
            }

            foreach (string id in kristal)
            {
                if (!string.IsNullOrEmpty(id) && !model.DuniaSelesai.Contains(id))
                {
                    model.DuniaSelesai.Add(id);
                }
            }
        }

        // Boss dunia dikalahkan: Kampanye kembali ke Peta Waktu, Expo lanjut ke dunia berikut atau Ending.
        public void DuniaSelesai()
        {
            if (!SedangDiDunia() || model.DuniaAktif == null)
            {
                return;
            }

            if (!model.DuniaSelesai.Contains(model.DuniaAktif))
            {
                model.DuniaSelesai.Add(model.DuniaAktif);
            }

            string selesai = model.DuniaAktif;
            model.DuniaAktif = null;
            if (model.Mode == ModePermainan.Expo)
            {
                if (selesai == DuniaPresent)
                {
                    MasukDunia(DuniaPast);
                }
                else
                {
                    Pindah(TujuanScene.Ending);
                }

                return;
            }

            bool semuaSelesai = model.DuniaSelesai.Contains(DuniaPresent) && model.DuniaSelesai.Contains(DuniaPast);
            Pindah(semuaSelesai ? TujuanScene.Ending : TujuanScene.PetaWaktu);
        }

        // Kembali ke Peta Waktu tanpa menyelesaikan dunia (hanya Kampanye).
        public void KembaliKePeta()
        {
            if (!SedangDiDunia() || model.Mode != ModePermainan.Kampanye)
            {
                return;
            }

            model.DuniaAktif = null;
            Pindah(TujuanScene.PetaWaktu);
        }

        // Tombol F5 di booth: bersihkan semua state dan kembali ke menu dari mana pun (kecuali Boot).
        public void ResetCepat()
        {
            if (model.SceneSaatIni == TujuanScene.Boot)
            {
                return;
            }

            model.Mode = ModePermainan.Belum;
            model.DuniaAktif = null;
            model.DuniaSelesai.Clear();
            Pindah(TujuanScene.MenuUtama);
        }

        public void KeMenuDariEnding()
        {
            if (model.SceneSaatIni == TujuanScene.Ending)
            {
                ResetCepat();
            }
        }

        private bool SedangDiDunia() =>
            model.SceneSaatIni == TujuanScene.DuniaPresent || model.SceneSaatIni == TujuanScene.DuniaPast;

        private DuniaData Cari(string id)
        {
            foreach (DuniaData d in dunia)
            {
                if (d.IdDunia == id)
                {
                    return d;
                }
            }

            return null;
        }

        private void MasukDunia(string idDunia)
        {
            model.DuniaAktif = idDunia;
            Pindah(idDunia == DuniaPast ? TujuanScene.DuniaPast : TujuanScene.DuniaPresent);
        }

        private void Pindah(TujuanScene tujuan)
        {
            model.SceneSaatIni = tujuan;
            view.PindahKe(tujuan);
        }
    }
}
