using System;
using System.Collections.Generic;
using TenseQuest.Data;
using TenseQuest.Model;
using TenseQuest.Presenter;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

namespace TenseQuest.View
{
    [Serializable]
    public class ZonaMisiKonfigurasi
    {
        public string idMisi;
        public ZonaVisualView visualZona;
        public InteractableView petunjuk1;
        public InteractableView petunjuk2;
        public InteractableView npc;
    }

    // Menghubungkan semua zona anomali di peta (1 atau 4 zona) + Altar Boss ke Model & Presenter.
    public class SceneBootstrap : MonoBehaviour
    {
        [SerializeField] private string idMisi = "PRESENT_M1";
        [SerializeField] private ZonaMisiKonfigurasi[] daftarZona;
        [SerializeField] private int syaratStabilitasAltar = 100;
        [SerializeField] private AnomalyZoneView tampilan;
        [SerializeField] private PemainInteraksiView interaksi;
        [SerializeField] private WizardDuelView tampilanDuelWizard;
        [SerializeField] private CrystalAltarView altarKristal;

        private readonly Dictionary<InteractableView, MissionPresenter> presenterPerObjek =
            new Dictionary<InteractableView, MissionPresenter>();
        private readonly List<MissionPresenter> semuaPresenterZona = new List<MissionPresenter>();

        private WorldProgressModel progresDunia;
        private MissionPresenter presenterAktif;
        private WizardDuelModel modelDuel;
        private WizardDuelPresenter presenterDuel;
        private string kodeDuniaAktif = "PRESENT";
        private bool duelSedangDibuka;
        private bool codexDiAtasDuel;

        private class ProxyTampilanZona : IMissionView
        {
            private readonly AnomalyZoneView induk;
            private readonly ZonaVisualView visualKhusus;

            public ProxyTampilanZona(AnomalyZoneView induk, ZonaVisualView visualKhusus)
            {
                this.induk = induk;
                this.visualKhusus = visualKhusus;
            }

            public void TampilkanPetunjuk(string teks, int terkumpul, int total) =>
                induk.TampilkanPetunjuk(teks, terkumpul, total);

            public void TampilkanPesan(string pesan) =>
                induk.TampilkanPesan(pesan);

            public void TampilkanDialog(string namaNpc, string teks, bool bahasaIndonesia) =>
                induk.TampilkanDialog(namaNpc, teks, bahasaIndonesia);

            public void TampilkanKartu(MisiData misi) =>
                induk.TampilkanKartu(misi);

            public void TampilkanSoal(SoalData soal, int nomor, int total, IReadOnlyList<string> opsiTampil) =>
                induk.TampilkanSoal(soal, nomor, total, opsiTampil);

            public void PerbaruiSusunKata(IReadOnlyList<string> opsiTampil, IReadOnlyList<int> indeksTerpilih) =>
                induk.PerbaruiSusunKata(opsiTampil, indeksTerpilih);

            public void TampilkanBantuan(string teksBantuan) =>
                induk.TampilkanBantuan(teksBantuan);

            public void TampilkanUmpanBalikSalah(string penjelasanId) =>
                induk.TampilkanUmpanBalikSalah(penjelasanId);

            public void TampilkanMisiSelesai(MisiData misi, int stabilitasDunia, bool baruPulih) =>
                induk.TampilkanMisiSelesai(misi, stabilitasDunia, baruPulih);

            public void AturVisualZonaPulih(bool pulih)
            {
                if (visualKhusus != null)
                {
                    visualKhusus.AturPulih(pulih);
                }
                else
                {
                    induk.AturVisualZonaPulih(pulih);
                }
            }

            public void PerbaruiHudProgres(int stabilitasDunia, int jumlahCodexTerbuka) =>
                induk.PerbaruiHudProgres(stabilitasDunia, jumlahCodexTerbuka);

            public void TampilkanCodex(IReadOnlyList<MisiData> kartuTerbuka, int indeksAktif) =>
                induk.TampilkanCodex(kartuTerbuka, indeksAktif);

            public void TutupPanel() => induk.TutupPanel();

            public void KunciGerak(bool terkunci) => induk.KunciGerak(terkunci);
        }

        private int StabilitasSaatIni => progresDunia != null ? progresDunia.AmbilStabilitas(kodeDuniaAktif) : 0;

        private bool AdaPanelMisiTerbuka => presenterAktif != null && presenterAktif.PanelTerbuka;

        private void Start()
        {
            HasilMuat hasil = KontenLoader.Muat(Application.streamingAssetsPath);
            if (!hasil.Berhasil)
            {
                string pesan = string.Join("\n", hasil.Galat.GetRange(0, Mathf.Min(5, hasil.Galat.Count)));
                Debug.LogError("Konten gagal dimuat:\n" + pesan);
                interaksi.enabled = false;
                tampilan.TampilkanGalat(pesan);
                return;
            }

            progresDunia = new WorldProgressModel();
            if (!SiapkanSemuaZona(hasil.Konten))
            {
                return;
            }

            List<MoveAndChangeStep> langkahBoss = hasil.Konten.LangkahBossUntukDunia(kodeDuniaAktif);
            if (tampilanDuelWizard != null && langkahBoss.Count > 0)
            {
                modelDuel = new WizardDuelModel(langkahBoss);
                presenterDuel = new WizardDuelPresenter(tampilanDuelWizard, modelDuel);
                tampilanDuelWizard.RuneDiklik += presenterDuel.KlikRune;
                tampilanDuelWizard.SlotRuneDiklik += presenterDuel.LepasSlotRune;
                tampilanDuelWizard.TombolResetDitekan += presenterDuel.ResetPilihanRune;
                tampilanDuelWizard.TombolCastDitekan += () =>
                {
                    presenterDuel.CastDariPilihanAktif();
                    SegarkanStatusAltar();
                };
                tampilanDuelWizard.TombolTutupDitekan += TutupDuelWizard;
                tampilanDuelWizard.Sembunyikan();
            }

            tampilan.TombolTutupDitekan += () =>
            {
                if (codexDiAtasDuel)
                {
                    TutupCodexSaatDuel();
                    return;
                }

                if (pesanUmumTerbuka)
                {
                    TutupPesanUmum();
                    return;
                }

                presenterAktif?.Tutup();
                SegarkanStatusAltar();
            };
            tampilan.TombolBahasaDitekan += () => presenterAktif?.GantiBahasa();
            tampilan.TombolLanjutDitekan += () => presenterAktif?.LanjutDariDialog();
            tampilan.TombolMulaiDitekan += () => presenterAktif?.MulaiStabilisasi();
            tampilan.TombolBantuanDitekan += () => presenterAktif?.MintaBantuan();
            tampilan.OpsiSoalDipilih += indeks =>
            {
                presenterAktif?.PilihOpsi(indeks);
                SegarkanStatusAltar();
            };
            tampilan.KepinganKataDiklik += indeks => presenterAktif?.KlikKepinganKata(indeks);
            tampilan.SlotKataDiklik += indeks => presenterAktif?.LepasSlotKata(indeks);
            tampilan.TombolResetSusunDitekan += () => presenterAktif?.ResetSusunKata();
            tampilan.TombolKirimSusunDitekan += () =>
            {
                presenterAktif?.KirimSusunKata();
                SegarkanStatusAltar();
            };
            tampilan.TombolCodexDitekan += TanganiTombolCodex;

            interaksi.Dipilih += TanganiInteraksiObjek;

            foreach (MissionPresenter p in semuaPresenterZona)
            {
                p.SinkronkanAwal();
            }

            SegarkanStatusAltar();
            Debug.Log($"Dunia dimuat: {kodeDuniaAktif} ({semuaPresenterZona.Count} zona anomali)");
        }

        private bool SiapkanSemuaZona(KontenGame konten)
        {
            if (daftarZona != null && daftarZona.Length > 0)
            {
                for (int i = 0; i < daftarZona.Length; i++)
                {
                    ZonaMisiKonfigurasi z = daftarZona[i];
                    MisiData misi = konten.CariMisi(z.idMisi);
                    if (misi == null)
                    {
                        LaporkanMisiHilang(z.idMisi);
                        return false;
                    }

                    if (i == 0 && !string.IsNullOrEmpty(misi.IdDunia))
                    {
                        kodeDuniaAktif = misi.IdDunia;
                    }

                    var proxy = new ProxyTampilanZona(tampilan, z.visualZona);
                    var p = new MissionPresenter(proxy, new MissionModel(misi, konten.SoalUntukMisi(z.idMisi)), progres: progresDunia);
                    semuaPresenterZona.Add(p);

                    if (z.petunjuk1 != null) presenterPerObjek[z.petunjuk1] = p;
                    if (z.petunjuk2 != null) presenterPerObjek[z.petunjuk2] = p;
                    if (z.npc != null) presenterPerObjek[z.npc] = p;
                }

                presenterAktif = semuaPresenterZona[0];
                return true;
            }

            // Fallback satu zona
            MisiData tunggal = konten.CariMisi(idMisi);
            if (tunggal == null)
            {
                LaporkanMisiHilang(idMisi);
                return false;
            }

            if (!string.IsNullOrEmpty(tunggal.IdDunia))
            {
                kodeDuniaAktif = tunggal.IdDunia;
            }

            presenterAktif = new MissionPresenter(tampilan, new MissionModel(tunggal, konten.SoalUntukMisi(idMisi)), progres: progresDunia);
            semuaPresenterZona.Add(presenterAktif);
            return true;
        }

        private void LaporkanMisiHilang(string kode)
        {
            string pesan = $"Misi '{kode}' tidak ada di misi.csv";
            Debug.LogError("Konten gagal dimuat:\n" + pesan);
            interaksi.enabled = false;
            tampilan.TampilkanGalat(pesan);
        }

        private void TanganiInteraksiObjek(InteractableView objek)
        {
            if (duelSedangDibuka || AdaPanelMisiTerbuka)
            {
                return;
            }

            if (objek.Jenis == JenisInteraksi.AltarBoss)
            {
                InteraksiAltarKristal();
                return;
            }

            if (presenterPerObjek.TryGetValue(objek, out MissionPresenter pZona))
            {
                presenterAktif = pZona;
            }

            if (presenterAktif == null)
            {
                return;
            }

            if (objek.Jenis == JenisInteraksi.Petunjuk)
            {
                presenterAktif.PeriksaPetunjuk(objek.IndeksPetunjuk);
            }
            else
            {
                presenterAktif.BicaraDenganNpc();
            }
        }

        private void InteraksiAltarKristal()
        {
            if (AdaPanelMisiTerbuka || duelSedangDibuka)
            {
                return;
            }

            if (modelDuel != null && modelDuel.KristalDuniaDiraih)
            {
                BukaPesanUmum("Present Crystal sudah berhasil dipulihkan! Clockwork Town kini stabil sepenuhnya.");
                return;
            }

            if (StabilitasSaatIni < syaratStabilitasAltar || presenterDuel == null)
            {
                BukaPesanUmum(
                    $"Altar Kristal belum aktif (Timeline Stability: {StabilitasSaatIni}% / {syaratStabilitasAltar}%). Pulihkan keempat zona anomali di Clockwork Town terlebih dahulu!");
                return;
            }

            duelSedangDibuka = true;
            tampilan.KunciGerak(true);
            tampilanDuelWizard.ResetDanBuka();
            presenterDuel.MulaiDuel();
        }

        private void BukaPesanUmum(string pesan)
        {
            if (presenterAktif == null && semuaPresenterZona.Count > 0)
            {
                presenterAktif = semuaPresenterZona[0];
            }

            // Gunakan PanelPesan lewat presenterAktif atau langsung kunci gerak
            tampilan.KunciGerak(true);
            tampilan.TampilkanPesan(pesan);
            // Tandai panel pesan aktif pada presenterAktif dengan aman bila perlu ditutup lewat TombolTutup
            duelSedangDibuka = false;
            pesanUmumTerbuka = true;
        }

        private bool pesanUmumTerbuka;

        private void TanganiTombolCodex()
        {
            if (pesanUmumTerbuka)
            {
                TutupPesanUmum();
                return;
            }

            if (duelSedangDibuka)
            {
                if (codexDiAtasDuel)
                {
                    TutupCodexSaatDuel();
                }
                else if (progresDunia != null && progresDunia.KartuCodexTerbuka.Count > 0)
                {
                    codexDiAtasDuel = true;
                    tampilan.TampilkanCodex(progresDunia.KartuCodexTerbuka, progresDunia.KartuCodexTerbuka.Count - 1);
                }

                return;
            }

            presenterAktif?.ToggleCodex();
        }

        private void TutupPesanUmum()
        {
            pesanUmumTerbuka = false;
            tampilan.TutupPanel();
            tampilan.KunciGerak(false);
        }

        private void TutupCodexSaatDuel()
        {
            codexDiAtasDuel = false;
            if (tampilan.PanelCodex != null)
            {
                tampilan.PanelCodex.Sembunyikan();
            }
        }

        private void TutupDuelWizard()
        {
            TutupCodexSaatDuel();
            duelSedangDibuka = false;
            if (tampilanDuelWizard != null)
            {
                tampilanDuelWizard.Sembunyikan();
            }

            tampilan.KunciGerak(false);
            SegarkanStatusAltar();
        }

        private void SegarkanStatusAltar()
        {
            if (pesanUmumTerbuka && !tampilan.PanelPesan.Terbuka)
            {
                pesanUmumTerbuka = false;
            }

            if (altarKristal == null)
            {
                return;
            }

            bool kristalDiraih = modelDuel != null && modelDuel.KristalDuniaDiraih;
            altarKristal.AturStatus(StabilitasSaatIni, syaratStabilitasAltar, kristalDiraih);
        }

        private void Update()
        {
            Keyboard papanKetik = Keyboard.current;
            if (papanKetik == null)
            {
                return;
            }

            if (papanKetik.escapeKey.wasPressedThisFrame)
            {
                if (codexDiAtasDuel)
                {
                    TutupCodexSaatDuel();
                }
                else if (duelSedangDibuka)
                {
                    TutupDuelWizard();
                }
                else if (pesanUmumTerbuka)
                {
                    TutupPesanUmum();
                }
                else if (AdaPanelMisiTerbuka)
                {
                    presenterAktif.Tutup();
                }
                else
                {
                    Application.Quit();
                }
            }
            else if (papanKetik.f5Key.wasPressedThisFrame)
            {
                SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
            }
            else if (papanKetik.f11Key.wasPressedThisFrame)
            {
                if (Screen.fullScreen)
                {
                    Screen.SetResolution(1366, 768, FullScreenMode.Windowed);
                }
                else
                {
                    Resolution asli = Screen.currentResolution;
                    Screen.SetResolution(asli.width, asli.height, FullScreenMode.FullScreenWindow);
                }
            }
        }
    }
}
