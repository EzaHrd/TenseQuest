using System;
using System.Collections.Generic;
using TenseQuest.Model;
using TenseQuest.Presenter;
using UnityEngine;

namespace TenseQuest.View
{
    // Menampilkan panel petunjuk, dialog, kartu Chronos Tuner, dan 3 soal misi. Tidak berisi aturan game.
    public class AnomalyZoneView : MonoBehaviour, IMissionView
    {
        [SerializeField] private PanelTeksView panelPesan;
        [SerializeField] private PanelTeksView panelDialog;
        [SerializeField] private ChronosTunerView kartu;
        [SerializeField] private PanelSoalView panelSoal;
        [SerializeField] private TopDownPlayerView pemain;

        public event Action TombolTutupDitekan;
        public event Action TombolBahasaDitekan;
        public event Action TombolLanjutDitekan;
        public event Action TombolMulaiDitekan;
        public event Action TombolBantuanDitekan;
        public event Action<int> OpsiSoalDipilih;
        public event Action<int> KepinganKataDiklik;
        public event Action<int> SlotKataDiklik;
        public event Action TombolResetSusunDitekan;
        public event Action TombolKirimSusunDitekan;

        public PanelTeksView PanelPesan => panelPesan;
        public PanelTeksView PanelDialog => panelDialog;
        public ChronosTunerView Kartu => kartu;
        public PanelSoalView PanelSoal => panelSoal;

        private void Awake()
        {
            if (panelPesan != null && panelPesan.TombolUtama != null)
            {
                panelPesan.TombolUtama.onClick.AddListener(() => TombolTutupDitekan?.Invoke());
            }

            if (panelDialog != null)
            {
                if (panelDialog.TombolUtama != null)
                {
                    panelDialog.TombolUtama.onClick.AddListener(() => TombolTutupDitekan?.Invoke());
                }

                if (panelDialog.TombolKedua != null)
                {
                    panelDialog.TombolKedua.onClick.AddListener(() => TombolBahasaDitekan?.Invoke());
                }

                if (panelDialog.TombolLanjut != null)
                {
                    panelDialog.TombolLanjut.onClick.AddListener(() => TombolLanjutDitekan?.Invoke());
                }
            }

            if (kartu != null && kartu.TombolMulai != null)
            {
                kartu.TombolMulai.onClick.AddListener(() => TombolMulaiDitekan?.Invoke());
            }

            if (panelSoal != null)
            {
                panelSoal.TombolTutupDitekan += () => TombolTutupDitekan?.Invoke();
                panelSoal.TombolBantuanDitekan += () => TombolBantuanDitekan?.Invoke();
                panelSoal.OpsiDipilih += indeks => OpsiSoalDipilih?.Invoke(indeks);
                panelSoal.KepinganKataDiklik += indeks => KepinganKataDiklik?.Invoke(indeks);
                panelSoal.SlotKataDiklik += indeks => SlotKataDiklik?.Invoke(indeks);
                panelSoal.TombolResetSusunDitekan += () => TombolResetSusunDitekan?.Invoke();
                panelSoal.TombolKirimSusunDitekan += () => TombolKirimSusunDitekan?.Invoke();
            }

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
            if (panelSoal != null)
            {
                panelSoal.Sembunyikan();
            }

            kartu.Tampilkan(misi);
        }

        public void TampilkanSoal(SoalData soal, int nomor, int total, IReadOnlyList<string> opsiTampil)
        {
            kartu.Sembunyikan();
            panelPesan.Sembunyikan();
            if (panelSoal != null)
            {
                panelSoal.TampilkanSoal(soal, nomor, total, opsiTampil);
            }
        }

        public void PerbaruiSusunKata(IReadOnlyList<string> opsiTampil, IReadOnlyList<int> indeksTerpilih)
        {
            if (panelSoal != null)
            {
                panelSoal.PerbaruiSusunKata(opsiTampil, indeksTerpilih);
            }
        }

        public void TampilkanBantuan(string teksBantuan)
        {
            if (panelSoal != null)
            {
                panelSoal.TampilkanBantuan(teksBantuan);
            }
        }

        public void TampilkanUmpanBalikSalah(string penjelasanId)
        {
            if (panelSoal != null)
            {
                panelSoal.TampilkanUmpanBalikSalah(penjelasanId);
            }
        }

        public void TampilkanMisiSelesai(MisiData misi)
        {
            if (panelSoal != null)
            {
                panelSoal.Sembunyikan();
            }

            kartu.Sembunyikan();
            panelPesan.Tampilkan(
                "Anomali Berhasil Distabilkan!",
                $"Ketiga soal di {misi.Zona} berhasil diselesaikan! Zona waktu ini kini stabil.");
        }

        public void TutupPanel()
        {
            if (panelPesan != null)
            {
                panelPesan.Sembunyikan();
            }

            if (panelDialog != null)
            {
                panelDialog.Sembunyikan();
            }

            if (kartu != null)
            {
                kartu.Sembunyikan();
            }

            if (panelSoal != null)
            {
                panelSoal.Sembunyikan();
            }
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
