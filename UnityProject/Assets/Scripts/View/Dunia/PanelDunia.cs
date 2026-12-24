using System;
using System.Collections.Generic;
using TenseQuest.Model;
using TenseQuest.Presenter;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace TenseQuest.View
{
    // Dasar semua panel dalam dunia. Selama ada panel terbuka, pemain tidak bergerak dan musik direndahkan.
    internal abstract class PanelDunia
    {
        private static readonly List<PanelDunia> terbuka = new List<PanelDunia>();
        protected readonly RectTransform Akar;
        private int bingkaiBuka;

        public static bool AdaTerbuka => terbuka.Count > 0;
        public static PanelDunia Teratas => terbuka.Count > 0 ? terbuka[terbuka.Count - 1] : null;

        protected PanelDunia(RectTransform kanvas, string nama, bool gelap)
        {
            Akar = UiKode.WadahPenuh(kanvas, nama);
            if (gelap)
            {
                Image g = UiKode.Gambar(Akar, "Gelap", new Color(0.03f, 0.03f, 0.09f, 0.72f));
                UiKode.Penuhi(g.rectTransform);
            }

            Akar.gameObject.SetActive(false);
        }

        public bool Terbuka => Akar != null && Akar.gameObject.activeSelf;
        protected bool BaruDibuka => Time.frameCount == bingkaiBuka; // tombol yang membuka panel tidak ikut terbaca

        // Saat scene berganti dengan panel masih terbuka (misalnya F5), musik dikembalikan ke volume penuh.
        public static void Reset()
        {
            for (int i = 0; i < terbuka.Count; i++) SesiGame.Audio?.PanelDitutup();
            terbuka.Clear();
        }

        protected void Buka()
        {
            if (Terbuka) return;
            bingkaiBuka = Time.frameCount;
            Akar.gameObject.SetActive(true);
            Akar.SetAsLastSibling();
            terbuka.Add(this);
            SesiGame.Audio?.PanelDibuka();
        }

        public virtual void Tutup()
        {
            if (!Terbuka) return;
            Akar.gameObject.SetActive(false);
            terbuka.Remove(this);
            SesiGame.Audio?.PanelDitutup();
        }

        // Dipanggil tiap bingkai hanya untuk panel teratas.
        public virtual void Perbarui()
        {
            if (Tekan(Key.Escape)) Batal();
        }

        protected virtual void Batal() => Tutup();

        protected bool Tekan(Key k) => !BaruDibuka && Keyboard.current != null && Keyboard.current[k].wasPressedThisFrame;
        protected bool TekanLanjut => Tekan(Key.Enter) || Tekan(Key.Space) || Tekan(Key.E) || Tekan(Key.NumpadEnter);
    }

    // Kotak dialog bawah: potret, nama, teks berjalan, dan pilihan bahasa cerita.
    internal class PanelDialog : PanelDunia
    {
        private readonly Image potret;
        private readonly TMP_Text nama;
        private readonly TMP_Text isi;
        private readonly TMP_Text label;
        private readonly Button bahasa;
        private string en;
        private string id;
        private bool indonesia;
        private float huruf;
        private Action selesai;
        private string siapa, tanda;

        public PanelDialog(RectTransform kanvas) : base(kanvas, "Dialog", false)
        {
            Image p = UiKode.Jangkar(UiKode.Panel(Akar, "Panel", new Vector2(0, 183), new Vector2(1680, 318)), 0.5f, 0f);
            Image bingkai = UiKode.Panel(p.transform, "Potret", new Vector2(-690, 0), new Vector2(228, 252), "PanelKertas");
            RectTransform jendela = UiKode.WadahPenuh(bingkai.transform, "Jendela");
            jendela.offsetMin = new Vector2(12, 12);
            jendela.offsetMax = new Vector2(-12, -12);
            jendela.gameObject.AddComponent<RectMask2D>();
            potret = UiKode.Sprite(jendela, "Gambar", "Tokoh/Oliver", Vector2.zero);
            potret.rectTransform.anchorMin = potret.rectTransform.anchorMax = potret.rectTransform.pivot = new Vector2(0.5f, 1f);
            nama = UiKode.Teks(p.transform, "Nama", string.Empty, UiKode.Kecil, new Vector2(-180, 105), new Vector2(720, 48), FontStyles.Normal, UiKode.Emas, TextAlignmentOptions.Left);
            isi = UiKode.Teks(p.transform, "Isi", string.Empty, UiKode.Kecil, new Vector2(126, 0), new Vector2(1332, 150), FontStyles.Normal, Color.white, TextAlignmentOptions.TopLeft);
            bahasa = UiKode.BuatTombol(p.transform, "EN / ID", new Vector2(657, 99), new Vector2(210, 60), GantiBahasa);
            bahasa.navigation = new Navigation { mode = Navigation.Mode.None };
            label = UiKode.Teks(p.transform, "Lanjut", "[E] Lanjut", UiKode.Kecil, new Vector2(522, -105), new Vector2(480, 48), FontStyles.Normal, UiKode.Cyan, TextAlignmentOptions.Right);
            Button klik = p.gameObject.AddComponent<Button>();
            klik.transition = Selectable.Transition.None;
            klik.navigation = new Navigation { mode = Navigation.Mode.None };
            klik.onClick.AddListener(Maju);
        }

        // teksId null = tanpa terjemahan (tombol bahasa disembunyikan).
        public void Tampilkan(string pembicara, string sprite, string teksEn, string teksId, Action selesai = null)
        {
            nama.text = pembicara;
            // Potret setengah badan: kepala selalu di atas, kaki terpotong bingkai.
            bool kecil = sprite.StartsWith("Tokoh/Robo") || sprite.StartsWith("Objek/");
            UiKode.GantiSprite(potret, sprite, kecil ? 220f : sprite.StartsWith("Boss/") ? 520f : 420f);
            potret.rectTransform.anchoredPosition = new Vector2(0f, kecil ? -6f : 4f);
            en = teksEn;
            id = teksId;
            indonesia = teksId != null && SesiGame.Pengaturan.DialogBahasaIndonesia;
            this.selesai = selesai;
            bahasa.gameObject.SetActive(teksId != null);
            // Petunjuk dibaca pemain, surat dibaca pencerita, sisanya oleh tokohnya sendiri.
            siapa = sprite == "Objek/Surat" ? NaskahSuara.Narator : sprite.StartsWith("Objek/") ? NaskahSuara.Pemain : NaskahSuara.NamaPembicara(sprite);
            Suara.Ucap(siapa, en);
            tanda = (Suara.AdaUcapan ? "[R] Dengar lagi   " : string.Empty) + "[E] Lanjut";
            label.text = tanda;
            Isi();
            Buka();
        }

        public override void Tutup()
        {
            if (Terbuka) Suara.HentiUcap();
            base.Tutup();
        }

        private void Isi()
        {
            isi.text = indonesia ? id : en;
            isi.maxVisibleCharacters = 0;
            huruf = 0f;
        }

        private void GantiBahasa()
        {
            indonesia = !indonesia;
            Isi();
        }

        public override void Perbarui()
        {
            float laju = PengaturanGameModel.KarakterPerDetik(SesiGame.Pengaturan.Teks);
            huruf = laju <= 0f ? 9999f : huruf + laju * Time.unscaledDeltaTime;
            isi.maxVisibleCharacters = Mathf.FloorToInt(huruf);
            label.enabled = isi.maxVisibleCharacters >= isi.text.Length;
            if (Tekan(Key.T) && id != null) GantiBahasa();
            if (Tekan(Key.R)) Suara.Ucap(siapa, en);
            if (TekanLanjut || Tekan(Key.Escape)) Maju();
        }

        private void Maju()
        {
            if (BaruDibuka) return;
            if (isi.maxVisibleCharacters < isi.text.Length)
            {
                huruf = 9999f;
                return;
            }

            Action a = selesai;
            selesai = null;
            Tutup();
            a?.Invoke();
        }
    }

    // Kartu Chronos Tuner: garis waktu, penjelasan, dan rumus. Muncul sebelum mantra pertama.
    internal class PanelTuner : PanelDunia
    {
        private readonly RectTransform isi;
        private Action mulai;

        public PanelTuner(RectTransform kanvas) : base(kanvas, "Tuner", true)
        {
            isi = UiKode.Panel(Akar, "Panel", Vector2.zero, new Vector2(1500, 936), "PanelSihir").rectTransform;
        }

        public void Tampilkan(MisiData m, Action mulai)
        {
            this.mulai = mulai;
            UiKode.Kosongkan(isi);
            Color warna = UiKode.WarnaDunia(m.IdDunia);
            UiKode.Teks(isi, "Kepala", "CHRONOS TUNER", UiKode.Kecil, new Vector2(0, 408), new Vector2(900, 48), FontStyles.Normal, UiKode.Redup);
            UiKode.TeksJudul(isi, m.JudulKartu.ToUpperInvariant(), new Vector2(0, 342), new Vector2(1440, 90), warna);
            GarisWaktuUi.Buat(isi, new Vector2(0, 183), m.Tense, warna);
            UiKode.Teks(isi, "Arti", m.PenjelasanId, UiKode.Kecil, new Vector2(0, 39), new Vector2(1320, 132));
            Rumus(isi, "+", m.RumusPositif, -72, UiKode.Hijau);
            Rumus(isi, "-", m.RumusNegatif, -159, UiKode.Merah);
            Rumus(isi, "?", m.RumusTanya, -246, UiKode.Cyan);
            Button b = UiKode.BuatTombol(isi, "Mulai merapal", new Vector2(0, -375), new Vector2(540, 90), Lanjut, null, UiKode.Kecil, "TombolEmas");
            b.navigation = new Navigation { mode = Navigation.Mode.None };
            Buka();
        }

        public static void Rumus(Transform induk, string pola, string rumus, float y, Color warna, float lebar = 1260)
        {
            Image k = UiKode.Panel(induk, "Rumus" + pola, new Vector2(0, y), new Vector2(lebar, 78), "PanelTipis");
            k.raycastTarget = false;
            UiKode.Teks(k.transform, "Pola", $"[{pola}]", UiKode.Kecil, new Vector2(-lebar / 2 + 54, 0), new Vector2(90, 60), FontStyles.Normal, warna);
            UiKode.Teks(k.transform, "Isi", rumus, UiKode.Kecil, new Vector2(48, 0), new Vector2(lebar - 150, 66));
        }

        public override void Perbarui()
        {
            base.Perbarui();
            if (Terbuka && TekanLanjut) Lanjut();
        }

        private void Lanjut()
        {
            Action a = mulai;
            Tutup();
            a?.Invoke();
        }
    }

    // Papan mantra di separuh bawah layar, sehingga objek yang diubah tetap terlihat di atasnya.
    internal class PanelMantra : PanelDunia
    {
        private readonly RectTransform panel;
        private readonly TMP_Text kepala;
        private readonly TMP_Text langkah;
        private readonly TMP_Text situasi;
        private readonly TMP_Text rumus;
        private readonly TMP_Text pesan;
        private readonly PapanKata papan;
        private readonly Button rapal;
        private readonly Image kotakPesan;
        private bool melihat;
        private bool tepat;
        private float sampai;

        public PapanKata Papan => papan;
        public Func<IReadOnlyList<string>, HasilMantra> Rapal;
        public Action<bool> MelihatDunia; // true saat papan disembunyikan untuk melihat akibat mantra
        public Action Bantuan;
        public Action Lanjut;
        public Action Ditutup;

        public PanelMantra(RectTransform kanvas) : base(kanvas, "Mantra", false)
        {
            panel = UiKode.Jangkar(UiKode.Panel(Akar, "Panel", new Vector2(0, 276), new Vector2(1860, 522), "PanelSihir"), 0.5f, 0f).rectTransform;
            kepala = UiKode.Teks(panel, "Kepala", string.Empty, UiKode.Kecil, new Vector2(-450, 210), new Vector2(840, 48), FontStyles.Normal, Color.white, TextAlignmentOptions.Left);
            rumus = UiKode.Teks(panel, "Rumus", string.Empty, UiKode.Kecil, new Vector2(300, 210), new Vector2(660, 48), FontStyles.Normal, UiKode.Emas);
            langkah = UiKode.Teks(panel, "Langkah", string.Empty, UiKode.Kecil, new Vector2(765, 210), new Vector2(210, 48), FontStyles.Normal, UiKode.Redup, TextAlignmentOptions.Right);
            situasi = UiKode.Teks(panel, "Situasi", string.Empty, UiKode.Kecil, new Vector2(0, 156), new Vector2(1740, 48));
            papan = new PapanKata(panel, 84, 1740);
            Tombol("[H] Bantuan", -630, () => Bantuan?.Invoke(), "Tombol");
            Tombol("[Esc] Tutup", -210, Batal, "Tombol");
            Tombol("Bersihkan", 210, papan.Bersihkan, "Tombol");
            rapal = Tombol("[Enter] RAPAL", 630, Kirim, "TombolEmas");
            papan.Berubah = () => rapal.interactable = papan.Jumlah > 0;

            kotakPesan = UiKode.Jangkar(UiKode.Panel(Akar, "Pesan", new Vector2(0, 603), new Vector2(1680, 126), "PanelTipis"), 0.5f, 0f);
            pesan = UiKode.Teks(kotakPesan.transform, "Isi", string.Empty, UiKode.Kecil, Vector2.zero, new Vector2(1620, 108));
        }

        private Button Tombol(string label, float x, Action klik, string rupa)
        {
            Button b = UiKode.BuatTombol(panel, label, new Vector2(x, -207), new Vector2(396, 72), klik, null, UiKode.Kecil, rupa);
            b.navigation = new Navigation { mode = Navigation.Mode.None };
            return b;
        }

        public void Tampilkan(MisiData misi, MantraData m, int nomor, int total)
        {
            string warna = m.Pola == "+" ? "8df0a0" : m.Pola == "-" ? "ff9a86" : "7fe3ff";
            kepala.text = $"{misi.JudulKartu}  <color=#{warna}>[{m.Pola}]</color>";
            kepala.color = UiKode.WarnaDunia(misi.IdDunia);
            langkah.text = $"Mantra {nomor}/{total}";
            situasi.text = m.SituasiId;
            // Bantuan berkurang bertahap: rumus dan huruf awal, lalu rumus saja, lalu mandiri.
            rumus.text = m.Tahap == TahapMantra.Mandiri ? string.Empty : m.Pola == "+" ? misi.RumusPositif : m.Pola == "-" ? misi.RumusNegatif : misi.RumusTanya;
            papan.Mulai(PapanKata.Acak(m.Keping, m.IdMantra), m.Tahap == TahapMantra.Tuntun ? m.Jawaban : null);
            melihat = false;
            kotakPesan.gameObject.SetActive(false);
            panel.gameObject.SetActive(true);
            papan.Aktif = true;
            Buka();
        }

        public void TampilkanPesan(string teks, Color warna)
        {
            kotakPesan.gameObject.SetActive(true);
            pesan.text = teks;
            pesan.color = warna;
        }

        private void Kirim()
        {
            if (melihat || papan.Jumlah == 0) return;
            HasilMantra h = Rapal?.Invoke(papan.Token);
            if (h == null) return;
            if (h.Jenis == JenisHasil.BelumUtuh)
            {
                papan.TandaiSalah(h.IndeksSalah);
                TampilkanPesan(h.PesanId, UiKode.Merah);
                return;
            }

            // Papan disembunyikan supaya pemain melihat akibat kalimatnya di dunia.
            Suara.Ucap(NaskahSuara.Pemain, h.Kalimat);
            melihat = true;
            tepat = h.Jenis == JenisHasil.Tepat;
            papan.Aktif = false;
            panel.gameObject.SetActive(false);
            MelihatDunia?.Invoke(true);
            string judul = $"\"{h.Kalimat}\"\n";
            TampilkanPesan(judul + h.PesanId, tepat ? UiKode.Hijau : UiKode.Emas);
            kotakPesan.rectTransform.anchoredPosition = new Vector2(0, 96);
            sampai = Time.unscaledTime + (tepat ? 1.2f : 1f);
        }

        public override void Perbarui()
        {
            if (melihat)
            {
                // Tidak ada batas waktu membaca: pemain sendiri yang melanjutkan.
                if (Time.unscaledTime > sampai && (TekanLanjut || Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)) SelesaiMelihat();
                else if (Time.unscaledTime > sampai && !pesan.text.EndsWith("</color>")) pesan.text += "  <color=#7fe3ff><nobr>[E] Lanjut</nobr></color>";
                return;
            }

            papan.Perbarui();
            if (Tekan(Key.H)) Bantuan?.Invoke();
            if (Tekan(Key.Enter) || Tekan(Key.NumpadEnter)) Kirim();
            if (Tekan(Key.Escape)) Batal();
        }

        private void SelesaiMelihat()
        {
            melihat = false;
            MelihatDunia?.Invoke(false);
            kotakPesan.gameObject.SetActive(false);
            kotakPesan.rectTransform.anchoredPosition = new Vector2(0, 603);
            if (tepat)
            {
                Tutup();
                Lanjut?.Invoke();
                return;
            }

            panel.gameObject.SetActive(true);
            papan.Aktif = true;
        }

        protected override void Batal()
        {
            Tutup();
            Ditutup?.Invoke();
        }
    }

    // Tantangan sampingan: tiga soal konteks (pilihan ganda atau susun kata).
    internal class PanelTantangan : PanelDunia
    {
        private readonly RectTransform isi;
        private readonly TMP_Text judul;
        private readonly TMP_Text soal;
        private readonly TMP_Text umpan;
        private readonly RectTransform wadah;
        private PapanKata papan;
        private TantanganPresenter p;
        private Action selesai;
        private readonly List<string> opsi = new List<string>();
        private bool menunggu;
        private string penjelasan;

        public PanelTantangan(RectTransform kanvas) : base(kanvas, "Tantangan", true)
        {
            isi = UiKode.Panel(Akar, "Panel", Vector2.zero, new Vector2(1680, 930)).rectTransform;
            judul = UiKode.Teks(isi, "Judul", string.Empty, UiKode.Kecil, new Vector2(0, 399), new Vector2(1500, 48), FontStyles.Normal, UiKode.Emas);
            soal = UiKode.Teks(isi, "Soal", string.Empty, UiKode.Kecil, new Vector2(0, 264), new Vector2(1500, 180));
            wadah = UiKode.WadahPenuh(isi, "Wadah");
            umpan = UiKode.Teks(isi, "Umpan", string.Empty, UiKode.Kecil, new Vector2(0, -276), new Vector2(1500, 132), FontStyles.Normal, UiKode.Redup);
            Kecil("[H] Bantuan", -480, () => { if (!menunggu) { umpan.color = UiKode.Emas; umpan.text = p.Bantuan(); } });
            Kecil("[Esc] Tutup", 0, Tutup);
            Kecil("[Enter] Lanjut", 480, Maju);
        }

        private void Kecil(string label, float x, Action klik)
        {
            Button b = UiKode.BuatTombol(isi, label, new Vector2(x, -393), new Vector2(420, 78), klik);
            b.navigation = new Navigation { mode = Navigation.Mode.None };
        }

        public void Tampilkan(TantanganPresenter presenter, Action selesai)
        {
            p = presenter;
            this.selesai = selesai;
            GambarSoal();
            Buka();
        }

        private void GambarSoal()
        {
            menunggu = false;
            SoalData s = p.Aktif;
            judul.text = $"Tantangan {InfoTense.Nama(s.Tense)}  {p.Indeks + 1}/{p.Total}";
            soal.text = s.KalimatSoal;
            umpan.text = string.Empty;
            UiKode.Kosongkan(wadah);
            papan = null;
            opsi.Clear();
            if (s.Tipe == TipeSoal.SusunKata)
            {
                papan = new PapanKata(wadah, 105, 1500) { Aktif = true };
                papan.Mulai(PapanKata.Acak(s.OpsiAtauToken, s.IdSoal), null);
                return;
            }

            opsi.AddRange(s.OpsiAtauToken);
            for (int i = 0; i < opsi.Count; i++)
            {
                string o = opsi[i];
                Button b = UiKode.BuatTombol(wadah, $"{i + 1}.  {o}", new Vector2(0, 117 - i * 96), new Vector2(1080, 84), () => Jawab(o));
                b.navigation = new Navigation { mode = Navigation.Mode.None };
            }
        }

        private void Jawab(string jawaban)
        {
            if (menunggu) return;
            penjelasan = p.Aktif.PenjelasanId;
            if (!p.Jawab(jawaban))
            {
                Suara.Sfx(JenisSfx.JawabanSalah);
                umpan.color = UiKode.Merah;
                umpan.text = "Belum tepat, coba lagi. " + penjelasan;
                return;
            }

            Suara.Sfx(JenisSfx.JawabanBenar);
            menunggu = true;
            umpan.color = UiKode.Hijau;
            umpan.text = "Tepat! " + penjelasan;
        }

#if UNITY_EDITOR || DEVELOPMENT_BUILD
        // Dipakai penguji otomatis.
        public bool JawabOtomatis()
        {
            Jawab(p.Aktif.JawabanBenar);
            return menunggu;
        }
#endif

        // Kalimat susun kata dicocokkan sebagai kalimat utuh.
        private void Maju()
        {
            if (menunggu)
            {
                if (!p.Selesai)
                {
                    GambarSoal();
                    return;
                }

                Action a = selesai;
                Tutup();
                a?.Invoke();
                return;
            }

            if (papan == null || papan.Jumlah == 0) return;
            string kalimat = Kalimat.Gabung((IReadOnlyList<string>)papan.Token);
            string kunci = p.Aktif.JawabanBenar;
            Jawab(string.Equals(kalimat, kunci, StringComparison.Ordinal) ? kunci : kalimat);
        }

        public override void Perbarui()
        {
            base.Perbarui();
            if (!Terbuka) return;
            papan?.Perbarui();
            for (int i = 0; i < opsi.Count && i < 9; i++) if (Tekan(Key.Digit1 + i)) { Jawab(opsi[i]); break; }
            if (Tekan(Key.Enter) || Tekan(Key.NumpadEnter)) Maju();
            if (Tekan(Key.H) && !menunggu) { umpan.color = UiKode.Emas; umpan.text = p.Bantuan(); }
        }
    }

    // Chronos Codex: 16 kartu tense di kiri, isi kartu di kanan; tab kedua berisi Catatan Oliver (pecahan waktu).
    internal class PanelCodex : PanelDunia, ICodexView
    {
        private readonly RectTransform daftar;
        private readonly RectTransform rincian;
        private readonly RectTransform panel;
        public CodexPresenter Presenter;
        private bool catatan;
        private int pecahanAktif;

        public PanelCodex(RectTransform kanvas) : base(kanvas, "Codex", true)
        {
            panel = UiKode.Panel(Akar, "Panel", Vector2.zero, new Vector2(1860, 1032)).rectTransform;
            UiKode.TeksJudul(panel, "CHRONOS CODEX", new Vector2(-510, 453), new Vector2(780, 90), null, 1);
            Tab("Kartu Tense", 210, () => { catatan = false; Presenter.Pilih(Presenter.Model.IndeksAktif); });
            Tab("Catatan Oliver", 540, () => { catatan = true; GambarCatatan(); });
            Button x = UiKode.BuatTombol(panel, "Tutup", new Vector2(804, 453), new Vector2(180, 72), () => Presenter.Tutup());
            x.navigation = new Navigation { mode = Navigation.Mode.None };
            daftar = UiKode.Wadah(panel, "Daftar");
            rincian = UiKode.Panel(panel, "Rincian", new Vector2(315, -45), new Vector2(1164, 876), "PanelTipis").rectTransform;
        }

        private void Tab(string label, float x, Action klik)
        {
            Button b = UiKode.BuatTombol(panel, label, new Vector2(x, 453), new Vector2(312, 72), klik);
            b.navigation = new Navigation { mode = Navigation.Mode.None };
        }

        public void Tampilkan(IReadOnlyList<KartuCodexInfo> kartu, int indeksAktif)
        {
            Buka();
            if (catatan)
            {
                GambarCatatan();
                return;
            }

            UiKode.Kosongkan(daftar);
            UiKode.Kosongkan(rincian);
            for (int i = 0; i < kartu.Count; i++)
            {
                int n = i;
                BarisDaftar(i, 16, kartu[i].Terbuka ? Singkat(kartu[i].Judul) : "???", kartu[i].Terbuka, i == indeksAktif, UiKode.WarnaDunia(InfoTense.UrutanDunia[i / 4]), () => Presenter.Pilih(n));
            }

            KartuCodexInfo k = kartu[indeksAktif];
            Color warna = UiKode.WarnaDunia(InfoTense.UrutanDunia[indeksAktif / 4]);
            if (!k.Terbuka)
            {
                UiKode.Sprite(rincian, "Gembok", "UI/Ikon_Gembok", new Vector2(0, 60), 130f);
                UiKode.Teks(rincian, "Info", "Kartu ini terbuka setelah zonanya kamu pulihkan.", UiKode.Kecil, new Vector2(0, -60), new Vector2(1000, 60), FontStyles.Normal, UiKode.Redup);
                return;
            }

            UiKode.TeksJudul(rincian, Singkat(k.Judul).ToUpperInvariant(), new Vector2(0, 375), new Vector2(1140, 90), warna);
            GarisWaktuUi.Buat(rincian, new Vector2(0, 219), k.Tense, warna);
            UiKode.Teks(rincian, "Arti", k.Arti, UiKode.Kecil, new Vector2(0, 84), new Vector2(1080, 132));
            PanelTuner.Rumus(rincian, "+", k.RumusPositif, -39, UiKode.Hijau, 1080);
            PanelTuner.Rumus(rincian, "-", k.RumusNegatif, -126, UiKode.Merah, 1080);
            PanelTuner.Rumus(rincian, "?", k.RumusTanya, -213, UiKode.Cyan, 1080);
            UiKode.Teks(rincian, "Contoh", "Contoh:\n" + k.Contoh, UiKode.Kecil, new Vector2(0, -339), new Vector2(1080, 132), FontStyles.Normal, UiKode.Emas);
        }

        private static string Singkat(string s) => s.Length > 24 ? s.Replace("Continuous", "Cont.") : s;

        private void BarisDaftar(int i, int total, string label, bool terbuka, bool aktif, Color warna, Action klik)
        {
            float t = total > 16 ? 36.5f : 54f;
            Button b = UiKode.BuatTombol(daftar, label, new Vector2(-600, 369 - i * t), new Vector2(600, t > 40 ? 52 : 36), klik, null, UiKode.Kecil, aktif ? "TombolEmas" : "Tombol");
            b.navigation = new Navigation { mode = Navigation.Mode.None };
            TMP_Text l = b.GetComponentInChildren<TMP_Text>();
            l.color = aktif ? Color.white : terbuka ? warna : new Color(0.6f, 0.63f, 0.74f);
        }

        private void GambarCatatan()
        {
            UiKode.Kosongkan(daftar);
            UiKode.Kosongkan(rincian);
            List<PecahanData> semua = SesiGame.Konten.Pecahan;
            for (int i = 0; i < semua.Count; i++)
            {
                int n = i;
                bool ada = SesiGame.Kampanye.Pecahan.Contains(semua[i].IdPecahan);
                BarisDaftar(i, semua.Count, ada ? semua[i].JudulEn : "...", ada, i == pecahanAktif, UiKode.WarnaDunia(semua[i].IdDunia), () => { pecahanAktif = n; GambarCatatan(); });
            }

            PecahanData p = semua[pecahanAktif];
            bool punya = SesiGame.Kampanye.Pecahan.Contains(p.IdPecahan);
            UiKode.Sprite(rincian, "Pecahan", "Objek/Pecahan", new Vector2(0, 270), 170f).color = punya ? Color.white : new Color(0.2f, 0.2f, 0.3f);
            UiKode.Teks(rincian, "Judul", punya ? $"{p.JudulEn}\n<color=#b9c0d6>{p.JudulId}</color>" : "Pecahan waktu ini belum ditemukan.", UiKode.Kecil, new Vector2(0, 135), new Vector2(1080, 96), FontStyles.Normal, UiKode.Emas);
            if (punya) UiKode.Teks(rincian, "Isi", p.IsiId, UiKode.Kecil, new Vector2(0, -60), new Vector2(1020, 240));
        }

        public void Sembunyikan() => Tutup();
        public void KunciGerak(bool terkunci) { }
        protected override void Batal() => Presenter.Tutup();

        public override void Perbarui()
        {
            if (Tekan(Key.Tab) || Tekan(Key.Escape)) Presenter.Tutup();
            else if (Tekan(Key.DownArrow) || Tekan(Key.S)) Geser(1);
            else if (Tekan(Key.UpArrow) || Tekan(Key.W)) Geser(-1);
        }

        private void Geser(int arah)
        {
            if (catatan)
            {
                int n = SesiGame.Konten.Pecahan.Count;
                pecahanAktif = (pecahanAktif + arah + n) % n;
                GambarCatatan();
            }
            else if (arah > 0) Presenter.Berikut();
            else Presenter.Sebelum();
        }
    }

    // Peta besar satu dunia sekaligus pilihan teleport.
    internal class PanelPeta : PanelDunia
    {
        private const float Zum = 4f;
        private readonly RectTransform wadah;
        private readonly TMP_Text info;
        private readonly Texture gambar;
        private readonly PetaDunia peta;
        public Action<TitikTeleport> Teleport;

        public PanelPeta(RectTransform kanvas, PetaDunia peta, Texture gambar, string namaDunia) : base(kanvas, "Peta", true)
        {
            this.peta = peta;
            this.gambar = gambar;
            Image p = UiKode.Panel(Akar, "Panel", Vector2.zero, new Vector2(1240, 1040));
            UiKode.TeksJudul(p.transform, namaDunia.ToUpperInvariant(), new Vector2(0, 452), new Vector2(1100, 80), UiKode.WarnaDunia(peta.IdDunia));
            wadah = UiKode.Wadah(p.transform, "Isi");
            wadah.anchoredPosition = new Vector2(0, 36);
            info = UiKode.Teks(p.transform, "Info", string.Empty, UiKode.Kecil, new Vector2(-170, -446), new Vector2(760, 84), FontStyles.Normal, UiKode.Emas);
            Button b = UiKode.BuatTombol(p.transform, "[M] Tutup", new Vector2(400, -446), new Vector2(300, 74), Tutup);
            b.navigation = new Navigation { mode = Navigation.Mode.None };
        }

        public void Tampilkan(Vector2 pemain, Func<TitikTeleport, bool> terbuka, Func<TitikTeleport, string> nama, bool dariTeleport)
        {
            UiKode.Kosongkan(wadah);
            var go = new GameObject("Gambar", typeof(RectTransform), typeof(RawImage));
            go.transform.SetParent(wadah, false);
            go.GetComponent<RawImage>().texture = gambar;
            ((RectTransform)go.transform).sizeDelta = new Vector2(PetaDunia.Lebar, PetaDunia.Tinggi) * Zum;
            info.text = dariTeleport ? "Pilih jam teleport tujuan." : "Kuning: jam teleport.  Merah: tantangan.  Hijau: tantangan selesai.";
            foreach (TitikTeleport t in peta.Teleport)
            {
                TitikTeleport tuju = t;
                bool ada = terbuka(t);
                Vector2 p = Letak(new Vector2(t.Posisi.X, t.Posisi.Y));
                Button b = UiKode.BuatTombol(wadah, string.Empty, p, new Vector2(42, 42), () =>
                {
                    if (!ada || !dariTeleport) return;
                    Tutup();
                    Teleport?.Invoke(tuju);
                }, null, UiKode.Kecil, ada ? "TombolEmas" : "TombolMati");
                b.GetComponent<SorotTombol>().Disorot = () => info.text = nama(tuju) + (ada ? dariTeleport ? "\nKlik untuk berpindah" : string.Empty : "\nDatangi jamnya untuk membuka");
            }

            foreach (ZonaDunia z in peta.Zona)
            {
                ZonaDunia zona = z;
                bool tamat = SesiGame.Kampanye.ZonaSelesai(peta.IdDunia, z.Id);
                Button b = UiKode.BuatTombol(wadah, string.Empty, Letak(new Vector2(z.Pusat.X, z.Pusat.Y)), new Vector2(46, 46), null, null, UiKode.Kecil, tamat ? "TombolHijau" : "TombolMerah");
                b.navigation = new Navigation { mode = Navigation.Mode.None };
                UiKode.Sprite(b.transform, "Ikon", tamat ? "UI/Ikon_Centang" : Lambang(z.Jenis), Vector2.zero, 28f);
                b.GetComponent<SorotTombol>().Disorot = () => info.text = $"{zona.Nama}\n{Jenis(zona.Jenis)}{(tamat ? ", sudah selesai" : string.Empty)}";
            }

            UiKode.Sprite(wadah, "Altar", "UI/Kristal_" + peta.IdDunia, Letak(new Vector2(peta.Altar.X, peta.Altar.Y + 4f)), 62f);

            Image aku = UiKode.Sprite(wadah, "Pemain", "UI/Ikon_Titik", Letak(pemain), 34f);
            aku.color = Color.white;
            aku.gameObject.AddComponent<Kedip>();
            Buka();
        }

        private static string Lambang(JenisZona j)
        {
            switch (j)
            {
                case JenisZona.Sarang: return "UI/Ikon_Tanda";
                case JenisZona.Balapan: return "UI/Ikon_Panah";
                case JenisZona.Reruntuhan: return "UI/Ikon_Tanya";
                default: return "UI/Ikon_Bintang";
            }
        }

        private static string Jenis(JenisZona j)
        {
            switch (j)
            {
                case JenisZona.Sarang: return "Sarang glitch";
                case JenisZona.Balok: return "Teka-teki balok kalimat";
                case JenisZona.Timbangan: return "Timbangan kata";
                case JenisZona.Bandul: return "Rintangan bandul";
                case JenisZona.Ketapel: return "Ketapel kata";
                case JenisZona.Balapan: return "Balapan waktu";
                case JenisZona.Reruntuhan: return "Reruntuhan rahasia";
                case JenisZona.Eja: return "Kebun ejaan";
                case JenisZona.Gerbang: return "Dua gerbang";
                case JenisZona.Balon: return "Tembak balon";
                default: return "Ubin berpasangan";
            }
        }

        private static Vector2 Letak(Vector2 dunia) => dunia * Zum;

        public override void Perbarui()
        {
            if (Tekan(Key.Escape) || Tekan(Key.M)) Tutup();
        }
    }

    internal class Kedip : MonoBehaviour
    {
        private void Update() => transform.localScale = Vector3.one * (1f + 0.22f * Mathf.Sin(Time.unscaledTime * 5f));
    }

    // Jeda: lanjut, kostum dan jejak, pengaturan, kembali.
    internal class PanelJeda : PanelDunia
    {
        private readonly RectTransform utama;
        private readonly RectTransform kostum;
        private readonly PanelPengaturanView pengaturan;
        private readonly Action kostumBerubah;

        public PanelJeda(RectTransform kanvas, Action kostumBerubah) : base(kanvas, "Jeda", true)
        {
            this.kostumBerubah = kostumBerubah;
            utama = UiKode.Panel(Akar, "Panel", Vector2.zero, new Vector2(780, 780)).rectTransform;
            UiKode.TeksJudul(utama, "JEDA", new Vector2(0, 300), new Vector2(700, 90));
            bool kampanye = SesiGame.Alur.Model.Mode == ModePermainan.Kampanye;
            Tombol("[Esc] Lanjutkan", 180, Tutup);
            Tombol("Kostum dan Jejak", 81, BukaKostum);
            Tombol("Pengaturan", -18, () => pengaturan.Tampilkan());
            if (kampanye) Tombol("Peta Waktu", -117, () => { Tutup(); SesiGame.Alur.KembaliKePeta(); });
            Tombol("Menu Utama", kampanye ? -216 : -117, () => { Tutup(); SesiGame.Alur.ResetCepat(); });
            UiKode.Teks(utama, "Info", kampanye ? "Kemajuan tersimpan otomatis." : "Mode Expo tidak menyimpan kemajuan.", UiKode.Kecil, new Vector2(0, -312), new Vector2(700, 48), FontStyles.Normal, UiKode.Redup);
            kostum = UiKode.Panel(Akar, "Kostum", Vector2.zero, new Vector2(1500, 900)).rectTransform;
            kostum.gameObject.SetActive(false);
            pengaturan = new PanelPengaturanView(Akar, false, null);
        }

        private void Tombol(string label, float y, Action klik) => UiKode.BuatTombol(utama, label, new Vector2(0, y), new Vector2(540, 84), klik);

        public void Tampilkan()
        {
            utama.gameObject.SetActive(true);
            kostum.gameObject.SetActive(false);
            Buka();
        }

        private void BukaKostum()
        {
            utama.gameObject.SetActive(false);
            kostum.gameObject.SetActive(true);
            UiKode.Kosongkan(kostum);
            UiKode.TeksJudul(kostum, "KOSTUM DAN JEJAK", new Vector2(0, 370), new Vector2(1400, 90));
            int[] baris = { 0, 0 };
            foreach (ItemKosmetik i in Kosmetik.Semua)
            {
                ItemKosmetik item = i;
                bool buka = Kosmetik.Terbuka(i, SesiGame.Kampanye);
                bool pakai = (i.Jejak ? SesiGame.Kampanye.Jejak : SesiGame.Kampanye.Kostum) == i.Id;
                float x = i.Jejak ? 360 : -360, y = 270 - baris[i.Jejak ? 1 : 0]++ * 92;
                Button b = UiKode.BuatTombol(kostum, buka ? i.Nama : i.TeksSyarat(), new Vector2(x + 42, y), new Vector2(570, 78), () =>
                {
                    if (!Kosmetik.Terbuka(item, SesiGame.Kampanye)) return;
                    if (item.Jejak) SesiGame.Kampanye.Jejak = item.Id; else SesiGame.Kampanye.Kostum = item.Id;
                    Suara.Sfx(JenisSfx.Kosmetik);
                    kostumBerubah?.Invoke();
                    BukaKostum();
                }, null, UiKode.Kecil, pakai ? "TombolHijau" : buka ? "Tombol" : "TombolMati");
                b.GetComponentInChildren<TMP_Text>().color = buka ? Color.white : UiKode.Redup;
                Image g = i.Jejak ? UiKode.Sprite(kostum, "Contoh", "Efek/Bintang", new Vector2(x - 294, y), 76f) : UiKode.Sprite(kostum, "Contoh", "Tokoh/Pemain_Depan_0", new Vector2(x - 294, y), 88f);
                if (!i.Jejak) g.material = PemainDuniaView.BahanKostum(i.Id);
                if (i.Jejak) g.color = JejakMantra.Warna(i.Id, 0);
                if (!buka) g.color = new Color(0.15f, 0.15f, 0.22f);
            }

            UiKode.BuatTombol(kostum, "Kembali", new Vector2(0, -384), new Vector2(360, 78), () => { utama.gameObject.SetActive(true); kostum.gameObject.SetActive(false); });
        }

        protected override void Batal()
        {
            if (pengaturan.Terbuka) pengaturan.Tutup();
            else if (kostum.gameObject.activeSelf)
            {
                utama.gameObject.SetActive(true);
                kostum.gameObject.SetActive(false);
            }
            else Tutup();
        }
    }

    internal static class JejakMantra
    {
        public static Color Warna(string id, int i)
        {
            switch (id)
            {
                case "bara": return i % 2 == 0 ? UiKode.Warna("#ff8a3c") : UiKode.Warna("#ffd36b");
                case "daun": return i % 2 == 0 ? UiKode.Warna("#6fdc6a") : UiKode.Warna("#c9f27a");
                case "neon": return i % 2 == 0 ? UiKode.Warna("#5cf0ff") : UiKode.Warna("#ff6be0");
                case "pelangi": return Color.HSVToRGB(i * 0.13f % 1f, 0.6f, 1f);
                default: return i % 2 == 0 ? UiKode.Warna("#ffe9a0") : Color.white;
            }
        }
    }
}
