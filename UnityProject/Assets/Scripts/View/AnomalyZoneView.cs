using System;
using System.Collections.Generic;
using TenseQuest.Model;
using TenseQuest.Presenter;
using UnityEngine;

namespace TenseQuest.View
{
    // Menampilkan panel petunjuk, dialog, kartu Chronos Tuner, 3 soal misi, HUD stabilitas, Codex, & visual Before->After.
    public class AnomalyZoneView : MonoBehaviour, IMissionView
    {
        [SerializeField] private PanelTeksView panelPesan;
        [SerializeField] private PanelTeksView panelDialog;
        [SerializeField] private ChronosTunerView kartu;
        [SerializeField] private PanelSoalView panelSoal;
        [SerializeField] private PanelCodexView panelCodex;
        [SerializeField] private HudProgresView hudProgres;
        [SerializeField] private ZonaVisualView zonaVisual;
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
        public event Action TombolCodexDitekan;

        public PanelTeksView PanelPesan => panelPesan;
        public PanelTeksView PanelDialog => panelDialog;
        public ChronosTunerView Kartu => kartu;
        public PanelSoalView PanelSoal => panelSoal;
        public PanelCodexView PanelCodex => panelCodex;
        public HudProgresView HudProgres => hudProgres;
        public ZonaVisualView ZonaVisual => zonaVisual;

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

            if (panelCodex != null)
            {
                panelCodex.TombolTutupDitekan += () => TombolTutupDitekan?.Invoke();
            }

            if (hudProgres != null)
            {
                hudProgres.TombolCodexDitekan += () => TombolCodexDitekan?.Invoke();
            }

            TutupPanel();
        }

        public void TampilkanPetunjuk(string teks, int terkumpul, int total)
        {
            panelPesan.Tampilkan($"Petunjuk terkumpul {terkumpul}/{total}", teks);
        }

        public void TampilkanPesan(string pesan)
        {
            panelPesan.Tampilkan("Informasi Chronos", pesan);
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

        public void TampilkanMisiSelesai(MisiData misi, int stabilitasDunia, bool baruPulih)
        {
            if (panelSoal != null)
            {
                panelSoal.Sembunyikan();
            }

            kartu.Sembunyikan();
            if (baruPulih)
            {
                panelPesan.Tampilkan(
                    "Anomali Berhasil Distabilkan! (+25%)",
                    $"Zona {misi.Zona} telah pulih! Timeline Stability kini {stabilitasDunia}% dan kartu Chronos Codex '{misi.JudulKartu}' terbuka (tekan Tab kapan saja).");
            }
            else
            {
                panelPesan.Tampilkan(
                    "Zona Sudah Stabil",
                    $"{misi.Zona} sudah pulih (Timeline Stability: {stabilitasDunia}%). Tekan Tab untuk melihat kartu Chronos Codex.");
            }
        }

        public void AturVisualZonaPulih(bool pulih)
        {
            if (zonaVisual != null)
            {
                zonaVisual.AturPulih(pulih);
            }
        }

        public void PerbaruiHudProgres(int stabilitasDunia, int jumlahCodexTerbuka)
        {
            if (hudProgres != null)
            {
                hudProgres.Perbarui(stabilitasDunia, jumlahCodexTerbuka);
            }
        }

        public void TampilkanCodex(IReadOnlyList<MisiData> kartuTerbuka, int indeksAktif)
        {
            if (panelCodex != null)
            {
                panelCodex.Tampilkan(kartuTerbuka, indeksAktif);
            }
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

            if (panelCodex != null)
            {
                panelCodex.Sembunyikan();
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
