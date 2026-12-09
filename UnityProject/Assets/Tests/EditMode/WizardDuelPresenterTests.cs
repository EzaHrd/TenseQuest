using System.Collections.Generic;
using NUnit.Framework;
using TenseQuest.Model;
using TenseQuest.Presenter;

namespace TenseQuest.Tests
{
    public class WizardDuelPresenterTests
    {
        private class FakeWizardView : IWizardDuelView
        {
            public MoveAndChangeStep LangkahTerakhir;
            public int NomorLangkahTerakhir;
            public int SisaKesempatanTerakhir;
            public int ComboTerakhir;
            public string KalimatBenarTerakhir;
            public string KalimatOliverTerakhir;
            public string TipsOliverTerakhir;
            public bool DuelSelesaiDipanggil;
            public int MaxComboAkhir;

            public void TampilkanLangkah(MoveAndChangeStep langkah, int nomorLangkah, int totalLangkah, int sisaKesempatan, int comboSaatIni)
            {
                LangkahTerakhir = langkah;
                NomorLangkahTerakhir = nomorLangkah;
                SisaKesempatanTerakhir = sisaKesempatan;
                ComboTerakhir = comboSaatIni;
            }

            public void TampilkanMantraBenar(string kalimatBaru, int comboSaatIni)
            {
                KalimatBenarTerakhir = kalimatBaru;
                ComboTerakhir = comboSaatIni;
            }

            public void TampilkanCobaLagi(int sisaKesempatan)
            {
                SisaKesempatanTerakhir = sisaKesempatan;
            }

            public void TampilkanPenyelamatanOliver(string kalimatStabil, string tipsOliverId)
            {
                KalimatOliverTerakhir = kalimatStabil;
                TipsOliverTerakhir = tipsOliverId;
            }

            public void TampilkanDuelSelesai(int langkahBenarMandiri, int totalLangkah, int maxCombo)
            {
                DuelSelesaiDipanggil = true;
                MaxComboAkhir = maxCombo;
            }
        }

        private static List<MoveAndChangeStep> BuatContohRantaiMoveAndChange()
        {
            return new List<MoveAndChangeStep>
            {
                new MoveAndChangeStep(
                    "PRESENT_BOSS_S1",
                    "PRESENT",
                    1,
                    "Lyra, Wizard of the Present",
                    "I speak English.",
                    "Simple Present [+]",
                    WizardCommandType.Move,
                    "Present Continuous [+]",
                    new[] { "I", "am", "is", "speak", "speaking", "English", "." },
                    new[] { "I", "am", "speaking", "English", "." },
                    "Gunakan am + V-ing untuk subjek I."),
                new MoveAndChangeStep(
                    "PRESENT_BOSS_S2",
                    "PRESENT",
                    2,
                    "Lyra, Wizard of the Present",
                    "I am speaking English.",
                    "Present Continuous [+]",
                    WizardCommandType.Change,
                    "Present Continuous [-]",
                    new[] { "I", "am", "not", "speaking", "English", "." },
                    new[] { "I", "am", "not", "speaking", "English", "." },
                    "Sisipkan not setelah am.")
            };
        }

        [Test]
        public void KirimMantra_BenarBeruntun_MenaikkanSpellComboDanMenyelesaikanDuel()
        {
            var model = new WizardDuelModel(BuatContohRantaiMoveAndChange());
            var view = new FakeWizardView();
            var presenter = new WizardDuelPresenter(view, model);

            presenter.MulaiDuel();
            Assert.AreEqual(1, view.NomorLangkahTerakhir);

            presenter.KirimMantra(new[] { "I", "am", "speaking", "English", "." });
            Assert.AreEqual("I am speaking English.", view.KalimatBenarTerakhir);
            Assert.AreEqual(1, model.SpellCombo);
            Assert.AreEqual(2, view.NomorLangkahTerakhir);

            presenter.KirimMantra(new[] { "I", "am", "not", "speaking", "English", "." });
            Assert.IsTrue(view.DuelSelesaiDipanggil);
            Assert.AreEqual(2, view.MaxComboAkhir);
            Assert.AreEqual(2, model.JumlahLangkahBenarMandiri);
        }

        [Test]
        public void KirimMantra_SalahDuaKali_MemicuPenyelamatanOliverTanpaMacet()
        {
            var model = new WizardDuelModel(BuatContohRantaiMoveAndChange());
            var view = new FakeWizardView();
            var presenter = new WizardDuelPresenter(view, model);

            presenter.MulaiDuel();

            // Salah ke-1: kesempatan sisa 1, masih di langkah 1.
            presenter.KirimMantra(new[] { "I", "is", "speaking", "English", "." });
            Assert.AreEqual(1, view.SisaKesempatanTerakhir);
            Assert.AreEqual(0, model.IndeksLangkahAktif);

            // Salah ke-2: Professor Oliver menstabilkan kalimat dan lanjut ke langkah 2.
            presenter.KirimMantra(new[] { "I", "speak", "English", "." });
            Assert.AreEqual("I am speaking English.", view.KalimatOliverTerakhir);
            Assert.AreEqual("Gunakan am + V-ing untuk subjek I.", view.TipsOliverTerakhir);
            Assert.AreEqual(1, model.JumlahPenyelamatanOliver);
            Assert.AreEqual(2, view.NomorLangkahTerakhir);
        }
    }
}
