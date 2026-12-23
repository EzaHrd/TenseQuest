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
    // Arena duel "Move & Change". Boss menyerang saat mantra keliru, tetapi pemain tidak bisa kalah:
    // dua perisai per langkah, lalu Professor Oliver menstabilkan kalimatnya.
    // Presenter memanggil view secara langsung; animasinya diantrekan supaya tampil berurutan.
    internal class PanelDuel : PanelDunia, IWizardDuelView
    {
        private struct Butir
        {
            public Image G;
            public Vector2 P;
            public Vector2 V;
            public float Sisa;
        }

        private readonly MonoBehaviour tuan;
        private readonly Queue<Func<IEnumerator>> antre = new Queue<Func<IEnumerator>>();
        private readonly Butir[] butir = new Butir[90];
        private readonly RectTransform arena;
        private readonly Image boss;
        private readonly Image pemain;
        private readonly Image bola;
        private readonly Image[] perisai = new Image[2];
        private readonly Image cincinBoss;
        private readonly RectTransform nyawa;
        private readonly TMP_Text namaBoss;
        private readonly TMP_Text langkah;
        private readonly TMP_Text combo;
        private readonly Image kotakCombo;
        private float geserArena = 231f;
        private readonly TMP_Text perintah;
        private readonly TMP_Text asal;
        private readonly TMP_Text pesan;
        private readonly Image kotakPesan;
        private readonly RectTransform papanInduk;
        private readonly PapanKata papan;
        private readonly Button rapal;
        private readonly string idDunia;
        private readonly string spriteBoss;
        private readonly Color warna;
        private readonly Vector2 rumahBoss = new Vector2(420, -120);
        private readonly Vector2 rumahPemain = new Vector2(-420, -126);
        private WizardDuelPresenter presenter;
        private bool berjalan;
        private bool menungguLanjut;
        private bool selesai;
        private int berikutButir;
        private int tertampilTotal = 1;
        private int fase;
        private float getar;

        public MoveAndChangeStep Aktif { get; private set; }
        public Action<MoveAndChangeStep> Diselamatkan;
        public Action Menang;

        public PanelDuel(RectTransform kanvas, MonoBehaviour tuan, string idDunia) : base(kanvas, "Duel", false)
        {
            this.tuan = tuan;
            this.idDunia = idDunia;
            warna = UiKode.WarnaDunia(idDunia);
            spriteBoss = idDunia == "PAST" ? "Malakor" : idDunia == "FUTURE" ? "Vega" : idDunia == "LOST" ? "Paradox" : "Lyra";
            Image latar = UiKode.Gambar(Akar, "Hitam", UiKode.Latar);
            UiKode.Penuhi(latar.rectTransform);

            // Arena digeser ke atas agar lantainya tepat di atas papan.
            arena = UiKode.Wadah(Akar, "Arena");
            arena.anchoredPosition = new Vector2(0, 231);
            UiKode.GambarLatar(arena, "Latar/Arena_" + idDunia);
            cincinBoss = UiKode.Sprite(arena, "Cincin", "Efek/Cincin", rumahBoss + new Vector2(0, 201));
            cincinBoss.color = new Color(warna.r, warna.g, warna.b, 0.5f);
            boss = Berdiri("Boss/" + spriteBoss, rumahBoss);
            string id = SesiGame.Kampanye.Kostum;
            pemain = Berdiri(id != "biru" && Aset32.Coba($"Kostum/{id}_Samping_0") != null ? $"Kostum/{id}_Samping_0" : "Tokoh/Pemain_Samping_0", rumahPemain);
            for (int i = 0; i < 2; i++) perisai[i] = UiKode.Sprite(arena, "Perisai", "Efek/CincinKecil", rumahPemain + new Vector2(0, 81), 1 + i);
            bola = UiKode.Sprite(arena, "Bola", "Efek/BolaSihir", Vector2.zero);
            bola.enabled = false;
            for (int i = 0; i < butir.Length; i++)
            {
                butir[i].G = UiKode.Sprite(arena, "Butir", "Efek/Kotak" + (1 + i % 3), Vector2.zero);
                butir[i].G.enabled = false;
            }

            Image atas = UiKode.Jangkar(UiKode.Panel(Akar, "Atas", new Vector2(591, -75), new Vector2(1140, 114)), 0f, 1f);
            namaBoss = UiKode.Teks(atas.transform, "Nama", string.Empty, 33, new Vector2(-120, 21), new Vector2(810, 48), FontStyles.Normal, warna, TextAlignmentOptions.Left);
            langkah = UiKode.Teks(atas.transform, "Langkah", string.Empty, 33, new Vector2(420, 21), new Vector2(210, 48), FontStyles.Normal, UiKode.Redup, TextAlignmentOptions.Right);
            nyawa = UiKode.Bilah(atas.transform, new Vector2(0, -24), 1050, UiKode.Merah);
            kotakCombo = UiKode.Jangkar(UiKode.Panel(Akar, "Combo", new Vector2(291, -192), new Vector2(540, 96), "PanelTipis"), 0f, 1f);
            combo = UiKode.TeksJudul(kotakCombo.transform, string.Empty, Vector2.zero, new Vector2(528, 90));
            kotakCombo.gameObject.SetActive(false);

            Image panel = UiKode.Jangkar(UiKode.Panel(Akar, "Papan", new Vector2(0, 276), new Vector2(1860, 522), "PanelSihir"), 0.5f, 0f);
            papanInduk = panel.rectTransform;
            perintah = UiKode.Teks(papanInduk, "Perintah", string.Empty, 33, new Vector2(0, 210), new Vector2(1740, 48), FontStyles.Normal, UiKode.Emas);
            asal = UiKode.Teks(papanInduk, "Asal", string.Empty, 33, new Vector2(0, 156), new Vector2(1740, 48));
            papan = new PapanKata(papanInduk, 84, 1740);
            Tombol("[Tab] Codex", -420, () => BukaCodex?.Invoke(), "Tombol");
            Tombol("Bersihkan", 0, () => { if (papan.Aktif) papan.Bersihkan(); }, "Tombol");
            rapal = Tombol("[Enter] RAPAL", 420, Kirim, "TombolEmas");
            papan.Berubah = () => rapal.interactable = papan.Jumlah > 0 && papan.Aktif;

            kotakPesan = UiKode.Jangkar(UiKode.Panel(Akar, "Pesan", new Vector2(0, 591), new Vector2(1740, 102), "PanelTipis"), 0.5f, 0f);
            pesan = UiKode.Teks(kotakPesan.transform, "Isi", string.Empty, 33, Vector2.zero, new Vector2(1692, 90));
            kotakPesan.gameObject.SetActive(false);
        }

        public Action BukaCodex;
        public PapanKata Papan => papan;
        public bool Siap => Terbuka && !berjalan && papan.Aktif;
        public bool MenungguLanjut => menungguLanjut;

        private Button Tombol(string label, float x, Action klik, string rupa)
        {
            Button b = UiKode.BuatTombol(papanInduk, label, new Vector2(x, -207), new Vector2(396, 72), klik, null, 33, rupa);
            b.navigation = new Navigation { mode = Navigation.Mode.None };
            return b;
        }

        private Image Berdiri(string path, Vector2 kaki)
        {
            Image i = UiKode.Sprite(arena, path, path, kaki);
            i.rectTransform.pivot = new Vector2(0.5f, 0f);
            i.rectTransform.anchoredPosition = kaki;
            return i;
        }

        public void Mulai(WizardDuelPresenter p)
        {
            presenter = p;
            Buka();
            fase = 1;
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
            AturPerisai(sisa);
            string jenis = l.JenisPerintah == WizardCommandType.Move ? "MOVE  Geser waktunya ke" : l.JenisPerintah == WizardCommandType.Change ? "CHANGE  Ubah polanya ke" : "MOVE & CHANGE  Ubah menjadi";
            perintah.text = $"{jenis}  <color=#ffffff>{l.InstruksiTarget}</color>";
            asal.text = $"<color=#b9c0d6>{l.LabelAwal}:</color>  {l.KalimatAwal}";
            papan.Mulai(PapanKata.Acak(l.KumpulanRune, l.IdLangkah), null);
            yield return null;
        }

        private IEnumerator AnimBenar(string kalimat, int k)
        {
            int tingkat = TingkatCombo.Hitung(k);
            Suara.Sfx(JenisSfx.MantraCast);
            string jejak = SesiGame.Kampanye.Jejak;
            yield return Lempar(rumahPemain + new Vector2(60, 90), rumahBoss + new Vector2(0, 210), 0.5f, i => JejakMantra.Warna(jejak, i), 1 + (tingkat >= 2 ? 1 : 0));
            Suara.Sfx(PemetaanSuara.SfxMantraKena(tingkat));
            Ledak(rumahBoss + new Vector2(0, 210), 26 + tingkat * 10, JejakMantra.Warna(jejak, 0));
            getar = 9 + tingkat * 3;
            combo.text = tingkat > 0 ? $"{TingkatCombo.Nama(tingkat).ToUpperInvariant()} X{k}" : string.Empty;
            Pesan($"\"{kalimat}\"", UiKode.Hijau);
            float awal = nyawa.anchorMax.x;
            for (float t = 0; t < 0.5f; t += Time.unscaledDeltaTime)
            {
                boss.color = Mathf.FloorToInt(t * 16f) % 2 == 0 ? new Color(1f, 0.55f, 0.55f) : Color.white;
                boss.rectTransform.anchoredPosition = rumahBoss + new Vector2(UiKode.Bulat(18f * Mathf.Sin(t * 30f) * (1f - t * 2f)), 0);
                UiKode.IsiBilah(nyawa, Mathf.Lerp(awal, awal - 1f / tertampilTotal, t * 2f));
                yield return null;
            }

            boss.color = Color.white;
            boss.rectTransform.anchoredPosition = rumahBoss;
        }

        private IEnumerator AnimSalah(int sisa, string teks)
        {
            combo.text = string.Empty;
            boss.sprite = Aset32.Gambar("Boss/" + spriteBoss + "_Serang");
            boss.rectTransform.sizeDelta = boss.sprite.rect.size * UiKode.Piksel;
            Suara.Sfx(JenisSfx.BossSerang);
            yield return new WaitForSecondsRealtime(0.25f);
            yield return Lempar(rumahBoss + new Vector2(-90, 240), rumahPemain + new Vector2(0, 90), 0.55f, i => i % 2 == 0 ? warna : Color.white, 2);
            Suara.Sfx(JenisSfx.PerisaiRetak);
            Ledak(rumahPemain + new Vector2(0, 90), 24, UiKode.Cyan);
            getar = 12;
            AturPerisai(sisa);
            for (float t = 0; t < 0.35f; t += Time.unscaledDeltaTime)
            {
                pemain.color = Mathf.FloorToInt(t * 18f) % 2 == 0 ? new Color(1f, 1f, 1f, 0.4f) : Color.white;
                yield return null;
            }

            pemain.color = Color.white;
            boss.sprite = Aset32.Gambar("Boss/" + spriteBoss);
            boss.rectTransform.sizeDelta = boss.sprite.rect.size * UiKode.Piksel;
            if (teks != null) Pesan(teks, UiKode.Emas);
        }

        private IEnumerator AnimOliver(string kalimat, string tips)
        {
            yield return AnimSalah(0, null);
            Image oliver = Berdiri("Tokoh/Oliver", rumahPemain + new Vector2(-150, 0));
            Suara.Sfx(JenisSfx.OliverSelamat);
            Ledak(oliver.rectTransform.anchoredPosition + new Vector2(0, 80), 20, UiKode.Emas);
            Pesan($"Oliver: \"{kalimat}\"\n{tips}  <color=#7fe3ff><nobr>[E] Lanjut</nobr></color>", UiKode.Emas);
            menungguLanjut = true;
            while (menungguLanjut) yield return null;
            UnityEngine.Object.Destroy(oliver.gameObject);
            kotakPesan.gameObject.SetActive(false);
        }

        private IEnumerator AnimFase(int f)
        {
            if (f <= 1) yield break;
            fase = f;
            Suara.Musik(PemetaanSuara.MusikDuel(idDunia, f));
            Suara.Sfx(JenisSfx.GlitchAcak);
            combo.text = string.Empty;
            TMP_Text t = UiKode.TeksJudul(Akar, "FASE " + f, new Vector2(0, 180), new Vector2(1500, 180), warna, 2);
            for (float u = 0; u < 1.6f; u += Time.unscaledDeltaTime)
            {
                getar = 6;
                t.enabled = u > 0.5f || Mathf.FloorToInt(u * 14f) % 2 == 0;
                if (UnityEngine.Random.value < 0.4f) Ledak(rumahBoss + new Vector2(UnityEngine.Random.Range(-120, 120), UnityEngine.Random.Range(30, 330)), 3, warna);
                yield return null;
            }

            UnityEngine.Object.Destroy(t.gameObject);
        }

        private IEnumerator AnimMenang(int benar, int total, int maxCombo)
        {
            selesai = true;
            papanInduk.gameObject.SetActive(false);
            combo.text = string.Empty;
            kotakPesan.gameObject.SetActive(false);
            UiKode.IsiBilah(nyawa, 0f);
            for (int i = 0; i < 7; i++)
            {
                Ledak(rumahBoss + new Vector2(UnityEngine.Random.Range(-120, 120), UnityEngine.Random.Range(30, 360)), 14, i % 2 == 0 ? warna : Color.white);
                Suara.Sfx(JenisSfx.BossHit);
                getar = 9;
                boss.enabled = i % 2 == 0;
                yield return new WaitForSecondsRealtime(0.16f);
            }

            boss.enabled = false;
            cincinBoss.enabled = false;
            Suara.Sfx(JenisSfx.Menang);
            Image kristal = UiKode.Sprite(arena, "Kristal", "UI/Kristal_" + idDunia, rumahBoss + new Vector2(0, 210), 2);
            Vector2 dari = kristal.rectTransform.anchoredPosition, ke = new Vector2(0, 285);
            for (float u = 0; u < 1f; u += Time.unscaledDeltaTime * 0.9f)
            {
                Vector2 p = Vector2.Lerp(dari, ke, u);
                kristal.rectTransform.anchoredPosition = Bulat(p + new Vector2(0, 240f * u * (1f - u)));
                yield return null;
            }

            kristal.rectTransform.anchoredPosition = ke;
            Suara.Sfx(JenisSfx.KristalDidapat);
            Ledak(ke, 60, warna);
            RectTransform kotak = UiKode.Panel(Akar, "Hasil", new Vector2(0, -225), new Vector2(1140, 510), "PanelSihir").rectTransform;
            UiKode.TeksJudul(kotak, "KRISTAL WAKTU PULIH", new Vector2(0, 174), new Vector2(1080, 90), warna);
            UiKode.Teks(kotak, "Isi", $"Kalimat yang kamu ubah sendiri: {benar} dari {total}\nCombo terbaik: {maxCombo}", 33, new Vector2(0, 33), new Vector2(1020, 120));
            Button b = UiKode.BuatTombol(kotak, "Ambil kristal", new Vector2(0, -144), new Vector2(480, 90), Selesai, null, 33, "TombolEmas");
            b.navigation = new Navigation { mode = Navigation.Mode.None };
            siapSelesai = true;
        }

        private bool siapSelesai;

        private void Selesai()
        {
            if (!siapSelesai) return;
            siapSelesai = false;
            Menang?.Invoke();
        }

        // ---------- Gerak ----------
        // Peluru sihir bergerak parabola: y = lerp + 4 H u (1 - u).
        private IEnumerator Lempar(Vector2 dari, Vector2 ke, float durasi, Func<int, Color> warnaJejak, int kali)
        {
            bola.enabled = true;
            bola.rectTransform.sizeDelta = bola.sprite.rect.size * UiKode.Piksel * kali;
            bola.color = warnaJejak(0);
            int n = 0;
            for (float u = 0f; u < 1f; u += Time.unscaledDeltaTime / durasi)
            {
                Vector2 p = Vector2.Lerp(dari, ke, u) + new Vector2(0, 4f * 120f * u * (1f - u));
                bola.rectTransform.anchoredPosition = Bulat(p);
                Pancar(p, UnityEngine.Random.insideUnitCircle * 90f, 0.4f, warnaJejak(n++));
                yield return null;
            }

            bola.enabled = false;
        }

        private void Pancar(Vector2 p, Vector2 v, float umur, Color c)
        {
            ref Butir b = ref butir[berikutButir];
            berikutButir = (berikutButir + 1) % butir.Length;
            b.P = p;
            b.V = v;
            b.Sisa = umur;
            b.G.color = c;
            b.G.enabled = true;
        }

        private void Ledak(Vector2 p, int n, Color c)
        {
            for (int i = 0; i < n; i++) Pancar(p, UnityEngine.Random.insideUnitCircle * 540f + new Vector2(0, 180f), UnityEngine.Random.Range(0.35f, 0.9f), Color.Lerp(c, Color.white, UnityEngine.Random.value * 0.5f));
        }

        private static Vector2 Bulat(Vector2 v) => new Vector2(UiKode.Bulat(v.x), UiKode.Bulat(v.y));

        private void AturPerisai(int sisa)
        {
            for (int i = 0; i < 2; i++) perisai[i].enabled = i < sisa;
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
            float dt = Time.unscaledDeltaTime;
            for (int i = 0; i < butir.Length; i++)
            {
                ref Butir b = ref butir[i];
                if (b.Sisa <= 0f) continue;
                b.Sisa -= dt;
                b.V.y -= 600f * dt;
                b.P += b.V * dt;
                b.G.rectTransform.anchoredPosition = Bulat(b.P);
                if (b.Sisa <= 0f) b.G.enabled = false;
            }

            getar = Mathf.MoveTowards(getar, 0f, dt * 30f);
            arena.anchoredPosition = Bulat(new Vector2(UnityEngine.Random.Range(-getar, getar), geserArena + UnityEngine.Random.Range(-getar, getar)));
            kotakCombo.gameObject.SetActive(combo.text.Length > 0);
            // Setelah menang papan hilang, jadi arena turun mengisi seluruh layar.
            geserArena = Mathf.MoveTowards(geserArena, selesai ? 0f : 231f, dt * 300f);
            float napas = Mathf.Round(Mathf.Sin(Time.unscaledTime * (fase >= 2 ? 3.4f : 2f)) * 2f) * 3f;
            if (!berjalan || selesai) boss.rectTransform.anchoredPosition = rumahBoss + new Vector2(0, 6 + napas);
            cincinBoss.color = new Color(warna.r, warna.g, warna.b, Mathf.FloorToInt(Time.unscaledTime * 4f) % 2 == 0 ? 0.55f : 0.35f);
            if (perisai[0].enabled) foreach (Image p in perisai) p.color = new Color(0.5f, 0.9f, 1f, Mathf.FloorToInt(Time.unscaledTime * 5f) % 2 == 0 ? 0.8f : 0.55f);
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
