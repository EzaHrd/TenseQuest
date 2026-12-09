using UnityEngine;

namespace TenseQuest.View
{
    // Scene Boot: muat CSV sekali, buat sesi, lalu lanjut ke menu. Bila konten gagal, tampilkan galatnya.
    public class BootView : MonoBehaviour
    {
        private string galat;

        private void Start()
        {
            SesiGame.Reset();
            if (SesiGame.Pastikan())
            {
                SesiGame.Alur.BootSelesai();
            }
            else
            {
                galat = SesiGame.GalatMuat;
            }
        }

        private void OnGUI()
        {
            if (galat != null)
            {
                GUI.Label(new Rect(20, 20, Screen.width - 40, Screen.height - 40), "Konten gagal dimuat:\n" + galat);
            }
        }
    }
}
