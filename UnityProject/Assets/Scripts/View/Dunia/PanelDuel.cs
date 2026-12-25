using System;
using System.Collections;
using System.Collections.Generic;
using TenseQuest.Model;
using TenseQuest.Presenter;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace TenseQuest.View
{
    // Papan duel "Move & Change"; adegannya dimainkan ArenaDuel di dunia 3D. Boss menyerang saat mantra keliru, tetapi pemain tidak bisa kalah:
    // dua perisai per langkah, lalu Professor Oliver menstabilkan kalimatnya.
    // Presenter memanggil view secara langsung; animasinya diantrekan supaya tampil berurutan.
    internal class PanelDuel : PanelDunia, IWizardDuelView
    {
        private readonly MonoBehaviour tuan;
        private readonly Queue<Func<IEnumerator>> antre = new Queue<Func<IEnumerator>>();
        private readonly ArenaDuel arena;
        private readonly RectTransform nyawa;
        private readonly TMP_Text namaBoss;
        private readonly TMP_Text langkah;
        private readonly TMP_Text combo;
        private readonly Image kotakCombo;
        private readonly TMP_Text perintah;
        private readonly TMP_Text asal;
        private readonly TMP_Text pesan;
        private readonly Image kotakPesan;
        private readonly RectTransform papanInduk;
        private readonly PapanKata papan;
        private readonly Button rapal;
        private readonly string idDunia;
        private readonly Color warna;
        private WizardDuelPresenter presenter;
        private bool berjalan;
        private bool menungguLanjut;
        private bool selesai;
        private int tertampilTotal = 1;

        public MoveAndChangeStep Aktif { get; private set; }
        public Action<MoveAndChangeStep> Diselamatkan;
        public Action Menang;

        public PanelDuel(RectTransform kanvas, MonoBehaviour tuan, string idDunia, ArenaDuel arena) : base(kanvas, "Duel", false)
        {
            this.tuan = tuan;
            this.idDunia = idDunia;
            this.arena = arena;
            warna = UiKode.WarnaDunia(idDunia);
            Image atas = UiKode.Jangkar(UiKode.Panel(Akar, "Atas", new Vector2(591, -72), new Vector2(1140, 114), "PanelTipis"), 0f, 1f);
            namaBoss = UiKode.Teks(atas.transform, "Nama", string.Empty, UiKode.Kecil, new Vector2(-120, 21), new Vector2(810, 48), FontStyles.Normal, warna, TextAlignmentOptions.Left);
            langkah = UiKode.Teks(atas.transform, "Langkah", string.Empty, UiKode.Kecil, new Vector2(420, 21), new Vector2(210, 48), FontStyles.Normal, UiKode.Redup, TextAlignmentOptions.Right);
            nyawa = UiKode.Bilah(atas.transform, new Vector2(0, -24), 1050, UiKode.Merah);
            kotakCombo = UiKode.Jangkar(UiKode.Panel(Akar, "Combo", new Vector2(291, -192), new Vector2(540, 96), "PanelTipis"), 0f, 1f);
            combo = UiKode.TeksJudul(kotakCombo.transform, string.Empty, Vector2.zero, new Vector2(528, 90));
            kotakCombo.gameObject.SetActive(false);

            Image panel = UiKode.Jangkar(UiKode.Panel(Akar, "Papan", new Vector2(0, 276), new Vector2(1860, 522), "PanelSihir"), 0.5f, 0f);
            papanInduk = panel.rectTransform;
            perintah = UiKode.Teks(papanInduk, "Perintah", string.Empty, UiKode.Kecil, new Vector2(0, 210), new Vector2(1740, 48), FontStyles.Normal, UiKode.Emas);
            asal = UiKode.Teks(papanInduk, "Asal", string.Empty, UiKode.Kecil, new Vector2(0, 156), new Vector2(1740, 48));
            papan = new PapanKata(papanInduk, 84, 1740);
            Tombol("[Tab] Codex", -420, () => BukaCodex?.Invoke(), "Tombol");
            Tombol("Bersihkan", 0, () => { if (papan.Aktif) papan.Bersihkan(); }, "Tombol");
            rapal = Tombol("[Enter] RAPAL", 420, Kirim, "TombolEmas");
            papan.Berubah = () => rapal.interactable = papan.Jumlah > 0 && papan.Aktif;

            kotakPesan = UiKode.Jangkar(UiKode.Panel(Akar, "Pesan", new Vector2(0, 591), new Vector2(1740, 102), "PanelTipis"), 0.5f, 0f);
            pesan = UiKode.Teks(kotakPesan.transform, "Isi", string.Empty, UiKode.Kecil, Vector2.zero, new Vector2(1692, 90));
            kotakPesan.gameObject.SetActive(false);
        }

        public Action BukaCodex;
        public PapanKata Papan => papan;
        public bool Siap => Terbuka && !berjalan && papan.Aktif;
        public bool MenungguLanjut => menungguLanjut;

        private Button Tombol(string label, float x, Action klik, string rupa)
        {
            Button b = UiKode.BuatTombol(papanInduk, label, new Vector2(x, -207), new Vector2(396, 72), klik, null, UiKode.Kecil, rupa);
            b.navigation = new Navigation { mode = Navigation.Mode.None };
            return b;
        }

        public void Mulai(WizardDuelPresenter p)
        {
            presenter = p;
            Buka();
            Suara.Musik(PemetaanSuara.MusikDuel(idDunia, 1));
            presenter.MulaiDuel();
        }

        // ---------- Panggilan presenter ----------
        public void TampilkanLangkah(MoveAndChangeStep l, int nomor, int total, int sisa, int comboSaatIni) => Antre(() => AnimLangkah(l, nomor, total, sisa));
        public void TampilkanMantraBenar(string kalimat, int comboSaatIni) => Antre(() => AnimBenar(kalimat, comboSaatIni));
        public void TampilkanCobaLagi(int sisa) => Antre(() => AnimSalah(sisa, "Belum tepat. Periksa kata bantu dan bentuk kata kerjanya, lalu coba sekali lagi."));
        public void TampilkanFaseBaru(int f, int jumlah) => Antre(() => AnimFase(f));

        public void TampilkanPenyelamatanOliver(string kalimat, string tips)
        {
            Diselamatkan?.Invoke(Aktif);
            Antre(() => AnimOliver(kalimat, tips));
        }

        public void TampilkanDuelSelesai(int benar, int total, int maxCombo) => Antre(() => AnimMenang(benar, total, maxCombo));

        private void Antre(Func<IEnumerator> a)
        {
            antre.Enqueue(a);
            if (!berjalan) tuan.StartCoroutine(Jalankan());
        }

        private IEnumerator Jalankan()
        {
            berjalan = true;
            papan.Aktif = false;
            while (antre.Count > 0) yield return antre.Dequeue()();
            berjalan = false;
            if (selesai) yield break;
            papan.Aktif = true;
            rapal.interactable = papan.Jumlah > 0;
        }

        private void Kirim()
        {
            if (berjalan || !papan.Aktif || papan.Jumlah == 0) return;
            kotakPesan.gameObject.SetActive(false);
            presenter.KirimMantra(papan.Token);
        }

        private IEnumerator AnimLangkah(MoveAndChangeStep l, int nomor, int total, int sisa)
        {
            Aktif = l;
            tertampilTotal = total;
            namaBoss.text = l.NamaBoss;
            langkah.text = $"{nomor}/{total}";
            UiKode.IsiBilah(nyawa, 1f - (nomor - 1f) / total);
            arena.AturPerisai(sisa);
            string jenis = l.JenisPerintah == WizardCommandType.Move ? "MOVE  Geser waktunya ke" : l.JenisPerintah == WizardCommandType.Change ? "CHANGE  Ubah polanya ke" : "MOVE & CHANGE  Ubah menjadi";
            perintah.text = $"{jenis}  <color=#ffffff>{l.InstruksiTarget}</color>";
            asal.text = $"<color=#b9c0d6>{l.LabelAwal}:</color>  {l.KalimatAwal}";
            papan.Mulai(PapanKata.Acak(l.KumpulanRune, l.IdLangkah), null);
            Suara.Ucap(arena.NamaBoss, l.KalimatAwal, true);
            yield return null;
        }

        private IEnumerator AnimBenar(string kalimat, int k)
        {
            int tingkat = TingkatCombo.Hitung(k);
            papanInduk.gameObject.SetActive(false);
            Suara.Ucap(NaskahSuara.Pemain, kalimat);
            yield return arena.SerangBoss(tingkat, SesiGame.Kampanye.Jejak);
            papanInduk.gameObject.SetActive(true);
            combo.text = tingkat > 0 ? $"{TingkatCombo.Nama(tingkat).ToUpperInvariant()} X{k}" : string.Empty;
            Pesan($"\"{kalimat}\"", UiKode.Hijau);
            float awal = nyawa.anchorMax.x;
            for (float t = 0; t < 0.5f; t += Time.unscaledDeltaTime)
            {
                UiKode.IsiBilah(nyawa, Mathf.Lerp(awal, awal - 1f / tertampilTotal, t * 2f));
                yield return null;
            }
        }

        private IEnumerator AnimSalah(int sisa, string teks)
        {
            combo.text = string.Empty;
            papanInduk.gameObject.SetActive(false);
            yield return arena.SerangPemain(sisa);
            papanInduk.gameObject.SetActive(true);
            if (teks != null) Pesan(teks, UiKode.Emas);
        }

        private IEnumerator AnimOliver(string kalimat, string tips)
        {
            yield return AnimSalah(0, null);
            GameObject oliver = arena.PanggilOliver();
            Suara.Ucap(NaskahSuara.Oliver, kalimat);
            Pesan($"Oliver: \"{kalimat}\"\n{tips}  <color=#7fe3ff><nobr>[E] Lanjut</nobr></color>", UiKode.Emas);
            menungguLanjut = true;
            while (menungguLanjut) yield return null;
            UnityEngine.Object.Destroy(oliver);
            kotakPesan.gameObject.SetActive(false);
        }

        private IEnumerator AnimFase(int f)
        {
            if (f <= 1) yield break;
            Suara.Musik(PemetaanSuara.MusikDuel(idDunia, f));
            combo.text = string.Empty;
            TMP_Text t = UiKode.TeksJudul(Akar, "FASE " + f, new Vector2(0, 180), new Vector2(1500, 180), warna, 2.4f);
            papanInduk.gameObject.SetActive(false);
            yield return arena.FaseBaru(f);
            papanInduk.gameObject.SetActive(true);
            UnityEngine.Object.Destroy(t.gameObject);
        }

        private IEnumerator AnimMenang(int benar, int total, int maxCombo)
        {
            selesai = true;
            papanInduk.gameObject.SetActive(false);
            combo.text = string.Empty;
            kotakPesan.gameObject.SetActive(false);
            UiKode.IsiBilah(nyawa, 0f);
            DwiBahasa akhir = NaskahCerita.BossKalah(idDunia);
            yield return arena.Kalahkan(() =>
            {
                Pesan($"{namaBoss.text}: \"{akhir.En}\"\n<color=#b9c0d6>{akhir.Id}</color>", Color.white);
                Suara.Ucap(arena.NamaBoss, akhir.En);
            });
            kotakPesan.gameObject.SetActive(false);
            RectTransform kotak = UiKode.Panel(Akar, "Hasil", new Vector2(0, -225), new Vector2(1140, 510), "PanelSihir").rectTransform;
            UiKode.TeksJudul(kotak, "KRISTAL WAKTU PULIH", new Vector2(0, 174), new Vector2(1080, 90), warna);
            UiKode.Teks(kotak, "Isi", $"Kalimat yang kamu ubah sendiri: {benar} dari {total}\nCombo terbaik: {maxCombo}", UiKode.Kecil, new Vector2(0, 33), new Vector2(1020, 120));
            Button b = UiKode.BuatTombol(kotak, "Ambil kristal", new Vector2(0, -144), new Vector2(480, 90), Selesai, null, UiKode.Kecil, "TombolEmas");
            b.navigation = new Navigation { mode = Navigation.Mode.None };
            siapSelesai = true;
        }

        private bool siapSelesai;
        public bool SiapSelesai => siapSelesai;

        private void Selesai()
        {
            if (!siapSelesai) return;
            siapSelesai = false;
            Menang?.Invoke();
        }

        private void Pesan(string teks, Color c)
        {
            kotakPesan.gameObject.SetActive(true);
            pesan.text = teks;
            pesan.color = c;
        }

        // Dipanggil setiap bingkai oleh DuniaView, juga saat Codex terbuka di atasnya.
        public void Animasi()
        {
            kotakCombo.gameObject.SetActive(combo.text.Length > 0);
        }

        public override void Perbarui()
        {
            if (menungguLanjut)
            {
                if (TekanLanjut || Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame) menungguLanjut = false;
                return;
            }

            if (siapSelesai)
            {
                if (TekanLanjut) Selesai();
                return;
            }

            if (berjalan) return;
            papan.Perbarui();
            if (Tekan(Key.Enter) || Tekan(Key.NumpadEnter)) Kirim();
            if (Tekan(Key.Tab)) BukaCodex?.Invoke();
        }
    }
}
