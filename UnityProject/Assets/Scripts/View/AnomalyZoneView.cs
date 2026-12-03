using System;
using TenseQuest.Presenter;
using UnityEngine;

namespace TenseQuest.View
{
    // Menampilkan panel petunjuk dan dialog. Tidak berisi aturan game.
    public class AnomalyZoneView : MonoBehaviour, IMissionView
    {
        [SerializeField] private PanelTeksView panelPesan;
        [SerializeField] private PanelTeksView panelDialog;
        [SerializeField] private TopDownPlayerView pemain;

        public event Action TombolTutupDitekan;
        public event Action TombolBahasaDitekan;

        public PanelTeksView PanelPesan => panelPesan;
        public PanelTeksView PanelDialog => panelDialog;

        private void Awake()
        {
            panelPesan.TombolUtama.onClick.AddListener(() => TombolTutupDitekan?.Invoke());
            panelDialog.TombolUtama.onClick.AddListener(() => TombolTutupDitekan?.Invoke());
            panelDialog.TombolKedua.onClick.AddListener(() => TombolBahasaDitekan?.Invoke());
            TutupPanel();
        }

        public void TampilkanPetunjuk(string teks, int terkumpul, int total)
        {
            panelPesan.Tampilkan($"Petunjuk terkumpul {terkumpul}/{total}", teks);
        }

        public void TampilkanPesan(string pesan)
        {
            panelPesan.Tampilkan("Belum lengkap", pesan);
        }

        public void TampilkanDialog(string namaNpc, string teks, bool bahasaIndonesia)
        {
            panelDialog.Tampilkan(namaNpc, teks);
        }

        public void TutupPanel()
        {
            panelPesan.Sembunyikan();
            panelDialog.Sembunyikan();
        }

        public void KunciGerak(bool terkunci)
        {
            pemain.SetMovementLocked(terkunci);
        }

        // Dipakai bila CSV gagal dimuat: tampil tanpa tombol dan pemain diam.
        public void TampilkanGalat(string pesan)
        {
            panelPesan.TombolUtama.gameObject.SetActive(false);
            panelPesan.Tampilkan("Konten gagal dimuat", pesan);
            KunciGerak(true);
        }
    }
}
