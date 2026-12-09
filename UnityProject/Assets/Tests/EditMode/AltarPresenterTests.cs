using System.Collections.Generic;
using NUnit.Framework;
using TenseQuest.Model;
using TenseQuest.Presenter;

namespace TenseQuest.Tests
{
    public class AltarPresenterTests
    {
        private class FakeAltarView : IAltarView
        {
            public bool Terkunci;
            public string Pesan;
            public int JumlahPesan;
            public int JumlahBukaDuel;
            public int JumlahTutup;

            public void KunciGerak(bool terkunci) => Terkunci = terkunci;

            public void TampilkanPesanAltar(string pesan)
            {
                Pesan = pesan;
                JumlahPesan++;
            }

            public void BukaPanelDuel() => JumlahBukaDuel++;

            public void TutupPanel() => JumlahTutup++;
        }

        private class FakeDuelView : IWizardDuelView
        {
            public int JumlahLangkah;
            public int NomorTerakhir;
            public bool Selesai;
            public int JumlahOliver;

            public void TampilkanLangkah(MoveAndChangeStep langkah, int nomorLangkah, int totalLangkah, int sisaKesempatan, int comboSaatIni)
            {
                JumlahLangkah++;
                NomorTerakhir = nomorLangkah;
            }

            public void TampilkanMantraBenar(string kalimatBaru, int comboSaatIni)
            {
            }

            public void TampilkanCobaLagi(int sisaKesempatan)
            {
            }

            public void TampilkanPenyelamatanOliver(string kalimatStabil, string tipsOliverId) => JumlahOliver++;

            public void TampilkanDuelSelesai(int langkahBenarMandiri, int totalLangkah, int maxCombo) => Selesai = true;
        }

        private FakeAltarView view;
        private FakeDuelView duelView;
        private ProgresDuniaModel progres;
        private AltarPresenter presenter;

        private static List<MoveAndChangeStep> BuatLangkah()
        {
            return new List<MoveAndChangeStep>
            {
                new MoveAndChangeStep("S1", "PRESENT", 1, "Lyra", "I speak English.", "Simple Present [+]", WizardCommandType.Move,
                    "Present Continuous [+]", new[] { "I", "am", "speaking", "English", "." }, new[] { "I", "am", "speaking", "English", "." }, "tips1"),
                new MoveAndChangeStep("S2", "PRESENT", 2, "Lyra", "I am speaking English.", "Present Continuous [+]", WizardCommandType.Change,
                    "Present Continuous [-]", new[] { "I", "am", "not", "speaking", "English", "." }, new[] { "I", "am", "not", "speaking", "English", "." }, "tips2")
            };
        }

        private static MisiData Misi(string id, string tense) => new MisiData { IdMisi = id, Tense = tense };

        [SetUp]
        public void Siapkan()
        {
            view = new FakeAltarView();
            duelView = new FakeDuelView();
            progres = new ProgresDuniaModel();
            presenter = new AltarPresenter(view, duelView, progres, BuatLangkah(), "Present Crystal", 25);
        }

        private void AktifkanAltar() => progres.CatatMisiSelesai(Misi("PRESENT_M1", "simple_present"));

        private void JawabLangkahPertamaBenar() => presenter.KirimMantra(new[] { "I", "am", "speaking", "English", "." });

        private void JawabLangkahKeduaBenar() => presenter.KirimMantra(new[] { "I", "am", "not", "speaking", "English", "." });

        private void SelesaikanDuel()
        {
            presenter.Interaksi();
            JawabLangkahPertamaBenar();
            JawabLangkahKeduaBenar();
        }

        [Test]
        public void StabilityBelumCukup_HanyaMemberiPesanDanDuelTidakDibuka()
        {
            presenter.Interaksi();

            Assert.AreEqual(AltarPresenter.PesanBelumAktif(0, 25), view.Pesan);
            Assert.AreEqual(0, view.JumlahBukaDuel);
            Assert.IsTrue(view.Terkunci);
            Assert.IsTrue(presenter.PanelTerbuka);
            Assert.IsFalse(presenter.DuelBerjalan);
        }

        [Test]
        public void TutupPesan_MembukaKunciGerak()
        {
            presenter.Interaksi();
            presenter.Tutup();

            Assert.IsFalse(view.Terkunci);
            Assert.IsFalse(presenter.PanelTerbuka);
            Assert.AreEqual(1, view.JumlahTutup);
        }

        [Test]
        public void StabilityCukup_MembukaDuelDanMenampilkanLangkahPertama()
        {
            AktifkanAltar();

            presenter.Interaksi();

            Assert.AreEqual(1, view.JumlahBukaDuel);
            Assert.IsTrue(view.Terkunci);
            Assert.IsTrue(presenter.DuelBerjalan);
            Assert.AreEqual(1, duelView.NomorTerakhir);
        }

        [Test]
        public void InteraksiSaatPanelTerbuka_Diabaikan()
        {
            AktifkanAltar();
            presenter.Interaksi();
            presenter.Interaksi();

            Assert.AreEqual(1, view.JumlahBukaDuel);
            Assert.AreEqual(1, duelView.JumlahLangkah);
        }

        [Test]
        public void MantraBenar_MajuKeLangkahBerikutnya()
        {
            AktifkanAltar();
            presenter.Interaksi();

            JawabLangkahPertamaBenar();

            Assert.AreEqual(2, duelView.NomorTerakhir);
            Assert.IsFalse(duelView.Selesai);
        }

        [Test]
        public void KirimMantra_TanpaDuel_Diabaikan()
        {
            AktifkanAltar();

            presenter.KirimMantra(new[] { "I" });

            Assert.AreEqual(0, duelView.JumlahLangkah);
        }

        [Test]
        public void DuelTidakBisaDitutupDiTengahJalan()
        {
            AktifkanAltar();
            presenter.Interaksi();
            JawabLangkahPertamaBenar();

            presenter.Tutup();

            Assert.IsTrue(presenter.DuelBerjalan);
            Assert.IsTrue(view.Terkunci);
            Assert.AreEqual(0, view.JumlahTutup);
            Assert.IsFalse(progres.KristalDidapat);
        }

        [Test]
        public void SalahDuaKali_OliverMenyelamatkanDanDuelTetapBisaSelesai()
        {
            AktifkanAltar();
            presenter.Interaksi();

            presenter.KirimMantra(new[] { "I" });
            presenter.KirimMantra(new[] { "I" });
            Assert.AreEqual(1, duelView.JumlahOliver);
            Assert.AreEqual(2, duelView.NomorTerakhir);

            JawabLangkahKeduaBenar();
            Assert.IsTrue(duelView.Selesai);
        }

        [Test]
        public void DuelSelesai_TutupMemberiKristalSekaliDanPesanHadiah()
        {
            AktifkanAltar();
            SelesaikanDuel();
            Assert.IsTrue(duelView.Selesai);
            Assert.IsFalse(progres.KristalDidapat);

            presenter.Tutup();

            Assert.IsTrue(progres.KristalDidapat);
            Assert.AreEqual(AltarPresenter.PesanKristalDidapat("Present Crystal"), view.Pesan);
            Assert.IsTrue(view.Terkunci);

            presenter.Tutup();
            Assert.IsFalse(view.Terkunci);
            Assert.IsFalse(presenter.PanelTerbuka);
        }

        [Test]
        public void SesudahKristalDidapat_AltarTidakMengulangDuel()
        {
            AktifkanAltar();
            SelesaikanDuel();
            presenter.Tutup();
            presenter.Tutup();

            presenter.Interaksi();

            Assert.AreEqual(AltarPresenter.PesanSudahDapat, view.Pesan);
            Assert.AreEqual(1, view.JumlahBukaDuel);
        }

        [Test]
        public void TanpaLangkahBoss_MemberiPesanKosongDanTidakMacet()
        {
            var kosong = new AltarPresenter(view, duelView, progres, new List<MoveAndChangeStep>(), "Present Crystal", 0);

            kosong.Interaksi();

            Assert.AreEqual(AltarPresenter.PesanDuelKosong, view.Pesan);
            kosong.Tutup();
            Assert.IsFalse(view.Terkunci);
        }

        [Test]
        public void DuniaTuntas_HanyaSetelahPesanKristalDitutup_DanSekali()
        {
            int tuntas = 0;
            presenter.DuniaTuntas += () => tuntas++;
            AktifkanAltar();
            SelesaikanDuel();
            presenter.Tutup(); // duel selesai -> pesan kristal tampil
            Assert.AreEqual(0, tuntas);

            presenter.Tutup(); // pesan ditutup
            Assert.AreEqual(1, tuntas);

            presenter.Interaksi(); // pesan 'sudah dimiliki'
            presenter.Tutup();
            Assert.AreEqual(1, tuntas);
        }

        [Test]
        public void DuniaTuntas_TidakTerpicuOlehPesanBiasa()
        {
            int tuntas = 0;
            presenter.DuniaTuntas += () => tuntas++;
            presenter.Interaksi(); // stability belum cukup
            presenter.Tutup();

            Assert.AreEqual(0, tuntas);
        }

        [Test]
        public void KontenGame_LangkahBossUntukDunia_DisaringDanDiurutkan()
        {
            var konten = new KontenGame();
            var langkah = BuatLangkah();
            konten.LangkahBoss.Add(langkah[1]);
            konten.LangkahBoss.Add(new MoveAndChangeStep("P1", "PAST", 1, "Malakor", "x", "x", WizardCommandType.Move, "x", new[] { "a" }, new[] { "a" }, "t"));
            konten.LangkahBoss.Add(langkah[0]);

            List<MoveAndChangeStep> hasil = konten.LangkahBossUntukDunia("PRESENT");

            Assert.AreEqual(2, hasil.Count);
            Assert.AreEqual("S1", hasil[0].IdLangkah);
            Assert.AreEqual("S2", hasil[1].IdLangkah);
        }
    }
}
