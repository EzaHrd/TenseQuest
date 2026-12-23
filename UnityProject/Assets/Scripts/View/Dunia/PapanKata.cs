using System;
using System.Collections.Generic;
using TenseQuest.Model;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace TenseQuest.View
{
    // Susunan kepingan kata: baris slot di atas, kepingan di bawah. Klik atau tombol 1-9; Backspace melepas yang terakhir.
    // Dipakai papan mantra, duel, dan tantangan susun kata.
    internal class PapanKata
    {
        private const float Tinggi = 72f;
        private const float Jarak = 12f;

        private readonly RectTransform wadah;
        private readonly RectTransform baris;
        private readonly RectTransform daftar;
        private readonly float lebar;
        private readonly SusunanMantra susunan = new SusunanMantra();
        private string[] tuntunan;
        private int salah = -1;

        public Action Berubah;
        public bool Aktif { get; set; }
        public IReadOnlyList<string> Token => susunan.Token();
        public int Jumlah => susunan.Jumlah;

        // yBaris: posisi baris jawaban; kepingan mulai 108 unit di bawahnya.
        public PapanKata(Transform induk, float yBaris, float lebar)
        {
            this.lebar = lebar;
            wadah = UiKode.Wadah(induk, "PapanKata");
            baris = UiKode.Wadah(wadah, "Jawaban");
            baris.anchoredPosition = new Vector2(0, yBaris);
            daftar = UiKode.Wadah(wadah, "Kepingan");
            daftar.anchoredPosition = new Vector2(0, yBaris - 108f);
        }

        // tuntunan: jawaban yang huruf awalnya diperlihatkan samar di slot (tahap tuntun); jumlahSlot 0 = tidak diberi tahu.
        public void Mulai(string[] keping, string[] tuntunan)
        {
            susunan.Mulai(keping);
            this.tuntunan = tuntunan;
            salah = -1;
            Gambar();
        }

        // Urutan kepingan diacak tetap per soal, sehingga tidak berubah saat mencoba lagi. Tanda baca selalu paling akhir.
        public static string[] Acak(string[] keping, string kunci)
        {
            int benih = 17;
            foreach (char c in kunci) benih = unchecked(benih * 31 + c);
            var acak = new System.Random(benih);
            var kata = new List<string>();
            var tanda = new List<string>();
            foreach (string k in keping) (Kalimat.TandaBaca(k) ? tanda : kata).Add(k);
            for (int i = kata.Count - 1; i > 0; i--)
            {
                int j = acak.Next(i + 1);
                (kata[i], kata[j]) = (kata[j], kata[i]);
            }

            kata.AddRange(tanda);
            return kata.ToArray();
        }

        public void TandaiSalah(int indeks)
        {
            salah = indeks;
            Gambar();
        }

        public void Bersihkan()
        {
            susunan.Bersihkan();
            salah = -1;
            Gambar();
        }

        public void Pilih(int i)
        {
            if (!Aktif || !susunan.Pilih(i)) return;
            salah = -1;
            Gambar();
        }

        public void Perbarui()
        {
            Keyboard k = Keyboard.current;
            if (!Aktif || k == null) return;
            for (int n = 1; n <= 9; n++)
            {
                if (k[Key.Digit1 + (n - 1)].wasPressedThisFrame || k[Key.Numpad1 + (n - 1)].wasPressedThisFrame)
                {
                    Suara.Sfx(JenisSfx.RuneKlik);
                    Pilih(n - 1);
                }
            }

            if (k.backspaceKey.wasPressedThisFrame && susunan.LepasTerakhir())
            {
                salah = -1;
                Gambar();
            }
        }

        private void Gambar()
        {
            UiKode.Kosongkan(baris);
            UiKode.Kosongkan(daftar);
            IReadOnlyList<int> pilih = susunan.Dipilih;

            // Baris jawaban: kepingan terpilih, lalu slot kosong (berisi huruf awal bila dituntun).
            int slot = Mathf.Max(pilih.Count, tuntunan != null ? tuntunan.Length : pilih.Count + 1);
            var teks = new List<string>();
            for (int i = 0; i < slot; i++) teks.Add(i < pilih.Count ? susunan.Rune[pilih[i]] : tuntunan != null ? Samar(tuntunan[i]) : string.Empty);
            List<Rect> kotak = Tata(teks, false);
            for (int i = 0; i < slot; i++)
            {
                int posisi = i;
                if (i < pilih.Count)
                {
                    string rupa = i == salah ? "TombolMerah" : "TombolHijau";
                    Button b = UiKode.BuatTombol(baris, teks[i], kotak[i].center, kotak[i].size, () => { if (Aktif) { susunan.Lepas(posisi); salah = -1; Gambar(); } }, null, UiKode.Kecil, rupa);
                    MatikanNavigasi(b);
                }
                else
                {
                    Image s = UiKode.Panel(baris, "Slot", kotak[i].center, kotak[i].size, "Slot");
                    s.raycastTarget = false;
                    if (teks[i].Length > 0) UiKode.Teks(s.transform, "Samar", teks[i], UiKode.Kecil, new Vector2(0, 3), kotak[i].size, FontStyles.Normal, new Color(0.62f, 0.66f, 0.8f));
                }
            }

            // Kepingan yang tersedia, bernomor untuk tombol 1-9.
            var isi = new List<string>(susunan.Rune);
            List<Rect> k2 = Tata(isi, true);
            for (int i = 0; i < isi.Count; i++)
            {
                int indeks = i;
                bool dipakai = susunan.SudahDipilih(i);
                Button b = UiKode.BuatTombol(daftar, dipakai ? string.Empty : isi[i], k2[i].center, k2[i].size, () => Pilih(indeks), null, UiKode.Kecil, dipakai ? "RunePakai" : "Rune");
                b.interactable = !dipakai;
                MatikanNavigasi(b);
                if (i < 9 && !dipakai)
                {
                    TMP_Text nomor = UiKode.Teks(b.transform, "Nomor", (i + 1).ToString(), UiKode.Kecil, new Vector2(-k2[i].width / 2f + 24f, 3), new Vector2(30, 48), FontStyles.Normal, new Color(1f, 0.9f, 0.55f, 0.85f));
                    nomor.alignment = TextAlignmentOptions.Center;
                    ((RectTransform)b.transform.Find("Label")).anchoredPosition = new Vector2(15, 3);
                }
            }

            Berubah?.Invoke();
        }

        // Huruf pertama saja, sisanya titik: petunjuk tanpa membocorkan bentuk kata kerja.
        private static string Samar(string kata) => Kalimat.TandaBaca(kata) ? kata : kata.Substring(0, 1) + "..";

        private static void MatikanNavigasi(Button b) => b.navigation = new Navigation { mode = Navigation.Mode.None };

        private List<Rect> Tata(List<string> teks, bool bernomor)
        {
            var lebarKata = new List<float>();
            foreach (string t in teks)
            {
                float w = t.Length == 0 ? 100f : LebarTeks(t) + (bernomor ? 78f : 48f);
                lebarKata.Add(Mathf.Max(w, 72f));
            }

            var hasil = new List<Rect>();
            int i = 0;
            float y = 0f;
            while (i < teks.Count)
            {
                int j = i;
                float total = 0f;
                while (j < teks.Count && (j == i || total + Jarak + lebarKata[j] <= lebar))
                {
                    total += (j == i ? 0f : Jarak) + lebarKata[j];
                    j++;
                }

                float x = -total / 2f;
                for (; i < j; i++)
                {
                    hasil.Add(new Rect(x, y - Tinggi / 2f, lebarKata[i], Tinggi));
                    x += lebarKata[i] + Jarak;
                }

                y -= Tinggi + Jarak;
            }

            return hasil;
        }

        private static TMP_Text ukur;

        private float LebarTeks(string t)
        {
            if (ukur == null)
            {
                ukur = UiKode.Teks(wadah, "Ukur", string.Empty, UiKode.Kecil, new Vector2(0, 9999), new Vector2(900, 60), FontStyles.Bold);
                ukur.textWrappingMode = TextWrappingModes.NoWrap;
            }

            return ukur.GetPreferredValues(t, 9999f, 100f).x;
        }
    }
}
