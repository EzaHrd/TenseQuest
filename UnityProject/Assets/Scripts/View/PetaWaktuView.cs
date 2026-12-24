using System.Collections.Generic;
using TenseQuest.Model;
using TenseQuest.Presenter;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace TenseQuest.View
{
    // Peta Waktu: muka jam dengan empat dunia di angka 12, 3, 6, dan 9, serta empat slot kristal Chronos Core.
    public class PetaWaktuView : MonoBehaviour, IPetaWaktuView
    {
        private static readonly string[] Lambang = { "Latar/PRESENT", "Latar/PAST", "Latar/FUTURE", "Latar/LOST" };

        private PetaWaktuPresenter presenter;
        private RectTransform wadah;
        private RectTransform slot;
        private RectTransform jarum;
        private TMP_Text info;
        private PanelPengaturanView pengaturan;

        private void Start()
        {
            if (!SesiGame.Pastikan(TujuanScene.PetaWaktu))
            {
                return;
            }

            SesiGame.Alur.Model.SceneSaatIni = TujuanScene.PetaWaktu;
            if (SesiGame.Alur.Model.Mode == ModePermainan.Belum)
            {
                SesiGame.Alur.Model.Mode = ModePermainan.Kampanye; // membuka scene ini langsung dari Editor
            }

            if (FindAnyObjectByType<ResetCepatView>() == null)
            {
                gameObject.AddComponent<ResetCepatView>();
            }

            UiKode.SiapkanEventSystem();
            RectTransform kanvas = UiKode.BuatKanvas(transform);
            Image latar = UiKode.GambarLatar(kanvas, "Latar/Judul");
            latar.color = new Color(0.38f, 0.38f, 0.55f);
            SerpihanLatar.Buat(kanvas, 24, UiKode.Cyan);
            UiKode.Jangkar(UiKode.TeksJudul(kanvas, "PETA WAKTU", new Vector2(0, -66), new Vector2(1200, 90)), 0.5f, 1f);
            Image jam = UiKode.Sprite(kanvas, "Jam", "Potret/MukaJam", new Vector2(0, 30), 430f);
            jarum = UiKode.Sprite(jam.transform, "Jarum", "Potret/JarumMenit", Vector2.zero, 190f).rectTransform;
            jarum.pivot = new Vector2(0.5f, 0.15f);
            wadah = UiKode.WadahPenuh(kanvas, "Dunia");
            slot = UiKode.Wadah(kanvas, "Slot");
            slot.anchoredPosition = new Vector2(0, -210);

            Image bawah = UiKode.Jangkar(UiKode.Panel(kanvas, "Info", new Vector2(0, 66), new Vector2(1260, 84), "PanelTipis"), 0.5f, 0f);
            info = UiKode.Teks(bawah.transform, "Isi", string.Empty, UiKode.Kecil, Vector2.zero, new Vector2(1220, 60), FontStyles.Normal, UiKode.Redup);
            UiKode.Jangkar(UiKode.BuatTombol(kanvas, "Menu", new Vector2(150, 66), new Vector2(228, 78), () => SesiGame.Alur.ResetCepat()), 0f, 0f);
            UiKode.Jangkar(UiKode.BuatTombol(kanvas, "Rapor", new Vector2(-150, 66), new Vector2(228, 78), () => SesiGame.Alur.BukaRapor()), 1f, 0f);
            pengaturan = new PanelPengaturanView(kanvas, false, null);

            presenter = new PetaWaktuPresenter(this, SesiGame.Alur, SesiGame.Konten.Dunia, () => SesiGame.Kampanye.Kristal);
            presenter.Mulai();
        }

        private void Update()
        {
            if (jarum == null) return;
            // Jarum berdetak per detik, seperti jam sungguhan.
            jarum.localRotation = Quaternion.Euler(0, 0, -6f * Mathf.Floor(Time.unscaledTime));
        }

        public void TampilkanPeta(IReadOnlyList<DuniaPetaInfo> dunia, int kristalTerisi, int jumlahSlot)
        {
            UiKode.Kosongkan(wadah);
            UiKode.Kosongkan(slot);
            Button pertama = null;
            for (int i = 0; i < dunia.Count; i++)
            {
                Vector2 p = new Vector2(i % 2 == 0 ? -570 : 570, i < 2 ? 238 : -166);
                Button b = BuatKartu(dunia[i], i, p);
                if (dunia[i].Status == StatusDunia.Terbuka || pertama == null) pertama = b;
            }

            UiKode.Pilih(pertama);
            for (int i = 0; i < jumlahSlot; i++)
            {
                string id = InfoTense.UrutanDunia[i];
                bool ada = SesiGame.Kampanye.PunyaKristal(id);
                UiKode.Sprite(slot, "Kristal" + id, "UI/Kristal_" + (ada ? id : "KOSONG"), new Vector2((i - 1.5f) * 78, 0), 96f);
            }

            int selesai = 0;
            foreach (MisiData m in SesiGame.Konten.Misi) if (SesiGame.MisiSelesai.Contains(m.IdMisi)) selesai++;
            info.text = $"Kristal {kristalTerisi}/{jumlahSlot}   Tense pulih {selesai}/16   Pecahan {SesiGame.Kampanye.Pecahan.Count}/24   Tantangan {SesiGame.Kampanye.JumlahZona}/48   XP {SesiGame.Kampanye.Xp}";
        }

        private Button BuatKartu(DuniaPetaInfo d, int i, Vector2 posisi)
        {
            bool bisa = d.Status == StatusDunia.Terbuka || d.Status == StatusDunia.Selesai;
            Image kartu = UiKode.Panel(wadah, "Kartu_" + d.IdDunia, posisi, new Vector2(660, 384), bisa ? "Panel" : "PanelSihir");
            Image gambar = UiKode.Sprite(kartu.transform, "Lambang", Lambang[i % Lambang.Length], new Vector2(-195, 9), 314f);
            // Pemandangan dunia dipotong rapi oleh jendela kartu.
            RectTransform bingkai = UiKode.Wadah(kartu.transform, "Bingkai");
            bingkai.anchoredPosition = new Vector2(-180, 0);
            bingkai.sizeDelta = new Vector2(252, 306);
            bingkai.gameObject.AddComponent<RectMask2D>();
            gambar.transform.SetParent(bingkai, false);
            gambar.rectTransform.anchorMin = gambar.rectTransform.anchorMax = gambar.rectTransform.pivot = new Vector2(0.5f, 0f);
            gambar.rectTransform.anchoredPosition = Vector2.zero;
            gambar.color = bisa ? Color.white : new Color(0.16f, 0.13f, 0.28f);

            Color warna = bisa ? UiKode.WarnaDunia(d.IdDunia) : UiKode.Redup;
            TMP_Text nama = UiKode.TeksJudul(kartu.transform, d.NamaDunia, new Vector2(129, 128), new Vector2(360, 56), warna, 0.62f);
            nama.name = "Nama";
            int baris = 0;
            foreach (string t in InfoTense.UntukDunia(d.IdDunia))
            {
                bool pulih = SesiGame.MisiSelesai.Contains(IdMisi(t));
                float y = 74 - 38 * baris++;
                UiKode.Sprite(kartu.transform, "Tanda", pulih ? "UI/Ikon_Centang" : "UI/Ikon_Titik", new Vector2(-18, y), pulih ? 26f : 14f).color = pulih ? Color.white : UiKode.Redup;
                UiKode.Teks(kartu.transform, "Tense", Ringkas(t), 28f, new Vector2(155, y), new Vector2(304, 40), FontStyles.Normal, pulih ? UiKode.Hijau : bisa ? Color.white : UiKode.Redup, TextAlignmentOptions.Left);
            }

            string label = d.Status == StatusDunia.Selesai ? "Kunjungi lagi" : bisa ? "Masuk" : "Terkunci";
            Button b = UiKode.BuatTombol(kartu.transform, label, new Vector2(129, -122), new Vector2(330, 72), () => presenter.PilihDunia(d.IdDunia), null, UiKode.Kecil,
                bisa ? "Tombol" : "TombolMati");
            if (!bisa) UiKode.Sprite(bingkai, "Gembok", "UI/Ikon_Gembok", new Vector2(0, 0), 110f);
            return b;
        }

        private static string IdMisi(string tense)
        {
            MisiData m = SesiGame.Konten.Misi.Find(x => x.Tense == tense);
            return m != null ? m.IdMisi : string.Empty;
        }

        // Kartu sempit: "Perfect Continuous" dan seterusnya tanpa nama zaman.
        private static string Ringkas(string tense)
        {
            string s = InfoTense.Nama(tense);
            foreach (string z in new[] { "Past Future ", "Present ", "Past ", "Future " })
            {
                if (s.StartsWith(z)) return s.Substring(z.Length);
            }

            return s.StartsWith("Simple") ? "Simple" : s;
        }

        public void TampilkanPesan(string pesan) => SesiGame.Pemuat.TampilkanPesan(pesan);
    }
}
