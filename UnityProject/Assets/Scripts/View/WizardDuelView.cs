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

        private readonly SusunanMantra susunan = new SusunanMantra();
        private string pesanFase = string.Empty;
        private Coroutine kilatBerjalan;
        private Vector3? asalJudul; // posisi judul sebelum diguncang; diambil sekali agar tidak melenceng
        private bool duelAktif;
        [SerializeField] private bool dibangun;
        private bool tersambung;
        private int faseSaatIni = 1;

        // Diisi bootstrap agar musik duel mengikuti dunia (Present: Duel, Past: Malakor fase 1/2).
        public string IdDunia { get; set; } = string.Empty;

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
            faseSaatIni = 1;
            Suara.Musik(PemetaanSuara.MusikDuel(IdDunia, faseSaatIni));
        }

        public void TutupPanel()
        {
            if (duelAktif)
            {
                Suara.Musik(PemetaanSuara.MusikEksplorasi(IdDunia));
            }

            duelAktif = false;
            gameObject.SetActive(false);
        }

        // ---- IWizardDuelView ----

        public void TampilkanLangkah(MoveAndChangeStep langkah, int nomorLangkah, int totalLangkah, int sisaKesempatan, int comboSaatIni)
        {
            judul.text = $"{langkah.NamaBoss}  |  Langkah {nomorLangkah}/{totalLangkah}  |  Combo {comboSaatIni}x  |  Kesempatan {sisaKesempatan}";
            kalimat.text = $"\"{langkah.KalimatAwal}\"  [{langkah.LabelAwal}]";
            perintah.text = $"{NamaPerintah(langkah.JenisPerintah)}  >>  {langkah.InstruksiTarget}";
            susunan.Mulai(langkah.KumpulanRune);
            GambarUlangRune();

            // Langkah MOVE+CHANGE = Overdrive: perintah ditandai emas agar pemain tahu dua perubahan sekaligus.
            if (langkah.Overdrive)
            {
                perintah.text = "OVERDRIVE  " + perintah.text;
                perintah.color = new Color(1f, 0.85f, 0.3f);
            }
            else
            {
                perintah.color = new Color(0.8f, 0.7f, 1f);
            }

            if (pesanFase.Length > 0)
            {
                AturUmpanBalik(pesanFase, new Color(1f, 0.75f, 0.4f));
                pesanFase = string.Empty;
            }
        }

        // Duel dua fase: pesan ditampilkan saat langkah pertama fase itu muncul.
        public void TampilkanFaseBaru(int fase, int jumlahFase)
        {
            pesanFase = $"Fase {fase}/{jumlahFase}" + (fase > 1 ? " - sang penyihir makin garang!" : string.Empty);
            if (fase != faseSaatIni)
            {
                faseSaatIni = fase;
                Suara.Musik(PemetaanSuara.MusikDuel(IdDunia, fase));
            }
        }

        public void TampilkanMantraBenar(string kalimatBaru, int comboSaatIni)
        {
            string tingkat = TingkatCombo.Nama(TingkatCombo.Hitung(comboSaatIni));
            string combo = tingkat.Length > 0 ? $"  Combo {tingkat} x{comboSaatIni}!" : string.Empty;
            AturUmpanBalik($"Mantra tepat!  {kalimatBaru}{combo}", new Color(0.6f, 1f, 0.7f));
            Kilat(new Color(0.6f, 1f, 0.7f));

            int tingkatCombo = TingkatCombo.Hitung(comboSaatIni);
            Suara.Sfx(PemetaanSuara.SfxMantraKena(tingkatCombo));
            EfekPartikel.Mantra((RectTransform)transform, tingkatCombo);
        }

        public void TampilkanCobaLagi(int sisaKesempatan)
        {
            susunan.Bersihkan();
            GambarUlangRune();
            Kilat(new Color(1f, 0.5f, 0.45f));
            Suara.Sfx(JenisSfx.JawabanSalah);
            AturUmpanBalik($"Belum tepat. Sisa kesempatan: {sisaKesempatan}. Susun ulang Word Runes.", new Color(1f, 0.6f, 0.5f));
        }

        public void TampilkanPenyelamatanOliver(string kalimatStabil, string tipsOliverId)
        {
            AturUmpanBalik($"Professor Oliver menstabilkan mantra: {kalimatStabil}\n{tipsOliverId}", new Color(1f, 0.92f, 0.5f));
            Suara.Sfx(JenisSfx.OliverSelamat);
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
            Suara.Musik(JenisMusik.Kemenangan);
            Suara.Sfx(JenisSfx.Menang);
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
        // Tiap rune bawah diberi nomor 1-9 sesuai urutan aslinya, yang sekaligus menjadi hotkey-nya.
        private void GambarUlangRune()
        {
            SoalView.Kosongkan(wadahJawaban);
            SoalView.Kosongkan(wadahRune);

            for (int posisi = 0; posisi < susunan.Dipilih.Count; posisi++)
            {
                int p = posisi;
                SoalView.BuatTombol(wadahJawaban, susunan.Rune[susunan.Dipilih[posisi]], new Vector2(0, 52), () => Lepas(p), WarnaRuneDipilih);
            }

            for (int i = 0; i < susunan.Rune.Count; i++)
            {
                if (susunan.SudahDipilih(i))
                {
                    continue;
                }

                int indeks = i;
                string label = i < SusunanMantra.HotkeyMaks ? $"{i + 1} {susunan.Rune[i]}" : susunan.Rune[i];
                SoalView.BuatTombol(wadahRune, label, new Vector2(0, 52), () => Pilih(indeks), WarnaRune);
            }

            tombolCast.interactable = susunan.Jumlah > 0;
        }

        private void Update()
        {
            if (!duelAktif || !gameObject.activeInHierarchy || Keyboard.current == null)
            {
                return;
            }

            Keyboard kb = Keyboard.current;
            Key[] angka =
            {
                Key.Digit1, Key.Digit2, Key.Digit3, Key.Digit4, Key.Digit5, Key.Digit6, Key.Digit7, Key.Digit8, Key.Digit9
            };
            for (int i = 0; i < angka.Length; i++)
            {
                if (kb[angka[i]].wasPressedThisFrame)
                {
                    if (susunan.PilihNomor(i + 1))
                    {
                        Suara.Sfx(JenisSfx.RuneKlik);
                        GambarUlangRune();
                    }
                }
            }

            if (kb.backspaceKey.wasPressedThisFrame && susunan.LepasTerakhir())
            {
                Suara.Sfx(JenisSfx.RuneKlik);
                GambarUlangRune();
            }

            if (kb.enterKey.wasPressedThisFrame || kb.numpadEnterKey.wasPressedThisFrame)
            {
                Cast();
            }
        }

        private void Pilih(int indeks)
        {
            if (duelAktif && susunan.Pilih(indeks))
            {
                GambarUlangRune();
            }
        }

        private void Lepas(int posisi)
        {
            if (duelAktif && susunan.Lepas(posisi))
            {
                GambarUlangRune();
            }
        }

        private void KosongkanPilihan()
        {
            susunan.Bersihkan();
            GambarUlangRune();
        }

        private void Cast()
        {
            if (!duelAktif || susunan.Jumlah == 0)
            {
                return;
            }

            Suara.Sfx(JenisSfx.MantraCast);
            CastDitekan?.Invoke(susunan.Token());
        }

        // Reaksi sesaat: judul (nama boss) dan papan kalimat berkilat dengan warna hasil mantra.
        private void Kilat(Color warna)
        {
            if (kilatBerjalan != null)
            {
                StopCoroutine(kilatBerjalan);
                PulihkanKilat();
            }

            kilatBerjalan = StartCoroutine(JalankanKilat(warna));
        }

        private void PulihkanKilat()
        {
            kilatBerjalan = null;
            if (judul == null)
            {
                return;
            }

            if (asalJudul.HasValue)
            {
                judul.rectTransform.localPosition = asalJudul.Value;
            }

            judul.color = Color.white;
            if (kalimat != null)
            {
                kalimat.color = Color.white;
            }
        }

        private void OnDisable()
        {
            if (kilatBerjalan != null)
            {
                PulihkanKilat();
            }
        }

        private System.Collections.IEnumerator JalankanKilat(Color warna)
        {
            if (!asalJudul.HasValue)
            {
                asalJudul = judul.rectTransform.localPosition;
            }

            Vector3 asal = asalJudul.Value;
            for (float t = 0f; t < 0.35f; t += Time.unscaledDeltaTime)
            {
                float k = t / 0.35f;
                kalimat.color = Color.Lerp(warna, Color.white, k);
                judul.color = Color.Lerp(warna, Color.white, k);
                // Boss "terguncang" saat terkena mantra benar.
                judul.rectTransform.localPosition = asal + new Vector3(Mathf.Sin(t * 60f) * 6f * (1f - k), 0f, 0f);
                yield return null;
            }

            PulihkanKilat();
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
