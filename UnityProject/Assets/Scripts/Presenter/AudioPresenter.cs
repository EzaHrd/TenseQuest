using System;
using TenseQuest.Model;

namespace TenseQuest.Presenter
{
    // Mengatur musik, SFX, volume per kelompok, dan penyimpanannya.
    public class AudioPresenter
    {
        public const float DurasiCrossfade = 1f;

        private readonly IAudioView view;
        private readonly PengaturanAudioModel model;
        private int panelTerbuka;

        public JenisMusik MusikSaatIni { get; private set; } = JenisMusik.Tidak;

        public AudioPresenter(IAudioView view, PengaturanAudioModel model)
        {
            this.view = view ?? throw new ArgumentNullException(nameof(view));
            this.model = model ?? throw new ArgumentNullException(nameof(model));
        }

        public PengaturanAudioModel Pengaturan => model;

        // Memuat volume tersimpan lalu menerapkannya ke semua kelompok.
        public void Mulai()
        {
            model.Muat(view.Baca());
            foreach (KelompokAudio k in Enum.GetValues(typeof(KelompokAudio)))
            {
                TerapkanKelompok(k);
            }
        }

        public void Sfx(JenisSfx sfx) => view.PutarSfx(sfx);

        // Musik yang sama tidak diputar ulang.
        public void Musik(JenisMusik musik)
        {
            if (musik == MusikSaatIni)
            {
                return;
            }

            MusikSaatIni = musik;
            view.PutarMusik(musik, DurasiCrossfade);
        }

        public void AturVolume(KelompokAudio kelompok, float nilai)
        {
            model.Atur(kelompok, nilai);
            TerapkanKelompok(kelompok);
        }

        public void SimpanPengaturan() => view.Simpan(model.Serialisasi());

        // Dipanggil tiap panel dibuka/ditutup; musik direndahkan selama ada panel terbuka.
        public void PanelDibuka()
        {
            panelTerbuka++;
            if (panelTerbuka == 1)
            {
                view.AturDucking(true);
            }

            Sfx(JenisSfx.PanelBuka);
        }

        public void PanelDitutup()
        {
            if (panelTerbuka == 0)
            {
                return;
            }

            panelTerbuka--;
            if (panelTerbuka == 0)
            {
                view.AturDucking(false);
            }

            Sfx(JenisSfx.PanelTutup);
        }

        private void TerapkanKelompok(KelompokAudio kelompok)
        {
            view.TerapkanVolume(kelompok, PengaturanAudioModel.KeDesibel(model.Volume(kelompok)));
        }
    }
}
