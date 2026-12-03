using UnityEngine;

namespace TenseQuest.View
{
    // Mengubah tampilan dunia zona anomali dari kondisi rusak (Before) menjadi pulih (After).
    public class ZonaVisualView : MonoBehaviour
    {
        [SerializeField] private SpriteRenderer lantaiZona;
        [SerializeField] private SpriteRenderer bangunanUtama;
        [SerializeField] private Color warnaLantaiRusak = new Color(0.28f, 0.25f, 0.36f, 1f);
        [SerializeField] private Color warnaLantaiPulih = new Color(0.30f, 0.66f, 0.34f, 1f);
        [SerializeField] private Color warnaBangunanRusak = new Color(0.32f, 0.20f, 0.42f, 1f);
        [SerializeField] private Color warnaBangunanPulih = new Color(0.82f, 0.66f, 0.34f, 1f);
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
