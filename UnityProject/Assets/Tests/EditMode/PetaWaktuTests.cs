using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TenseQuest.Model;
using TenseQuest.Presenter;

namespace TenseQuest.Tests
{
    public class PetaWaktuTests
    {
        private class ViewPalsu : IPetaWaktuView
        {
            public IReadOnlyList<DuniaPetaInfo> Dunia;
            public int Terisi, Slot;
            public string Pesan;

            public void TampilkanPeta(IReadOnlyList<DuniaPetaInfo> dunia, int kristalTerisi, int jumlahSlot)
            {
                Dunia = dunia;
                Terisi = kristalTerisi;
                Slot = jumlahSlot;
            }

            public void TampilkanPesan(string pesan) => Pesan = pesan;
        }

        private class AlurPalsu : IAlurGameView
        {
            public List<TujuanScene> Riwayat = new List<TujuanScene>();
            public string Pesan;
            public void PindahKe(TujuanScene tujuan) => Riwayat.Add(tujuan);
            public void TampilkanPesan(string pesan) => Pesan = pesan;
        }

        private static List<DuniaData> Dunia(bool futureBisaDimainkan = false) => new List<DuniaData>
        {
            new DuniaData { IdDunia = "PRESENT", Urutan = 1, NamaDunia = "Present World", BisaDimainkan = true, NamaKristal = "Present Crystal" },
            new DuniaData { IdDunia = "PAST", Urutan = 2, NamaDunia = "Past World", BisaDimainkan = true, NamaKristal = "Past Crystal" },
            new DuniaData { IdDunia = "FUTURE", Urutan = 3, NamaDunia = "Future World", BisaDimainkan = futureBisaDimainkan, PesanTerkunci = "Teaser future." },
            new DuniaData { IdDunia = "LOST", Urutan = 4, NamaDunia = "Lost Timeline", BisaDimainkan = false, PesanTerkunci = "" }
        };

        private AlurGameModel model;
        private AlurPalsu alurView;
        private AlurGamePresenter alur;
        private ViewPalsu view;
        private HashSet<string> kristal;
        private PetaWaktuPresenter presenter;

        [SetUp]
        public void Siapkan()
        {
            model = new AlurGameModel();
            alurView = new AlurPalsu();
            alur = new AlurGamePresenter(alurView, model, Dunia());
            alur.BootSelesai();
            alur.PilihMode(ModePermainan.Kampanye);
            alur.KalibrasiSelesai();
            view = new ViewPalsu();
            kristal = new HashSet<string>();
            presenter = new PetaWaktuPresenter(view, alur, Dunia(), () => kristal);
            presenter.Mulai();
        }

        private DuniaPetaInfo Info(string id) => view.Dunia.First(d => d.IdDunia == id);

        [Test]
        public void Awal_PresentTerbuka_PastMenunggu_DuaTerkunci_NolKristal()
        {
            Assert.AreEqual(StatusDunia.Terbuka, Info("PRESENT").Status);
            Assert.AreEqual(StatusDunia.MenungguDunia, Info("PAST").Status);
            Assert.AreEqual(StatusDunia.Terkunci, Info("FUTURE").Status);
            Assert.AreEqual(StatusDunia.Terkunci, Info("LOST").Status);
            Assert.AreEqual(0, view.Terisi);
            Assert.AreEqual(4, view.Slot);
        }

        [Test]
        public void SetelahKristalPresent_PastTerbuka_DanSatuSlotTerisi()
        {
            kristal.Add("PRESENT");
            presenter.Mulai();

            Assert.AreEqual(StatusDunia.Selesai, Info("PRESENT").Status);
            Assert.AreEqual(StatusDunia.Terbuka, Info("PAST").Status);
            Assert.AreEqual(1, view.Terisi);
        }

        [Test]
        public void DuaKristal_DuaSlotTerisi_DanDuniaTerkunciTetapTerkunci()
        {
            kristal.Add("PRESENT");
            kristal.Add("PAST");
            presenter.Mulai();

            Assert.AreEqual(2, view.Terisi);
            Assert.AreEqual(StatusDunia.Terkunci, Info("FUTURE").Status);
            Assert.AreEqual(StatusDunia.Terkunci, Info("LOST").Status);
        }

        [Test]
        public void KristalPastTanpaPresent_TidakDihitung_KarenaPastBelumTerbuka()
        {
            kristal.Add("PAST");
            presenter.Mulai();

            Assert.AreEqual(StatusDunia.MenungguDunia, Info("PAST").Status);
            Assert.IsFalse(Info("PAST").PunyaKristal);
            Assert.AreEqual(0, view.Terisi);
        }

        [Test]
        public void PastSebelumPresentSelesai_HanyaPesan_TidakPindahScene()
        {
            int sebelum = alurView.Riwayat.Count;
            presenter.PilihDunia("PAST");

            Assert.AreEqual(PetaWaktuModel.PesanMenunggu, view.Pesan);
            Assert.AreEqual(sebelum, alurView.Riwayat.Count);
        }

        [Test]
        public void PilihPresent_MasukScenePresent_DanPastSetelahKristal()
        {
            presenter.PilihDunia("PRESENT");
            Assert.AreEqual(TujuanScene.DuniaPresent, alurView.Riwayat.Last());

            alur.KembaliKePeta();
            kristal.Add("PRESENT");
            presenter.Mulai();
            presenter.PilihDunia("PAST");
            Assert.AreEqual(TujuanScene.DuniaPast, alurView.Riwayat.Last());
        }

        [TestCase("FUTURE")]
        [TestCase("LOST")]
        public void DuniaTerkunci_TidakBisaDibukaLewatCaraApaPun(string id)
        {
            kristal.Add("PRESENT");
            kristal.Add("PAST");
            kristal.Add(id);
            presenter.Mulai();
            int sebelum = alurView.Riwayat.Count;

            presenter.PilihDunia(id);
            alur.PilihDunia(id); // jalur langsung ke alur pun ditolak

            Assert.AreEqual(sebelum, alurView.Riwayat.Count);
            Assert.AreEqual(StatusDunia.Terkunci, Info(id).Status);
            Assert.IsFalse(Info(id).PunyaKristal);
            Assert.AreEqual(2, view.Terisi); // kristal "palsu" tidak dihitung
        }

        [Test]
        public void DuniaFutureTetapTerkunci_MeskipunCsvMenandaiBisaDimainkan()
        {
            var peta = PetaWaktuModel.Bangun(Dunia(futureBisaDimainkan: true), new string[0]);
            Assert.AreEqual(StatusDunia.Terkunci, peta.First(d => d.IdDunia == "FUTURE").Status);

            var a = new AlurGamePresenter(alurView, model, Dunia(futureBisaDimainkan: true));
            int sebelum = alurView.Riwayat.Count;
            a.PilihDunia("FUTURE");
            Assert.AreEqual(sebelum, alurView.Riwayat.Count);
        }

        [Test]
        public void PesanTerkunci_DariCsv_AtauBawaanBilaKosong()
        {
            presenter.PilihDunia("FUTURE");
            Assert.AreEqual("Teaser future.", view.Pesan);

            presenter.PilihDunia("LOST");
            Assert.AreEqual(PetaWaktuModel.PesanTerkunciBawaan, view.Pesan);
        }

        [Test]
        public void Tooltip_TerkunciMemberiTeaser_TerbukaKosong_SelesaiMenyebutKristal()
        {
            Assert.AreEqual("Teaser future.", presenter.Tooltip("FUTURE"));
            Assert.AreEqual(string.Empty, presenter.Tooltip("PRESENT"));

            kristal.Add("PRESENT");
            presenter.Mulai();
            StringAssert.Contains("Present Crystal", presenter.Tooltip("PRESENT"));
        }

        [Test]
        public void Mulai_MenyelaraskanKristalSaveKeAlur_AgarPastTerbukaDiAlur()
        {
            kristal.Add("PRESENT");
            presenter.Mulai();

            CollectionAssert.Contains(model.DuniaSelesai, "PRESENT");
        }

        [Test]
        public void IdTidakDikenal_Diabaikan()
        {
            int sebelum = alurView.Riwayat.Count;
            presenter.PilihDunia("XYZ");

            Assert.AreEqual(sebelum, alurView.Riwayat.Count);
            Assert.IsNull(view.Pesan);
        }
    }
}
