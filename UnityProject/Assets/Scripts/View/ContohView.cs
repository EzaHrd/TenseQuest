// Contoh kerangka T00, hapus/ganti saat fitur misi dibuat (T04-T06).
using TenseQuest.Presenter;
using UnityEngine;

namespace TenseQuest.View
{
    // View hanya menampilkan. Di contoh ini cukup lewat Console.
    public class ContohView : MonoBehaviour, IContohView
    {
        public void Tampilkan(string teks)
        {
            Debug.Log(teks);
        }
    }
}
