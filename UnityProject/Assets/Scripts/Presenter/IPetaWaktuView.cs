using System.Collections.Generic;
using TenseQuest.Model;

namespace TenseQuest.Presenter
{
    public interface IPetaWaktuView
    {
        // Menggambar ulang peta: simpul dunia dan slot Chronos Core (terisi dari kiri).
        void TampilkanPeta(IReadOnlyList<DuniaPetaInfo> dunia, int kristalTerisi, int jumlahSlot);
        void TampilkanPesan(string pesan);
    }
}
