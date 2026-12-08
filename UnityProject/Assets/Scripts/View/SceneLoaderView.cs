using System.Collections;
using TenseQuest.Model;
using TenseQuest.Presenter;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace TenseQuest.View
{
    // Memuat scene secara asinkron dengan fade hitam. Bertahan antar scene (DontDestroyOnLoad).
    public class SceneLoaderView : MonoBehaviour, IAlurGameView
    {
        private const float DurasiFade = 0.25f;

        private Image tirai;
        private bool sedangMemuat;
        private string sceneTertunda; // tujuan terakhir yang diminta saat fade/muat masih berjalan
        private Text pesan;
        private float pesanSampai;

        public static string NamaScene(TujuanScene tujuan)
        {
            switch (tujuan)
            {
                case TujuanScene.Boot: return "Boot";
                case TujuanScene.MenuUtama: return "MenuUtama";
                case TujuanScene.Intro: return "Intro";
                case TujuanScene.PetaWaktu: return "PetaWaktu";
                case TujuanScene.DuniaPresent: return "DuniaPresent";
                case TujuanScene.DuniaPast: return "DuniaPast";
                default: return "Ending";
            }
        }

        public static SceneLoaderView Buat()
        {
            var objek = new GameObject("SceneLoader");
            DontDestroyOnLoad(objek);
            var pemuat = objek.AddComponent<SceneLoaderView>();
            pemuat.SiapkanTirai();
            return pemuat;
        }

        private void SiapkanTirai()
        {
            var kanvas = gameObject.AddComponent<Canvas>();
            kanvas.renderMode = RenderMode.ScreenSpaceOverlay;
            kanvas.sortingOrder = 1000;

            var gambar = new GameObject("Tirai");
            gambar.transform.SetParent(transform, false);
            tirai = gambar.AddComponent<Image>();
            tirai.color = new Color(0.07f, 0.06f, 0.12f, 0f);
            tirai.raycastTarget = false;
            var rt = tirai.rectTransform;
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = rt.offsetMax = Vector2.zero;

            var teks = new GameObject("Pesan");
            teks.transform.SetParent(transform, false);
            pesan = teks.AddComponent<Text>();
            pesan.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            pesan.fontSize = 28;
            pesan.alignment = TextAnchor.LowerCenter;
            pesan.color = Color.white;
            pesan.raycastTarget = false;
            var rtp = pesan.rectTransform;
            rtp.anchorMin = Vector2.zero;
            rtp.anchorMax = Vector2.one;
            rtp.offsetMin = new Vector2(40, 40);
            rtp.offsetMax = new Vector2(-40, -40);
            pesan.text = string.Empty;
        }

        public void PindahKe(TujuanScene tujuan)
        {
            // Presenter sudah memutakhirkan modelnya; tujuan terakhir ditunda (bukan dibuang) agar model dan scene tetap sama.
            if (sedangMemuat)
            {
                sceneTertunda = NamaScene(tujuan);
                return;
            }

            StartCoroutine(Muat(NamaScene(tujuan)));
        }

        // Musik latar per scene; scene tanpa aturan khusus memakai musik eksplorasi.
        private static JenisMusik MusikUntuk(string namaScene)
        {
            if (namaScene == NamaScene(TujuanScene.MenuUtama) || namaScene == NamaScene(TujuanScene.Intro))
            {
                return JenisMusik.MenuUtama;
            }

            if (namaScene == NamaScene(TujuanScene.Ending))
            {
                return JenisMusik.Kemenangan;
            }

            return JenisMusik.Eksplorasi;
        }

        public void TampilkanPesan(string teks)
        {
            pesan.text = teks;
            pesanSampai = Time.unscaledTime + 3f;
        }

        private void Update()
        {
            if (pesan != null && pesan.text.Length > 0 && Time.unscaledTime > pesanSampai)
            {
                pesan.text = string.Empty;
            }
        }

        private IEnumerator Muat(string nama)
        {
            sedangMemuat = true;
            yield return Pudar(0f, 1f);
            SesiGame.Audio?.Musik(MusikUntuk(nama));
            AsyncOperation operasi = SceneManager.LoadSceneAsync(nama);
            while (operasi != null && !operasi.isDone)
            {
                yield return null;
            }

            yield return Pudar(1f, 0f);
            sedangMemuat = false;

            if (sceneTertunda != null)
            {
                string berikut = sceneTertunda;
                sceneTertunda = null;
                StartCoroutine(Muat(berikut));
            }
        }

        private IEnumerator Pudar(float dari, float ke)
        {
            for (float t = 0f; t < DurasiFade; t += Time.unscaledDeltaTime)
            {
                SetAlfa(Mathf.Lerp(dari, ke, t / DurasiFade));
                yield return null;
            }

            SetAlfa(ke);
        }

        private void SetAlfa(float alfa)
        {
            Color c = tirai.color;
            c.a = alfa;
            tirai.color = c;
        }
    }
}
