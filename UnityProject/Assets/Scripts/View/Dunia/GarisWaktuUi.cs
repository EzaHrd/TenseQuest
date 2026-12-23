using TenseQuest.Model;
using UnityEngine;
using UnityEngine.UI;

namespace TenseQuest.View
{
    // Garis waktu visual untuk Chronos Tuner dan Codex. Bentuknya dihitung dari nama tense:
    // titik acuan dari zaman (past/present/future), bentuk tanda dari aspek (simple/continuous/perfect).
    internal static class GarisWaktuUi
    {
        public static void Buat(Transform induk, Vector2 pos, string tense, Color warna)
        {
            RectTransform w = UiKode.Wadah(induk, "GarisWaktu");
            w.anchoredPosition = pos;
            Batang(w, 0, 0, 1080, 6, UiKode.Redup);
            float[] x = { -390, 0, 390 };
            string[] nama = { "PAST", "NOW", "FUTURE" };
            for (int i = 0; i < 3; i++)
            {
                Batang(w, x[i], 0, 6, 30, UiKode.Redup);
                UiKode.Teks(w, nama[i], nama[i], UiKode.Kecil, new Vector2(x[i], -48), new Vector2(240, 42), TMPro.FontStyles.Normal, i == 1 ? Color.white : UiKode.Redup);
            }

            bool andai = tense.Contains("past_future");
            bool masaDepan = !andai && tense.Contains("future");
            bool lampau = !andai && tense.Contains("past");
            float acuan = andai ? -60 : masaDepan ? 390 : lampau ? -390 : 0;
            bool perfect = tense.Contains("perfect"), cont = tense.Contains("continuous");

            if (andai)
            {
                // Cabang putus-putus: masa depan yang dilihat dari masa lalu dan tidak terjadi.
                for (int i = 0; i < 9; i++) Batang(w, -390 + i * 36, 12 + i * 9, 21, 6, warna);
            }

            float y = andai ? 93 : 0;
            if (perfect)
            {
                float mulai = acuan - 180;
                if (andai) y = 93;
                if (cont)
                {
                    Batang(w, (mulai + acuan) / 2f, y + 24, acuan - mulai, 18, warna);
                    for (int i = 0; i < 4; i++) Batang(w, mulai + 24 + i * 45, y + 24, 6, 18, UiKode.Latar);
                }
                else
                {
                    Titik(w, mulai, y + 24, warna);
                    for (int i = 0; i < 5; i++) Batang(w, mulai + 30 + i * 27, y + 24, 15, 6, warna);
                }

                Batang(w, acuan, y + 18, 6, 48, Color.white);
            }
            else if (cont)
            {
                Batang(w, acuan, y + 24, 210, 18, warna);
                Batang(w, acuan, y + 24, 6, 42, Color.white);
            }
            else if (tense == "simple_present")
            {
                for (int i = -4; i <= 4; i++) Titik(w, i * 117, 24, warna);
            }
            else
            {
                Titik(w, acuan, y + 24, warna);
            }
        }

        private static void Titik(Transform w, float x, float y, Color c)
        {
            Image i = UiKode.Sprite(w, "Titik", "UI/Ikon_Titik", new Vector2(x, y));
            i.color = c;
        }

        private static void Batang(Transform w, float x, float y, float l, float t, Color c)
        {
            Image i = UiKode.Gambar(w, "Batang", c);
            i.raycastTarget = false;
            i.rectTransform.sizeDelta = new Vector2(Mathf.Max(3, Mathf.Round(l / 6f) * 6f), Mathf.Max(3, t));
            i.rectTransform.anchoredPosition = new Vector2(UiKode.Bulat(x), UiKode.Bulat(y));
        }
    }
}
