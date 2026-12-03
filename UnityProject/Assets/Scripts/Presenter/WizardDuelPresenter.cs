using System;
using System.Collections.Generic;
using TenseQuest.Model;

namespace TenseQuest.Presenter
{
    // Mesin aturan C# murni untuk duel Time Wizard ("Move & Change").
    public class WizardDuelPresenter
    {
        private readonly IWizardDuelView view;
        private readonly WizardDuelModel model;
        private readonly Random acak;

        public WizardDuelPresenter(IWizardDuelView view, WizardDuelModel model, Random acak = null)
        {
            this.view = view ?? throw new ArgumentNullException(nameof(view));
            this.model = model ?? throw new ArgumentNullException(nameof(model));
            this.acak = acak ?? new Random();
        }

        public bool SudahSelesai => model.SudahSelesai;
        public int SpellCombo => model.SpellCombo;
        public int MaxSpellCombo => model.MaxSpellCombo;
        public int SisaKesempatan => model.SisaKesempatan;

        public void MulaiDuel()
        {
            model.IndeksLangkahAktif = 0;
            model.SisaKesempatan = WizardDuelModel.KesempatanPerLangkah;
            model.SpellCombo = 0;
            model.MaxSpellCombo = 0;
            model.JumlahLangkahBenarMandiri = 0;
            model.JumlahPenyelamatanOliver = 0;
            model.SudahSelesai = false;
            model.KristalDuniaDiraih = false;
            model.IndeksRuneTerpilih.Clear();

            SiapkanDanTampilkanLangkahSaatIni();
        }

        // Klik kepingan Word Rune: bila belum dipilih masuk slot, bila diklik ulang batal pilih.
        public void KlikRune(int indeksRune)
        {
            if (model.SudahSelesai || model.LangkahAktif == null)
            {
                return;
            }

            if (indeksRune < 0 || indeksRune >= model.RuneAktif.Length)
            {
                throw new ArgumentOutOfRangeException(nameof(indeksRune));
            }

            int posisi = model.IndeksRuneTerpilih.IndexOf(indeksRune);
            if (posisi >= 0)
            {
                model.IndeksRuneTerpilih.RemoveAt(posisi);
            }
            else
            {
                model.IndeksRuneTerpilih.Add(indeksRune);
            }

            view.PerbaruiRuneDanSlot(model.RuneAktif, model.IndeksRuneTerpilih);
        }

        public void LepasSlotRune(int indeksSlot)
        {
            if (model.SudahSelesai || model.LangkahAktif == null)
            {
                return;
            }

            if (indeksSlot < 0 || indeksSlot >= model.IndeksRuneTerpilih.Count)
            {
                throw new ArgumentOutOfRangeException(nameof(indeksSlot));
            }

            model.IndeksRuneTerpilih.RemoveAt(indeksSlot);
            view.PerbaruiRuneDanSlot(model.RuneAktif, model.IndeksRuneTerpilih);
        }

        public void ResetPilihanRune()
        {
            if (model.SudahSelesai || model.LangkahAktif == null)
            {
                return;
            }

            model.IndeksRuneTerpilih.Clear();
            view.PerbaruiRuneDanSlot(model.RuneAktif, model.IndeksRuneTerpilih);
        }

        // Menembakkan mantra (CAST) berdasarkan urutan Word Runes yang sudah disusun di slot.
        public void CastDariPilihanAktif()
        {
            if (model.SudahSelesai || model.LangkahAktif == null)
            {
                return;
            }

            var tokenPilihan = new string[model.IndeksRuneTerpilih.Count];
            for (int i = 0; i < model.IndeksRuneTerpilih.Count; i++)
            {
                tokenPilihan[i] = model.RuneAktif[model.IndeksRuneTerpilih[i]];
            }

            KirimMantra(tokenPilihan);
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
            model.IndeksRuneTerpilih.Clear();

            if (model.IndeksLangkahAktif >= model.DaftarLangkah.Count)
            {
                model.SudahSelesai = true;
                model.KristalDuniaDiraih = true;
                view.TampilkanDuelSelesai(
                    model.JumlahLangkahBenarMandiri,
                    model.DaftarLangkah.Count,
                    model.MaxSpellCombo);
                return;
            }

            SiapkanDanTampilkanLangkahSaatIni();
        }

        private void SiapkanDanTampilkanLangkahSaatIni()
        {
            MoveAndChangeStep langkah = model.LangkahAktif;
            if (langkah == null)
            {
                return;
            }

            model.RuneAktif = AcakSalinan(langkah.KumpulanRune);
            model.IndeksRuneTerpilih.Clear();

            view.TampilkanLangkah(
                langkah,
                model.IndeksLangkahAktif + 1,
                model.DaftarLangkah.Count,
                model.SisaKesempatan,
                model.SpellCombo);
            view.PerbaruiRuneDanSlot(model.RuneAktif, model.IndeksRuneTerpilih);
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
