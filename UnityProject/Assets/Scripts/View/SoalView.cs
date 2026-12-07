using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace TenseQuest.View
{
    // Panel soal: pilihan ganda atau susun kata. Seluruh UI dibuat lewat kode saat Awake
    // supaya tidak perlu mengedit scene/prefab. Tidak berisi aturan game.
    public class SoalView : MonoBehaviour
    {
        private static readonly Color WarnaPanel = new Color(0.08f, 0.09f, 0.16f, 0.96f);
        private static readonly Color WarnaTombol = new Color(0.22f, 0.32f, 0.55f, 1f);
        private static readonly Color WarnaSlot = new Color(0.14f, 0.16f, 0.26f, 1f);

        public const string PathPrefab = "Prefabs/UI/PanelSoal";

        public event Action<int> OpsiDipilih;
        public event Action<int> KepingDitaruh;
        public event Action<int> SlotDiambil;
        public event Action KirimDitekan;
        public event Action BantuanDitekan;
        public event Action TutupBantuanDitekan;
        public event Action TutupDitekan;

        [SerializeField] private TMP_Text judul;
        [SerializeField] private TMP_Text kalimat;
        [SerializeField] private TMP_Text umpanBalik;
        [SerializeField] private TMP_Text bantuan;
        [SerializeField] private RectTransform wadahOpsi;
        [SerializeField] private RectTransform wadahSlot;
        [SerializeField] private RectTransform wadahKeping;
        [SerializeField] private Button tombolKirim;
        [SerializeField] private Button tombolBantuan;
        [SerializeField] private Button tombolTutup;
        private bool bantuanTampil;
        [SerializeField] private bool dibangun;
        private bool tersambung;

        public bool Terbuka => gameObject.activeSelf;
        public string Judul => judul.text;
        public string Kalimat => kalimat.text;
        public string UmpanBalik => umpanBalik.text;
        public string Bantuan => bantuan.text;

        // Membuat panel di bawah canvas induk. Dipanggil sekali oleh AnomalyZoneView.
        public static SoalView Buat(Transform canvas)
        {
            var objek = new GameObject("PanelSoal", typeof(RectTransform));
            objek.transform.SetParent(canvas, false);
            var tampilan = objek.AddComponent<SoalView>();
            tampilan.Bangun();
            objek.SetActive(false);
            return tampilan;
        }

        private void Awake()
        {
            Bangun();
        }

        public void TampilkanPilihanGanda(int nomor, int total, string teksSoal, string[] opsi)
        {
            MulaiSoal(nomor, total, teksSoal);
            wadahSlot.gameObject.SetActive(false);
            wadahKeping.gameObject.SetActive(false);
            tombolKirim.gameObject.SetActive(false);
            wadahOpsi.gameObject.SetActive(true);

            Kosongkan(wadahOpsi);
            for (int i = 0; i < opsi.Length; i++)
            {
                int indeks = i;
                BuatTombol(wadahOpsi, opsi[i], new Vector2(560, 56), () => OpsiDipilih?.Invoke(indeks));
            }
        }

        public void TampilkanSusunKata(int nomor, int total, string teksSoal, string[] keping)
        {
            MulaiSoal(nomor, total, teksSoal);
            wadahOpsi.gameObject.SetActive(false);
            wadahSlot.gameObject.SetActive(true);
            wadahKeping.gameObject.SetActive(true);
            tombolKirim.gameObject.SetActive(true);
            PerbaruiSlot(keping, new List<int>());
        }

        // Kepingan di slot muncul di baris atas (klik = keluar); sisanya di baris bawah (klik = masuk).
        public void PerbaruiSlot(string[] keping, IReadOnlyList<int> kepingDiSlot)
        {
            Kosongkan(wadahSlot);
            Kosongkan(wadahKeping);

            for (int posisi = 0; posisi < kepingDiSlot.Count; posisi++)
            {
                int p = posisi;
                BuatTombol(wadahSlot, keping[kepingDiSlot[posisi]], new Vector2(0, 52), () => SlotDiambil?.Invoke(p), WarnaSlot);
            }

            var terpakai = new HashSet<int>(kepingDiSlot);
            for (int i = 0; i < keping.Length; i++)
            {
                if (terpakai.Contains(i))
                {
                    continue;
                }

                int indeks = i;
                BuatTombol(wadahKeping, keping[i], new Vector2(0, 52), () => KepingDitaruh?.Invoke(indeks));
            }

            tombolKirim.interactable = kepingDiSlot.Count > 0;
        }

        public void TampilkanUmpanBalikSalah(string penjelasan)
        {
            umpanBalik.text = "Belum tepat. " + penjelasan + "\nCoba lagi!";
            umpanBalik.gameObject.SetActive(true);
        }

        public void TampilkanBantuan(string teks)
        {
            bantuanTampil = true;
            bantuan.text = "Bantuan: " + teks;
            bantuan.gameObject.SetActive(true);
        }

        public void SembunyikanBantuan()
        {
            bantuanTampil = false;
            bantuan.gameObject.SetActive(false);
        }

        public void TampilkanSelesai(int stabilityBaru, string namaKartuCodex)
        {
            judul.text = "Semua soal benar!";
            kalimat.text = $"Anomali waktu mulai stabil.\nTimeline Stability: {stabilityBaru}%\nKartu Codex terbuka: {namaKartuCodex}";
            umpanBalik.gameObject.SetActive(false);
            SembunyikanBantuan();
            wadahOpsi.gameObject.SetActive(false);
            wadahSlot.gameObject.SetActive(false);
            wadahKeping.gameObject.SetActive(false);
            tombolKirim.gameObject.SetActive(false);
            tombolBantuan.gameObject.SetActive(false);
            tombolTutup.gameObject.SetActive(true);
            gameObject.SetActive(true);
        }

        public void Sembunyikan()
        {
            gameObject.SetActive(false);
        }

        private void MulaiSoal(int nomor, int total, string teksSoal)
        {
            judul.text = $"Soal {nomor} dari {total}";
            kalimat.text = teksSoal;
            umpanBalik.gameObject.SetActive(false);
            SembunyikanBantuan();
            tombolBantuan.gameObject.SetActive(true);
            tombolTutup.gameObject.SetActive(false);
            gameObject.SetActive(true);
        }

        private void Bangun()
        {
            if (!dibangun)
            {
                BangunHierarki();
                dibangun = true;
            }

            if (!tersambung)
            {
                tersambung = true;
                tombolBantuan.onClick.AddListener(AlihkanBantuan);
                tombolKirim.onClick.AddListener(() => KirimDitekan?.Invoke());
                tombolTutup.onClick.AddListener(() => TutupDitekan?.Invoke());
            }
        }

        private void BangunHierarki()
        {
            var rect = (RectTransform)transform;
            rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(0.5f, 0.5f);
            rect.sizeDelta = new Vector2(900, 700);
            rect.anchoredPosition = Vector2.zero;

            var latar = gameObject.AddComponent<Image>();
            latar.color = WarnaPanel;

            var tata = gameObject.AddComponent<VerticalLayoutGroup>();
            tata.padding = new RectOffset(32, 32, 24, 24);
            tata.spacing = 12;
            tata.childAlignment = TextAnchor.UpperCenter;
            tata.childControlWidth = true;
            tata.childControlHeight = true;
            tata.childForceExpandWidth = true;
            tata.childForceExpandHeight = false;

            judul = BuatTeks("Judul", 30, FontStyles.Bold, 44);
            kalimat = BuatTeks("Kalimat", 26, FontStyles.Normal, 110);
            wadahOpsi = BuatWadah("Opsi", true);
            wadahSlot = BuatWadah("Slot", false);
            wadahKeping = BuatWadah("Keping", false);
            umpanBalik = BuatTeks("UmpanBalik", 22, FontStyles.Normal, 80);
            umpanBalik.color = new Color(1f, 0.6f, 0.5f);
            bantuan = BuatTeks("Bantuan", 22, FontStyles.Italic, 60);
            bantuan.color = new Color(0.7f, 0.9f, 1f);

            var baris = new GameObject("Tombol", typeof(RectTransform));
            baris.transform.SetParent(transform, false);
            var tataBaris = baris.AddComponent<HorizontalLayoutGroup>();
            tataBaris.spacing = 16;
            tataBaris.childAlignment = TextAnchor.MiddleCenter;
            tataBaris.childControlWidth = false;
            tataBaris.childControlHeight = false;
            baris.AddComponent<LayoutElement>().preferredHeight = 56;

            tombolBantuan = BuatTombol((RectTransform)baris.transform, "Bantuan", new Vector2(180, 52), null);
            tombolKirim = BuatTombol((RectTransform)baris.transform, "Kirim", new Vector2(180, 52), null);
            tombolTutup = BuatTombol((RectTransform)baris.transform, "Tutup", new Vector2(180, 52), null);

            umpanBalik.gameObject.SetActive(false);
            bantuan.gameObject.SetActive(false);
        }

        private void AlihkanBantuan()
        {
            if (bantuanTampil)
            {
                TutupBantuanDitekan?.Invoke();
            }
            else
            {
                BantuanDitekan?.Invoke();
            }
        }

        private TMP_Text BuatTeks(string nama, float ukuran, FontStyles gaya, float tinggi)
        {
            var objek = new GameObject(nama, typeof(RectTransform));
            objek.transform.SetParent(transform, false);
            var teks = objek.AddComponent<TextMeshProUGUI>();
            teks.fontSize = ukuran;
            teks.fontStyle = gaya;
            teks.alignment = TextAlignmentOptions.Center;
            teks.textWrappingMode = TextWrappingModes.Normal;
            teks.color = Color.white;
            objek.AddComponent<LayoutElement>().preferredHeight = tinggi;
            return teks;
        }

        private RectTransform BuatWadah(string nama, bool vertikal)
        {
            var objek = new GameObject(nama, typeof(RectTransform));
            objek.transform.SetParent(transform, false);
            HorizontalOrVerticalLayoutGroup grup = vertikal
                ? objek.AddComponent<VerticalLayoutGroup>()
                : (HorizontalOrVerticalLayoutGroup)objek.AddComponent<HorizontalLayoutGroup>();
            grup.spacing = vertikal ? 8 : 10;
            grup.childAlignment = TextAnchor.MiddleCenter;
            grup.childControlWidth = false;
            grup.childControlHeight = false;
            grup.childForceExpandWidth = false;
            grup.childForceExpandHeight = false;
            objek.AddComponent<LayoutElement>().minHeight = vertikal ? 260 : 64;
            return (RectTransform)objek.transform;
        }

        internal static Button BuatTombol(RectTransform induk, string label, Vector2 ukuran, Action klik, Color? warna = null)
        {
            var objek = new GameObject("Tombol_" + label, typeof(RectTransform));
            objek.transform.SetParent(induk, false);
            var gambar = objek.AddComponent<Image>();
            gambar.color = warna ?? WarnaTombol;
            var tombol = objek.AddComponent<Button>();
            tombol.targetGraphic = gambar;
            if (klik != null)
            {
                tombol.onClick.AddListener(() => klik());
            }


            var teks = new GameObject("Teks", typeof(RectTransform)).AddComponent<TextMeshProUGUI>();
            teks.transform.SetParent(objek.transform, false);
            teks.text = label;
            teks.fontSize = 24;
            teks.alignment = TextAlignmentOptions.Center;
            teks.color = Color.white;
            teks.textWrappingMode = TextWrappingModes.NoWrap;
            var rt = teks.rectTransform;
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = rt.offsetMax = Vector2.zero;

            var rectTombol = (RectTransform)objek.transform;
            if (ukuran.x > 0)
            {
                rectTombol.sizeDelta = ukuran;
            }
            else
            {
                // Lebar mengikuti isi kepingan.
                teks.ForceMeshUpdate();
                rectTombol.sizeDelta = new Vector2(teks.preferredWidth + 40, ukuran.y);
            }

            return tombol;
        }

        internal static void Kosongkan(RectTransform wadah)
        {
            for (int i = wadah.childCount - 1; i >= 0; i--)
            {
                Transform anak = wadah.GetChild(i);
                anak.SetParent(null);
                Destroy(anak.gameObject);
            }
        }
    }
}
