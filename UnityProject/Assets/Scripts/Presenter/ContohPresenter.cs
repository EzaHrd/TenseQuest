// Contoh kerangka T00, hapus/ganti saat fitur misi dibuat (T04-T06).
using TenseQuest.Model;

namespace TenseQuest.Presenter
{
    // Presenter: kelas C# biasa, mengubah Model lalu menyuruh View menampilkan.
    public class ContohPresenter
    {
        private readonly IContohView view;
        private readonly ContohModel model;

        public ContohPresenter(IContohView view, ContohModel model)
        {
            this.view = view;
            this.model = model;
        }

        public void Tambah()
        {
            model.Jumlah++;
            view.Tampilkan($"Jumlah: {model.Jumlah}");
        }
    }
}
