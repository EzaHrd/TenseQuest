using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace TenseQuest.View
{
    // Mengubah tampilan dan pencahayaan zona anomali dari kondisi rusak (Before) menjadi pulih (After).
    public class ZonaVisualView : MonoBehaviour
    {
        [SerializeField] private SpriteRenderer lantaiZona;
        [SerializeField] private SpriteRenderer bangunanUtama;
        [SerializeField] private Light2D lampuZona;
        [SerializeField] private Color warnaLantaiRusak = new Color(0.58f, 0.46f, 0.78f, 0.72f);
        [SerializeField] private Color warnaLantaiPulih = new Color(1.00f, 0.92f, 0.74f, 0.82f);
        [SerializeField] private Color warnaBangunanRusak = new Color(0.76f, 0.70f, 0.92f, 1f);
        [SerializeField] private Color warnaBangunanPulih = Color.white;
        [SerializeField] private Color warnaCahayaRusak = new Color(0.80f, 0.34f, 1.00f, 1f);
        [SerializeField] private Color warnaCahayaPulih = new Color(1.00f, 0.84f, 0.45f, 1f);
        [SerializeField] private float intensitasCahayaRusak = 0.95f;
        [SerializeField] private float intensitasCahayaPulih = 1.25f;
        [SerializeField] private GameObject[] objekSaatRusak;
        [SerializeField] private GameObject[] objekSaatPulih;

        public bool SudahPulih { get; private set; }

        public void AturPulih(bool pulih)
        {
            SudahPulih = pulih;

            if (lantaiZona != null)
            {
                lantaiZona.color = pulih ? warnaLantaiPulih : warnaLantaiRusak;
            }

            if (bangunanUtama != null)
            {
                bangunanUtama.color = pulih ? warnaBangunanPulih : warnaBangunanRusak;
            }

            if (lampuZona != null)
            {
                lampuZona.color = pulih ? warnaCahayaPulih : warnaCahayaRusak;
                lampuZona.intensity = pulih ? intensitasCahayaPulih : intensitasCahayaRusak;
            }

            AturAktif(objekSaatRusak, !pulih);
            AturAktif(objekSaatPulih, pulih);
        }

        private static void AturAktif(GameObject[] daftar, bool aktif)
        {
            if (daftar == null)
            {
                return;
            }

            for (int i = 0; i < daftar.Length; i++)
            {
                if (daftar[i] != null)
                {
                    daftar[i].SetActive(aktif);
                }
            }
        }
    }
}
