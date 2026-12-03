using System;
using System.Collections.Generic;
using TenseQuest.Model;
using TMPro;
using UnityEngine;

namespace TenseQuest.View
{
    // Panel 3 soal kontekstual: Pilihan Ganda & Word-Crystal Slots, Bantuan, dan umpan balik ID.
    public class PanelSoalView : MonoBehaviour
    {
        private static readonly Color WarnaBankAktif = new Color(0.17f, 0.36f, 0.52f, 1f);
        private static readonly Color WarnaBankTerpakai = new Color(0.72f, 0.70f, 0.64f, 0.65f);
        private static readonly Color WarnaTeksTerang = new Color(0.97f, 0.96f, 0.93f, 1f);
        private static readonly Color WarnaTeksRedup = new Color(0.28f, 0.27f, 0.25f, 0.8f);

        [Header("Header & Kalimat Soal")]
        [SerializeField] private TMP_Text labelNomorSoal;
        [SerializeField] private TMP_Text labelTipeSoal;
        [SerializeField] private TMP_Text teksKalimatSoal;
        [SerializeField] private UnityEngine.UI.Button tombolBantuan;
        [SerializeField] private UnityEngine.UI.Button tombolTutup;

        [Header("Mode Pilihan Ganda")]
        [SerializeField] private GameObject grupPilihanGanda;
        [SerializeField] private UnityEngine.UI.Button[] tombolOpsi;
        [SerializeField] private TMP_Text[] teksOpsi;

        [Header("Mode Susun Kata (Word-Crystal Slots)")]
        [SerializeField] private GameObject grupSusunKata;
        [SerializeField] private TMP_Text teksPetunjukSlotKosong;
        [SerializeField] private UnityEngine.UI.Button[] tombolSlot;
        [SerializeField] private TMP_Text[] teksSlot;
        [SerializeField] private UnityEngine.UI.Button[] tombolKepingan;
        [SerializeField] private UnityEngine.UI.Image[] latarKepingan;
        [SerializeField] private TMP_Text[] teksKepingan;
        [SerializeField] private UnityEngine.UI.Button tombolResetSusun;
        [SerializeField] private UnityEngine.UI.Button tombolKirimSusun;

        [Header("Bantuan & Umpan Balik Bahasa Indonesia")]
        [SerializeField] private GameObject kotakBantuan;
        [SerializeField] private TMP_Text teksBantuan;
        [SerializeField] private GameObject kotakUmpanBalik;
        [SerializeField] private TMP_Text teksUmpanBalik;

        public event Action<int> OpsiDipilih;
        public event Action<int> KepinganKataDiklik;
        public event Action<int> SlotKataDiklik;
        public event Action TombolResetSusunDitekan;
        public event Action TombolKirimSusunDitekan;
        public event Action TombolBantuanDitekan;
        public event Action TombolTutupDitekan;

        public bool Terbuka => gameObject.activeSelf;

        private void Awake()
        {
            if (tombolBantuan != null)
            {
                tombolBantuan.onClick.AddListener(() => TombolBantuanDitekan?.Invoke());
            }

            if (tombolTutup != null)
            {
                tombolTutup.onClick.AddListener(() => TombolTutupDitekan?.Invoke());
            }

            if (tombolResetSusun != null)
            {
                tombolResetSusun.onClick.AddListener(() => TombolResetSusunDitekan?.Invoke());
            }

            if (tombolKirimSusun != null)
            {
                tombolKirimSusun.onClick.AddListener(() => TombolKirimSusunDitekan?.Invoke());
            }

            DaftarkanKlikIndeks(tombolOpsi, indeks => OpsiDipilih?.Invoke(indeks));
            DaftarkanKlikIndeks(tombolKepingan, indeks => KepinganKataDiklik?.Invoke(indeks));
            DaftarkanKlikIndeks(tombolSlot, indeks => SlotKataDiklik?.Invoke(indeks));
        }

        public void TampilkanSoal(SoalData soal, int nomor, int total, IReadOnlyList<string> opsiTampil)
        {
            if (soal == null)
            {
                return;
            }

            if (labelNomorSoal != null)
            {
                labelNomorSoal.text = $"SOAL {nomor} DARI {total}";
            }

            bool susunKata = soal.Tipe == TipeSoal.SusunKata;
            if (labelTipeSoal != null)
            {
                labelTipeSoal.text = susunKata ? "WORD-CRYSTAL SLOTS" : "PILIHAN GANDA";
            }

            if (teksKalimatSoal != null)
            {
                teksKalimatSoal.text = soal.KalimatSoal;
            }

            if (kotakBantuan != null)
            {
                kotakBantuan.SetActive(false);
            }

            if (kotakUmpanBalik != null)
            {
                kotakUmpanBalik.SetActive(false);
            }

            if (grupPilihanGanda != null)
            {
                grupPilihanGanda.SetActive(!susunKata);
            }

            if (grupSusunKata != null)
            {
                grupSusunKata.SetActive(susunKata);
            }

            if (susunKata)
            {
                AturSusunKata(opsiTampil, Array.Empty<int>());
            }
            else
            {
                AturPilihanGanda(opsiTampil);
            }

            gameObject.SetActive(true);
        }

        public void PerbaruiSusunKata(IReadOnlyList<string> opsiTampil, IReadOnlyList<int> indeksTerpilih)
        {
            AturSusunKata(opsiTampil, indeksTerpilih);
        }

        public void TampilkanBantuan(string bantuanId)
        {
            if (teksBantuan != null)
            {
                teksBantuan.text = $"Bantuan: {bantuanId}";
            }

            if (kotakBantuan != null)
            {
                kotakBantuan.SetActive(true);
            }
        }

        public void TampilkanUmpanBalikSalah(string penjelasanId)
        {
            if (teksUmpanBalik != null)
            {
                teksUmpanBalik.text = $"Belum tepat — coba lagi: {penjelasanId}";
            }

            if (kotakUmpanBalik != null)
            {
                kotakUmpanBalik.SetActive(true);
            }
        }

        public void Sembunyikan()
        {
            gameObject.SetActive(false);
        }

        private void AturPilihanGanda(IReadOnlyList<string> opsiTampil)
        {
            if (tombolOpsi == null)
            {
                return;
            }

            int jumlah = opsiTampil != null ? opsiTampil.Count : 0;
            for (int i = 0; i < tombolOpsi.Length; i++)
            {
                bool aktif = i < jumlah;
                if (tombolOpsi[i] != null)
                {
                    tombolOpsi[i].gameObject.SetActive(aktif);
                }

                if (aktif && teksOpsi != null && i < teksOpsi.Length && teksOpsi[i] != null)
                {
                    char huruf = (char)('A' + i);
                    teksOpsi[i].text = $"{huruf}.  {opsiTampil[i]}";
                }
            }
        }

        private void AturSusunKata(IReadOnlyList<string> opsiTampil, IReadOnlyList<int> indeksTerpilih)
        {
            int jumlahBank = opsiTampil != null ? opsiTampil.Count : 0;
            int jumlahSlot = indeksTerpilih != null ? indeksTerpilih.Count : 0;

            if (teksPetunjukSlotKosong != null)
            {
                teksPetunjukSlotKosong.gameObject.SetActive(jumlahSlot == 0);
            }

            if (tombolSlot != null)
            {
                for (int i = 0; i < tombolSlot.Length; i++)
                {
                    bool aktif = i < jumlahSlot && indeksTerpilih[i] >= 0 && indeksTerpilih[i] < jumlahBank;
                    if (tombolSlot[i] != null)
                    {
                        tombolSlot[i].gameObject.SetActive(aktif);
                    }

                    if (aktif && teksSlot != null && i < teksSlot.Length && teksSlot[i] != null)
                    {
                        teksSlot[i].text = opsiTampil[indeksTerpilih[i]];
                    }
                }
            }

            var setTerpilih = new HashSet<int>();
            if (indeksTerpilih != null)
            {
                for (int i = 0; i < indeksTerpilih.Count; i++)
                {
                    setTerpilih.Add(indeksTerpilih[i]);
                }
            }

            if (tombolKepingan != null)
            {
                for (int i = 0; i < tombolKepingan.Length; i++)
                {
                    bool aktif = i < jumlahBank;
                    if (tombolKepingan[i] != null)
                    {
                        tombolKepingan[i].gameObject.SetActive(aktif);
                    }

                    if (!aktif)
                    {
                        continue;
                    }

                    bool sudahDipakai = setTerpilih.Contains(i);
                    if (teksKepingan != null && i < teksKepingan.Length && teksKepingan[i] != null)
                    {
                        teksKepingan[i].text = opsiTampil[i];
                        teksKepingan[i].color = sudahDipakai ? WarnaTeksRedup : WarnaTeksTerang;
                    }

                    if (latarKepingan != null && i < latarKepingan.Length && latarKepingan[i] != null)
                    {
                        latarKepingan[i].color = sudahDipakai ? WarnaBankTerpakai : WarnaBankAktif;
                    }
                }
            }

            if (tombolKirimSusun != null)
            {
                tombolKirimSusun.interactable = jumlahSlot > 0;
            }
        }

        private static void DaftarkanKlikIndeks(UnityEngine.UI.Button[] daftarTombol, Action<int> saatKlik)
        {
            if (daftarTombol == null)
            {
                return;
            }

            for (int i = 0; i < daftarTombol.Length; i++)
            {
                if (daftarTombol[i] == null)
                {
                    continue;
                }

                int salinanIndeks = i;
                daftarTombol[i].onClick.AddListener(() => saatKlik(salinanIndeks));
            }
        }
    }
}
