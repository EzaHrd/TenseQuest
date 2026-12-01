// Contoh kerangka T00, hapus/ganti saat fitur misi dibuat (T04-T06).
using NUnit.Framework;
using TenseQuest.Model;
using TenseQuest.Presenter;

namespace TenseQuest.Tests
{
    public class ContohPresenterTests
    {
        // View tiruan: hanya mengingat teks terakhir.
        private class FakeView : IContohView
        {
            public string TeksTerakhir;

            public void Tampilkan(string teks)
            {
                TeksTerakhir = teks;
            }
        }

        [Test]
        public void Tambah_MengubahModel_DanMemberiTahuView()
        {
            var model = new ContohModel();
            var view = new FakeView();
            var presenter = new ContohPresenter(view, model);

            presenter.Tambah();

            Assert.AreEqual(1, model.Jumlah);
            Assert.AreEqual("Jumlah: 1", view.TeksTerakhir);
        }
    }
}
