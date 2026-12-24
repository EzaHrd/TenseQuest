using System.Collections;
using System.IO;
using TenseQuest.Model;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace TenseQuest.View
{
    // Ending: penutup Expo (satu kristal, ajakan memainkan kampanye) atau penutup kampanye beserta rapor 16 tense.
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
            BuatLatar();
            if (AturanMode.EndingUntuk(SesiGame.Alur.Model.Mode) == JenisEnding.Laporan && !SesiGame.Alur.SemuaSelesai())
            {
                TampilkanRapor(); // dibuka dari Peta Waktu sebelum tamat
            }
            else
            {
                StartCoroutine(JalankanPenutup());
            }
        }

        private void BuatLatar()
        {
            UiKode.Kosongkan(transform);
            kanvas = UiKode.BuatKanvas(transform);
            UiKode.GambarLatar(kanvas, "Latar/Penutup").color = new Color(0.6f, 0.6f, 0.78f);
            SerpihanLatar.Buat(kanvas, 34, UiKode.Emas);
        }

        private IEnumerator JalankanPenutup()
        {
            bool expo = AturanMode.EndingUntuk(SesiGame.Alur.Model.Mode) == JenisEnding.PenutupExpo;
            var kristal = new RectTransform[4];
            for (int i = 0; i < 4; i++)
            {
                string id = InfoTense.UrutanDunia[i];
                kristal[i] = UiKode.Sprite(kanvas, "Kristal" + id, "UI/Kristal_" + (SesiGame.Kampanye.PunyaKristal(id) ? id : "KOSONG"), Vector2.zero, 200f).rectTransform;
            }

            // Kristal mengorbit lalu menyatu: jari-jari mengecil, momentum sudut tetap (makin dekat makin cepat).
            float sudut = 0f;
            for (float t = 0f; t < 3.4f; t += Time.unscaledDeltaTime)
            {
                float r = Mathf.Lerp(420f, 36f, Mathf.SmoothStep(0, 1, t / 3.4f));
                sudut += Mathf.Min(14f, 1.1f * (420f / r)) * Time.unscaledDeltaTime;
                for (int i = 0; i < 4; i++)
                {
                    float a = sudut + i * Mathf.PI / 2f;
                    kristal[i].anchoredPosition = new Vector2((Mathf.Cos(a) * r), (150 + Mathf.Sin(a) * r * 0.6f));
                }

                yield return null;
            }

            Suara.Sfx(JenisSfx.ChronosMenyatu);
            foreach (RectTransform k in kristal) Destroy(k.gameObject);
            Image cincinGambar = UiKode.Sprite(kanvas, "Cincin", "Efek/LingkaranSihir", new Vector2(0, 142), 480f);
            Image core = UiKode.Sprite(kanvas, "Core", "Potret/MukaJam", new Vector2(0, 142), 270f);
            Image jarum = UiKode.Sprite(core.transform, "Jarum", "Potret/JarumMenit", Vector2.zero, 120f);
            jarum.rectTransform.pivot = new Vector2(0.5f, 0.15f);
            jarum.rectTransform.anchoredPosition = Vector2.zero;
            UiKode.TeksJudul(kanvas, expo ? "PRESENT WORLD PULIH!" : "CHRONOS CORE PULIH!", new Vector2(0, 450), new Vector2(1700, 120));
            Image kilat = UiKode.Gambar(kanvas, "Kilat", Color.white);
            UiKode.Penuhi(kilat.rectTransform);
            kilat.raycastTarget = false;

            Image panel = UiKode.Panel(kanvas, "Panel", new Vector2(0, -204), new Vector2(1500, 270));
            UiKode.Teks(panel.transform, "Isi", expo ? NaskahCerita.PenutupExpo : NaskahCerita.PenutupKampanye, UiKode.Kecil, new Vector2(0, 0), new Vector2(1380, 210));
            Button b = UiKode.BuatTombol(kanvas, expo ? "Kembali ke Menu" : "Lihat Rapor", new Vector2(0, -414), new Vector2(480, 90),
                () => { if (expo) SesiGame.Alur.KeMenuDariEnding(); else { StopAllCoroutines(); BuatLatar(); TampilkanRapor(); } }, null, UiKode.Kecil, "TombolEmas");
            UiKode.Pilih(b);
            kilat.transform.SetAsLastSibling();
            for (float t = 0f; t < 1.2f; t += Time.unscaledDeltaTime)
            {
                kilat.color = new Color(1f, 1f, 1f, 1f - t / 1.2f);
                yield return null;
            }

            Destroy(kilat.gameObject);
            while (cincinGambar != null)
            {
                cincinGambar.color = new Color(1f, 0.9f, 0.55f, 0.6f + 0.3f * Mathf.Sin(Time.unscaledTime * 2f));
                cincinGambar.rectTransform.localRotation = Quaternion.Euler(0f, 0f, Time.unscaledTime * 14f);
                jarum.rectTransform.localRotation = Quaternion.Euler(0f, 0f, -Time.unscaledTime * 30f);
                yield return null;
            }
        }

        private void TampilkanRapor()
        {
            RaporTense rapor = RaporTense.Bangun(SesiGame.Kampanye.Catatan);
            UiKode.TeksJudul(kanvas, "RAPOR WAKTU", new Vector2(0, 465), new Vector2(1200, 90));
            Image panel = UiKode.Panel(kanvas, "Panel", new Vector2(0, 42), new Vector2(1800, 726));
            for (int kolom = 0; kolom < 2; kolom++)
            {
                float x = kolom == 0 ? -435 : 435;
                Kepala(panel.transform, x);
                for (int i = 0; i < 8; i++) Baris(panel.transform, rapor.Baris[kolom * 8 + i], x, 246 - i * 72, kolom * 8 + i);
            }

            UiKode.Panel(kanvas, "LatarTotal", new Vector2(0, -354), new Vector2(1500, 60), "PanelTipis");
            UiKode.Teks(kanvas, "Total",
                $"Latihan {rapor.TotalLatihan}   Benar sekali coba {rapor.PersenBenarPertama}%   Tense mahir {rapor.Dikuasai}/16   XP {SesiGame.Kampanye.Xp}   Rank {SesiGame.Kampanye.Rank}",
                UiKode.Kecil, new Vector2(0, -354), new Vector2(1800, 48), FontStyles.Normal, UiKode.Emas);
            Button ekspor = UiKode.BuatTombol(kanvas, "Ekspor CSV", new Vector2(-270, -438), new Vector2(480, 84), () => Ekspor(rapor));
            UiKode.BuatTombol(kanvas, "Kembali ke Menu", new Vector2(270, -438), new Vector2(480, 84), () => SesiGame.Alur.KeMenuDariEnding());
            UiKode.Pilih(ekspor);
            UiKode.Panel(kanvas, "LatarCatatan", new Vector2(0, -510), new Vector2(1500, 54), "PanelTipis");
            catatan = UiKode.Teks(kanvas, "Catatan", "Skor membandingkan latihan awal dan akhir di dalam game.", UiKode.Kecil, new Vector2(0, -510), new Vector2(1800, 48), FontStyles.Normal, UiKode.Redup);
        }

        private static void Kepala(Transform induk, float x)
        {
            UiKode.Teks(induk, "H1", "Tense", UiKode.Kecil, new Vector2(x - 150, 312), new Vector2(516, 48), FontStyles.Normal, UiKode.Cyan, TextAlignmentOptions.Left);
            UiKode.Teks(induk, "H2", "Awal → Akhir", UiKode.Kecil, new Vector2(x + 285, 312), new Vector2(270, 48), FontStyles.Normal, UiKode.Cyan);
        }

        private static void Baris(Transform induk, BarisRapor b, float x, float y, int i)
        {
            Color warna = b.Kuasa == TingkatKuasa.Mahir ? UiKode.Hijau : b.Kuasa == TingkatKuasa.Paham ? UiKode.Emas : b.Kuasa == TingkatKuasa.Berlatih ? UiKode.Merah : UiKode.Redup;
            UiKode.Teks(induk, "T" + i, InfoTense.Nama(b.Tense).Replace("Past Future Perfect Continuous", "Past Fut. Perfect Cont.").Replace("Perfect Continuous", "Perfect Cont."),
                UiKode.Kecil, new Vector2(x - 180, y), new Vector2(456, 48), FontStyles.Normal, Color.white, TextAlignmentOptions.Left);
            for (int s = 0; s < 3; s++)
            {
                Image bintang = UiKode.Sprite(induk, "B", "UI/Ikon_Bintang", new Vector2(x + 78 + s * 33, y), 32f);
                if (s >= (int)b.Kuasa) bintang.color = new Color(0.2f, 0.2f, 0.3f);
            }

            string teks = b.Jumlah == 0 ? "-" : $"{b.SkorAwal} → {b.SkorAkhir}";
            UiKode.Teks(induk, "S" + i, teks, UiKode.Kecil, new Vector2(x + 285, y), new Vector2(252, 48), FontStyles.Normal, warna);
        }

        // Berkas lokal anonim: nama berkas hanya memuat cap waktu, isinya hanya data permainan.
        private void Ekspor(RaporTense rapor)
        {
            try
            {
                string path = Path.Combine(Application.persistentDataPath, $"rapor_tense_{System.DateTime.Now:yyyyMMdd_HHmmss}.csv");
                File.WriteAllText(path, rapor.KeCsv(), new System.Text.UTF8Encoding(false));
                // Hanya nama berkas yang ditampilkan: path lengkap memuat nama pengguna Windows.
                catatan.text = "Rapor disimpan di folder data game: " + Path.GetFileName(path);
            }
            catch (System.Exception e)
            {
                Debug.LogWarning("Gagal mengekspor rapor: " + e.Message);
                catatan.text = "Rapor gagal disimpan. Periksa izin folder.";
            }
        }
    }
}
