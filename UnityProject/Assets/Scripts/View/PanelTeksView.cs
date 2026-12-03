using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace TenseQuest.View
{
    // Panel sederhana: judul, isi, tombol utama, dan (opsional) tombol tambahan.
    public class PanelTeksView : MonoBehaviour
    {
        [SerializeField] private TMP_Text judul;
        [SerializeField] private TMP_Text isi;
        [SerializeField] private Button tombolUtama;
        [SerializeField] private Button tombolKedua;
        [SerializeField] private Button tombolLanjut;

        public Button TombolUtama => tombolUtama;
        public Button TombolKedua => tombolKedua;
        public Button TombolLanjut => tombolLanjut;
        public bool Terbuka => gameObject.activeSelf;
        public string Judul => judul.text;
        public string Isi => isi.text;

        public void Tampilkan(string teksJudul, string teksIsi)
        {
            judul.text = teksJudul;
            isi.text = teksIsi;
            gameObject.SetActive(true);
        }

        public void Sembunyikan()
        {
            gameObject.SetActive(false);
        }
    }
}
