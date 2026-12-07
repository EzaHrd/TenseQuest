using System;
using System.Collections.Generic;
using TenseQuest.Model;

namespace TenseQuest.Presenter
{
    // Mesin aturan C# murni untuk duel Time Wizard ("Move & Change").
    public class WizardDuelPresenter
    {
        // Dipicu tiap langkah duel benar: (percobaan pertama, combo saat ini).
        public event System.Action<bool, int> LangkahBenar;

        private readonly IWizardDuelView view;
        private readonly WizardDuelModel model;
        private int faseTerakhir;

        public WizardDuelPresenter(IWizardDuelView view, WizardDuelModel model)
        {
            this.view = view ?? throw new ArgumentNullException(nameof(view));
            this.model = model ?? throw new ArgumentNullException(nameof(model));
        }

        public void MulaiDuel()
        {
            model.IndeksLangkahAktif = 0;
            model.SisaKesempatan = WizardDuelModel.KesempatanPerLangkah;
            model.SpellCombo = 0;
            model.MaxSpellCombo = 0;
            model.JumlahLangkahBenarMandiri = 0;
            model.JumlahPenyelamatanOliver = 0;
            model.SudahSelesai = false;
            faseTerakhir = 0;

            TampilkanLangkahSaatIni();
        }

        public void KirimMantra(IReadOnlyList<string> pilihanToken)
        {
            if (model.SudahSelesai || model.LangkahAktif == null)
            {
                return;
            }

            MoveAndChangeStep langkah = model.LangkahAktif;
            if (ApakahUrutanTokenCocok(pilihanToken, langkah.JawabanToken))
            {
                bool berhasilPercobaanPertama = model.SisaKesempatan == WizardDuelModel.KesempatanPerLangkah;
                model.SpellCombo = berhasilPercobaanPertama ? model.SpellCombo + 1 : 1;
                if (model.SpellCombo > model.MaxSpellCombo)
                {
                    model.MaxSpellCombo = model.SpellCombo;
                }

                model.JumlahLangkahBenarMandiri++;
                LangkahBenar?.Invoke(berhasilPercobaanPertama, model.SpellCombo);
                view.TampilkanMantraBenar(langkah.GabungkanKalimatBenar(), model.SpellCombo);
                LanjutKeLangkahBerikutnya();
                return;
            }

            model.SisaKesempatan--;
            model.SpellCombo = 0;

            if (model.SisaKesempatan > 0)
            {
                view.TampilkanCobaLagi(model.SisaKesempatan);
                return;
            }

            // Kesalahan ke-2: Professor Oliver menstabilkan kalimat agar rantai Move & Change tidak pernah macet.
            model.JumlahPenyelamatanOliver++;
            view.TampilkanPenyelamatanOliver(langkah.GabungkanKalimatBenar(), langkah.TipsOliverId);
            LanjutKeLangkahBerikutnya();
        }

        private void LanjutKeLangkahBerikutnya()
        {
            model.IndeksLangkahAktif++;
            model.SisaKesempatan = WizardDuelModel.KesempatanPerLangkah;

            if (model.IndeksLangkahAktif >= model.DaftarLangkah.Count)
            {
                model.SudahSelesai = true;
                view.TampilkanDuelSelesai(
                    model.JumlahLangkahBenarMandiri,
                    model.DaftarLangkah.Count,
                    model.MaxSpellCombo);
                return;
            }

            TampilkanLangkahSaatIni();
        }

        private void TampilkanLangkahSaatIni()
        {
            MoveAndChangeStep langkah = model.LangkahAktif;
            if (langkah == null)
            {
                return;
            }

            int fase = model.FaseAktif;
            if (fase != faseTerakhir)
            {
                faseTerakhir = fase;
                if (model.JumlahFase > 1)
                {
                    view.TampilkanFaseBaru(fase, model.JumlahFase);
                }
            }

            view.TampilkanLangkah(
                langkah,
                model.IndeksLangkahAktif + 1,
                model.DaftarLangkah.Count,
                model.SisaKesempatan,
                model.SpellCombo);
        }

        private static bool ApakahUrutanTokenCocok(IReadOnlyList<string> input, string[] target)
        {
            if (input == null || target == null || input.Count != target.Length)
            {
                return false;
            }

            for (int i = 0; i < target.Length; i++)
            {
                if (!string.Equals(input[i], target[i], StringComparison.Ordinal))
                {
                    return false;
                }
            }

            return true;
        }
    }
}
