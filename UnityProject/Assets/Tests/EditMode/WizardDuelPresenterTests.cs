using System;
using System.Collections.Generic;
using System.Linq;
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
            public int TotalLangkahTerakhir;
            public int SisaKesempatanTerakhir;
            public int ComboTerakhir;
            public List<string> RuneTampil = new List<string>();
            public List<int> IndeksTerpilih = new List<int>();
            public string KalimatBenarTerakhir;
            public string KalimatOliverTerakhir;
            public string TipsOliverTerakhir;
            public bool DuelSelesaiDipanggil;
            public int LangkahMandiriAkhir;
            public int MaxComboAkhir;

            public void TampilkanLangkah(MoveAndChangeStep langkah, int nomorLangkah, int totalLangkah, int sisaKesempatan, int comboSaatIni)
            {
                LangkahTerakhir = langkah;
                NomorLangkahTerakhir = nomorLangkah;
                TotalLangkahTerakhir = totalLangkah;
                SisaKesempatanTerakhir = sisaKesempatan;
                ComboTerakhir = comboSaatIni;
            }

            public void PerbaruiRuneDanSlot(IReadOnlyList<string> runeTampil, IReadOnlyList<int> indeksTerpilih)
            {
                RuneTampil = new List<string>(runeTampil);
                IndeksTerpilih = new List<int>(indeksTerpilih);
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
                LangkahMandiriAkhir = langkahBenarMandiri;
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
                    new[] { "I", "am", "is", "do", "speak", "speaking", "English", "." },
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
                    new[] { "I", "am", "do", "not", "speak", "speaking", "English", "." },
                    new[] { "I", "am", "not", "speaking", "English", "." },
                    "Sisipkan not setelah am."),
                new MoveAndChangeStep(
                    "PRESENT_BOSS_S3",
                    "PRESENT",
                    3,
                    "Lyra, Wizard of the Present",
                    "I am not speaking English.",
                    "Present Continuous [-]",
                    WizardCommandType.MoveAndChange,
                    "Present Perfect [?]",
                    new[] { "Have", "Has", "I", "not", "spoken", "speaking", "English", "?" },
                    new[] { "Have", "I", "spoken", "English", "?" },
                    "Gunakan Have + I + V3 (spoken) untuk kalimat tanya.")
            };
        }

        [Test]
        public void KirimMantra_BenarBeruntun_MenaikkanSpellComboDanMenyelesaikanDuel()
        {
            var model = new WizardDuelModel(BuatContohRantaiMoveAndChange());
            var view = new FakeWizardView();
            var presenter = new WizardDuelPresenter(view, model, new Random(11));

            presenter.MulaiDuel();
            Assert.AreEqual(1, view.NomorLangkahTerakhir);
            Assert.AreEqual(3, view.TotalLangkahTerakhir);

            presenter.KirimMantra(new[] { "I", "am", "speaking", "English", "." });
            Assert.AreEqual("I am speaking English.", view.KalimatBenarTerakhir);
            Assert.AreEqual(1, model.SpellCombo);
            Assert.AreEqual(2, view.NomorLangkahTerakhir);

            presenter.KirimMantra(new[] { "I", "am", "not", "speaking", "English", "." });
            Assert.AreEqual(2, model.SpellCombo);
            Assert.AreEqual(3, view.NomorLangkahTerakhir);

            presenter.KirimMantra(new[] { "Have", "I", "spoken", "English", "?" });
            Assert.IsTrue(view.DuelSelesaiDipanggil);
            Assert.IsTrue(model.KristalDuniaDiraih);
            Assert.AreEqual(3, view.MaxComboAkhir);
            Assert.AreEqual(3, model.JumlahLangkahBenarMandiri);
        }

        [Test]
        public void KirimMantra_SalahDuaKali_MemicuPenyelamatanOliverTanpaMacet()
        {
            var model = new WizardDuelModel(BuatContohRantaiMoveAndChange());
            var view = new FakeWizardView();
            var presenter = new WizardDuelPresenter(view, model, new Random(5));

            presenter.MulaiDuel();
            string[] urutanRuneAwal = view.RuneTampil.ToArray();

            // Salah ke-1: kesempatan sisa 1, masih di langkah 1, urutan rune tidak diacak ulang.
            presenter.KirimMantra(new[] { "I", "is", "speaking", "English", "." });
            Assert.AreEqual(1, view.SisaKesempatanTerakhir);
            Assert.AreEqual(0, model.IndeksLangkahAktif);
            CollectionAssert.AreEqual(urutanRuneAwal, view.RuneTampil);

            // Salah ke-2: Professor Oliver menstabilkan kalimat dan lanjut ke langkah 2.
            presenter.KirimMantra(new[] { "I", "speak", "English", "." });
            Assert.AreEqual("I am speaking English.", view.KalimatOliverTerakhir);
            Assert.AreEqual("Gunakan am + V-ing untuk subjek I.", view.TipsOliverTerakhir);
            Assert.AreEqual(1, model.JumlahPenyelamatanOliver);
            Assert.AreEqual(2, view.NomorLangkahTerakhir);
            Assert.AreEqual("I am speaking English.", view.LangkahTerakhir.KalimatAwal);
        }

        [Test]
        public void KlikRune_MasukDanBatalPilih_LaluCastDariPilihanAktif()
        {
            var model = new WizardDuelModel(BuatContohRantaiMoveAndChange());
            var view = new FakeWizardView();
            var presenter = new WizardDuelPresenter(view, model, new Random(19));

            presenter.MulaiDuel();
            CollectionAssert.AreEquivalent(model.LangkahAktif.KumpulanRune, view.RuneTampil);
            CollectionAssert.AreNotEqual(model.LangkahAktif.KumpulanRune, view.RuneTampil);

            int idxIs = view.RuneTampil.IndexOf("is");
            presenter.KlikRune(idxIs);
            Assert.AreEqual(1, view.IndeksTerpilih.Count);

            // Klik ulang kepingan rune yang sama untuk batal pilih.
            presenter.KlikRune(idxIs);
            Assert.AreEqual(0, view.IndeksTerpilih.Count);

            // Susun "I am speaking English ." lewat klik Word Runes lalu CAST.
            foreach (string token in new[] { "I", "am", "speaking", "English", "." })
            {
                presenter.KlikRune(view.RuneTampil.IndexOf(token));
            }

            Assert.AreEqual(5, view.IndeksTerpilih.Count);
            presenter.CastDariPilihanAktif();

            Assert.AreEqual("I am speaking English.", view.KalimatBenarTerakhir);
            Assert.AreEqual(2, view.NomorLangkahTerakhir);
            Assert.AreEqual(0, view.IndeksTerpilih.Count);

            Assert.Throws<ArgumentOutOfRangeException>(() => presenter.KlikRune(-1));
            Assert.Throws<ArgumentOutOfRangeException>(() => presenter.LepasSlotRune(0));
        }

        [Test]
        public void LangkahBossUntukDunia_MengurutkanSesuaiKolomUrutan()
        {
            var konten = new KontenGame();
            List<MoveAndChangeStep> contoh = BuatContohRantaiMoveAndChange();
            konten.LangkahBoss.Add(contoh[2]);
            konten.LangkahBoss.Add(contoh[0]);
            konten.LangkahBoss.Add(contoh[1]);

            List<MoveAndChangeStep> urut = konten.LangkahBossUntukDunia("PRESENT");
            Assert.AreEqual(3, urut.Count);
            Assert.AreEqual("PRESENT_BOSS_S1", urut[0].IdLangkah);
            Assert.AreEqual("PRESENT_BOSS_S2", urut[1].IdLangkah);
            Assert.AreEqual("PRESENT_BOSS_S3", urut[2].IdLangkah);
        }
    }
}
