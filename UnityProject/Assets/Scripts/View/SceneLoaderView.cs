using System.Collections;
using TenseQuest.Model;
using TenseQuest.Presenter;
using TMPro;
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
        private TujuanScene? tujuanTertunda; // tujuan terakhir yang diminta saat fade/muat masih berjalan
        private TMP_Text pesan;
        private Image latarPesan;
        private Image jam;
        private float pesanSampai;

        public static string NamaScene(TujuanScene tujuan)
        {
            switch (tujuan)
            {
                case TujuanScene.Boot: return "Boot";
                case TujuanScene.MenuUtama: return "MenuUtama";
                case TujuanScene.Intro: return "Intro";
                case TujuanScene.PetaWaktu: return "PetaWaktu";
                case TujuanScene.DuniaPresent:
                case TujuanScene.DuniaPast:
                case TujuanScene.DuniaFuture:
                case TujuanScene.DuniaLost: return "Dunia"; // satu scene, isinya dibangun menurut dunia aktif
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
            RectTransform kanvas = UiKode.BuatKanvas(transform, false, 1000);
            tirai = UiKode.Gambar(kanvas, "Tirai", new Color(0.07f, 0.06f, 0.12f, 0f));
            tirai.raycastTarget = false;
            UiKode.Penuhi(tirai.rectTransform);
            jam = UiKode.Sprite(kanvas, "Roda", "Potret/Roda", Vector2.zero, 150f);
            jam.color = Color.clear;
            latarPesan = UiKode.Jangkar(UiKode.Panel(kanvas, "LatarPesan", new Vector2(0, 150), new Vector2(1200, 90), "PanelTipis"), 0.5f, 0f);
            latarPesan.raycastTarget = false;
            pesan = UiKode.Teks(latarPesan.transform, "Pesan", string.Empty, UiKode.Kecil, Vector2.zero, new Vector2(1160, 60));
            latarPesan.gameObject.SetActive(false);
        }

        public void PindahKe(TujuanScene tujuan)
        {
            // Presenter sudah memutakhirkan modelnya; tujuan terakhir ditunda (bukan dibuang) agar model dan scene tetap sama.
            if (sedangMemuat)
            {
                tujuanTertunda = tujuan;
                return;
            }

            StartCoroutine(Muat(NamaScene(tujuan), tujuan));
        }

        public void TampilkanPesan(string teks)
        {
            pesan.text = teks;
            latarPesan.gameObject.SetActive(true);
            pesanSampai = Time.unscaledTime + 3f;
        }

        private void Update()
        {
            if (jam != null && jam.color.a > 0f) jam.rectTransform.localRotation = Quaternion.Euler(0f, 0f, -Time.unscaledTime * 90f);
            if (latarPesan != null && latarPesan.gameObject.activeSelf && Time.unscaledTime > pesanSampai)
            {
                latarPesan.gameObject.SetActive(false);
            }
        }

        private IEnumerator Muat(string nama, TujuanScene tujuan)
        {
            sedangMemuat = true;
            yield return Pudar(0f, 1f);
            SesiGame.Audio?.Musik(PemetaanSuara.MusikUntukScene(tujuan));
            AsyncOperation operasi = SceneManager.LoadSceneAsync(nama);
            while (operasi != null && !operasi.isDone)
            {
                yield return null;
            }

            yield return Pudar(1f, 0f);
            sedangMemuat = false;

            if (tujuanTertunda.HasValue)
            {
                TujuanScene berikut = tujuanTertunda.Value;
                tujuanTertunda = null;
                StartCoroutine(Muat(NamaScene(berikut), berikut));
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
            jam.color = alfa >= 0.99f ? Color.white : Color.clear;
        }
    }
}
