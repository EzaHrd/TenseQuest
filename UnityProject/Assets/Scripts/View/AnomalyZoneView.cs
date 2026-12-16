using System;
using System.Collections.Generic;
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
        public event Action<int> OpsiDipilih;
        public event Action<int> KepingDitaruh;
        public event Action<int> SlotDiambil;
        public event Action KirimDitekan;
        public event Action BantuanDitekan;
        public event Action TutupBantuanDitekan;

        private SoalView soal;
        private EfekZonaView efekZona;
        // Di peta dunia, efek rusak dan pulih dipasang per zona (bukan selubung layar penuh).
        [SerializeField] private ZonaAnomaliView zonaLokal;
        private StabilityHudView hud;

        public PanelTeksView PanelPesan => panelPesan;
        public PanelTeksView PanelDialog => panelDialog;
        public ChronosTunerView Kartu => kartu;
        public SoalView Soal => soal;

        private void Awake()
        {
            Transform canvas = panelDialog.GetComponentInParent<Canvas>(true).transform;
            if (zonaLokal == null)
            {
                efekZona = EfekZonaView.Buat();
            }

            hud = StabilityHudView.Buat(canvas);
            hud.transform.SetAsFirstSibling();
            soal = SoalView.Buat(canvas);
            soal.OpsiDipilih += i => OpsiDipilih?.Invoke(i);
            soal.KepingDitaruh += i => KepingDitaruh?.Invoke(i);
            soal.SlotDiambil += i => SlotDiambil?.Invoke(i);
            soal.KirimDitekan += () => KirimDitekan?.Invoke();
            soal.BantuanDitekan += () => BantuanDitekan?.Invoke();
            soal.TutupBantuanDitekan += () => TutupBantuanDitekan?.Invoke();
            soal.TutupDitekan += () => TombolTutupDitekan?.Invoke();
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

        public void TampilkanInfoDunia(string judul, string pesan)
        {
            KunciGerak(true);
            panelPesan.Tampilkan(string.IsNullOrEmpty(judul) ? "Catatan Dunia" : judul, pesan);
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

        public void TampilkanSoalPilihanGanda(int nomor, int total, string kalimat, string[] opsi)
        {
            kartu.Sembunyikan();
            soal.TampilkanPilihanGanda(nomor, total, kalimat, opsi);
        }

        public void TampilkanSoalSusunKata(int nomor, int total, string kalimat, string[] keping)
        {
            kartu.Sembunyikan();
            soal.TampilkanSusunKata(nomor, total, kalimat, keping);
        }

        public void PerbaruiSlot(string[] keping, IReadOnlyList<int> kepingDiSlot) => soal.PerbaruiSlot(keping, kepingDiSlot);

        public void TampilkanUmpanBalikSalah(string penjelasan)
        {
            Suara.Sfx(JenisSfx.JawabanSalah);
            soal.TampilkanUmpanBalikSalah(penjelasan);
        }

        public void TampilkanBantuan(string bantuan)
        {
            Suara.Sfx(JenisSfx.Bantuan);
            soal.TampilkanBantuan(bantuan);
        }

        public void SembunyikanBantuan() => soal.SembunyikanBantuan();

        // Hasil ditampilkan di panel soal; efek pulih baru berjalan lewat PulihkanZona setelah panel ditutup.
        public void TampilkanMisiSelesai(int stabilityBaru, string namaKartuCodex) => soal.TampilkanSelesai(stabilityBaru, namaKartuCodex);

        public void PerbaruiStability(int persen) => hud.Perbarui(persen);

        public void PulihkanZona(string namaKartuCodex)
        {
            if (zonaLokal != null)
            {
                zonaLokal.Pulihkan();
            }
            else
            {
                efekZona.Pulihkan();
            }
            Suara.Sfx(JenisSfx.ZonaPulih);
            Suara.Sfx(JenisSfx.StabilityNaik);
            hud.TampilkanKartuCodex(namaKartuCodex);
        }

        // Zona yang sedang dikerjakan: efek pulih dijalankan pada zona ini.
        public ZonaAnomaliView ZonaAktif
        {
            get => zonaLokal;
            set => zonaLokal = value;
        }

        // Dipakai saat memuat save: zona yang sudah pulih langsung tampil pulih.
        public void TandaiZonaPulih(ZonaAnomaliView zona)
        {
            zona?.Pulihkan(false);
        }

        public void TutupPanel()
        {
            panelPesan.Sembunyikan();
            panelDialog.Sembunyikan();
            kartu.Sembunyikan();
            soal.Sembunyikan();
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
