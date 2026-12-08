using System.IO;
using TenseQuest.Model;
using TenseQuest.Presenter;
using TMPro;
using UnityEngine;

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

        private void TampilkanPenutup()
        {
            UiKode.Kosongkan(kanvas.parent);
            kanvas = UiKode.BuatKanvas(transform);
            UiKode.Teks(kanvas, "Judul", "CHRONOS CORE PULIH!", 80, new Vector2(0, 300), new Vector2(1700, 130), FontStyles.Bold, UiKode.Emas);
            UiKode.Teks(kanvas, "Isi",
                "Present Crystal dan Past Crystal menyatu di Chronos Core.\nDua lini waktu kembali berdetak.\n\nFuture World dan Lost Timeline menunggu di versi berikutnya...",
                36, new Vector2(0, 60), new Vector2(1500, 350));
            for (int i = 0; i < PetaWaktuModel.JumlahSlot; i++)
            {
                var slot = UiKode.Gambar(kanvas, "Slot", i < 2 ? UiKode.Cyan : new Color(0.18f, 0.2f, 0.3f));
                slot.rectTransform.anchoredPosition = new Vector2(-150 + i * 100, -190);
                slot.rectTransform.sizeDelta = new Vector2(56, 56);
                slot.rectTransform.localRotation = Quaternion.Euler(0, 0, 45);
            }

            UiKode.BuatTombol(kanvas, "Kembali ke Menu", new Vector2(0, -340), new Vector2(520, 100), () => SesiGame.Alur.KeMenuDariEnding(), UiKode.Tombol, 36);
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
