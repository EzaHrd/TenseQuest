using System;
using System.Collections.Generic;
using TenseQuest.Model;
using TenseQuest.Presenter;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace TenseQuest.View
{
    // Buku saku Chronos Codex: daftar 8 kartu di kiri, isi kartu di kanan. Tab membuka/menutup, panah kiri/kanan
    // berpindah kartu. Hanya menampilkan data dari Presenter dan meneruskan input.
    public class CodexView : MonoBehaviour, ICodexView
    {
        private static readonly Color WarnaPanel = new Color(0.07f, 0.09f, 0.16f, 0.97f);
        private static readonly Color WarnaKartu = new Color(0.22f, 0.32f, 0.55f, 1f);
        private static readonly Color WarnaKartuAktif = new Color(0.75f, 0.55f, 0.15f, 1f);
        private static readonly Color WarnaTerkunci = new Color(0.16f, 0.17f, 0.22f, 1f);

        public event Action AlihkanDitekan;
        public event Action BerikutDitekan;
        public event Action SebelumDitekan;
        public event Action<int> KartuDipilih;

        private TopDownPlayerView pemain;
        private GameObject panel;
        private RectTransform daftar;
        private TMP_Text judul;
        private TMP_Text isi;

        public bool Terlihat => panel != null && panel.activeSelf;
        public string TeksIsi => isi != null ? isi.text : string.Empty;

        public static CodexView Buat(Transform canvas, TopDownPlayerView pemain)
        {
            var go = new GameObject("Codex", typeof(RectTransform));
            go.transform.SetParent(canvas, false);
            var rect = (RectTransform)go.transform;
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = rect.offsetMax = Vector2.zero;
            var view = go.AddComponent<CodexView>();
            view.pemain = pemain;
            view.Bangun();
            return view;
        }

        private void Update()
        {
            Keyboard kb = Keyboard.current;
            if (kb == null)
            {
                return;
            }

            if (kb.tabKey.wasPressedThisFrame && !KeluarDuniaView.JedaAktif)
            {
                AlihkanDitekan?.Invoke();
            }

            if (Terlihat)
            {
                if (kb.rightArrowKey.wasPressedThisFrame)
                {
                    BerikutDitekan?.Invoke();
                }
                else if (kb.leftArrowKey.wasPressedThisFrame)
                {
                    SebelumDitekan?.Invoke();
                }
            }
        }

        public void Tampilkan(IReadOnlyList<KartuCodexInfo> kartu, int indeksAktif)
        {
            panel.SetActive(true);
            SoalView.Kosongkan(daftar);
            for (int i = 0; i < kartu.Count; i++)
            {
                int indeks = i;
                string label = kartu[i].Terbuka ? kartu[i].Judul.Replace("[DUMMY] ", string.Empty) : $"{i + 1}. ???";
                Color warna = i == indeksAktif ? WarnaKartuAktif : kartu[i].Terbuka ? WarnaKartu : WarnaTerkunci;
                SoalView.BuatTombol(daftar, label, new Vector2(290, 52), () => KartuDipilih?.Invoke(indeks), warna);
            }

            KartuCodexInfo k = kartu[indeksAktif];
            if (!k.Terbuka)
            {
                judul.text = "Kartu terkunci";
                isi.text = "Pulihkan zona anomali tense ini untuk membuka kartunya.";
                return;
            }

            judul.text = k.Judul;
            isi.text =
                $"<b>Garis waktu</b>\n{k.GarisWaktu}\n\n" +
                $"<b>Arti</b>\n{k.Arti}\n\n" +
                $"<b>Rumus</b>\n[+]  {k.RumusPositif}\n[-]  {k.RumusNegatif}\n[?]  {k.RumusTanya}\n\n" +
                $"<b>Contoh</b>\n{k.Contoh}";
        }

        public void Sembunyikan()
        {
            if (panel != null)
            {
                panel.SetActive(false);
            }
        }

        public void KunciGerak(bool terkunci)
        {
            if (pemain != null)
            {
                pemain.SetMovementLocked(terkunci);
            }
        }

        private void Bangun()
        {
            panel = new GameObject("PanelCodex", typeof(RectTransform), typeof(Image));
            panel.transform.SetParent(transform, false);
            var rect = (RectTransform)panel.transform;
            rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(0.5f, 0.5f);
            rect.sizeDelta = new Vector2(1180, 680);
            panel.GetComponent<Image>().color = WarnaPanel;

            judul = BuatTeks("Judul", rect, new Vector2(170, 280), new Vector2(740, 60), 36, FontStyles.Bold);
            isi = BuatTeks("Isi", rect, new Vector2(170, -10), new Vector2(740, 500), 26, FontStyles.Normal);
            isi.alignment = TextAlignmentOptions.TopLeft;
            isi.textWrappingMode = TextWrappingModes.Normal;
            BuatTeks("Petunjuk", rect, new Vector2(0, -318), new Vector2(1100, 36), 20, FontStyles.Italic).text =
                "Chronos Codex  |  Tab: tutup  |  Panah kiri/kanan: ganti kartu";

            var wadah = new GameObject("Daftar", typeof(RectTransform), typeof(VerticalLayoutGroup));
            wadah.transform.SetParent(panel.transform, false);
            daftar = (RectTransform)wadah.transform;
            daftar.anchorMin = daftar.anchorMax = daftar.pivot = new Vector2(0.5f, 0.5f);
            daftar.anchoredPosition = new Vector2(-420, -10);
            daftar.sizeDelta = new Vector2(320, 560);
            var tata = wadah.GetComponent<VerticalLayoutGroup>();
            tata.spacing = 8;
            tata.childAlignment = TextAnchor.UpperCenter;
            tata.childControlWidth = false;
            tata.childControlHeight = false;
            tata.childForceExpandWidth = false;
            tata.childForceExpandHeight = false;

            panel.SetActive(false);
        }

        private static TMP_Text BuatTeks(string nama, RectTransform induk, Vector2 posisi, Vector2 ukuran, float besar, FontStyles gaya)
        {
            var go = new GameObject(nama, typeof(RectTransform));
            go.transform.SetParent(induk, false);
            var teks = go.AddComponent<TextMeshProUGUI>();
            teks.fontSize = besar; teks.enableAutoSizing = false;
            teks.fontStyle = gaya;
            teks.color = Color.white;
            teks.alignment = TextAlignmentOptions.Center;
            teks.raycastTarget = false;
            var rt = teks.rectTransform;
            rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = posisi;
            rt.sizeDelta = ukuran;
            return teks;
        }
    }
}
