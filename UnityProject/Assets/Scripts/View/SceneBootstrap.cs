using System.Collections.Generic;
using TenseQuest.Data;
using TenseQuest.Model;
using TenseQuest.Presenter;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

namespace TenseQuest.View
{
    // Satu-satunya tempat yang membuat Model dan Presenter lalu menyambungkannya ke View.
    public class SceneBootstrap : MonoBehaviour
    {
        [SerializeField] private string idMisi = "PRESENT_M1";
        [SerializeField] private int syaratStabilitasAltar = 25;
        [SerializeField] private AnomalyZoneView tampilan;
        [SerializeField] private PemainInteraksiView interaksi;
        [SerializeField] private WizardDuelView tampilanDuelWizard;
        [SerializeField] private CrystalAltarView altarKristal;

        private MissionPresenter presenter;
        private WizardDuelModel modelDuel;
        private WizardDuelPresenter presenterDuel;
        private bool duelSedangDibuka;
        private bool codexDiAtasDuel;

        private void Start()
        {
            HasilMuat hasil = KontenLoader.Muat(Application.streamingAssetsPath);
            MisiData misi = hasil.Berhasil ? hasil.Konten.CariMisi(idMisi) : null;
            if (misi == null)
            {
                string pesan = hasil.Berhasil
                    ? $"Misi '{idMisi}' tidak ada di misi.csv"
                    : string.Join("\n", hasil.Galat.GetRange(0, Mathf.Min(5, hasil.Galat.Count)));
                Debug.LogError("Konten gagal dimuat:\n" + pesan);
                interaksi.enabled = false;
                tampilan.TampilkanGalat(pesan);
                return;
            }

            List<SoalData> daftarSoal = hasil.Konten.SoalUntukMisi(idMisi);
            var progresDunia = new WorldProgressModel();
            presenter = new MissionPresenter(tampilan, new MissionModel(misi, daftarSoal), progres: progresDunia);

            string idDunia = string.IsNullOrEmpty(misi.IdDunia) ? "PRESENT" : misi.IdDunia;
            List<MoveAndChangeStep> langkahBoss = hasil.Konten.LangkahBossUntukDunia(idDunia);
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

                presenter.Tutup();
                SegarkanStatusAltar();
            };
            tampilan.TombolBahasaDitekan += presenter.GantiBahasa;
            tampilan.TombolLanjutDitekan += presenter.LanjutDariDialog;
            tampilan.TombolMulaiDitekan += presenter.MulaiStabilisasi;
            tampilan.TombolBantuanDitekan += presenter.MintaBantuan;
            tampilan.OpsiSoalDipilih += indeks =>
            {
                presenter.PilihOpsi(indeks);
                SegarkanStatusAltar();
            };
            tampilan.KepinganKataDiklik += presenter.KlikKepinganKata;
            tampilan.SlotKataDiklik += presenter.LepasSlotKata;
            tampilan.TombolResetSusunDitekan += presenter.ResetSusunKata;
            tampilan.TombolKirimSusunDitekan += () =>
            {
                presenter.KirimSusunKata();
                SegarkanStatusAltar();
            };
            tampilan.TombolCodexDitekan += TanganiTombolCodex;

            interaksi.Dipilih += objek =>
            {
                if (duelSedangDibuka)
                {
                    return;
                }

                if (objek.Jenis == JenisInteraksi.Petunjuk)
                {
                    presenter.PeriksaPetunjuk(objek.IndeksPetunjuk);
                }
                else if (objek.Jenis == JenisInteraksi.AltarBoss)
                {
                    InteraksiAltarKristal();
                }
                else
                {
                    presenter.BicaraDenganNpc();
                }
            };

            presenter.SinkronkanAwal();
            SegarkanStatusAltar();
            Debug.Log("Misi dimuat: " + misi.IdMisi);
        }

        private void InteraksiAltarKristal()
        {
            if (presenter.PanelTerbuka || duelSedangDibuka)
            {
                return;
            }

            if (modelDuel != null && modelDuel.KristalDuniaDiraih)
            {
                tampilan.KunciGerak(true);
                tampilan.TampilkanPesan("Present Crystal sudah berhasil dipulihkan! Dunia ini telah stabil.");
                return;
            }

            if (presenter.StabilitasDunia < syaratStabilitasAltar || presenterDuel == null)
            {
                tampilan.KunciGerak(true);
                tampilan.TampilkanPesan(
                    $"Altar Kristal belum aktif (Timeline Stability: {presenter.StabilitasDunia}%/{syaratStabilitasAltar}%). Pulihkan zona anomali terlebih dahulu!");
                return;
            }

            duelSedangDibuka = true;
            tampilan.KunciGerak(true);
            tampilanDuelWizard.ResetDanBuka();
            presenterDuel.MulaiDuel();
        }

        private void TanganiTombolCodex()
        {
            if (duelSedangDibuka)
            {
                if (codexDiAtasDuel)
                {
                    TutupCodexSaatDuel();
                }
                else if (presenter.KartuCodexTerbuka.Count > 0)
                {
                    codexDiAtasDuel = true;
                    tampilan.TampilkanCodex(presenter.KartuCodexTerbuka, presenter.KartuCodexTerbuka.Count - 1);
                }

                return;
            }

            presenter.ToggleCodex();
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
            if (altarKristal == null)
            {
                return;
            }

            bool siap = presenter != null && presenter.StabilitasDunia >= syaratStabilitasAltar;
            bool kristalDiraih = modelDuel != null && modelDuel.KristalDuniaDiraih;
            altarKristal.AturStatus(siap, kristalDiraih);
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
                else if (presenter != null && presenter.PanelTerbuka)
                {
                    presenter.Tutup();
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
