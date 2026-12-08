using System;
using System.Collections.Generic;
using TenseQuest.Model;

namespace TenseQuest.Presenter
{
    // Aturan Altar Kristal: duel boss hanya terbuka bila Timeline Stability cukup,
    // tidak bisa ditutup di tengah duel, dan kristal diberikan sekali setelah duel selesai.
    public class AltarPresenter
    {
        public const string PesanDuelKosong = "Altar belum punya penjaga untuk dunia ini.";
        public const string PesanSudahDapat = "Kristal dunia ini sudah kamu miliki.";

        private enum Panel
        {
            TidakAda,
            Pesan,
            Duel
        }

        private readonly IAltarView view;
        private readonly IWizardDuelView tampilanDuel;
        private readonly ProgresDuniaModel progres;
        private readonly IReadOnlyList<MoveAndChangeStep> langkah;
        private readonly string namaKristal;
        private readonly int ambangStability;

        private Panel panel = Panel.TidakAda;
        private WizardDuelModel modelDuel;
        private WizardDuelPresenter duel;

        public AltarPresenter(
            IAltarView view,
            IWizardDuelView tampilanDuel,
            ProgresDuniaModel progres,
            IReadOnlyList<MoveAndChangeStep> langkah,
            string namaKristal,
            int ambangStability = ProgresDuniaModel.StabilityMaks)
        {
            this.view = view ?? throw new ArgumentNullException(nameof(view));
            this.tampilanDuel = tampilanDuel ?? throw new ArgumentNullException(nameof(tampilanDuel));
            this.progres = progres ?? throw new ArgumentNullException(nameof(progres));
            this.langkah = langkah ?? throw new ArgumentNullException(nameof(langkah));
            this.namaKristal = namaKristal;
            this.ambangStability = ambangStability;
        }

        public event System.Action<bool, int> LangkahDuelBenar;
        public event System.Action KristalDiterima;

        // Dipanggil setelah pemain menutup pesan 'kristal didapat': dunia dianggap tuntas (alur lanjut).
        public event System.Action DuniaTuntas;

        private bool kristalBaru;


        public bool PanelTerbuka => panel != Panel.TidakAda;
        public bool DuelBerjalan => panel == Panel.Duel;

        public static string PesanBelumAktif(int stability, int ambang)
        {
            return $"Altar belum aktif. Stabilkan zona dulu: Timeline Stability {stability}% dari {ambang}%.";
        }

        public static string PesanKristalDidapat(string namaKristal)
        {
            return $"Duel selesai! Kamu mendapatkan {namaKristal}.";
        }

        public void Interaksi()
        {
            if (PanelTerbuka)
            {
                return;
            }

            if (progres.KristalDidapat)
            {
                BukaPesan(PesanSudahDapat);
                return;
            }

            if (langkah.Count == 0)
            {
                BukaPesan(PesanDuelKosong);
                return;
            }

            if (progres.Stability < ambangStability)
            {
                BukaPesan(PesanBelumAktif(progres.Stability, ambangStability));
                return;
            }

            panel = Panel.Duel;
            view.KunciGerak(true);
            view.BukaPanelDuel();
            modelDuel = new WizardDuelModel(langkah);
            duel = new WizardDuelPresenter(tampilanDuel, modelDuel);
            duel.LangkahBenar += (pertama, combo) => LangkahDuelBenar?.Invoke(pertama, combo);
            duel.MulaiDuel();
        }

        // Dipanggil View saat pemain menekan CAST dengan urutan Word Runes yang dipilih.
        public void KirimMantra(IReadOnlyList<string> pilihanToken)
        {
            if (!DuelBerjalan)
            {
                return;
            }

            duel.KirimMantra(pilihanToken);
        }

        public void Tutup()
        {
            if (panel == Panel.Pesan)
            {
                Selesaikan();
                return;
            }

            // Duel tidak boleh ditutup di tengah jalan; Oliver menjamin duel selalu bisa selesai.
            if (panel == Panel.Duel && modelDuel.SudahSelesai)
            {
                progres.DapatkanKristal();
                kristalBaru = true;
                KristalDiterima?.Invoke();
                BukaPesan(PesanKristalDidapat(namaKristal));
            }
        }

        private void BukaPesan(string pesan)
        {
            panel = Panel.Pesan;
            view.KunciGerak(true);
            view.TampilkanPesanAltar(pesan);
        }

        private void Selesaikan()
        {
            panel = Panel.TidakAda;
            view.TutupPanel();
            view.KunciGerak(false);
            if (kristalBaru)
            {
                kristalBaru = false;
                DuniaTuntas?.Invoke();
            }
        }
    }
}
