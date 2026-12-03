using System;
using System.Collections.Generic;
using TenseQuest.Model;
using TMPro;
using UnityEngine;

namespace TenseQuest.View
{
    // Buku saku Chronos Codex: menampilkan kartu tense yang sudah dibuka pemain.
    public class PanelCodexView : MonoBehaviour
    {
        [SerializeField] private TMP_Text labelHeader;
        [SerializeField] private TMP_Text judulTense;
        [SerializeField] private TMP_Text garisWaktu;
        [SerializeField] private TMP_Text penjelasanId;
        [SerializeField] private TMP_Text rumusPositif;
        [SerializeField] private TMP_Text rumusNegatif;
        [SerializeField] private TMP_Text rumusTanya;
        [SerializeField] private UnityEngine.UI.Button tombolSebelum;
        [SerializeField] private UnityEngine.UI.Button tombolSesudah;
        [SerializeField] private UnityEngine.UI.Button tombolTutup;

        private IReadOnlyList<MisiData> daftarKartu = Array.Empty<MisiData>();
        private int indeksAktif;

        public event Action TombolTutupDitekan;

        public bool Terbuka => gameObject.activeSelf;

        private void Awake()
        {
            if (tombolTutup != null)
            {
                tombolTutup.onClick.AddListener(() => TombolTutupDitekan?.Invoke());
            }

            if (tombolSebelum != null)
            {
                tombolSebelum.onClick.AddListener(() => Geser(-1));
            }

            if (tombolSesudah != null)
            {
                tombolSesudah.onClick.AddListener(() => Geser(1));
            }
        }

        public void Tampilkan(IReadOnlyList<MisiData> kartuTerbuka, int indeksMulai)
        {
            if (kartuTerbuka == null || kartuTerbuka.Count == 0)
            {
                return;
            }

            daftarKartu = kartuTerbuka;
            indeksAktif = Mathf.Clamp(indeksMulai, 0, daftarKartu.Count - 1);
            SegarkanKartu();
            gameObject.SetActive(true);
        }

        public void Sembunyikan()
        {
            gameObject.SetActive(false);
        }

        private void Geser(int arah)
        {
            if (daftarKartu == null || daftarKartu.Count <= 1)
            {
                return;
            }

            indeksAktif = (indeksAktif + arah + daftarKartu.Count) % daftarKartu.Count;
            SegarkanKartu();
        }

        private void SegarkanKartu()
        {
            MisiData m = daftarKartu[indeksAktif];
            if (labelHeader != null)
            {
                labelHeader.text = $"CHRONOS CODEX — KARTU {indeksAktif + 1} / {daftarKartu.Count}";
            }

            if (judulTense != null)
            {
                judulTense.text = m.JudulKartu;
            }

            if (garisWaktu != null)
            {
                garisWaktu.text = m.GarisWaktu;
            }

            if (penjelasanId != null)
            {
                penjelasanId.text = m.PenjelasanId;
            }

            if (rumusPositif != null)
            {
                rumusPositif.text = $"[+]  {m.RumusPositif}";
            }

            if (rumusNegatif != null)
            {
                rumusNegatif.text = $"[-]  {m.RumusNegatif}";
            }

            if (rumusTanya != null)
            {
                rumusTanya.text = $"[?]  {m.RumusTanya}";
            }

            bool banyakKartu = daftarKartu.Count > 1;
            if (tombolSebelum != null)
            {
                tombolSebelum.gameObject.SetActive(banyakKartu);
            }

            if (tombolSesudah != null)
            {
                tombolSesudah.gameObject.SetActive(banyakKartu);
            }
        }
    }
}
