using TenseQuest.Model;

namespace TenseQuest.Presenter
{
    // Pemuat scene (dengan fade) dan pesan singkat untuk pemain.
    public interface IAlurGameView
    {
        void PindahKe(TujuanScene tujuan);
        void TampilkanPesan(string pesan);
    }
}
