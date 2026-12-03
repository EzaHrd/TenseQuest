using System;
using System.Collections.Generic;
using TenseQuest.Model;
using TenseQuest.Presenter;
using TMPro;
using UnityEngine;

namespace TenseQuest.View
{
    // Panel pertarungan boss Time Wizard ("Move & Change") berbasis klik Word Runes.
    public class WizardDuelView : MonoBehaviour, IWizardDuelView
    {
        private static readonly Color WarnaMove = new Color(0.11f, 0.44f, 0.68f, 1f);
        private static readonly Color WarnaChange = new Color(0.46f, 0.22f, 0.64f, 1f);
        private static readonly Color WarnaMoveChange = new Color(0.72f, 0.26f, 0.12f, 1f);

        private static readonly Color WarnaRuneAktif = new Color(0.15f, 0.28f, 0.44f, 1f);
        private static readonly Color WarnaRuneTerpakai = new Color(0.68f, 0.66f, 0.61f, 0.65f);
        private static readonly Color WarnaTeksTerang = new Color(0.98f, 0.96f, 0.92f, 1f);
        private static readonly Color WarnaTeksRedup = new Color(0.28f, 0.27f, 0.25f, 0.85f);

        private static readonly Color WarnaBannerBenar = new Color(0.86f, 0.96f, 0.89f, 1f);
        private static readonly Color WarnaTeksBenar = new Color(0.10f, 0.34f, 0.18f, 1f);
        private static readonly Color WarnaBannerPeringatan = new Color(0.99f, 0.92f, 0.78f, 1f);
        private static readonly Color WarnaTeksPeringatan = new Color(0.44f, 0.22f, 0.05f, 1f);
        private static readonly Color WarnaBannerOliver = new Color(0.85f, 0.94f, 0.99f, 1f);
        private static readonly Color WarnaTeksOliver = new Color(0.09f, 0.25f, 0.42f, 1f);

        [Header("Header Duel")]
        [SerializeField] private TMP_Text teksNamaBoss;
        [SerializeField] private TMP_Text teksNomorLangkah;
        [SerializeField] private TMP_Text teksKesempatan;
        [SerializeField] private TMP_Text teksSpellCombo;
        [SerializeField] private UnityEngine.UI.Button tombolTutup;

        [Header("Papan Transformasi Move & Change")]
        [SerializeField] private TMP_Text teksLabelAwal;
        [SerializeField] private TMP_Text teksKalimatAwal;
        [SerializeField] private UnityEngine.UI.Image latarBadgePerintah;
        [SerializeField] private TMP_Text teksBadgePerintah;
        [SerializeField] private TMP_Text teksInstruksiTarget;

        [Header("Arena Word Runes")]
        [SerializeField] private GameObject grupArenaAktif;
        [SerializeField] private TMP_Text teksSlotKosong;
        [SerializeField] private UnityEngine.UI.Button[] tombolSlotRune;
        [SerializeField] private TMP_Text[] teksSlotRune;
        [SerializeField] private UnityEngine.UI.Button[] tombolBankRune;
        [SerializeField] private UnityEngine.UI.Image[] latarBankRune;
        [SerializeField] private TMP_Text[] teksBankRune;
        [SerializeField] private UnityEngine.UI.Button tombolResetRune;
        [SerializeField] private UnityEngine.UI.Button tombolCast;

        [Header("Umpan Balik & Professor Oliver")]
        [SerializeField] private GameObject kotakStatus;
        [SerializeField] private UnityEngine.UI.Image latarKotakStatus;
        [SerializeField] private TMP_Text teksKotakStatus;

        [Header("Layar Kemenangan Duel")]
        [SerializeField] private GameObject grupMenang;
        [SerializeField] private TMP_Text teksRingkasanMenang;
        [SerializeField] private UnityEngine.UI.Button tombolSelesaiDuel;

        private bool pertahankanPesanTransisi;

        public event Action<int> RuneDiklik;
        public event Action<int> SlotRuneDiklik;
        public event Action TombolResetDitekan;
        public event Action TombolCastDitekan;
        public event Action TombolTutupDitekan;

        public bool Terbuka => gameObject.activeSelf;

        private void Awake()
        {
            if (tombolTutup != null)
            {
                tombolTutup.onClick.AddListener(() => TombolTutupDitekan?.Invoke());
            }

            if (tombolSelesaiDuel != null)
            {
                tombolSelesaiDuel.onClick.AddListener(() => TombolTutupDitekan?.Invoke());
            }

            if (tombolResetRune != null)
            {
                tombolResetRune.onClick.AddListener(() => TombolResetDitekan?.Invoke());
            }

            if (tombolCast != null)
            {
                tombolCast.onClick.AddListener(() => TombolCastDitekan?.Invoke());
            }

            DaftarkanKlikIndeks(tombolBankRune, indeks => RuneDiklik?.Invoke(indeks));
            DaftarkanKlikIndeks(tombolSlotRune, indeks => SlotRuneDiklik?.Invoke(indeks));
        }

        public void ResetDanBuka()
        {
            pertahankanPesanTransisi = false;
            if (kotakStatus != null)
            {
                kotakStatus.SetActive(false);
            }

            if (grupMenang != null)
            {
                grupMenang.SetActive(false);
            }

            if (grupArenaAktif != null)
            {
                grupArenaAktif.SetActive(true);
            }

            gameObject.SetActive(true);
        }

        public void Sembunyikan()
        {
            gameObject.SetActive(false);
        }

        public void TampilkanLangkah(
            MoveAndChangeStep langkah,
            int nomorLangkah,
            int totalLangkah,
            int sisaKesempatan,
            int comboSaatIni)
        {
            if (langkah == null)
            {
                return;
            }

            if (grupMenang != null) grupMenang.SetActive(false);
            if (grupArenaAktif != null) grupArenaAktif.SetActive(true);

            if (teksNamaBoss != null) teksNamaBoss.text = langkah.NamaBoss.ToUpperInvariant();
            if (teksNomorLangkah != null) teksNomorLangkah.text = $"LANGKAH {nomorLangkah} / {totalLangkah}";
            PerbaruiLabelKesempatanDanCombo(sisaKesempatan, comboSaatIni);

            if (teksLabelAwal != null) teksLabelAwal.text = langkah.LabelAwal;
            if (teksKalimatAwal != null) teksKalimatAwal.text = langkah.KalimatAwal;

            AturBadgePerintah(langkah.JenisPerintah);
            if (teksInstruksiTarget != null)
            {
                teksInstruksiTarget.text = $"Target Mantra:  {langkah.InstruksiTarget}";
            }

            if (!pertahankanPesanTransisi && kotakStatus != null)
            {
                kotakStatus.SetActive(false);
            }

            pertahankanPesanTransisi = false;
            gameObject.SetActive(true);
        }

        public void PerbaruiRuneDanSlot(IReadOnlyList<string> runeTampil, IReadOnlyList<int> indeksTerpilih)
        {
            int jumlahBank = runeTampil != null ? runeTampil.Count : 0;
            int jumlahSlot = indeksTerpilih != null ? indeksTerpilih.Count : 0;

            if (teksSlotKosong != null)
            {
                teksSlotKosong.gameObject.SetActive(jumlahSlot == 0);
            }

            if (tombolSlotRune != null)
            {
                for (int i = 0; i < tombolSlotRune.Length; i++)
                {
                    bool aktif = i < jumlahSlot && indeksTerpilih[i] >= 0 && indeksTerpilih[i] < jumlahBank;
                    if (tombolSlotRune[i] != null)
                    {
                        tombolSlotRune[i].gameObject.SetActive(aktif);
                    }

                    if (aktif && teksSlotRune != null && i < teksSlotRune.Length && teksSlotRune[i] != null)
                    {
                        teksSlotRune[i].text = runeTampil[indeksTerpilih[i]];
                    }
                }
            }

            var terpakai = new HashSet<int>();
            if (indeksTerpilih != null)
            {
                for (int i = 0; i < indeksTerpilih.Count; i++)
                {
                    terpakai.Add(indeksTerpilih[i]);
                }
            }

            if (tombolBankRune != null)
            {
                for (int i = 0; i < tombolBankRune.Length; i++)
                {
                    bool aktif = i < jumlahBank;
                    if (tombolBankRune[i] != null)
                    {
                        tombolBankRune[i].gameObject.SetActive(aktif);
                    }

                    if (!aktif)
                    {
                        continue;
                    }

                    bool dipakai = terpakai.Contains(i);
                    if (teksBankRune != null && i < teksBankRune.Length && teksBankRune[i] != null)
                    {
                        teksBankRune[i].text = runeTampil[i];
                        teksBankRune[i].color = dipakai ? WarnaTeksRedup : WarnaTeksTerang;
                    }

                    if (latarBankRune != null && i < latarBankRune.Length && latarBankRune[i] != null)
                    {
                        latarBankRune[i].color = dipakai ? WarnaRuneTerpakai : WarnaRuneAktif;
                    }
                }
            }

            if (tombolCast != null)
            {
                tombolCast.interactable = jumlahSlot > 0;
            }
        }

        public void TampilkanMantraBenar(string kalimatBaru, int comboSaatIni)
        {
            TampilkanBanner(
                WarnaBannerBenar,
                WarnaTeksBenar,
                $"Mantra Tepat! '{kalimatBaru}' dikunci ke papan — Spell Combo x{comboSaatIni}!");
            pertahankanPesanTransisi = true;
        }

        public void TampilkanCobaLagi(int sisaKesempatan)
        {
            PerbaruiLabelKesempatanDanCombo(sisaKesempatan, 0);
            TampilkanBanner(
                WarnaBannerPeringatan,
                WarnaTeksPeringatan,
                $"Mantra belum tepat! Periksa pola kalimat target — sisa {sisaKesempatan} kesempatan lagi (tekan [Tab] untuk membuka Codex).");
            pertahankanPesanTransisi = false;
        }

        public void TampilkanPenyelamatanOliver(string kalimatStabil, string tipsOliverId)
        {
            TampilkanBanner(
                WarnaBannerOliver,
                WarnaTeksOliver,
                $"Bantuan Professor Oliver: '{kalimatStabil}' dikunci ke papan agar rantai tidak putus! Tips: {tipsOliverId}");
            pertahankanPesanTransisi = true;
        }

        public void TampilkanDuelSelesai(int langkahBenarMandiri, int totalLangkah, int maxCombo)
        {
            if (grupArenaAktif != null)
            {
                grupArenaAktif.SetActive(false);
            }

            if (grupMenang != null)
            {
                grupMenang.SetActive(true);
            }

            if (teksNomorLangkah != null)
            {
                teksNomorLangkah.text = "DUEL SELESAI";
            }

            PerbaruiLabelKesempatanDanCombo(WizardDuelModel.KesempatanPerLangkah, maxCombo);

            if (teksRingkasanMenang != null)
            {
                teksRingkasanMenang.text =
                    $"Mantra Time Wizard berhasil dipatahkan!\n\n" +
                    $"• Langkah Mandiri Berhasil:  {langkahBenarMandiri} dari {totalLangkah}\n" +
                    $"• Spell Combo Tertinggi:  x{maxCombo}\n\n" +
                    $"Present Crystal kini telah stabil dan siap dikembalikan ke Chronos Core!";
            }

            gameObject.SetActive(true);
        }

        private void PerbaruiLabelKesempatanDanCombo(int sisaKesempatan, int combo)
        {
            if (teksKesempatan != null)
            {
                string simbol = sisaKesempatan >= 2 ? "●●" : (sisaKesempatan == 1 ? "●-" : "--");
                teksKesempatan.text = $"COBA: {simbol} ({sisaKesempatan}/2)";
            }

            if (teksSpellCombo != null)
            {
                teksSpellCombo.text = $"COMBO x{combo}";
                teksSpellCombo.color = combo >= 2
                    ? new Color(1f, 0.86f, 0.36f, 1f)
                    : new Color(0.84f, 0.88f, 0.94f, 1f);
            }
        }

        private void AturBadgePerintah(WizardCommandType jenis)
        {
            if (teksBadgePerintah == null || latarBadgePerintah == null)
            {
                return;
            }

            switch (jenis)
            {
                case WizardCommandType.Move:
                    latarBadgePerintah.color = WarnaMove;
                    teksBadgePerintah.text = "► MOVE";
                    break;
                case WizardCommandType.Change:
                    latarBadgePerintah.color = WarnaChange;
                    teksBadgePerintah.text = "◄► CHANGE";
                    break;
                default:
                    latarBadgePerintah.color = WarnaMoveChange;
                    teksBadgePerintah.text = "► MOVE + CHANGE ◄";
                    break;
            }
        }

        private void TampilkanBanner(Color warnaLatar, Color warnaTeks, string pesan)
        {
            if (kotakStatus == null || teksKotakStatus == null)
            {
                return;
            }

            if (latarKotakStatus != null)
            {
                latarKotakStatus.color = warnaLatar;
            }

            teksKotakStatus.color = warnaTeks;
            teksKotakStatus.text = pesan;
            kotakStatus.SetActive(true);
        }

        private static void DaftarkanKlikIndeks(UnityEngine.UI.Button[] daftar, Action<int> aksiKlik)
        {
            if (daftar == null)
            {
                return;
            }

            for (int i = 0; i < daftar.Length; i++)
            {
                if (daftar[i] == null)
                {
                    continue;
                }

                int idx = i;
                daftar[i].onClick.AddListener(() => aksiKlik(idx));
            }
        }
    }
}
