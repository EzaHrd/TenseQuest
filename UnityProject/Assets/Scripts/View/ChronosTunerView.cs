using TenseQuest.Model;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace TenseQuest.View
{
    // Kartu pelajaran Chronos Tuner. Seluruh isinya berasal dari misi.csv.
    public class ChronosTunerView : MonoBehaviour
    {
        [SerializeField] private TMP_Text judul;
        [SerializeField] private TMP_Text garisWaktu;
        [SerializeField] private TMP_Text penjelasan;
        [SerializeField] private TMP_Text rumusPositif;
        [SerializeField] private TMP_Text rumusNegatif;
        [SerializeField] private TMP_Text rumusTanya;
        [SerializeField] private Button tombolMulai;

        public Button TombolMulai => tombolMulai;
        public bool Terbuka => gameObject.activeSelf;
        public string Judul => judul.text;
        public string GarisWaktu => garisWaktu.text;
        public string Penjelasan => penjelasan.text;
        public string RumusPositif => rumusPositif.text;
        public string RumusNegatif => rumusNegatif.text;
        public string RumusTanya => rumusTanya.text;
        public TMP_Text TeksGarisWaktu => garisWaktu;

        public void Tampilkan(MisiData misi)
        {
            judul.text = misi.JudulKartu;
            garisWaktu.text = misi.GarisWaktu;
            penjelasan.text = misi.PenjelasanId;
            rumusPositif.text = misi.RumusPositif;
            rumusNegatif.text = misi.RumusNegatif;
            rumusTanya.text = misi.RumusTanya;
            gameObject.SetActive(true);
        }

        public void Sembunyikan()
        {
            gameObject.SetActive(false);
        }
    }
}
