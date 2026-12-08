using System.Collections.Generic;
using TenseQuest.Model;

namespace TenseQuest.Presenter
{
    public interface ICodexView
    {
        void Tampilkan(IReadOnlyList<KartuCodexInfo> kartu, int indeksAktif);
        void Sembunyikan();
        void KunciGerak(bool terkunci);
    }
}
