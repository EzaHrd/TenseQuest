using TenseQuest.Model;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace TenseQuest.View
{
    // Panel Pengaturan: volume per grup, tampilan, kecepatan teks, bahasa dialog bawaan, dan (dari menu) hapus progres.
    // Semua kontrol bisa dipakai dengan mouse maupun keyboard (panah/Tab untuk pindah, Enter untuk memilih, panah kiri/kanan di slider, Esc menutup).
    public class PanelPengaturanView
    {
        private static readonly KelompokAudio[] Grup = { KelompokAudio.Master, KelompokAudio.Musik, KelompokAudio.Bicara, KelompokAudio.Sfx, KelompokAudio.Ambience, KelompokAudio.Ui };
        private static readonly string[] NamaGrup = { "Volume Utama", "Musik", "Suara Tokoh", "Efek Suara", "Suara Alam", "Suara UI" };

        private readonly GameObject akar;
        private readonly System.Action tutup;
        private Button tombolLayar;
        private Button tombolResolusi;
        private Button tombolTeks;
        private Button tombolBahasa;
        private Button tombolHapus;
        private TMP_Text catatan;
        private Button tombolGerak;
        private bool menungguKonfirmasi;
        private const float Jarak = 46f;
        private Button tombolGrafis;
        private Button tombolTetikus;

        public bool Terbuka => akar.activeSelf;

        public PanelPengaturanView(RectTransform kanvas, bool bolehHapusProgres, System.Action tutup)
        {
            this.tutup = tutup;
            Image tirai = UiKode.Gambar(kanvas, "PanelPengaturan", new Color(0.03f, 0.03f, 0.08f, 0.75f));
            UiKode.Penuhi(tirai.rectTransform);
            akar = tirai.gameObject;
            var rt = UiKode.Panel(akar.transform, "Isi", Vector2.zero, new Vector2(1200, 990)).rectTransform;

            UiKode.TeksJudul(rt, "PENGATURAN", new Vector2(0, 405), new Vector2(900, 90));

            float y = 326f;
            for (int i = 0; i < Grup.Length; i++)
            {
                KelompokAudio k = Grup[i];
                UiKode.Teks(rt, "Nama" + k, NamaGrup[i], 30, new Vector2(-330, y), new Vector2(420, 50), FontStyles.Normal, Color.white, TextAlignmentOptions.Left);
                TMP_Text persen = UiKode.Teks(rt, "Persen" + k, string.Empty, 28, new Vector2(440, y), new Vector2(120, 50), FontStyles.Bold, UiKode.Cyan);
                Slider s = UiKode.BuatSlider(rt, new Vector2(90, y), new Vector2(480, 22), SesiGame.Audio != null ? SesiGame.Audio.Pengaturan.Volume(k) : PengaturanAudioModel.VolumeBawaan, v =>
                {
                    SesiGame.Audio?.AturVolume(k, v);
                    persen.text = Mathf.RoundToInt(v * 100f) + "%";
                });
                persen.text = Mathf.RoundToInt(s.value * 100f) + "%";
                y -= Jarak;
            }

            tombolLayar = Baris(rt, "Tampilan", ref y, () => { SesiGame.Pengaturan.LayarPenuh = !SesiGame.Pengaturan.LayarPenuh; Terapkan(); });
            tombolResolusi = Baris(rt, "Resolusi", ref y, () => { SesiGame.Pengaturan.ResolusiBerikut(1); Terapkan(); });
            tombolTeks = Baris(rt, "Kecepatan teks dialog", ref y, () => { SesiGame.Pengaturan.KecepatanBerikut(); Terapkan(); });
            tombolBahasa = Baris(rt, "Bahasa dialog bawaan", ref y, () => { SesiGame.Pengaturan.GantiBahasa(); Terapkan(); });

            tombolGerak = Baris(rt, "Guncangan dan kilatan", ref y, () => { SesiGame.Pengaturan.KurangiGerak = !SesiGame.Pengaturan.KurangiGerak; Terapkan(); });

            tombolGrafis = Baris(rt, "Mutu gambar", ref y, () => { SesiGame.Pengaturan.GrafisRingan = !SesiGame.Pengaturan.GrafisRingan; Terapkan(); });
            tombolTetikus = Baris(rt, "Kepekaan tetikus", ref y, () => { SesiGame.Pengaturan.KepekaanBerikut(); Terapkan(); });

            if (bolehHapusProgres)
            {
                tombolHapus = UiKode.BuatTombol(rt, "Hapus Progres Kampanye", new Vector2(-270, -318), new Vector2(510, 84), KlikHapus, null, UiKode.Kecil, "TombolMerah");
            }

            UiKode.BuatTombol(rt, "Tutup (Esc)", new Vector2(bolehHapusProgres ? 270 : 0, -318), new Vector2(510, 84), Tutup, UiKode.Tombol, 30);
            catatan = UiKode.Teks(rt, "Catatan", string.Empty, 24, new Vector2(0, -414), new Vector2(1080, 90), FontStyles.Normal, new Color(1f, 0.8f, 0.5f));

            akar.SetActive(false);
        }

        // Satu baris: nama di kiri, tombol nilai di kanan (tombol bergulir ke pilihan berikutnya).
        private Button Baris(RectTransform rt, string nama, ref float y, System.Action klik)
        {
            UiKode.Teks(rt, "Nama" + nama, nama, 30, new Vector2(-300, y), new Vector2(480, 50), FontStyles.Normal, Color.white, TextAlignmentOptions.Left);
            Button b = UiKode.BuatTombol(rt, string.Empty, new Vector2(300, y), new Vector2(420, 44), klik, UiKode.Tombol, 24);
            y -= Jarak;
            return b;
        }

        private void Terapkan()
        {
            SesiGame.TerapkanTampilan();
            SesiGame.SimpanPengaturan();
            Segarkan();
        }

        private void Segarkan()
        {
            PengaturanGameModel p = SesiGame.Pengaturan;
            UiKode.UbahLabel(tombolLayar, p.LayarPenuh ? "Layar Penuh" : "Jendela");
            UiKode.UbahLabel(tombolResolusi, p.ResolusiDipilih.ToString());
            UiKode.UbahLabel(tombolTeks, p.Teks.ToString());
            UiKode.UbahLabel(tombolGerak, p.KurangiGerak ? "Dikurangi" : "Penuh");
            UiKode.UbahLabel(tombolGrafis, p.GrafisRingan ? "Ringan" : "Tinggi");
            UiKode.UbahLabel(tombolTetikus, Mathf.RoundToInt(p.KepekaanTetikus * 100f) + "%");
            UiKode.UbahLabel(tombolBahasa, p.DialogBahasaIndonesia ? "Indonesia" : "English");
        }

        // Hapus progres butuh dua klik agar tidak terhapus tak sengaja.
        private void KlikHapus()
        {
            if (!menungguKonfirmasi)
            {
                menungguKonfirmasi = true;
                UiKode.UbahLabel(tombolHapus, "Yakin? Klik lagi");
                catatan.text = "Progres Full Campaign akan dihapus permanen. Pengaturan tidak ikut terhapus.";
                return;
            }

            SesiGame.HapusProgres();
            menungguKonfirmasi = false;
            UiKode.UbahLabel(tombolHapus, "Hapus Progres Kampanye");
            catatan.text = "Progres dihapus. Kampanye berikutnya dimulai dari awal.";
        }

        public void Tampilkan()
        {
            menungguKonfirmasi = false;
            catatan.text = string.Empty;
            if (tombolHapus != null) UiKode.UbahLabel(tombolHapus, "Hapus Progres Kampanye");
            Segarkan();
            akar.SetActive(true);
            akar.transform.SetAsLastSibling();
            if (EventSystem.current != null)
            {
                EventSystem.current.SetSelectedGameObject(akar.GetComponentInChildren<Slider>().gameObject);
            }
        }

        public void KeDepan() => akar.transform.SetAsLastSibling();

        public void Tutup()
        {
            if (!akar.activeSelf)
            {
                return;
            }

            SesiGame.SimpanPengaturan();
            akar.SetActive(false);
            tutup?.Invoke();
        }
    }
}
