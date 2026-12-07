using System;
using System.Collections.Generic;
using TenseQuest.Model;

namespace TenseQuest.Presenter
{
    // Logika layar Peta Waktu: status dunia dari progres kristal, dan pilihan dunia.
    // Dunia terkunci hanya menampilkan teaser; perpindahan scene tetap lewat AlurGamePresenter.
    public class PetaWaktuPresenter
    {
        private readonly IPetaWaktuView view;
        private readonly AlurGamePresenter alur;
        private readonly IReadOnlyList<DuniaData> dunia;
        private readonly Func<IReadOnlyCollection<string>> kristal;
        private List<DuniaPetaInfo> peta = new List<DuniaPetaInfo>();

        public PetaWaktuPresenter(IPetaWaktuView view, AlurGamePresenter alur, IReadOnlyList<DuniaData> dunia, Func<IReadOnlyCollection<string>> kristal)
        {
            this.view = view ?? throw new ArgumentNullException(nameof(view));
            this.alur = alur ?? throw new ArgumentNullException(nameof(alur));
            this.dunia = dunia ?? throw new ArgumentNullException(nameof(dunia));
            this.kristal = kristal ?? throw new ArgumentNullException(nameof(kristal));
        }

        public IReadOnlyList<DuniaPetaInfo> Peta => peta;

        public void Mulai()
        {
            IReadOnlyCollection<string> punya = kristal();
            alur.SelaraskanKristal(punya);
            peta = PetaWaktuModel.Bangun(dunia, punya);
            view.TampilkanPeta(peta, PetaWaktuModel.HitungKristal(peta), PetaWaktuModel.JumlahSlot);
        }

        public void PilihDunia(string idDunia)
        {
            DuniaPetaInfo info = peta.Find(d => d.IdDunia == idDunia);
            if (info == null)
            {
                return;
            }

            if (info.Status == StatusDunia.Terkunci || info.Status == StatusDunia.MenungguDunia)
            {
                view.TampilkanPesan(info.Pesan);
                return;
            }

            alur.PilihDunia(idDunia);
        }

        // Teks tooltip saat kursor di atas dunia; kosong bila dunia terbuka.
        public string Tooltip(string idDunia)
        {
            DuniaPetaInfo info = peta.Find(d => d.IdDunia == idDunia);
            if (info == null)
            {
                return string.Empty;
            }

            switch (info.Status)
            {
                case StatusDunia.Terkunci:
                case StatusDunia.MenungguDunia:
                    return info.Pesan;
                case StatusDunia.Selesai:
                    return $"{info.NamaKristal} sudah didapat.";
                default:
                    return string.Empty;
            }
        }
    }
}
