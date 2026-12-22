using UnityEngine;
using UnityEngine.UI;

namespace TenseQuest.View
{
    // Pecahan waktu melayang pelan ke atas di layar cerita. Bergerak per piksel seni, tanpa diputar.
    public class SerpihanLatar : MonoBehaviour
    {
        private RectTransform[] serpihan;
        private Vector2[] posisi;
        private float[] laju;

        public static SerpihanLatar Buat(RectTransform kanvas, int jumlah, Color warna)
        {
            RectTransform akar = UiKode.WadahPenuh(kanvas, "SerpihanLatar");
            var s = akar.gameObject.AddComponent<SerpihanLatar>();
            s.serpihan = new RectTransform[jumlah];
            s.posisi = new Vector2[jumlah];
            s.laju = new float[jumlah];
            var acak = new System.Random(7);
            for (int i = 0; i < jumlah; i++)
            {
                Image g = i % 5 == 0
                    ? UiKode.Sprite(akar, "Serpih", "Objek/Pecahan", Vector2.zero)
                    : UiKode.Sprite(akar, "Serpih", "Efek/Kotak" + (1 + i % 3), Vector2.zero);
                if (i % 5 != 0) g.color = new Color(warna.r, warna.g, warna.b, 0.35f + (float)acak.NextDouble() * 0.5f);
                s.serpihan[i] = g.rectTransform;
                s.posisi[i] = new Vector2((float)(acak.NextDouble() - 0.5) * 2100f, (float)(acak.NextDouble() - 0.5) * 1200f);
                // Pecahan besar hanya melayang di tepi, supaya tidak menutupi judul dan panel di tengah.
                if (i % 5 == 0) s.posisi[i].x = (i % 2 == 0 ? -1f : 1f) * (760f + (float)acak.NextDouble() * 160f);
                s.laju[i] = 15f + (float)acak.NextDouble() * 50f;
            }

            return s;
        }

        private void Update()
        {
            for (int i = 0; i < serpihan.Length; i++)
            {
                posisi[i].y += laju[i] * Time.unscaledDeltaTime;
                if (posisi[i].y > 660f) posisi[i].y = -660f;
                float ayun = Mathf.Sin(Time.unscaledTime * 0.7f + i) * 18f;
                serpihan[i].anchoredPosition = new Vector2(UiKode.Bulat(posisi[i].x + ayun), UiKode.Bulat(posisi[i].y));
            }
        }
    }
}
