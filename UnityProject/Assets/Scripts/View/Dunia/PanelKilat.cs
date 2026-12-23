using System;
using TenseQuest.Model;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace TenseQuest.View
{
    // Kalimat cepat untuk memulihkan makhluk glitch: satu lubang, tiga pilihan. Salah hanya mengunci pilihan itu dan menjelaskan sebabnya.
    internal class PanelKilat : PanelDunia
    {
        private readonly TMP_Text judul;
        private readonly TMP_Text kalimat;
        private readonly TMP_Text umpan;
        private readonly Button[] tombol = new Button[3];
        private SoalKilat soal;
        private Action<int> benar;
        private Action salah;
        private Action batal;
        private int percobaan;
        private bool menunggu;

        public PanelKilat(RectTransform kanvas) : base(kanvas, "Kilat", false)
        {
            Image p = UiKode.Jangkar(UiKode.Panel(Akar, "Panel", new Vector2(0, 234), new Vector2(1680, 420), "PanelSihir"), 0.5f, 0f);
            judul = UiKode.Teks(p.transform, "Judul", string.Empty, UiKode.Kecil, new Vector2(0, 147), new Vector2(1480, 48), FontStyles.Normal, UiKode.Emas);
            kalimat = UiKode.Teks(p.transform, "Kalimat", string.Empty, 40f, new Vector2(0, 75), new Vector2(1480, 104));
            for (int i = 0; i < 3; i++)
            {
                int n = i;
                tombol[i] = UiKode.BuatTombol(p.transform, string.Empty, new Vector2((i - 1) * 492, -33), new Vector2(474, 84), () => Jawab(n));
                tombol[i].navigation = new Navigation { mode = Navigation.Mode.None };
            }

            umpan = UiKode.Teks(p.transform, "Umpan", string.Empty, UiKode.Kecil, new Vector2(0, -132), new Vector2(1480, 84), FontStyles.Normal, UiKode.Redup);
        }

        public SoalKilat Soal => soal;

        // benar menerima jumlah percobaan. salah dipanggil tiap pilihan keliru.
        public void Tampilkan(SoalKilat s, string teksJudul, Action<int> benar, Action salah = null, Action batal = null)
        {
            soal = s;
            this.benar = benar;
            this.salah = salah;
            this.batal = batal;
            percobaan = 1;
            menunggu = false;
            judul.text = teksJudul;
            kalimat.text = s.Kalimat.Replace("____", "<color=#ffd76a>_____</color>");
            umpan.color = UiKode.Redup;
            umpan.text = "Lihat penanda waktunya, lalu pilih dengan tombol 1, 2, atau 3.";
            for (int i = 0; i < 3; i++)
            {
                tombol[i].gameObject.SetActive(true);
                tombol[i].interactable = true;
                UiKode.UbahLabel(tombol[i], $"{i + 1}.  {s.Opsi[i]}");
            }

            Buka();
        }

        public void Jawab(int i)
        {
            if (menunggu || i < 0 || i >= soal.Opsi.Length || !tombol[i].interactable) return;
            if (soal.Opsi[i] != soal.Jawaban)
            {
                percobaan++;
                tombol[i].interactable = false;
                Suara.Sfx(JenisSfx.JawabanSalah);
                umpan.color = UiKode.Merah;
                umpan.text = $"Belum tepat. Kalimat ini butuh {soal.Alasan}";
                salah?.Invoke();
                return;
            }

            menunggu = true;
            Suara.Sfx(JenisSfx.JawabanBenar);
            kalimat.text = soal.Kalimat.Replace("____", $"<color=#8df0a0>{soal.Jawaban}</color>");
            for (int n = 0; n < 3; n++) tombol[n].gameObject.SetActive(n == i);
            umpan.color = UiKode.Hijau;
            umpan.text = $"{soal.Alasan}   <color=#7fe3ff>[E] Rapalkan</color>";
        }

        protected override void Batal()
        {
            if (menunggu) return;
            Tutup();
            batal?.Invoke();
        }

        public override void Perbarui()
        {
            base.Perbarui();
            if (!Terbuka) return;
            if (menunggu)
            {
                if (!TekanLanjut && !(Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame && !BaruDibuka)) return;
                Tutup();
                benar?.Invoke(percobaan);
                return;
            }

            for (int i = 0; i < 3; i++) if (Tekan(Key.Digit1 + i) || Tekan(Key.Numpad1 + i)) { Jawab(i); break; }
        }
    }
}
