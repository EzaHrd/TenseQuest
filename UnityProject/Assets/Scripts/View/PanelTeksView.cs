using TenseQuest.Model;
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

        private Coroutine mengetik;

        public void Tampilkan(string teksJudul, string teksIsi)
        {
            judul.text = teksJudul;
            isi.text = teksIsi;
            gameObject.SetActive(true);

            // Efek ketik mengikuti pengaturan kecepatan teks; Instan menampilkan seluruh teks sekaligus.
            if (mengetik != null)
            {
                StopCoroutine(mengetik);
                mengetik = null;
            }

            float laju = PengaturanGameModel.KarakterPerDetik(SesiGame.Pengaturan.Teks);
            isi.maxVisibleCharacters = int.MaxValue;
            if (laju > 0f && teksIsi != null && teksIsi.Length > 0)
            {
                mengetik = StartCoroutine(Ketik(laju));
            }
        }

        private System.Collections.IEnumerator Ketik(float laju)
        {
            isi.ForceMeshUpdate();
            int total = isi.textInfo.characterCount;
            isi.maxVisibleCharacters = 0;
            float waktu = 0f;
            while (isi.maxVisibleCharacters < total)
            {
                waktu += Time.unscaledDeltaTime;
                isi.maxVisibleCharacters = Mathf.Min(total, Mathf.FloorToInt(waktu * laju));
                yield return null;
            }

            isi.maxVisibleCharacters = int.MaxValue;
            mengetik = null;
        }

        public void Sembunyikan()
        {
            if (mengetik != null)
            {
                StopCoroutine(mengetik);
                mengetik = null;
            }

            isi.maxVisibleCharacters = int.MaxValue;
            gameObject.SetActive(false);
        }
    }
}
