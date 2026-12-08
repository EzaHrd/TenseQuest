using UnityEngine;
using UnityEngine.UI;

namespace TenseQuest.View
{
    // Latar bergerak untuk Intro/Ending: serpihan kristal waktu melayang pelan ke atas (UI, tanpa aset).
    public class SerpihanLatar : MonoBehaviour
    {
        private RectTransform[] serpihan;
        private float[] laju;
        private float[] putar;

        public static SerpihanLatar Buat(RectTransform kanvas, int jumlah, Color warna)
        {
            var go = new GameObject("SerpihanLatar", typeof(RectTransform));
            go.transform.SetParent(kanvas, false);
            go.transform.SetAsFirstSibling();
            var rt = (RectTransform)go.transform;
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = rt.offsetMax = Vector2.zero;
            var s = go.AddComponent<SerpihanLatar>();
            s.serpihan = new RectTransform[jumlah];
            s.laju = new float[jumlah];
            s.putar = new float[jumlah];
            var acak = new System.Random(7);
            for (int i = 0; i < jumlah; i++)
            {
                Image g = UiKode.Gambar(go.transform, "Serpih", new Color(warna.r, warna.g, warna.b, 0.10f + (float)acak.NextDouble() * 0.2f));
                g.raycastTarget = false;
                float ukuran = 14f + (float)acak.NextDouble() * 46f;
                g.rectTransform.sizeDelta = new Vector2(ukuran, ukuran);
                g.rectTransform.anchoredPosition = new Vector2((float)(acak.NextDouble() - 0.5) * 1900f, (float)(acak.NextDouble() - 0.5) * 1100f);
                g.rectTransform.localRotation = Quaternion.Euler(0, 0, (float)acak.NextDouble() * 90f);
                s.serpihan[i] = g.rectTransform;
                s.laju[i] = 15f + (float)acak.NextDouble() * 40f;
                s.putar[i] = ((float)acak.NextDouble() - 0.5f) * 40f;
            }

            return s;
        }

        private void Update()
        {
            for (int i = 0; i < serpihan.Length; i++)
            {
                RectTransform r = serpihan[i];
                Vector2 p = r.anchoredPosition + Vector2.up * (laju[i] * Time.unscaledDeltaTime);
                if (p.y > 620f)
                {
                    p.y = -620f;
                }

                r.anchoredPosition = p;
                r.Rotate(0, 0, putar[i] * Time.unscaledDeltaTime);
            }
        }
    }
}
