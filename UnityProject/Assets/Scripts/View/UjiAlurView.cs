#if UNITY_EDITOR || DEVELOPMENT_BUILD
using System.Collections;
using System.IO;
using TenseQuest.Model;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace TenseQuest.View
{
    // Hanya di Editor dan Development Build: memainkan alur penuh dari Boot sampai Ending untuk satu mode, dengan save di folder terpisah.
    public class UjiAlurView : MonoBehaviour
    {
        public static string Catatan { get; private set; } = string.Empty;
        private string folder;
        private int nomor;

        public static void Mulai(ModePermainan mode, string folder)
        {
            Catatan = "mulai " + mode;
            Directory.CreateDirectory(folder);
            var u = new GameObject("UjiAlur").AddComponent<UjiAlurView>();
            DontDestroyOnLoad(u.gameObject);
            u.folder = folder;
            u.StartCoroutine(u.Jalan(mode));
        }

        // Development Build: TenseQuest.exe -ujiAlur Kampanye -ujiFolder C:/hasil
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void DariBarisPerintah()
        {
            if (Application.isEditor) return;
            string[] arg = System.Environment.GetCommandLineArgs();
            int m = System.Array.IndexOf(arg, "-ujiAlur"), f = System.Array.IndexOf(arg, "-ujiFolder");
            if (m < 0 || f < 0 || m + 1 >= arg.Length || f + 1 >= arg.Length) return;
            Application.runInBackground = true;
            InputSystem.settings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
            if (Keyboard.current != null) InputSystem.EnableDevice(Keyboard.current); // jendela yang dibuka di belakang sudah terlanjur mematikannya
            if (System.Enum.TryParse(arg[m + 1], out ModePermainan mode)) Mulai(mode, arg[f + 1]);
        }

        private void OnDestroy()
        {
            if (!Application.isEditor) File.WriteAllText(Path.Combine(folder, "hasil.txt"), Catatan);
        }

        private IEnumerator Foto(string nama)
        {
            yield return new WaitForEndOfFrame();
            ScreenCapture.CaptureScreenshot(Path.Combine(folder, $"ALUR_{nomor++:00}_{nama}.png"));
            yield return null;
        }

        private static IEnumerator Tunggu(TujuanScene t)
        {
            for (float s = 0f; s < 20f; s += Time.unscaledDeltaTime)
            {
                if (SesiGame.Siap && SesiGame.Alur.Model.SceneSaatIni == t && SceneManager.GetActiveScene().name == SceneLoaderView.NamaScene(t)) break;
                yield return null;
            }

            if (!SesiGame.Siap || SesiGame.Alur.Model.SceneSaatIni != t) Catatan += "\nGAGAL menunggu " + t;
            yield return new WaitForSecondsRealtime(1.2f);
        }

        private static void Klik()
        {
            GameObject g = EventSystem.current != null ? EventSystem.current.currentSelectedGameObject : null;
            Button b = g != null ? g.GetComponent<Button>() : null;
            if (b != null) b.onClick.Invoke();
            else Catatan += "\nGAGAL tidak ada tombol terpilih";
        }

        private IEnumerator Jalan(ModePermainan mode)
        {
            string simpan = Path.Combine(folder, "save");
            Directory.CreateDirectory(simpan);
            File.Delete(Path.Combine(simpan, BerkasSaveView.NamaBerkas));
            SesiGame.Reset();
            SesiGame.FolderSaveUji = simpan;
            SceneManager.LoadScene("Boot");
            yield return Tunggu(TujuanScene.MenuUtama);
            yield return Foto("menu");
            SesiGame.Alur.PilihMode(mode);
            yield return Tunggu(TujuanScene.Intro);
            yield return Foto("intro");
            yield return new WaitForSecondsRealtime(6f);
            yield return Foto("intro2");
            foreach (Button b in FindObjectsByType<Button>(FindObjectsInactive.Exclude))
            {
                if (b.GetComponentInChildren<TMPro.TMP_Text>().text == "Lewati") { b.onClick.Invoke(); break; }
            }

            string[] dunia = mode == ModePermainan.Expo ? new[] { AturanMode.DuniaExpo } : new[] { "PRESENT", "PAST", "FUTURE", "LOST" };
            foreach (string id in dunia)
            {
                if (mode == ModePermainan.Kampanye)
                {
                    yield return Tunggu(TujuanScene.PetaWaktu);
                    yield return Foto("peta");
                    SesiGame.Alur.PilihDunia(id);
                }

                yield return Tunggu(Presenter.AlurGamePresenter.SceneDunia(id));
                var d = FindAnyObjectByType<DuniaView>();
                d.MainOtomatis(folder);
                for (float s = 0f; s < 260f && !DuniaView.CatatanOtomatis.Contains("TAMAT"); s += Time.unscaledDeltaTime) yield return null;
                Catatan += "\n" + DuniaView.CatatanOtomatis;
                if (!DuniaView.CatatanOtomatis.Contains("TAMAT")) { Catatan += "\nBERHENTI"; if (!Application.isEditor) Application.Quit(); yield break; }
            }

            yield return Tunggu(TujuanScene.Ending);
            yield return Foto("ending_orbit");
            yield return new WaitForSecondsRealtime(5f);
            yield return Foto("ending");
            if (mode == ModePermainan.Kampanye)
            {
                Klik();
                yield return new WaitForSecondsRealtime(0.5f);
                yield return Foto("rapor");
            }

            // F5 harus kembali ke menu dengan keadaan bersih; di Kampanye, menu lalu menawarkan "Lanjutkan" dari save.
            InputSystem.QueueStateEvent(Keyboard.current, new UnityEngine.InputSystem.LowLevel.KeyboardState(Key.F5));
            yield return null;
            yield return null;
            InputSystem.QueueStateEvent(Keyboard.current, new UnityEngine.InputSystem.LowLevel.KeyboardState());
            yield return Tunggu(TujuanScene.MenuUtama);
            yield return Foto("menu_f5");
            if (SesiGame.Alur.Model.Mode != ModePermainan.Belum) Catatan += "\nGAGAL F5 tidak mereset mode";
            if (mode == ModePermainan.Kampanye)
            {
                int misi = SesiGame.MisiSelesai.Count;
                SesiGame.Alur.PilihMode(mode);
                yield return Tunggu(TujuanScene.PetaWaktu);
                Catatan += $"\nlanjut dari save: misi {SesiGame.MisiSelesai.Count} (sebelumnya {misi}), kristal {SesiGame.Kampanye.Kristal.Count}";
                yield return Foto("lanjut");
            }

            Catatan += "\nALUR SELESAI";
            yield return new WaitForSecondsRealtime(1f);
            if (!Application.isEditor) Application.Quit();
        }
    }
}
#endif
