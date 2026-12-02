using System;
using TenseQuest.Model;
using TenseQuest.Presenter;
using UnityEngine;

namespace TenseQuest.View
{
    // Menampilkan panel petunjuk, dialog, dan kartu. Tidak berisi aturan game.
    public class AnomalyZoneView : MonoBehaviour, IMissionView
    {
        [SerializeField] private PanelTeksView panelPesan;
        [SerializeField] private PanelTeksView panelDialog;
        [SerializeField] private ChronosTunerView kartu;
        [SerializeField] private TopDownPlayerView pemain;

        public event Action TombolTutupDitekan;
        public event Action TombolBahasaDitekan;
        public event Action TombolLanjutDitekan;
        public event Action TombolMulaiDitekan;

        public PanelTeksView PanelPesan => panelPesan;
        public PanelTeksView PanelDialog => panelDialog;
        public ChronosTunerView Kartu => kartu;

        private void Awake()
        {
            panelPesan.TombolUtama.onClick.AddListener(() => TombolTutupDitekan?.Invoke());
            panelDialog.TombolUtama.onClick.AddListener(() => TombolTutupDitekan?.Invoke());
            panelDialog.TombolKedua.onClick.AddListener(() => TombolBahasaDitekan?.Invoke());
            panelDialog.TombolLanjut.onClick.AddListener(() => TombolLanjutDitekan?.Invoke());
            kartu.TombolMulai.onClick.AddListener(() => TombolMulaiDitekan?.Invoke());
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

        public void TampilkanKartu(MisiData misi)
        {
            panelDialog.Sembunyikan();
            kartu.Tampilkan(misi);
        }

        // Pengganti sementara sampai soal dibuat di T06.
        public void TampilkanSoalSementara(int nomor, int total)
        {
            kartu.Sembunyikan();
            panelPesan.Tampilkan($"Soal {nomor} dari {total}", "Soal belum tersedia (menunggu T06).");
        }

        public void TutupPanel()
        {
            panelPesan.Sembunyikan();
            panelDialog.Sembunyikan();
            kartu.Sembunyikan();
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
