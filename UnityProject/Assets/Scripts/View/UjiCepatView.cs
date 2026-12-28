#if UNITY_EDITOR || DEVELOPMENT_BUILD
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using TenseQuest.Model;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace TenseQuest.View
{
    // Hanya di Development Build: mengukur kecepatan gambar di keempat dunia.
    // TenseQuest.exe -ujiCepat C:/hasil [-ujiMutu ringan]
    public class UjiCepatView : MonoBehaviour
    {
        private string folder;
        private bool ringan;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void DariBarisPerintah()
        {
            if (Application.isEditor) return;
            string[] arg = System.Environment.GetCommandLineArgs();
            int f = System.Array.IndexOf(arg, "-ujiCepat"), m = System.Array.IndexOf(arg, "-ujiMutu");
            if (f < 0 || f + 1 >= arg.Length) return;
            Application.runInBackground = true;
            var u = new GameObject("UjiCepat").AddComponent<UjiCepatView>();
            DontDestroyOnLoad(u.gameObject);
            u.folder = arg[f + 1];
            u.ringan = m >= 0 && m + 1 < arg.Length && arg[m + 1] == "ringan";
            u.StartCoroutine(u.Jalan());
        }

        private IEnumerator Jalan()
        {
            Directory.CreateDirectory(folder);
            SesiGame.Reset();
            SesiGame.FolderSaveUji = Path.Combine(folder, "save");
            Directory.CreateDirectory(SesiGame.FolderSaveUji);
            SesiGame.Pastikan(TujuanScene.DuniaPresent);
            SesiGame.SimpanAktif = false;
            SesiGame.Pengaturan.GrafisRingan = ringan;
            MutuGambar.Terapkan();
            var hasil = new StringBuilder();
            hasil.AppendLine($"{SystemInfo.graphicsDeviceName} | {QualitySettings.names[QualitySettings.GetQualityLevel()]} | {Screen.width} x {Screen.height}");
            foreach (string id in new[] { "PRESENT", "PAST", "FUTURE", "LOST" })
            {
                SesiGame.MulaiTanpaMenu(ModePermainan.Kampanye, id);
                SceneManager.LoadScene("Dunia");
                yield return new WaitForSecondsRealtime(4f);
                QualitySettings.vSyncCount = 0;
                Application.targetFrameRate = -1;
                yield return FindAnyObjectByType<DuniaView>().Ukur(id, hasil);
                yield return new WaitForEndOfFrame();
                ScreenCapture.CaptureScreenshot(Path.Combine(folder, id + ".png"));
                yield return new WaitForSecondsRealtime(0.5f);
            }

            File.WriteAllText(Path.Combine(folder, "cepat.txt"), hasil.ToString());
            Application.Quit();
        }
    }

    public partial class DuniaView
    {
        // Berputar satu keliling di titik awal, altar, keempat misi, dan beberapa zona.
        // Titik awal diukur dua kali: selisihnya adalah sendatan saat benda pertama kali terlihat.
        public IEnumerator Ukur(string id, StringBuilder hasil)
        {
            var titik = new List<Titik> { peta.Mulai };
            foreach (SitusMisi m in peta.Misi) titik.Add(m.Npc);
            for (int i = 0; i < peta.Zona.Count; i += 3) titik.Add(peta.Zona[i].Masuk);
            titik.Add(peta.Mulai);
            var rinci = new StringBuilder();
            var semua = new List<float>();
            string terberat = string.Empty;
            float palingLama = 0f;
            foreach (Titik t in titik)
            {
                pemain.Pindah(new Vector2(t.X, t.Y - 2f));
                KameraDunia.Aktif.Lompat();
                yield return new WaitForSecondsRealtime(0.4f);
                float jumlah = 0f;
                int n = 0;
                for (float s = 0f; s < 2f; s += Time.unscaledDeltaTime)
                {
                    KameraDunia.Aktif.Pandang(s * 180f);
                    yield return null;
                    semua.Add(Time.unscaledDeltaTime);
                    jumlah += Time.unscaledDeltaTime;
                    n++;
                }

                semua.Sort(semua.Count - n, n, null);
                rinci.Append(string.Format(CultureInfo.InvariantCulture, " ({0:0}, {1:0}) {2:0}/{3:0}", t.X, t.Y, n / jumlah, 1f / semua[semua.Count - n + n / 2]));
                if (jumlah / n <= palingLama) continue;
                palingLama = jumlah / n;
                terberat = $"({t.X:0}, {t.Y:0})";
            }

            semua.Sort();
            float total = 0f;
            foreach (float d in semua) total += d;
            hasil.AppendLine(string.Format(CultureInfo.InvariantCulture, "{0}: rata-rata {1:0} fps, 1% terendah {2:0} fps, tempat terberat {3} {4:0} fps",
                id, semua.Count / total, 1f / semua[(int)(semua.Count * 0.99f)], terberat, 1f / palingLama));
            hasil.AppendLine("  per titik, rata-rata/tengah:" + rinci);
        }
    }
}
#endif
