using TenseQuest.Presenter;
using TMPro;
using UnityEngine;

namespace TenseQuest.View
{
    // Panel Chronos Calibration (Pre-Test) / Final Calibration (Post-Test): satu soal, empat pilihan, tanpa kunci jawaban.
    public class KalibrasiPanelView : IKalibrasiView
    {
        private readonly RectTransform wadah;
        private readonly System.Action lanjut;

        public KalibrasiPanelView(RectTransform akar, System.Action setelahSelesai)
        {
            lanjut = setelahSelesai;
            wadah = new GameObject("PanelKalibrasi", typeof(RectTransform)).GetComponent<RectTransform>();
            wadah.SetParent(akar, false);
            wadah.anchorMin = Vector2.zero;
            wadah.anchorMax = Vector2.one;
            wadah.offsetMin = wadah.offsetMax = Vector2.zero;
        }

        public Presenter.KalibrasiPresenter Presenter { get; set; }

        private static string Nama(bool post) => post ? "FINAL CALIBRATION" : "CHRONOS CALIBRATION";

        public void TampilkanSoal(int nomor, int total, bool postTest, string kalimat, string[] pilihan)
        {
            UiKode.Kosongkan(wadah);
            UiKode.Teks(wadah, "Judul", $"{Nama(postTest)}   Soal {nomor} / {total}", 40, new Vector2(0, 420), new Vector2(1500, 70), FontStyles.Bold, UiKode.Emas);
            UiKode.Teks(wadah, "Petunjuk", "Pilih jawaban yang paling tepat. Jawabanmu dicatat tanpa koreksi sampai laporan akhir.", 24, new Vector2(0, 355), new Vector2(1500, 50), FontStyles.Italic, new Color(0.7f, 0.75f, 0.9f));
            UiKode.Teks(wadah, "Soal", kalimat, 38, new Vector2(0, 190), new Vector2(1500, 200));

            for (int i = 0; i < pilihan.Length; i++)
            {
                int nomorPilihan = i + 1;
                UiKode.BuatTombol(wadah, $"{nomorPilihan}. {pilihan[i]}", new Vector2(i % 2 == 0 ? -400 : 400, -20 - (i / 2) * 150), new Vector2(740, 110),
                    () => Presenter.Jawab(nomorPilihan), UiKode.Tombol, 34);
            }
        }

        public void TampilkanSelesai(bool postTest, int skor, int total)
        {
            UiKode.Kosongkan(wadah);
            UiKode.Teks(wadah, "Judul", $"{Nama(postTest)} SELESAI", 52, new Vector2(0, 250), new Vector2(1500, 90), FontStyles.Bold, UiKode.Emas);
            UiKode.Teks(wadah, "Isi", postTest
                ? "Final Calibration tercatat. Lihat Mastery Report Card untuk membandingkan kemajuanmu."
                : "Jawabanmu tercatat. Sekarang jelajahi lini waktu dan pulihkan tiap tense!", 32, new Vector2(0, 110), new Vector2(1400, 160));
            UiKode.BuatTombol(wadah, "Lanjut", new Vector2(0, -150), new Vector2(420, 110), () => lanjut?.Invoke(), UiKode.Tombol, 40);
        }
    }
}
