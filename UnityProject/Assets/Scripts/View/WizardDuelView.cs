using System;
using System.Collections.Generic;
using TenseQuest.Model;
using TenseQuest.Presenter;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace TenseQuest.View
{
    // Panel Altar: pesan singkat dan duel Time Wizard ("Move & Change") dengan klik Word Runes.
    // Dibuat lewat kode agar scene tidak diedit. Tidak berisi aturan game: urutan runes dikirim ke Presenter.
    public class WizardDuelView : MonoBehaviour, IWizardDuelView, IAltarView
    {
        private static readonly Color WarnaPanel = new Color(0.10f, 0.07f, 0.18f, 0.97f);
        private static readonly Color WarnaRune = new Color(0.42f, 0.30f, 0.70f, 1f);
        private static readonly Color WarnaRuneDipilih = new Color(0.20f, 0.55f, 0.70f, 1f);

        public event Action<IReadOnlyList<string>> CastDitekan;
        public event Action TutupDitekan;

        private TopDownPlayerView pemain;
        [SerializeField] private TMP_Text judul;
        [SerializeField] private TMP_Text kalimat;
        [SerializeField] private TMP_Text perintah;
        [SerializeField] private TMP_Text umpanBalik;
        [SerializeField] private RectTransform wadahJawaban;
        [SerializeField] private RectTransform wadahRune;
        [SerializeField] private Button tombolCast;
        [SerializeField] private Button tombolHapus;
        [SerializeField] private Button tombolTutup;

        private string[] rune = new string[0];
        private readonly List<int> dipilih = new List<int>();
        private bool duelAktif;
        [SerializeField] private bool dibangun;
        private bool tersambung;

        public const string PathPrefab = "Prefabs/UI/PanelDuel";

        public static WizardDuelView Buat(Transform canvas, TopDownPlayerView pemain)
        {
            var objek = new GameObject("PanelDuel", typeof(RectTransform));
            objek.transform.SetParent(canvas, false);
            var tampilan = objek.AddComponent<WizardDuelView>();
            tampilan.pemain = pemain;
            tampilan.Bangun();
            objek.SetActive(false);
            return tampilan;
        }

        // ---- IAltarView ----

        public void KunciGerak(bool terkunci)
        {
            pemain.SetMovementLocked(terkunci);
        }

        public void TampilkanPesanAltar(string pesan)
        {
            duelAktif = false;
            judul.text = "Altar Kristal";
            kalimat.text = pesan;
            AturModePesan();
            gameObject.SetActive(true);
        }

        public void BukaPanelDuel()
        {
            duelAktif = true;
            umpanBalik.text = string.Empty;
            umpanBalik.gameObject.SetActive(false);
            perintah.gameObject.SetActive(true);
            wadahJawaban.gameObject.SetActive(true);
            wadahRune.gameObject.SetActive(true);
            tombolCast.gameObject.SetActive(true);
            tombolHapus.gameObject.SetActive(true);
            tombolTutup.gameObject.SetActive(false);
            gameObject.SetActive(true);
        }

        public void TutupPanel()
        {
            duelAktif = false;
            gameObject.SetActive(false);
        }

        // ---- IWizardDuelView ----

        public void TampilkanLangkah(MoveAndChangeStep langkah, int nomorLangkah, int totalLangkah, int sisaKesempatan, int comboSaatIni)
        {
            judul.text = $"{langkah.NamaBoss}  |  Langkah {nomorLangkah}/{totalLangkah}  |  Combo {comboSaatIni}x  |  Kesempatan {sisaKesempatan}";
            kalimat.text = $"\"{langkah.KalimatAwal}\"  [{langkah.LabelAwal}]";
            perintah.text = $"{NamaPerintah(langkah.JenisPerintah)}  >>  {langkah.InstruksiTarget}";
            rune = langkah.KumpulanRune;
            dipilih.Clear();
            GambarUlangRune();
        }

        public void TampilkanMantraBenar(string kalimatBaru, int comboSaatIni)
        {
            AturUmpanBalik($"Mantra tepat!  {kalimatBaru}  (Combo {comboSaatIni}x)", new Color(0.6f, 1f, 0.7f));
        }

        public void TampilkanCobaLagi(int sisaKesempatan)
        {
            dipilih.Clear();
            GambarUlangRune();
            AturUmpanBalik($"Belum tepat. Sisa kesempatan: {sisaKesempatan}. Susun ulang Word Runes.", new Color(1f, 0.6f, 0.5f));
        }

        public void TampilkanPenyelamatanOliver(string kalimatStabil, string tipsOliverId)
        {
            AturUmpanBalik($"Professor Oliver menstabilkan mantra: {kalimatStabil}\n{tipsOliverId}", new Color(1f, 0.92f, 0.5f));
        }

        public void TampilkanDuelSelesai(int langkahBenarMandiri, int totalLangkah, int maxCombo)
        {
            string ringkasan = $"Duel selesai! Mantra benar mandiri: {langkahBenarMandiri}/{totalLangkah}. Combo tertinggi: {maxCombo}x.";
            // Header diganti agar tidak menampilkan combo/langkah lama; rinciannya ada di ringkasan di bawah.
            judul.text = "Duel selesai";
            umpanBalik.text += "\n" + ringkasan;
            wadahJawaban.gameObject.SetActive(false);
            wadahRune.gameObject.SetActive(false);
            tombolCast.gameObject.SetActive(false);
            tombolHapus.gameObject.SetActive(false);
            tombolTutup.gameObject.SetActive(true);
        }

        // ---- Tampilan ----

        private static string NamaPerintah(WizardCommandType jenis)
        {
            switch (jenis)
            {
                case WizardCommandType.Move:
                    return "MOVE (pindah tense)";
                case WizardCommandType.Change:
                    return "CHANGE (ubah pola + / - / ?)";
                default:
                    return "MOVE + CHANGE";
            }
        }

        private void AturModePesan()
        {
            perintah.gameObject.SetActive(false);
            umpanBalik.gameObject.SetActive(false);
            wadahJawaban.gameObject.SetActive(false);
            wadahRune.gameObject.SetActive(false);
            tombolCast.gameObject.SetActive(false);
            tombolHapus.gameObject.SetActive(false);
            tombolTutup.gameObject.SetActive(true);
        }

        private void AturUmpanBalik(string teks, Color warna)
        {
            umpanBalik.text = teks;
            umpanBalik.color = warna;
            umpanBalik.gameObject.SetActive(true);
        }

        // Baris atas: runes yang sudah dipilih (klik = lepas). Baris bawah: runes tersisa (klik = pilih).
        private void GambarUlangRune()
        {
            SoalView.Kosongkan(wadahJawaban);
            SoalView.Kosongkan(wadahRune);

            for (int posisi = 0; posisi < dipilih.Count; posisi++)
            {
                int p = posisi;
                SoalView.BuatTombol(wadahJawaban, rune[dipilih[posisi]], new Vector2(0, 52), () => Lepas(p), WarnaRuneDipilih);
            }

            for (int i = 0; i < rune.Length; i++)
            {
                if (dipilih.Contains(i))
                {
                    continue;
                }

                int indeks = i;
                SoalView.BuatTombol(wadahRune, rune[i], new Vector2(0, 52), () => Pilih(indeks), WarnaRune);
            }

            tombolCast.interactable = dipilih.Count > 0;
        }

        private void Pilih(int indeks)
        {
            if (!duelAktif || dipilih.Contains(indeks))
            {
                return;
            }

            dipilih.Add(indeks);
            GambarUlangRune();
        }

        private void Lepas(int posisi)
        {
            if (!duelAktif || posisi < 0 || posisi >= dipilih.Count)
            {
                return;
            }

            dipilih.RemoveAt(posisi);
            GambarUlangRune();
        }

        private void KosongkanPilihan()
        {
            dipilih.Clear();
            GambarUlangRune();
        }

        private void Cast()
        {
            if (!duelAktif || dipilih.Count == 0)
            {
                return;
            }

            var token = new List<string>();
            foreach (int indeks in dipilih)
            {
                token.Add(rune[indeks]);
            }

            CastDitekan?.Invoke(token);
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
                tombolCast.onClick.AddListener(Cast);
                tombolHapus.onClick.AddListener(KosongkanPilihan);
                tombolTutup.onClick.AddListener(() => TutupDitekan?.Invoke());
            }
        }

        private void BangunHierarki()
        {
            var rect = (RectTransform)transform;
            rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(0.5f, 0.5f);
            rect.sizeDelta = new Vector2(1000, 700);
            rect.anchoredPosition = Vector2.zero;

            gameObject.AddComponent<Image>().color = WarnaPanel;

            var tata = gameObject.AddComponent<VerticalLayoutGroup>();
            tata.padding = new RectOffset(32, 32, 24, 24);
            tata.spacing = 12;
            tata.childAlignment = TextAnchor.UpperCenter;
            tata.childControlWidth = true;
            tata.childControlHeight = true;
            tata.childForceExpandWidth = true;
            tata.childForceExpandHeight = false;

            judul = BuatTeks("Judul", 24, FontStyles.Bold, 40);
            kalimat = BuatTeks("Kalimat", 30, FontStyles.Normal, 90);
            perintah = BuatTeks("Perintah", 26, FontStyles.Bold, 44);
            perintah.color = new Color(0.8f, 0.7f, 1f);
            wadahJawaban = BuatWadah("Jawaban", 66);
            wadahRune = BuatWadah("Rune", 66);
            umpanBalik = BuatTeks("UmpanBalik", 22, FontStyles.Normal, 130);

            var baris = new GameObject("Tombol", typeof(RectTransform));
            baris.transform.SetParent(transform, false);
            var tataBaris = baris.AddComponent<HorizontalLayoutGroup>();
            tataBaris.spacing = 16;
            tataBaris.childAlignment = TextAnchor.MiddleCenter;
            tataBaris.childControlWidth = false;
            tataBaris.childControlHeight = false;
            baris.AddComponent<LayoutElement>().preferredHeight = 56;

            var barisRect = (RectTransform)baris.transform;
            tombolCast = SoalView.BuatTombol(barisRect, "CAST", new Vector2(180, 52), null);
            tombolHapus = SoalView.BuatTombol(barisRect, "Hapus", new Vector2(180, 52), null);
            tombolTutup = SoalView.BuatTombol(barisRect, "Tutup", new Vector2(180, 52), null);
        }

        private TMP_Text BuatTeks(string nama, float ukuran, FontStyles gaya, float tinggi)
        {
            var teks = new GameObject(nama, typeof(RectTransform)).AddComponent<TextMeshProUGUI>();
            teks.transform.SetParent(transform, false);
            teks.fontSize = ukuran;
            teks.fontStyle = gaya;
            teks.alignment = TextAlignmentOptions.Center;
            teks.textWrappingMode = TextWrappingModes.Normal;
            teks.color = Color.white;
            teks.gameObject.AddComponent<LayoutElement>().preferredHeight = tinggi;
            return teks;
        }

        private RectTransform BuatWadah(string nama, float tinggi)
        {
            var objek = new GameObject(nama, typeof(RectTransform));
            objek.transform.SetParent(transform, false);
            var grup = objek.AddComponent<HorizontalLayoutGroup>();
            grup.spacing = 10;
            grup.childAlignment = TextAnchor.MiddleCenter;
            grup.childControlWidth = false;
            grup.childControlHeight = false;
            grup.childForceExpandWidth = false;
            grup.childForceExpandHeight = false;
            objek.AddComponent<LayoutElement>().minHeight = tinggi;
            return (RectTransform)objek.transform;
        }
    }
}
