using System.Collections.Generic;
using NUnit.Framework;
using TenseQuest.Model;
using TenseQuest.Presenter;

namespace TenseQuest.Tests
{
    public class CodexPresenterTests
    {
        private class FakeView : ICodexView
        {
            public IReadOnlyList<KartuCodexInfo> Kartu;
            public int Indeks = -1;
            public int JumlahTampil;
            public int JumlahSembunyi;
            public List<bool> Kunci = new List<bool>();

            public void Tampilkan(IReadOnlyList<KartuCodexInfo> kartu, int indeksAktif)
            {
                Kartu = kartu;
                Indeks = indeksAktif;
                JumlahTampil++;
            }

            public void Sembunyikan() => JumlahSembunyi++;
            public void KunciGerak(bool terkunci) => Kunci.Add(terkunci);
        }

        private FakeView view;
        private CodexPresenter presenter;
        private bool panelLain;

        [SetUp]
        public void Siapkan()
        {
            view = new FakeView();
            panelLain = false;
            var misi = new List<MisiData>
            {
                new MisiData
                {
                    IdMisi = "PRESENT_M1", Tense = "simple_present", JudulKartu = "Simple Present", GarisWaktu = "PAST ... NOW",
                    PenjelasanId = "Kebiasaan.", RumusPositif = "S + V1", RumusNegatif = "S + do not + V1", RumusTanya = "Do + S + V1?"
                },
                new MisiData { IdMisi = "PRESENT_M2", Tense = "present_continuous", JudulKartu = "Present Continuous" }
            };
            var soal = new List<SoalData>
            {
                new SoalData
                {
                    IdMisi = "PRESENT_M1", Urutan = 1, Tipe = TipeSoal.PilihanGanda,
                    KalimatSoal = "[DUMMY] Hendra ___ the workshop at 7.", JawabanBenar = "opens"
                }
            };
            presenter = new CodexPresenter(view, new CodexModel(), misi, soal, () => panelLain);
        }

        [Test]
        public void AwalnyaSemuaKartuTerkunci_DelapanKartu()
        {
            IReadOnlyList<KartuCodexInfo> kartu = presenter.BuatKartu();
            Assert.AreEqual(8, kartu.Count);
            foreach (KartuCodexInfo k in kartu)
            {
                Assert.IsFalse(k.Terbuka);
                Assert.AreEqual("???", k.Judul);
            }
        }

        [Test]
        public void MisiSelesai_MembukaKartuTenseItuSaja()
        {
            presenter.Segarkan(new[] { "PRESENT_M1" });
            IReadOnlyList<KartuCodexInfo> kartu = presenter.BuatKartu();
            Assert.IsTrue(kartu[0].Terbuka);
            Assert.AreEqual("Simple Present", kartu[0].Judul);
            Assert.IsFalse(kartu[1].Terbuka);
            Assert.AreEqual(1, presenter.Model.JumlahTerbuka);
        }

        [Test]
        public void IsiKartu_BerasalDariDataMisi_DenganContohDariSoal()
        {
            presenter.Segarkan(new[] { "PRESENT_M1" });
            KartuCodexInfo k = presenter.BuatKartu()[0];
            Assert.AreEqual("PAST ... NOW", k.GarisWaktu);
            Assert.AreEqual("Kebiasaan.", k.Arti);
            Assert.AreEqual("S + V1", k.RumusPositif);
            Assert.AreEqual("S + do not + V1", k.RumusNegatif);
            Assert.AreEqual("Do + S + V1?", k.RumusTanya);
            Assert.AreEqual("Hendra opens the workshop at 7.", k.Contoh);
        }

        [Test]
        public void MisiTidakDikenal_Diabaikan_DanSegarkanBerulangTidakDobel()
        {
            presenter.Segarkan(new[] { "TIDAK_ADA", "PRESENT_M1", "PRESENT_M1" });
            Assert.AreEqual(1, presenter.Model.JumlahTerbuka);
        }

        [Test]
        public void Alihkan_BukaKunciGerak_LaluTutupLepasKunci()
        {
            presenter.Alihkan();
            Assert.IsTrue(presenter.Terbuka);
            Assert.AreEqual(new[] { true }, view.Kunci.ToArray());
            Assert.AreEqual(1, view.JumlahTampil);

            presenter.Alihkan();
            Assert.IsFalse(presenter.Terbuka);
            Assert.AreEqual(1, view.JumlahSembunyi);
            Assert.AreEqual(new[] { true, false }, view.Kunci.ToArray());
        }

        [Test]
        public void TutupSaatPanelLainTerbuka_GerakTetapTerkunci()
        {
            panelLain = true; // mis. sedang duel
            presenter.Alihkan();
            presenter.Alihkan();
            Assert.AreEqual(new[] { true }, view.Kunci.ToArray());
        }

        [Test]
        public void Tutup_SaatSudahTertutup_Diabaikan()
        {
            presenter.Tutup();
            Assert.AreEqual(0, view.JumlahSembunyi);
            Assert.IsEmpty(view.Kunci);
        }

        [Test]
        public void BerikutDanSebelum_BerputarDiDelapanKartu()
        {
            presenter.Buka();
            presenter.Sebelum();
            Assert.AreEqual(7, view.Indeks);
            presenter.Berikut();
            Assert.AreEqual(0, view.Indeks);
            presenter.Pilih(99);
            Assert.AreEqual(7, view.Indeks);
        }

        [Test]
        public void MisiPulihSaatCodexTerbuka_TampilanDiperbarui()
        {
            presenter.Buka();
            int sebelum = view.JumlahTampil;
            presenter.Segarkan(new[] { "PRESENT_M2" });
            Assert.AreEqual(sebelum + 1, view.JumlahTampil);
            Assert.IsTrue(view.Kartu[1].Terbuka);
        }
    }
}
