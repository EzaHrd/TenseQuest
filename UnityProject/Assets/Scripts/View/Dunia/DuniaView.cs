using System;
using System.Collections;
using System.Collections.Generic;
using TenseQuest.Model;
using TenseQuest.Presenter;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using Random = UnityEngine.Random;

namespace TenseQuest.View
{
    // Perakit satu dunia. Semua isi dibuat saat scene dibuka dari PetaDunia dan CSV, sehingga satu scene melayani empat dunia.
    public partial class DuniaView : MonoBehaviour
    {
        // Titik yang bisa didatangi pemain. Label null berarti sedang tidak tersedia.
        private class Titik2
        {
            public Func<Vector2> Posisi;
            public float Radius = 1.7f;
            public float TinggiLabel = 2f;
            public Func<string> Label;
            public Action Aksi;
            public bool Sentuh; // langsung terpicu saat disentuh, tanpa tombol
        }

        private readonly List<Titik2> titik = new List<Titik2>();
        private readonly List<MisiDuniaView> misi = new List<MisiDuniaView>();
        private readonly ProgresDuniaModel progres = new ProgresDuniaModel();
        private PetaDunia peta;
        private string idDunia;
        private Color warna;
        private ModePermainan mode;
        private PemainDuniaView pemain;
        private KameraPiksel kamera;
        private HudDunia hud;
        private PanelDialog dialog;
        private PanelTuner tuner;
        private PanelMantra mantra;
        private PanelTantangan tantangan;
        private PanelCodex codexPanel;
        private CodexPresenter codex;
        private PanelPeta petaBesar;
        private PanelJeda jeda;
        private PanelDuel duel;
        private RectTransform kanvas;
        private SpriteRenderer kristalAltar;
        private SpriteRenderer bossDiAltar;
        private MisiDuniaView misiAktif;
        private bool sibuk;
        private float hitungTujuan;
        private Vector2? targetTujuan;

        internal PetaDunia Peta => peta;
        internal PemainDuniaView Pemain => pemain;
        internal PanelDialog Dialog => dialog;
        internal PanelTuner Tuner => tuner;
        internal PanelMantra Mantra => mantra;
        internal HudDunia Hud => hud;
        internal KameraPiksel Kamera => kamera;

        private bool Expo => mode == ModePermainan.Expo;

        private void Start()
        {
            if (!SesiGame.Pastikan(TujuanScene.DuniaPresent))
            {
                enabled = false;
                return;
            }

            if (string.IsNullOrEmpty(SesiGame.Alur.Model.DuniaAktif)) SesiGame.MulaiTanpaMenu(ModePermainan.Kampanye, "PRESENT");
            idDunia = SesiGame.Alur.Model.DuniaAktif;
            mode = SesiGame.Alur.Model.Mode;
            warna = UiKode.WarnaDunia(idDunia);
            Suara.Musik(PemetaanSuara.MusikEksplorasi(idDunia));
            PanelDunia.Reset();
            UiKode.SiapkanEventSystem();
            if (FindAnyObjectByType<ResetCepatView>() == null) gameObject.AddComponent<ResetCepatView>();

            foreach (MisiData m in SesiGame.Konten.MisiUntukDunia(idDunia)) if (SesiGame.MisiSelesai.Contains(m.IdMisi)) progres.CatatMisiSelesai(m);
            if (SesiGame.Kampanye.PunyaKristal(idDunia)) progres.DapatkanKristal();

            peta = PembangkitPeta.Bangun(idDunia);
            PetaView petaView = PetaView.Buat(transform, peta);
            PartikelPiksel.Buat(transform);
            pemain = PemainDuniaView.Buat(transform, TitikMulai());
            petaView.Pemain = pemain.transform;
            Camera cam = Camera.main;
            cam.orthographic = true;
            cam.backgroundColor = UiKode.Latar;
            kamera = KameraPiksel.Pasang(cam, pemain.transform);
            kamera.Lompat();

            BuatUi();
            BuatMisi();
            BuatPenghuni();
            BuatKoleksi();
            BuatAltar();
            SegarkanHud();
            StartCoroutine(Sambutan());
        }

        private Vector2 TitikMulai()
        {
            if (!Expo) return AlatDunia.V(peta.Mulai);
            // Expo langsung dimulai di dekat satu-satunya misi yang aktif, supaya muat 5-7 menit.
            List<MisiData> daftar = SesiGame.Konten.MisiUntukDunia(idDunia);
            for (int i = 0; i < daftar.Count && i < peta.Misi.Length; i++)
            {
                if (AturanMode.MisiAktif(mode, daftar[i].IdMisi)) return Lega(AlatDunia.V(peta.Misi[i].Npc) + new Vector2(0f, -2f));
            }

            return AlatDunia.V(peta.Mulai);
        }

        // Titik kosong terdekat, supaya pemain tidak muncul di dalam benda.
        private Vector2 Lega(Vector2 p)
        {
            for (int r = 0; r < 8; r++)
            {
                for (int k = 0; k < 8; k++)
                {
                    Vector2 q = p + new Vector2(Mathf.Cos(k * Mathf.PI / 4f), Mathf.Sin(k * Mathf.PI / 4f)) * r;
                    if (!peta.PadatDi(Mathf.FloorToInt(q.x), Mathf.FloorToInt(q.y))) return q;
                }
            }

            return p;
        }

        // ---------- UI ----------
        private void BuatUi()
        {
            kanvas = UiKode.BuatKanvas(transform, false, 10);
            Texture2D gambarPeta = HudDunia.BuatGambarPeta(peta);
            string nama = NamaDunia();
            hud = new HudDunia(kanvas, nama, warna, gambarPeta);
            dialog = new PanelDialog(kanvas);
            tuner = new PanelTuner(kanvas);
            mantra = new PanelMantra(kanvas);
            tantangan = new PanelTantangan(kanvas);
            petaBesar = new PanelPeta(kanvas, peta, gambarPeta, nama) { Teleport = t => StartCoroutine(Berpindah(t)) };
            jeda = new PanelJeda(kanvas, () => { pemain.GantiKostum(SesiGame.Kampanye.Kostum); SesiGame.Simpan(); });
            codexPanel = new PanelCodex(kanvas);
            codex = new CodexPresenter(codexPanel, new CodexModel(), SesiGame.Konten.Misi, SesiGame.Konten.Soal);
            codexPanel.Presenter = codex;
            codex.Segarkan(SesiGame.MisiSelesai);

            mantra.Rapal = token => misiAktif?.Presenter.Rapal(token);
            mantra.Bantuan = () => misiAktif?.Presenter.MintaBantuan();
            mantra.Lanjut = () =>
            {
                kamera.Fokus(null);
                misiAktif?.Presenter.Lanjut();
            };
            mantra.Ditutup = () => kamera.Fokus(null);
            mantra.MelihatDunia = FokusMisi;
        }

        private string NamaDunia()
        {
            foreach (DuniaData d in SesiGame.Konten.Dunia) if (d.IdDunia == idDunia) return d.NamaDunia;
            return idDunia;
        }

        // ---------- Isi dunia ----------
        private void Tambah(Func<Vector2> posisi, float radius, float tinggiLabel, Func<string> label, Action aksi, bool sentuh = false) =>
            titik.Add(new Titik2 { Posisi = posisi, Radius = radius, TinggiLabel = tinggiLabel, Label = label, Aksi = aksi, Sentuh = sentuh });

        internal void TambahTitik(Vector2 posisi, float radius, float tinggiLabel, Func<string> label, Action aksi, bool sentuh = false) =>
            Tambah(() => posisi, radius, tinggiLabel, label, aksi, sentuh);

        private void BuatMisi()
        {
            List<MisiData> daftar = SesiGame.Konten.MisiUntukDunia(idDunia);
            for (int i = 0; i < daftar.Count && i < peta.Misi.Length; i++)
            {
                MisiData m = daftar[i];
                var v = new MisiDuniaView(this, transform, m, peta.Misi[i], AturanMode.MisiAktif(mode, m.IdMisi), SesiGame.MisiSelesai.Contains(m.IdMisi));
                v.Presenter.MantraBerhasil += c =>
                {
                    SesiGame.Kampanye.CatatLatihan(c);
                    SegarkanHud();
                };
                v.Presenter.Pulih += d => StartCoroutine(MisiSelesai(v, d));
                misi.Add(v);
            }
        }

        private void BuatPenghuni()
        {
            var warga = new List<WargaData>();
            foreach (WargaData w in SesiGame.Konten.Warga) if (w.IdDunia == idDunia) warga.Add(w);
            string[] rupa = AlatDunia.SpriteWarga(idDunia);
            for (int i = 0; i < peta.Warga.Count && warga.Count > 0; i++)
            {
                WargaData w = warga[i % warga.Count];
                string sprite = rupa[i % rupa.Length];
                PenghuniView p = PenghuniView.Buat(transform, peta, pemain.transform, AlatDunia.V(peta.Warga[i]), new[] { sprite }, 1.1f, false);
                Tambah(() => p.Posisi, 1.5f, 2.1f, () => "Sapa", () =>
                {
                    p.Berhenti = true;
                    pemain.Hadap(p.Posisi);
                    dialog.Tampilkan($"Warga  <color=#b9c0d6>{InfoTense.Nama(w.Tense)}</color>", sprite, w.KalimatEn, w.ArtiId, () => p.Berhenti = false);
                });
            }

            List<string[]> hewan = AlatDunia.Hewan(idDunia);
            for (int i = 0; i < peta.Hewan.Count; i++)
            {
                PenghuniView.Buat(transform, peta, pemain.transform, AlatDunia.V(peta.Hewan[i]), hewan[i % hewan.Count], 0.8f, true);
            }
        }

        private void BuatKoleksi()
        {
            var pecahan = new List<PecahanData>();
            foreach (PecahanData p in SesiGame.Konten.Pecahan) if (p.IdDunia == idDunia) pecahan.Add(p);
            for (int i = 0; i < peta.Pecahan.Count && i < pecahan.Count; i++)
            {
                PecahanData p = pecahan[i];
                if (SesiGame.Kampanye.Pecahan.Contains(p.IdPecahan)) continue;
                Vector2 pos = AlatDunia.V(peta.Pecahan[i]);
                GameObject benda = BendaMelayang("Objek/Pecahan", pos, UiKode.Emas);
                Titik2 t = null;
                t = new Titik2
                {
                    Posisi = () => pos, Radius = 0.9f, Sentuh = true, Label = () => "Pecahan", Aksi = () =>
                    {
                        titik.Remove(t);
                        Destroy(benda);
                        SesiGame.Kampanye.AmbilPecahan(p.IdPecahan);
                        Suara.Sfx(JenisSfx.PecahanWaktu);
                        PartikelPiksel.Pusaran(pos, 18, UiKode.Emas);
                        SegarkanHud();
                        SesiGame.Simpan();
                        dialog.Tampilkan($"Catatan Oliver: {p.JudulEn}", "Tokoh/Oliver", p.IsiId, null);
                    }
                };
                titik.Add(t);
            }

            foreach (TitikTeleport tele in peta.Teleport)
            {
                TitikTeleport t = tele;
                Vector2 pos = AlatDunia.V(t.Posisi);
                AlatDunia.Bayangan(transform, pos);
                AlatDunia.Gambar(transform, "Teleport", "Objek/Teleport", pos + new Vector2(0f, 61f / 64f), AlatDunia.Urut(pos.y));
                AlatDunia.Lampu(transform, pos + new Vector2(0f, 1.2f), warna, 3f, 0.6f);
                Tambah(() => pos, 1.7f, 2.2f, () => "Jam teleport", () => petaBesar.Tampilkan(pemain.Posisi, TeleportTerbuka, NamaTeleport, true));
                Tambah(() => pos, 2.4f, 0f, () => TeleportTerbuka(t) ? null : "Buka", () =>
                {
                    SesiGame.Kampanye.Teleport.Add(KunciTeleport(t));
                    Suara.Sfx(JenisSfx.Teleport);
                    PartikelPiksel.Pusaran(pos, 14, warna);
                    hud.Toast($"Jam teleport terbuka: {NamaTeleport(t)}");
                    SesiGame.Simpan();
                }, true);
            }

            if (Expo) return;
            for (int i = 0; i < peta.Tantangan.Count && i < misi.Count; i++)
            {
                MisiDuniaView m = misi[i];
                Vector2 pos = AlatDunia.V(peta.Tantangan[i]);
                AlatDunia.Bayangan(transform, pos);
                AlatDunia.Gambar(transform, "Papan", "Prop/Present_Signpost", pos, AlatDunia.Urut(pos.y));
                SpriteRenderer tanda = AlatDunia.Gambar(transform, "Tanda", "UI/Ikon_Bintang", pos + new Vector2(0f, 2.1f), AlatDunia.Urut(pos.y) + 5, true);
                Action warnai = () => tanda.color = SesiGame.Kampanye.Tantangan.Contains(m.Data.IdMisi) ? Color.white : new Color(0.35f, 0.38f, 0.5f);
                warnai();
                Tambah(() => pos, 1.6f, 2.5f, () => "Papan tantangan", () => BukaTantangan(m, warnai));
            }
        }

        private void BukaTantangan(MisiDuniaView m, Action warnai)
        {
            if (!SesiGame.MisiSelesai.Contains(m.Data.IdMisi))
            {
                hud.Toast($"Tantangan ini terbuka setelah {m.Data.Zona} pulih.");
                return;
            }

            var p = new TantanganPresenter(SesiGame.Konten.SoalUntukMisi(m.Data.IdMisi));
            bool pertama = !SesiGame.Kampanye.Tantangan.Contains(m.Data.IdMisi);
            // Latihan ulang tetap boleh, tetapi XP hanya diberikan sekali.
            p.SoalBenar += c =>
            {
                if (pertama) SesiGame.Kampanye.CatatLatihan(c); else SesiGame.Kampanye.Catatan.Add(c);
                SegarkanHud();
            };
            tantangan.Tampilkan(p, () =>
            {
                SesiGame.Kampanye.Tantangan.Add(m.Data.IdMisi);
                warnai();
                Suara.Sfx(JenisSfx.NaikRank);
                PartikelPiksel.Pusaran(pemain.Posisi, 20, UiKode.Emas);
                hud.Toast($"Tantangan {InfoTense.Nama(m.Data.Tense)} selesai!");
                SesiGame.Simpan();
            });
        }

        internal GameObject BendaMelayang(string path, Vector2 pos, Color cahaya)
        {
            var go = new GameObject("Melayang");
            go.transform.SetParent(transform, false);
            go.transform.position = pos;
            AlatDunia.Bayangan(go.transform, Vector2.zero);
            SpriteRenderer g = AlatDunia.Gambar(go.transform, "Gambar", path, new Vector2(0f, 0.9f), AlatDunia.Urut(pos.y), true);
            AlatDunia.Lampu(go.transform, new Vector2(0f, 0.8f), cahaya, 2.4f, 0.7f);
            go.AddComponent<NaikTurun>().Target = g.transform;
            return go;
        }

        // ---------- Altar dan duel ----------
        private void BuatAltar()
        {
            Vector2 a = AlatDunia.V(peta.Altar);
            AlatDunia.Gambar(transform, "Altar", "Prop/Present_AltarBase", a, AlatDunia.Urut(a.y));
            kristalAltar = AlatDunia.Gambar(transform, "KristalAltar", "UI/Kristal_KOSONG", a + new Vector2(0f, 3f), AlatDunia.Urut(a.y) + 4, true);
            kristalAltar.gameObject.AddComponent<NaikTurun>().Target = kristalAltar.transform;
            AlatDunia.Lampu(transform, a + new Vector2(0f, 2.6f), warna, 5f, 0.9f);
            string boss = idDunia == "PAST" ? "Malakor" : idDunia == "FUTURE" ? "Vega" : idDunia == "LOST" ? "Paradox" : "Lyra";
            bossDiAltar = AlatDunia.Gambar(transform, "Boss", "Boss/" + boss, a + new Vector2(0f, 1.7f), AlatDunia.Urut(a.y + 1.7f));
            SegarkanAltar();
            Tambah(() => a + new Vector2(0f, -0.6f), 2.6f, 2.4f, () => "Crystal Altar", PeriksaAltar);
        }

        private int Ambang => AturanMode.AmbangAltar(mode);

        private void SegarkanAltar()
        {
            kristalAltar.sprite = Aset32.Gambar("UI/Kristal_" + (progres.KristalDidapat ? idDunia : "KOSONG"));
            bool bangun = !progres.KristalDidapat && progres.Stability >= Ambang;
            bossDiAltar.gameObject.SetActive(bangun);
            kristalAltar.enabled = !bangun;
        }

        private void PeriksaAltar()
        {
            if (progres.KristalDidapat)
            {
                hud.Toast("Kristal dunia ini sudah kamu dapatkan.");
                return;
            }

            if (progres.Stability < Ambang)
            {
                hud.Toast($"Altar butuh Timeline Stability {Ambang}%. Sekarang {progres.Stability}%.");
                return;
            }

            List<MoveAndChangeStep> langkah = SesiGame.Konten.LangkahBossUntukDunia(idDunia);
            string nama = langkah[0].NamaBoss;
            TampilkanBoss(nama, () => StartCoroutine(MulaiDuel(langkah)));
        }

        private void TampilkanBoss(string nama, Action lanjut)
        {
            string en, id;
            switch (idDunia)
            {
                case "PAST":
                    en = "I ruled these ruins long before you came. If you know what had happened, change my words!";
                    id = "Aku sudah menguasai reruntuhan ini jauh sebelum kau datang. Kalau kau tahu apa yang telah terjadi, ubah kalimatku!";
                    break;
                case "FUTURE":
                    en = "By tonight I will have rewritten tomorrow. Will you be standing here then?";
                    id = "Malam ini aku sudah akan selesai menulis ulang hari esok. Apakah kau masih akan berdiri di sini?";
                    break;
                case "LOST":
                    en = "I would have been your teacher, if time had been kind. Show me the sentence that never was.";
                    id = "Aku seharusnya menjadi gurumu, andai waktu berbaik hati. Tunjukkan kalimat yang tidak pernah ada itu.";
                    break;
                default:
                    en = "I hold this moment still because I am afraid of losing it. Move my words, if you can.";
                    id = "Aku menahan momen ini karena aku takut kehilangannya. Geser kalimatku, kalau kau bisa.";
                    break;
            }

            dialog.Tampilkan(nama, "Boss/" + bossDiAltar.sprite.name, en, id, lanjut);
        }

        private IEnumerator MulaiDuel(List<MoveAndChangeStep> langkah)
        {
            sibuk = true;
            Suara.Sfx(JenisSfx.GlitchAcak);
            kamera.Getar(0.15f);
            PartikelPiksel.Pusaran(AlatDunia.V(peta.Altar) + new Vector2(0f, 1.5f), 30, warna);
            yield return new WaitForSeconds(0.7f);
            hud.Tampak(false);
            duel = new PanelDuel(kanvas, this, idDunia) { BukaCodex = codex.Buka, Menang = DuelMenang };
            var p = new WizardDuelPresenter(duel, new WizardDuelModel(langkah));
            p.LangkahBenar += (pertama, combo) =>
            {
                SesiGame.Kampanye.CatatLangkahDuel(pertama, combo);
                CatatDuel(duel.Aktif, pertama ? 1 : 2);
            };
            duel.Diselamatkan = l => CatatDuel(l, 3);
            duel.Mulai(p);
            sibuk = false;
        }

        private static void CatatDuel(MoveAndChangeStep l, int percobaan)
        {
            if (l != null && InfoTense.UraiLabel(l.InstruksiTarget, out string tense, out string pola))
            {
                SesiGame.Kampanye.Catatan.Add(new CatatanLatihan { Tense = tense, Pola = pola, Percobaan = percobaan });
            }
        }

        private void DuelMenang()
        {
            sibuk = true;
            progres.DapatkanKristal();
            SesiGame.Kampanye.DapatKristal(idDunia);
            SesiGame.Simpan();
            SesiGame.Alur.DuniaSelesai();
        }

        // ---------- Alur ----------
        private IEnumerator Sambutan()
        {
            sibuk = true;
            hud.Toast(NamaDunia(), 2.5f);
            yield return new WaitForSeconds(0.9f);
            sibuk = false;
            if (progres.Stability > 0) yield break;
            string en, id;
            switch (idDunia)
            {
                case "PAST":
                    en = "Welcome to the Past World. Old events are falling apart here. Your sentences must say WHEN they happened.";
                    id = "Selamat datang di Past World. Kejadian lama di sini mulai runtuh. Kalimatmu harus menyatakan KAPAN semuanya terjadi.";
                    break;
                case "FUTURE":
                    en = "This city has not been built yet. Plans, schedules, and deadlines: your words will decide them.";
                    id = "Kota ini belum selesai dibangun. Rencana, jadwal, dan tenggat: kata-katamu yang akan menentukannya.";
                    break;
                case "LOST":
                    en = "Here live the things that would have happened. Be careful: nothing here is real until you name it.";
                    id = "Di sini tinggal hal-hal yang seharusnya terjadi. Hati-hati: tidak ada yang nyata sampai kamu menyebutnya.";
                    break;
                default:
                    en = "Time is broken here. Talk to people, look for clues, and collect word crystals. Then cast a sentence, and the world will obey its tense!";
                    id = "Waktu di sini rusak. Bicaralah dengan warga, cari petunjuk, dan kumpulkan kristal kata. Lalu rapalkan kalimat, dan dunia akan menuruti tense-nya!";
                    break;
            }

            dialog.Tampilkan("Professor Oliver", "Tokoh/Oliver", en, id, () => hud.Toast("Ikuti titik emas di peta kecil.", 5f));
        }

        internal void BukaPapan(MisiDuniaView v, MantraData m, int nomor, int total)
        {
            misiAktif = v;
            Action buka = () =>
            {
                FokusMisi(false);
                mantra.Tampilkan(v.Data, m, nomor, total);
            };
            if (nomor == 1 && !v.KartuSudah)
            {
                v.KartuSudah = true;
                tuner.Tampilkan(v.Data, buka);
            }
            else buka();
        }

        // Papan menutupi separuh bawah layar, jadi objek ditaruh di separuh atas. Saat melihat akibatnya, objek di tengah.
        private void FokusMisi(bool melihat)
        {
            float tinggi = AnomaliView.Tinggi(misiAktif.Data.IdMisi);
            kamera.Fokus(misiAktif.Pusat + new Vector2(0f, melihat ? 1.3f + tinggi : -1.1f + tinggi * 0.8f));
        }

        // Lintasan sihir dari pemain ke objek; parabola seperti bola dilempar.
        internal void LemparSihir(Vector2 ke)
        {
            Suara.Sfx(JenisSfx.MantraCast);
            StartCoroutine(Sihir(pemain.Posisi + new Vector2(0f, 1f), ke));
        }

        private IEnumerator Sihir(Vector2 dari, Vector2 ke)
        {
            string jejak = SesiGame.Kampanye.Jejak;
            int n = 0;
            for (float u = 0f; u < 1f; u += Time.deltaTime / 0.45f)
            {
                Vector2 p = Vector2.Lerp(dari, ke, u) + new Vector2(0f, 4f * 1.4f * u * (1f - u));
                for (int i = 0; i < 2; i++) PartikelPiksel.Pancar(p, Random.insideUnitCircle * 0.9f, 1f, 0.5f, JejakMantra.Warna(jejak, n++), "Kotak" + Random.Range(1, 4));
                yield return null;
            }

            PartikelPiksel.Ledak(ke, 16, JejakMantra.Warna(jejak, 0), 3.5f, 5f);
        }

        private IEnumerator MisiSelesai(MisiDuniaView v, MisiData m)
        {
            sibuk = true;
            progres.CatatMisiSelesai(m);
            SesiGame.MisiSelesai.Add(m.IdMisi);
            codex.Segarkan(SesiGame.MisiSelesai);
            SesiGame.Simpan();
            Suara.Sfx(JenisSfx.ZonaPulih);
            kamera.Fokus(v.Pusat + new Vector2(0f, 1f + AnomaliView.Tinggi(m.IdMisi)));
            v.Pulihkan(false);
            kamera.Getar(0.1f);
            yield return new WaitForSeconds(1.1f);
            Suara.Sfx(JenisSfx.StabilityNaik);
            SegarkanHud();
            SegarkanAltar();
            hud.Toast($"{m.Zona} pulih!  Timeline Stability +25%");
            yield return new WaitForSeconds(2.2f);
            Suara.Sfx(JenisSfx.CodexTerbuka);
            hud.Toast($"Kartu Codex terbuka: {InfoTense.Nama(m.Tense)}  [Tab]");
            yield return new WaitForSeconds(1.4f);
            kamera.Fokus(null);
            sibuk = false;
            if (progres.Stability < Ambang) yield break;
            dialog.Tampilkan("Professor Oliver", "Tokoh/Oliver",
                "The Crystal Altar is awake! The Time Wizard is waiting there. I will open a path for you.",
                "Crystal Altar sudah bangun! Time Wizard menunggu di sana. Aku akan membukakan jalan untukmu.",
                () => StartCoroutine(Berpindah(peta.Teleport[0])));
        }

        private IEnumerator Berpindah(TitikTeleport t)
        {
            sibuk = true;
            Suara.Sfx(JenisSfx.Teleport);
            PartikelPiksel.Pusaran(pemain.Posisi, 24, warna);
            yield return new WaitForSeconds(0.45f);
            pemain.Pindah(Lega(AlatDunia.V(t.Posisi) + new Vector2(0f, -1.4f)));
            kamera.Lompat();
            PartikelPiksel.Pusaran(pemain.Posisi, 24, warna);
            yield return new WaitForSeconds(0.25f);
            sibuk = false;
        }

        private string KunciTeleport(TitikTeleport t) => idDunia + "_" + t.Id;
        private bool TeleportTerbuka(TitikTeleport t) => SesiGame.Kampanye.Teleport.Contains(KunciTeleport(t));

        private string NamaTeleport(TitikTeleport t)
        {
            if (t.Nama != null) return t.Nama;
            return t.Id.StartsWith("SITUS") && int.TryParse(t.Id.Substring(5), out int n) && n >= 1 && n <= misi.Count ? misi[n - 1].Data.Zona : t.Id;
        }

        // ---------- HUD ----------
        internal void SegarkanHud()
        {
            hud.AturStability(progres.Stability);
            hud.AturKoleksi(HitungPecahan(), peta.Pecahan.Count, SesiGame.Kampanye.Xp);
            hitungTujuan = 0f;
        }

        private int HitungPecahan()
        {
            int n = 0;
            foreach (PecahanData p in SesiGame.Konten.Pecahan) if (p.IdDunia == idDunia && SesiGame.Kampanye.Pecahan.Contains(p.IdPecahan)) n++;
            return n;
        }

        // Tujuan mengikuti zona rusak terdekat bila pemain sudah di sana; kalau tidak, misi pertama yang belum pulih.
        private void HitungTujuan()
        {
            MisiDuniaView pilih = null;
            bool diZona = false;
            float tinggi = 0f;
            foreach (MisiDuniaView m in misi)
            {
                if (Vector2.Distance(m.Pusat, pemain.Posisi) >= 9f || pemain.Posisi.y >= m.Pusat.y + 2f) continue;
                diZona = true;
                tinggi = AnomaliView.Tinggi(m.Data.IdMisi);
            }

            diZona |= Vector2.Distance(AlatDunia.V(peta.Altar), pemain.Posisi) < 5f;
            kamera.Angkat = diZona ? 2.4f + tinggi * 0.75f : 0.6f;
            foreach (MisiDuniaView m in misi)
            {
                if (!m.Aktif || m.Presenter.Model.Selesai) continue;
                if (pilih == null || Vector2.Distance(m.Pusat, pemain.Posisi) < 14f) pilih = m;
            }

            if (progres.Stability >= Ambang || pilih == null)
            {
                hud.AturTujuan(progres.KristalDidapat ? "Dunia ini sudah pulih. Jelajahi sesukamu." : "Hadapi Time Wizard di Crystal Altar.");
                targetTujuan = progres.KristalDidapat ? (Vector2?)null : AlatDunia.V(peta.Altar);
                return;
            }

            hud.AturTujuan(pilih.TeksTujuan());
            targetTujuan = pilih.TargetBerikut(pemain.Posisi);
        }

        private void Update()
        {
            if (hud == null) return;
            // Tombol yang baru diklik tidak boleh tetap terpilih, supaya Enter tidak menekannya sekali lagi.
            if (!(PanelDunia.Teratas is PanelJeda) && EventSystem.current != null) EventSystem.current.SetSelectedGameObject(null);
            duel?.Animasi();
            bool panel = PanelDunia.AdaTerbuka;
            pemain.Dikunci = panel || sibuk;
            hud.Tampak(!(duel != null && duel.Terbuka));
            hud.TampakTombol(!panel);
            hitungTujuan -= Time.deltaTime;
            if (hitungTujuan <= 0f)
            {
                hitungTujuan = 0.3f;
                HitungTujuan();
            }

            Titik2 dekat = panel || sibuk ? null : Terdekat();
            hud.Perbarui(pemain.Posisi, dekat?.Label(), dekat != null ? dekat.Posisi() + new Vector2(0f, dekat.TinggiLabel) : Vector2.zero, targetTujuan);
            if (panel)
            {
                PanelDunia.Teratas.Perbarui();
                return;
            }

            Keyboard k = Keyboard.current;
            if (sibuk || k == null) return;
            if (k.eKey.wasPressedThisFrame && dekat != null)
            {
                Suara.Sfx(JenisSfx.Interaksi);
                dekat.Aksi();
            }
            else if (k.tabKey.wasPressedThisFrame) codex.Buka();
            else if (k.mKey.wasPressedThisFrame) petaBesar.Tampilkan(pemain.Posisi, TeleportTerbuka, NamaTeleport, false);
            else if (k.escapeKey.wasPressedThisFrame) jeda.Tampilkan();
        }

        // Titik terdekat yang tersedia. Titik sentuh langsung dijalankan.
        private Titik2 Terdekat()
        {
            Titik2 hasil = null;
            float terbaik = float.MaxValue;
            Vector2 p = pemain.Posisi;
            for (int i = titik.Count - 1; i >= 0; i--)
            {
                Titik2 t = titik[i];
                float d = Vector2.Distance(t.Posisi(), p);
                if (d > t.Radius || t.Label() == null) continue;
                if (t.Sentuh)
                {
                    t.Aksi();
                    return null;
                }

                if (d < terbaik)
                {
                    terbaik = d;
                    hasil = t;
                }
            }

            return hasil;
        }

        private void OnDestroy() => PanelDunia.Reset();
    }

    // Gerak naik turun halus per piksel untuk benda yang bisa diambil.
    internal class NaikTurun : MonoBehaviour
    {
        public Transform Target;
        private Vector3 awal;
        private float fase;

        private void Start()
        {
            awal = Target.localPosition;
            fase = transform.position.x;
        }

        private void Update() => Target.localPosition = AlatDunia.Snap(awal + new Vector3(0f, 0.12f * Mathf.Sin(Time.time * 2.6f + fase), 0f));
    }
}
