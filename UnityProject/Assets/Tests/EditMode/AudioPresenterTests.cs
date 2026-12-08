using System.Collections.Generic;
using NUnit.Framework;
using TenseQuest.Model;
using TenseQuest.Presenter;

namespace TenseQuest.Tests
{
    public class AudioPresenterTests
    {
        private class FakeView : IAudioView
        {
            public List<JenisSfx> Sfx = new List<JenisSfx>();
            public List<JenisMusik> Musik = new List<JenisMusik>();
            public Dictionary<KelompokAudio, float> Db = new Dictionary<KelompokAudio, float>();
            public List<bool> Ducking = new List<bool>();
            public string Tersimpan;

            public void PutarSfx(JenisSfx sfx) => Sfx.Add(sfx);
            public void PutarMusik(JenisMusik musik, float durasi) => Musik.Add(musik);
            public void TerapkanVolume(KelompokAudio kelompok, float desibel) => Db[kelompok] = desibel;
            public void AturDucking(bool aktif) => Ducking.Add(aktif);
            public void Simpan(string teks) => Tersimpan = teks;
            public string Baca() => Tersimpan;
        }

        private FakeView view;
        private AudioPresenter presenter;

        [SetUp]
        public void Siapkan()
        {
            view = new FakeView();
            presenter = new AudioPresenter(view, new PengaturanAudioModel());
        }

        [Test]
        public void Volume_DibatasiNolSampaiSatu()
        {
            var m = new PengaturanAudioModel();
            m.Atur(KelompokAudio.Musik, 5f);
            Assert.AreEqual(1f, m.Volume(KelompokAudio.Musik));
            m.Atur(KelompokAudio.Musik, -2f);
            Assert.AreEqual(0f, m.Volume(KelompokAudio.Musik));
            m.Atur(KelompokAudio.Musik, float.NaN);
            Assert.AreEqual(PengaturanAudioModel.VolumeBawaan, m.Volume(KelompokAudio.Musik));
        }

        [Test]
        public void KeDesibel_NolSenyap_SatuNolDb()
        {
            Assert.AreEqual(-80f, PengaturanAudioModel.KeDesibel(0f));
            Assert.AreEqual(0f, PengaturanAudioModel.KeDesibel(1f), 0.001f);
            Assert.AreEqual(-6.02f, PengaturanAudioModel.KeDesibel(0.5f), 0.01f);
        }

        [Test]
        public void AturVolume_MenerapkanDesibelKeView()
        {
            presenter.AturVolume(KelompokAudio.Sfx, 0.5f);
            Assert.AreEqual(-6.02f, view.Db[KelompokAudio.Sfx], 0.01f);
        }

        [Test]
        public void Simpan_LaluMuat_MengembalikanVolume()
        {
            presenter.AturVolume(KelompokAudio.Musik, 0.3f);
            presenter.AturVolume(KelompokAudio.Ui, 0.6f);
            presenter.SimpanPengaturan();

            var baru = new AudioPresenter(view, new PengaturanAudioModel());
            baru.Mulai();
            Assert.AreEqual(0.3f, baru.Pengaturan.Volume(KelompokAudio.Musik), 0.001f);
            Assert.AreEqual(0.6f, baru.Pengaturan.Volume(KelompokAudio.Ui), 0.001f);
        }

        [Test]
        public void Muat_TeksRusak_TidakMelempar_DanMemakaiBawaan()
        {
            var m = new PengaturanAudioModel();
            m.Muat("sampah;Musik=abc;=;Sfx=0.2;Bukan=1");
            Assert.AreEqual(0.2f, m.Volume(KelompokAudio.Sfx), 0.001f);
            Assert.AreEqual(PengaturanAudioModel.VolumeBawaan, m.Volume(KelompokAudio.Musik));
        }

        [Test]
        public void Mulai_MenerapkanSemuaKelompok()
        {
            presenter.Mulai();
            Assert.AreEqual(5, view.Db.Count);
        }

        [Test]
        public void Musik_SamaTidakDiputarUlang()
        {
            presenter.Musik(JenisMusik.Eksplorasi);
            presenter.Musik(JenisMusik.Eksplorasi);
            presenter.Musik(JenisMusik.Duel);
            Assert.AreEqual(new[] { JenisMusik.Eksplorasi, JenisMusik.Duel }, view.Musik.ToArray());
        }

        [Test]
        public void Panel_DuckingHanyaSaatPanelPertamaDanTerakhir()
        {
            presenter.PanelDibuka();
            presenter.PanelDibuka();
            presenter.PanelDitutup();
            Assert.AreEqual(new[] { true }, view.Ducking.ToArray());
            presenter.PanelDitutup();
            Assert.AreEqual(new[] { true, false }, view.Ducking.ToArray());
        }

        [Test]
        public void PanelDitutup_TanpaPanelTerbuka_Diabaikan()
        {
            presenter.PanelDitutup();
            Assert.IsEmpty(view.Ducking);
            Assert.IsEmpty(view.Sfx);
        }

        [Test]
        public void Sfx_DiteruskanKeView()
        {
            presenter.Sfx(JenisSfx.JawabanBenar);
            Assert.AreEqual(JenisSfx.JawabanBenar, view.Sfx[0]);
        }
    }
}
