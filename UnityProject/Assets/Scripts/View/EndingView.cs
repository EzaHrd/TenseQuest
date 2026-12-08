using System.IO;
using TenseQuest.Data;
using TenseQuest.Model;
using TenseQuest.Presenter;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace TenseQuest.View
{
    // Scene Ending: Expo menampilkan penutup Chronos Core; Kampanye menjalankan Post-Test lalu Mastery Report Card.
    // Pilihan perilaku datang dari Core (AturanMode.EndingUntuk).
    public class EndingView : MonoBehaviour
    {
        private RectTransform kanvas;
        private TMP_Text catatan;

        private void Start()
        {
            if (!SesiGame.Pastikan(TujuanScene.Ending))
            {
                return;
            }

            SesiGame.Alur.Model.SceneSaatIni = TujuanScene.Ending;
            if (SesiGame.Alur.Model.Mode == ModePermainan.Belum)
            {
                SesiGame.Alur.Model.Mode = ModePermainan.Expo; // scene dibuka langsung dari Editor
            }

            if (FindAnyObjectByType<ResetCepatView>() == null)
            {
                gameObject.AddComponent<ResetCepatView>();
            }

            UiKode.SiapkanEventSystem();
            kanvas = UiKode.BuatKanvas(transform);

            JenisEnding jenis = AturanMode.EndingUntuk(SesiGame.Alur.Model.Mode, SesiGame.Kampanye.Kalibrasi.PostSelesai);
            switch (jenis)
            {
                case JenisEnding.PenutupExpo:
                    TampilkanPenutup();
                    break;
                case JenisEnding.PostTest:
                    JalankanPostTest();
                    break;
                default:
                    TampilkanLaporan();
                    break;
            }
        }

        // Penutup Expo: dua kristal menyatu jadi Chronos Core, dua dunia terkunci diperlihatkan sebagai teaser, lalu kredit bergulir.
        private void TampilkanPenutup()
        {
            UiKode.Kosongkan(kanvas.parent);
            kanvas = UiKode.BuatKanvas(transform);
            SerpihanLatar.Buat(kanvas, 18, UiKode.Emas);
            StartCoroutine(JalankanPenutup());
        }

        private System.Collections.IEnumerator JalankanPenutup()
        {
            // Tahap 1: Present Crystal (cyan) dan Past Crystal (emas) bergerak ke tengah dan menyatu.
            Image kiri = UiKode.Gambar(kanvas, "PresentCrystal", UiKode.Cyan);
            Image kanan = UiKode.Gambar(kanvas, "PastCrystal", UiKode.Emas);
            foreach (Image g in new[] { kiri, kanan })
            {
                g.rectTransform.sizeDelta = new Vector2(90, 90);
                g.rectTransform.localRotation = Quaternion.Euler(0, 0, 45);
            }

            for (float t = 0f; t < 2.2f; t += Time.unscaledDeltaTime)
            {
                float k = Mathf.SmoothStep(0f, 1f, t / 2.2f);
                kiri.rectTransform.anchoredPosition = new Vector2(Mathf.Lerp(-600f, 0f, k), 250f);
                kanan.rectTransform.anchoredPosition = new Vector2(Mathf.Lerp(600f, 0f, k), 250f);
                yield return null;
            }

            Suara.Sfx(JenisSfx.ChronosMenyatu);
            Destroy(kiri.gameObject);
            Destroy(kanan.gameObject);
            Image inti = UiKode.Gambar(kanvas, "ChronosCore", new Color(1f, 0.95f, 0.7f));
            inti.rectTransform.anchoredPosition = new Vector2(0, 250);
            inti.rectTransform.localRotation = Quaternion.Euler(0, 0, 45);
            Image kilat = UiKode.Gambar(kanvas, "KilatCore", new Color(1f, 1f, 1f, 0.9f));
            kilat.rectTransform.anchorMin = new Vector2(-5, -5);
            kilat.rectTransform.anchorMax = new Vector2(6, 6);
            kilat.rectTransform.offsetMin = kilat.rectTransform.offsetMax = Vector2.zero;
            kilat.raycastTarget = false;
            EfekPartikel.Mantra(inti.rectTransform, 3);

            TMP_Text judul = UiKode.Teks(kanvas, "Judul", "CHRONOS CORE PULIH!", 80, new Vector2(0, 90), new Vector2(1700, 130), FontStyles.Bold, UiKode.Emas);
            TMP_Text isi = UiKode.Teks(kanvas, "Isi",
                "Present Crystal dan Past Crystal menyatu di Chronos Core.\nSebagian lini waktu kembali berdetak, tetapi dua dunia lain masih terkunci.",
                34, new Vector2(0, -20), new Vector2(1500, 150));
            for (float t = 0f; t < 1.2f; t += Time.unscaledDeltaTime)
            {
                float k = t / 1.2f;
                inti.rectTransform.sizeDelta = Vector2.one * Mathf.Lerp(70f, 170f, Mathf.SmoothStep(0f, 1f, k));
                kilat.color = new Color(1f, 1f, 1f, 0.9f * (1f - k));
                judul.alpha = k;
                isi.alpha = k;
                yield return null;
            }

            Destroy(kilat.gameObject);

            // Tahap 2: teaser dunia terkunci (rantai + siluet) memakai pesan dari dunia.csv.
            float xTeaser = -330f;
            foreach (string id in new[] { "FUTURE", "LOST" })
            {
                DuniaData dunia = SesiGame.Konten.CariDunia(id);
                if (dunia == null)
                {
                    continue;
                }

                Image kartu = UiKode.Gambar(kanvas, "Teaser_" + id, new Color(0.1f, 0.1f, 0.15f, 0.95f));
                kartu.rectTransform.anchoredPosition = new Vector2(xTeaser, -200);
                kartu.rectTransform.sizeDelta = new Vector2(600, 250);
                UiKode.Teks(kartu.transform, "Nama", dunia.NamaDunia + "  [TERKUNCI]", 30, new Vector2(0, 90), new Vector2(560, 50), FontStyles.Bold, new Color(0.7f, 0.72f, 0.85f));
                UiKode.Teks(kartu.transform, "Siluet", "?", 120, new Vector2(-180, -10), new Vector2(160, 150), FontStyles.Bold, new Color(0.25f, 0.27f, 0.38f));
                UiKode.Teks(kartu.transform, "Pesan", dunia.PesanTerkunci, 18, new Vector2(60, -20), new Vector2(380, 170), FontStyles.Italic, new Color(0.75f, 0.6f, 0.6f));
                var rantai = UiKode.Gambar(kartu.transform, "Rantai", new Color(0.55f, 0.55f, 0.62f));
                rantai.rectTransform.sizeDelta = new Vector2(620, 8);
                rantai.rectTransform.localRotation = Quaternion.Euler(0, 0, 12);
                rantai.raycastTarget = false;
                Suara.Sfx(JenisSfx.Gembok);
                xTeaser += 660f;
                yield return new WaitForSecondsRealtime(0.6f);
            }

            UiKode.BuatTombol(kanvas, "Kembali ke Menu", new Vector2(0, -420), new Vector2(520, 90), () => SesiGame.Alur.KeMenuDariEnding(), UiKode.Tombol, 34);

            // Tahap 3: kredit bergulir pelan di sisi bawah selama layar dibiarkan.
            TMP_Text kredit = UiKode.Teks(kanvas, "Kredit", string.Join("\n", NaskahCerita.Kredit), 22, new Vector2(790, -700), new Vector2(340, 700), FontStyles.Normal, new Color(0.8f, 0.85f, 1f, 0.9f));
            kredit.raycastTarget = false;
            kredit.rectTransform.SetAsFirstSibling();
            for (float y = -700f; y < 600f; y += 45f * Time.unscaledDeltaTime)
            {
                kredit.rectTransform.anchoredPosition = new Vector2(790, y);
                yield return null;
            }
        }

        private void JalankanPostTest()
        {
            var panel = new KalibrasiPanelView(kanvas, () =>
            {
                UiKode.Kosongkan(transform);
                kanvas = UiKode.BuatKanvas(transform);
                TampilkanLaporan();
            });
            var presenter = new KalibrasiPresenter(panel, SesiGame.Konten.Kalibrasi, SesiGame.Kampanye.Kalibrasi);
            panel.Presenter = presenter;
            presenter.TesSelesai += _ => SesiGame.Simpan(null);
            presenter.Mulai(true);
        }

        private void TampilkanLaporan()
        {
            MasteryReport laporan = MasteryReport.Bangun(SesiGame.Kampanye.Kalibrasi, SesiGame.Kampanye);
            UiKode.Teks(kanvas, "Judul", "MASTERY REPORT CARD", 60, new Vector2(0, 470), new Vector2(1600, 90), FontStyles.Bold, UiKode.Emas);

            // Tabel: tense | Pre | Post | Perubahan
            float y = 380f;
            string[] kepala = { "Tense", "Pre-Test", "Post-Test", "Perubahan" };
            float[] x = { -520f, -60f, 160f, 430f };
            for (int c = 0; c < kepala.Length; c++)
            {
                UiKode.Teks(kanvas, "H" + c, kepala[c], 30, new Vector2(x[c], y), new Vector2(420, 50), FontStyles.Bold, UiKode.Cyan);
            }

            foreach (BarisLaporan b in laporan.Baris)
            {
                y -= 52f;
                UiKode.Teks(kanvas, "Tense", NamaTense(b.Tense), 28, new Vector2(x[0], y), new Vector2(520, 48), FontStyles.Normal, Color.white, TextAlignmentOptions.Left);
                UiKode.Teks(kanvas, "Pre", Tanda(b.Pre), 28, new Vector2(x[1], y), new Vector2(200, 48));
                UiKode.Teks(kanvas, "Post", Tanda(b.Post), 28, new Vector2(x[2], y), new Vector2(200, 48));
                Color warna = b.Perubahan == PerubahanTense.Naik ? new Color(0.5f, 1f, 0.6f)
                    : b.Perubahan == PerubahanTense.Turun ? new Color(1f, 0.55f, 0.5f) : Color.white;
                UiKode.Teks(kanvas, "Ubah", NamaPerubahan(b.Perubahan), 28, new Vector2(x[3], y), new Vector2(300, 48), FontStyles.Bold, warna);
            }

            UiKode.Teks(kanvas, "Total",
                $"Skor: Pre {laporan.SkorPre}/8   Post {laporan.SkorPost}/8   ({(laporan.Peningkatan >= 0 ? "+" : string.Empty)}{laporan.Peningkatan})      XP {laporan.Xp}   Rank {laporan.Rank}   Kristal {laporan.Kristal}/{PetaWaktuModel.JumlahSlot}",
                32, new Vector2(0, -130), new Vector2(1700, 60), FontStyles.Bold, UiKode.Emas);

            UiKode.BuatTombol(kanvas, "Ekspor CSV", new Vector2(-300, -250), new Vector2(460, 100), () => Ekspor(laporan), UiKode.Tombol, 34);
            UiKode.BuatTombol(kanvas, "Kembali ke Menu", new Vector2(300, -250), new Vector2(460, 100), () => SesiGame.Alur.KeMenuDariEnding(), UiKode.Tombol, 34);
            catatan = UiKode.Teks(kanvas, "Catatan", string.Empty, 24, new Vector2(0, -350), new Vector2(1700, 80), FontStyles.Italic, new Color(1f, 0.8f, 0.5f));
        }

        // Berkas lokal anonim: nama berkas hanya memuat cap waktu, isinya hanya data permainan.
        private void Ekspor(MasteryReport laporan)
        {
            try
            {
                string path = Path.Combine(Application.persistentDataPath, $"mastery_report_{System.DateTime.Now:yyyyMMdd_HHmmss}.csv");
                File.WriteAllText(path, laporan.KeCsv(), new System.Text.UTF8Encoding(false));
                // Hanya nama berkas yang ditampilkan: path lengkap memuat nama pengguna Windows.
                catatan.text = "Laporan disimpan di folder data game: " + Path.GetFileName(path);
            }
            catch (System.Exception e)
            {
                Debug.LogWarning("Gagal mengekspor laporan: " + e.Message);
                catatan.text = "Gagal menyimpan laporan (cek izin folder).";
            }
        }

        private static string Tanda(bool? nilai) => nilai.HasValue ? (nilai.Value ? "Benar" : "Salah") : "-";

        private static string NamaPerubahan(PerubahanTense p)
        {
            switch (p)
            {
                case PerubahanTense.Naik: return "Naik";
                case PerubahanTense.Turun: return "Turun";
                case PerubahanTense.Tetap: return "Tetap";
                default: return "-";
            }
        }

        private static string NamaTense(string kode)
        {
            string[] kata = kode.Split('_');
            for (int i = 0; i < kata.Length; i++)
            {
                if (kata[i].Length == 0)
                {
                    continue;
                }

                kata[i] = char.ToUpperInvariant(kata[i][0]) + kata[i].Substring(1);
            }

            return string.Join(" ", kata);
        }
    }
}
