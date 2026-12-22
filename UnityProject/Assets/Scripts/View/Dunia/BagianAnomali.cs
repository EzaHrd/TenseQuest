using System.Collections.Generic;
using TenseQuest.Model;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace TenseQuest.View
{
    // Satu bagian objek misi. Tense menentukan CARA bagian ini bergerak:
    //   Laju  = seberapa cepat ia bergerak sekarang (Continuous bergerak terus, Simple berulang, Perfect sudah diam)
    //   Maju  = seberapa jauh ia menuju bentuk akhirnya (Perfect sudah selesai, Continuous baru separuh, Future masih rancangan)
    // Turunan hanya menerjemahkan kedua angka itu menjadi gerak dengan rumus fisika.
    internal abstract class BagianAnomali
    {
        private static readonly Color Beku = new Color(0.5f, 0.58f, 0.8f);
        private readonly List<SpriteRenderer> gambar = new List<SpriteRenderer>();

        protected Transform Akar;
        protected EfekWaktu Efek { get; private set; } = EfekWaktu.Beku;
        protected float T { get; private set; }
        protected float Laju { get; private set; }
        protected float Maju { get; private set; }
        protected bool Pulih { get; private set; }

        public Vector2 PusatDunia => Akar.position;

        public void Siapkan(Transform induk, Vector2 posisi)
        {
            Akar = new GameObject(GetType().Name).transform;
            Akar.SetParent(induk, false);
            Akar.localPosition = AlatDunia.Snap(posisi);
            Bangun();
            Warnai();
        }

        public void Atur(EfekWaktu efek)
        {
            Efek = efek;
            T = 0f;
            Mulai();
        }

        public void Pulihkan(bool langsung)
        {
            Pulih = true;
            T = langsung ? 20f : 0f;
            if (langsung) Maju = Laju = 1f;
            Warnai();
        }

        public void Perbarui(float dt)
        {
            T += dt;
            Maju = Mathf.MoveTowards(Maju, TujuanMaju(), dt * (Efek == EfekWaktu.Sedang ? 0.25f : 1.6f));
            Laju = Mathf.MoveTowards(Laju, TujuanLaju(), dt * 2.4f);
            Gerak(dt);
            Warnai();
        }

        private float TujuanLaju()
        {
            if (Pulih) return 1f;
            switch (Efek)
            {
                case EfekWaktu.Rutin: return T % 2.6f < 1.5f ? 1f : 0f; // berulang: jalan, berhenti, jalan lagi
                case EfekWaktu.Sedang:
                case EfekWaktu.Tanya:
                case EfekWaktu.Lama: return 1f;
                case EfekWaktu.Selesai: return T < 1f ? 1f : 0f;
                case EfekWaktu.Lampau: return T < 1.8f ? 1f : 0f; // sekali, lalu tertutup
                case EfekWaktu.Andai: return 0.5f;
                default: return 0f;
            }
        }

        private float TujuanMaju()
        {
            if (Pulih) return 1f;
            switch (Efek)
            {
                case EfekWaktu.Rutin: return T % 2.6f < 1.5f ? 1f : 0f;
                case EfekWaktu.Sedang: return 0.55f;
                case EfekWaktu.Lampau: return T < 1.8f ? 1f : 0f;
                case EfekWaktu.Selesai:
                case EfekWaktu.Lama:
                case EfekWaktu.Rencana:
                case EfekWaktu.Andai:
                case EfekWaktu.Tanya: return 1f;
                default: return 0f;
            }
        }

        private void Warnai()
        {
            Color c = Color.white;
            if (!Pulih)
            {
                switch (Efek)
                {
                    case EfekWaktu.Beku: c = Beku; break;
                    case EfekWaktu.Lampau: c = new Color(1f, 0.8f, 0.5f, T < 1.8f ? 0.85f : 0.45f); break;               // sepia, memudar
                    case EfekWaktu.Rencana: c = new Color(0.4f, 0.92f, 1f, Mathf.FloorToInt(T * 5f) % 5 == 0 ? 0.35f : 0.65f); break; // garis rancangan
                    case EfekWaktu.Andai: c = new Color(0.85f, 0.62f, 1f, 0.55f + 0.1f * Mathf.Sin(T * 3f)); break;     // tidak nyata
                    case EfekWaktu.Henti: c = new Color(0.85f, 0.5f, 0.5f); break;
                    case EfekWaktu.Tanya: c = T < 0.5f ? new Color(1f, 0.95f, 0.6f) : Color.white; break;
                }
            }

            foreach (SpriteRenderer s in gambar)
            {
                if (s != null) s.color = new Color(c.r, c.g, c.b, c.a * AlfaTambahan(s));
            }
        }

        protected virtual float AlfaTambahan(SpriteRenderer s) => 1f;

        protected SpriteRenderer Gambar(string path, Vector2 lokal, Transform induk = null, int geserUrut = 0, bool terang = false)
        {
            SpriteRenderer sr = AlatDunia.Gambar(induk != null ? induk : Akar, "G", path, lokal, AlatDunia.Urut(Akar.position.y) + geserUrut, terang);
            gambar.Add(sr);
            return sr;
        }

        protected Transform Poros(Vector2 lokal)
        {
            var t = new GameObject("Poros").transform;
            t.SetParent(Akar, false);
            t.localPosition = AlatDunia.Snap(lokal);
            return t;
        }

        protected abstract void Bangun();
        protected abstract void Gerak(float dt);
        protected virtual void Mulai() { }
    }

    // Bandul: T = 2 pi akar(L/g). Dipakai lonceng dan lentera.
    internal class Bandul : BagianAnomali
    {
        private readonly string path;
        private readonly float panjang;
        private readonly bool lonceng;
        private Transform poros;
        private float waktu;
        private float dentang;

        public Bandul(string path, float panjang, bool lonceng)
        {
            this.path = path;
            this.panjang = panjang;
            this.lonceng = lonceng;
        }

        protected override void Bangun()
        {
            poros = Poros(Vector2.zero);
            float h = Aset32.Gambar(path).rect.height / 32f;
            float tali = Mathf.Max(0.1f, panjang - h * 0.5f);
            Gambar("UI/Putih", new Vector2(0f, -tali / 2f), poros, -1).transform.localScale = new Vector3(2f / Aset32.Putih.rect.width, tali * 32f / Aset32.Putih.rect.height, 1f);
            Gambar(path, new Vector2(0f, -panjang), poros);
        }

        protected override void Mulai() => dentang = 0f;

        protected override void Gerak(float dt)
        {
            waktu += dt * (Laju > 0.02f ? 1f : 0f);
            double sudut = FisikaWaktu.SudutBandul(0.42 * Laju, panjang, waktu, FisikaWaktu.G * 1.0);
            poros.localRotation = Quaternion.Euler(0f, 0f, (float)sudut * Mathf.Rad2Deg);
            if (!lonceng) return;
            dentang -= dt;
            if (Laju > 0.8f && dentang <= 0f && !(Pulih && T > 12f))
            {
                dentang = Efek == EfekWaktu.Sedang && !Pulih ? 99f : 2.6f;
                Suara.Sfx(JenisSfx.Lonceng);
                PartikelPiksel.Ledak((Vector2)poros.position + Vector2.down * panjang, 6, UiKode.Emas, 2.2f, 1f);
            }
        }
    }

    // Dua roda gigi bertaut: arah berlawanan, kecepatan sudut menurut perbandingan gigi.
    internal class RodaGigi : BagianAnomali
    {
        private readonly int jumlah;
        private Transform[] roda;
        private double sudut;

        public RodaGigi(int jumlah = 2)
        {
            this.jumlah = jumlah;
        }

        protected override void Bangun()
        {
            roda = new Transform[jumlah];
            for (int i = 0; i < jumlah; i++) roda[i] = Gambar("Objek/Roda", new Vector2(i * 1.72f, i % 2 == 0 ? 0f : 0.35f)).transform;
        }

        protected override void Gerak(float dt)
        {
            sudut += 70.0 * Laju * dt;
            double s = sudut;
            for (int i = 0; i < jumlah; i++)
            {
                roda[i].localRotation = Quaternion.Euler(0f, 0f, (float)s + (i % 2 == 0 ? 0f : 11f));
                s = FisikaWaktu.SudutRodaPasangan(s, 8, 8);
            }
        }
    }

    // Muka jam. Pada tense "Lama", jam berputar cepat untuk memperlihatkan lamanya kegiatan.
    internal class JamBesar : BagianAnomali
    {
        private Transform menit;
        private Transform jam;
        private float sudut = 300f;

        protected override void Bangun()
        {
            Gambar("Objek/MukaJam", Vector2.zero);
            jam = Gambar("Objek/JarumJam", Vector2.zero, null, 1).transform;
            menit = Gambar("Objek/JarumMenit", Vector2.zero, null, 2).transform;
            Putar();
        }

        protected override void Gerak(float dt)
        {
            sudut += Laju * dt * (Efek == EfekWaktu.Lama && !Pulih ? 420f : 45f);
            Putar();
        }

        private void Putar()
        {
            menit.localRotation = Quaternion.Euler(0f, 0f, -sudut);
            jam.localRotation = Quaternion.Euler(0f, 0f, -sudut / 12f);
        }
    }

    // Butir yang bergerak parabola. Saat beku, butirnya benar-benar berhenti di udara.
    internal class Pancuran : BagianAnomali
    {
        private readonly int jumlah;
        private readonly float tinggi;
        private readonly float sebar;
        private readonly string rupa;
        private readonly Color warna;
        private Transform[] butir;
        private float waktu;

        public Pancuran(int jumlah, float tinggi, float sebar, string rupa, Color warna)
        {
            this.jumlah = jumlah;
            this.tinggi = tinggi;
            this.sebar = sebar;
            this.rupa = rupa;
            this.warna = warna;
        }

        protected override void Bangun()
        {
            butir = new Transform[jumlah];
            for (int i = 0; i < jumlah; i++)
            {
                SpriteRenderer s = AlatDunia.Gambar(Akar, "Butir", "Efek/" + rupa, Vector2.zero, AlatDunia.Urut(Akar.position.y) + 40);
                s.color = warna;
                butir[i] = s.transform;
            }

            Letakkan();
        }

        protected override void Mulai()
        {
            if (Efek == EfekWaktu.Sedang) Suara.Sfx(JenisSfx.Air);
        }

        protected override void Gerak(float dt)
        {
            waktu += dt * Laju;
            Letakkan();
            for (int i = 0; i < jumlah; i++) butir[i].gameObject.SetActive(Efek != EfekWaktu.Lampau || Pulih || T < 1.8f || i % 3 == 0);
        }

        private void Letakkan()
        {
            float v0 = (float)FisikaWaktu.KecepatanUntukTinggi(tinggi);
            float durasi = 2f * v0 / (float)FisikaWaktu.G;
            for (int i = 0; i < jumlah; i++)
            {
                float t = Mathf.Repeat(waktu + i * durasi / jumlah * 3.37f, durasi);
                float arah = (i * 0.618f % 1f - 0.5f) * 2f * sebar;
                butir[i].localPosition = AlatDunia.Snap(new Vector2(arah * t / durasi, (float)FisikaWaktu.Ketinggian(0, v0, t)));
            }
        }
    }

    // Tokoh atau hewan yang melompat di tempat (menari, bekerja, terbang rendah).
    internal class Rombongan : BagianAnomali
    {
        private readonly string[] path;
        private readonly string[] pathB;
        private readonly float jarak;
        private readonly float loncat;
        private readonly bool terbang;
        private SpriteRenderer[] orang;
        private float fase;

        public Rombongan(string[] path, float jarak, float loncat, string[] pathB = null, bool terbang = false)
        {
            this.path = path;
            this.pathB = pathB;
            this.jarak = jarak;
            this.loncat = loncat;
            this.terbang = terbang;
        }

        protected override void Bangun()
        {
            orang = new SpriteRenderer[path.Length];
            for (int i = 0; i < path.Length; i++)
            {
                orang[i] = Gambar(path[i], Tempat(i), null, 2);
                orang[i].sortingOrder = AlatDunia.Urut(Akar.position.y + Tempat(i).y);
            }
        }

        private Vector2 Tempat(int i) => new Vector2((i - (path.Length - 1) / 2f) * jarak, i % 2 == 0 ? 0f : -0.45f);

        protected override void Gerak(float dt)
        {
            fase += dt * Laju;
            for (int i = 0; i < orang.Length; i++)
            {
                float f = fase * 1.6f + i * 0.31f;
                Vector2 p = Tempat(i);
                if (terbang)
                {
                    // Terbang mengitari pusat; ketinggian mengikuti Maju.
                    float a = f * 1.1f + i * 1.3f;
                    p += new Vector2(Mathf.Cos(a) * 1.8f, 1.4f + Mathf.Sin(a * 1.7f) * 0.5f) * Maju;
                    orang[i].flipX = Mathf.Sin(a) > 0f;
                    if (Maju > 0.1f && pathB != null) orang[i].sprite = Aset32.Gambar(Mathf.FloorToInt(f * 5f) % 2 == 0 ? pathB[0] : pathB[1]);
                    else orang[i].sprite = Aset32.Gambar(path[i]);
                }
                else
                {
                    // Lompatan parabola: h = 4 H u (1 - u).
                    float u = Mathf.Repeat(f, 1f);
                    p.y += loncat * 4f * u * (1f - u) * Laju;
                    if (Laju > 0.1f) orang[i].flipX = Mathf.FloorToInt(f) % 2 == 0;
                }

                orang[i].transform.localPosition = AlatDunia.Snap(p);
            }
        }
    }

    // Benda yang belum ada, sedang dibuat, atau sudah jadi. "dari" adalah bentuk sebelum jadi.
    internal class Jadi : BagianAnomali
    {
        private readonly string dari;
        private readonly string ke;
        private readonly int jumlah;
        private readonly float jarak;
        private readonly float naik; // selisih tinggi tiap potongan, untuk benda yang digambar serong
        private SpriteRenderer[] awal;
        private SpriteRenderer[] akhir;
        private bool sudah;

        public Jadi(string dari, string ke, int jumlah = 1, float jarak = 1.4f, float naik = 0f)
        {
            this.naik = naik;
            this.dari = dari;
            this.ke = ke;
            this.jumlah = jumlah;
            this.jarak = jarak;
        }

        protected override void Bangun()
        {
            awal = new SpriteRenderer[jumlah];
            akhir = new SpriteRenderer[jumlah];
            for (int i = 0; i < jumlah; i++)
            {
                var p = new Vector2((i - (jumlah - 1) / 2f) * jarak, i * naik);
                akhir[i] = Gambar(ke, p, null, naik > 0f ? 2 - i * 4 : 2);
                if (dari != null) awal[i] = Gambar(dari, p, null, 2);
            }

            Gerak(0f);
        }

        protected override void Gerak(float dt)
        {
            for (int i = 0; i < jumlah; i++)
            {
                // Muncul berurutan dari kiri ke kanan.
                bool jadi = Maju * jumlah >= i + 0.9f;
                akhir[i].enabled = jadi;
                if (awal[i] != null) awal[i].enabled = !jadi;
            }

            bool semua = Maju > 0.95f;
            if (semua && !sudah && dt > 0f) PartikelPiksel.Ledak(PusatDunia + Vector2.up * 0.4f, 12, UiKode.Emas, 2.6f, 4f);
            sudah = semua;
        }
    }

    // Benda yang melaju di sepanjang rel: GLBB untuk kereta, GLB untuk trem dan meteor.
    internal class Lintasan : BagianAnomali
    {
        private readonly string path;
        private readonly float jarak;
        private readonly float percepatan;
        private readonly float laju;
        private readonly float busur;
        private readonly bool asap;
        private readonly Vector2 arah;
        private SpriteRenderer g;
        private float waktu;
        private float hitungAsap;

        public Lintasan(string path, float jarak, float percepatan, float laju, float busur = 0f, bool asap = false, float turun = 0f)
        {
            // Kereta digambar serong ke kiri bawah, jadi lintasannya juga serong.
            arah = turun > 0f ? new Vector2(-1f, -turun) : Vector2.right;
            this.path = path;
            this.jarak = jarak;
            this.percepatan = percepatan;
            this.laju = laju;
            this.busur = busur;
            this.asap = asap;
        }

        protected override void Bangun() => g = Gambar(path, Vector2.zero, null, -6);

        protected override void Gerak(float dt)
        {
            waktu += dt * Laju;
            float s = percepatan > 0f ? (float)FisikaWaktu.Jarak(percepatan, laju, waktu) : laju * waktu;
            if (s > jarak * 2f)
            {
                waktu = 0f;
                s = 0f;
            }

            // Keluar di satu ujung lalu masuk lagi dari ujung lain.
            float x = s <= jarak ? s : s - 2f * jarak;
            float tepi = Mathf.Clamp01((jarak - Mathf.Abs(x)) / 1.2f);
            float y = busur * (1f - x * x / (jarak * jarak));
            g.transform.localPosition = AlatDunia.Snap(arah * x + new Vector2(0f, y + (percepatan > 0f && Laju > 0.1f ? Mathf.Round(Mathf.PingPong(waktu * 9f, 1f)) / 32f : 0f)));
            alfa = tepi;
            hitungAsap -= dt * Laju;
            if (asap && hitungAsap <= 0f && Laju > 0.1f)
            {
                hitungAsap = 0.16f;
                PartikelPiksel.Pancar((Vector2)g.transform.position + new Vector2(-0.6f, 4.2f), new Vector2(1.2f, 1.4f), -0.6f, 1.1f, new Color(0.92f, 0.92f, 0.96f, 0.8f), "Kotak3");
            }
        }

        private float alfa = 1f;

        protected override float AlfaTambahan(SpriteRenderer s) => alfa;
    }

    // Benda tinggi yang tumbang dan berdiri kembali. Percepatan sudut = (3g / 2L) sin(sudut).
    internal class Tumbang : BagianAnomali
    {
        private readonly string path;
        private readonly bool tegakSaatPulih;
        private Transform g;
        private double sudut = System.Math.PI / 2;
        private double kecepatan;
        private float panjang;
        private bool membentur;

        public Tumbang(string path, bool tegakSaatPulih = true)
        {
            this.path = path;
            this.tegakSaatPulih = tegakSaatPulih;
        }

        protected override void Bangun()
        {
            g = Gambar(path, Vector2.zero, null, 1).transform;
            panjang = Aset32.Gambar(path).rect.height / 32f;
            Terapkan();
        }

        protected override void Mulai()
        {
            // Setiap mantra kecuali "berhenti" memutar ulang kejadiannya dari posisi berdiri.
            if (Efek == EfekWaktu.Beku || Efek == EfekWaktu.Henti) return;
            sudut = 0.06;
            kecepatan = 0;
            membentur = false;
        }

        protected override void Gerak(float dt)
        {
            bool tegak = Pulih && tegakSaatPulih || Efek == EfekWaktu.Tanya || Efek == EfekWaktu.Rencana || Efek == EfekWaktu.Andai;
            if (tegak)
            {
                sudut = System.Math.Max(0, sudut - dt * 1.8);
            }
            else if (Efek != EfekWaktu.Beku && Efek != EfekWaktu.Henti)
            {
                sudut = FisikaWaktu.LangkahTumbang(sudut, ref kecepatan, panjang, dt * 0.7f);
                if (sudut >= System.Math.PI / 2 && !membentur)
                {
                    membentur = true;
                    kecepatan = 0;
                    Suara.Sfx(JenisSfx.Benturan);
                    KameraPiksel.Aktif?.Getar(0.12f);
                    PartikelPiksel.Ledak(PusatDunia + Vector2.right * panjang * 0.6f, 10, new Color(0.8f, 0.72f, 0.6f), 2.2f, 5f);
                }

                if (Efek == EfekWaktu.Rutin && membentur && T % 2.6f < 0.1f) Mulai();
            }

            Terapkan();
        }

        private void Terapkan() => g.localRotation = Quaternion.Euler(0f, 0f, -(float)(sudut * 180.0 / System.Math.PI));
    }

    // Wadah energi yang terisi pada daya tetap.
    internal class Pengisi : BagianAnomali
    {
        private const float LebarTabung = 37f;
        private const float DasarTabung = 27f / 32f;
        private readonly string path;
        private readonly int jumlah;
        private SpriteRenderer[] isi;
        private float energi;

        public Pengisi(string path, int jumlah)
        {
            this.path = path;
            this.jumlah = jumlah;
        }

        protected override void Bangun()
        {
            isi = new SpriteRenderer[jumlah];
            for (int i = 0; i < jumlah; i++)
            {
                float x = (i - (jumlah - 1) / 2f) * 1.9f;
                Gambar(path, new Vector2(x, 0f));
                isi[i] = AlatDunia.Kotak(Akar, new Vector2(x, DasarTabung), new Vector2(LebarTabung, 1), UiKode.Hijau, AlatDunia.Urut(Akar.position.y) + 3);
            }
        }

        protected override void Gerak(float dt)
        {
            energi = Mathf.MoveTowards(energi, Maju, dt * (float)FisikaWaktu.Isi(0.45, 1));
            for (int i = 0; i < jumlah; i++)
            {
                float f = Mathf.Clamp01(energi * jumlah - i);
                float px = Mathf.Max(1f, Mathf.Round(f * 54f));
                isi[i].transform.localScale = new Vector3(LebarTabung / Aset32.Putih.rect.width, px / Aset32.Putih.rect.height, 1f);
                isi[i].transform.localPosition = new Vector3(isi[i].transform.localPosition.x, DasarTabung + px / 64f, 0f);
                Color c = Efek == EfekWaktu.Rencana && !Pulih ? new Color(0.4f, 0.92f, 1f) : Color.Lerp(UiKode.Merah, UiKode.Hijau, f);
                c.a = 0.72f; // kaca tabung tetap terlihat
                isi[i].color = c;
            }
        }
    }

    // Sumber cahaya: lampu, api, atau menara. Suhunya mendingin menurut hukum Newton saat dimatikan.
    internal class Nyala : BagianAnomali
    {
        private readonly Vector2[] titik;
        private readonly Color warna;
        private readonly float radius;
        private readonly bool percik;
        private Light2D[] cahaya;
        private SpriteRenderer[] badan;
        private SpriteRenderer[] inti;
        private float hitung;

        // Benda sumber cahayanya (obor, tiang lampu). Kosong bila sudah ada di gambar lain.
        public string Rupa { get; set; }

        public Nyala(Color warna, float radius, bool percik, params Vector2[] titik)
        {
            this.titik = titik;
            this.warna = warna;
            this.radius = radius;
            this.percik = percik;
        }

        protected override void Bangun()
        {
            cahaya = new Light2D[titik.Length];
            inti = new SpriteRenderer[titik.Length];
            for (int i = 0; i < titik.Length; i++)
            {
                cahaya[i] = AlatDunia.Lampu(Akar, titik[i], warna, radius, 0f);
                inti[i] = AlatDunia.Gambar(Akar, "Inti", "Efek/Pendar", titik[i], AlatDunia.Urut(Akar.position.y) + 60, true);
                inti[i].color = Color.clear;
                if (Rupa == null) continue;
                badan ??= new SpriteRenderer[titik.Length];
                float kaki = titik[i].y - Aset32.Gambar(Rupa).rect.height / 32f + 0.4f;
                badan[i] = Gambar(Rupa, new Vector2(titik[i].x, kaki));
            }
        }

        protected override void Gerak(float dt)
        {
            for (int i = 0; i < titik.Length; i++)
            {
                float urut = Mathf.Clamp01(Maju * titik.Length - i);
                float kedip = Mathf.FloorToInt(Time.time * 8f + i * 3) % 6 == 0 ? 0.85f : 1f;
                float k = urut * kedip * (Efek == EfekWaktu.Andai && !Pulih ? 0.5f : 1f);
                cahaya[i].intensity = k * 0.9f;
                if (badan != null) badan[i].color = Color.Lerp(new Color(0.42f, 0.42f, 0.52f), Color.white, urut);
                inti[i].color = new Color(warna.r, warna.g, warna.b, k * 0.7f);
            }

            hitung -= dt * Laju;
            if (percik && hitung <= 0f && Maju > 0.3f)
            {
                hitung = 0.14f;
                Vector2 p = (Vector2)Akar.position + titik[Random.Range(0, titik.Length)];
                PartikelPiksel.Pancar(p, new Vector2(Random.Range(-0.4f, 0.4f), 1.2f), -0.4f, 0.8f, warna, "Kotak1");
            }
        }
    }

    // Asap, hujan, atau uap. "hilangSaatMaju" untuk hal yang harus berhenti (hujan reda, asap hilang).
    internal class Cuaca : BagianAnomali
    {
        private readonly Vector2 area;
        private readonly Vector2 arah;
        private readonly Color warna;
        private readonly string rupa;
        private readonly bool hilang;
        private readonly Transform[] tetap = new Transform[14];
        private float hitung;

        public Cuaca(Vector2 area, Vector2 arah, Color warna, string rupa, bool hilang)
        {
            this.area = area;
            this.arah = arah;
            this.warna = warna;
            this.rupa = rupa;
            this.hilang = hilang;
        }

        protected override void Bangun()
        {
            // Butir yang menggantung saat waktu beku.
            for (int i = 0; i < tetap.Length; i++)
            {
                var p = new Vector2((i * 0.618f % 1f - 0.5f) * area.x, (i * 0.383f % 1f) * area.y);
                SpriteRenderer s = AlatDunia.Gambar(Akar, "Beku", "Efek/" + rupa, p, AlatDunia.UrutAtas - 10);
                s.color = warna;
                tetap[i] = s.transform;
            }
        }

        protected override void Gerak(float dt)
        {
            bool beku = Laju < 0.05f && !Pulih && Maju < 0.5f;
            for (int i = 0; i < tetap.Length; i++) tetap[i].gameObject.SetActive(beku || hilang && !Pulih && Maju < 0.9f && i % 2 == 0);
            hitung -= dt * Laju * (hilang ? 1f - Maju : 1f);
            if (hitung > 0f) return;
            hitung = 0.07f;
            Vector2 mulai = (Vector2)Akar.position + new Vector2(Random.Range(-0.5f, 0.5f) * area.x, arah.y < 0f ? area.y : Random.value * 0.4f);
            PartikelPiksel.Pancar(mulai, arah + new Vector2(Random.Range(-0.2f, 0.2f), 0f), 0f, Mathf.Abs(area.y / Mathf.Max(0.5f, Mathf.Abs(arah.y))), warna, rupa);
        }
    }

    // Benda melayang pada gravitasi rendah.
    internal class Melayang : BagianAnomali
    {
        private const double GravitasiRendah = 1.6;
        private readonly string path;
        private readonly float tinggi;
        private readonly int jumlah;
        private readonly float jarak;
        private Transform[] g;
        private float y;
        private float v;
        private float fase;

        public Melayang(string path, float tinggi, int jumlah = 1, float jarak = 1.5f)
        {
            this.path = path;
            this.tinggi = tinggi;
            this.jumlah = jumlah;
            this.jarak = jarak;
        }

        protected override void Bangun()
        {
            g = new Transform[jumlah];
            for (int i = 0; i < jumlah; i++)
            {
                var p = new Vector2((i - (jumlah - 1) / 2f) * jarak, 0f);
                AlatDunia.Bayangan(Akar, p);
                g[i] = Gambar(path, p, null, 1).transform;
            }
        }

        protected override void Gerak(float dt)
        {
            float tujuan = Maju * tinggi;
            if (y < tujuan) { y = Mathf.MoveTowards(y, tujuan, dt * 0.9f); v = 0f; }
            else if (y > tujuan + 0.01f)
            {
                // Kehilangan daya angkat: jatuh perlahan karena gravitasi rendah.
                v += (float)GravitasiRendah * dt;
                y = Mathf.Max(tujuan, y - v * dt);
            }

            fase += dt * Mathf.Max(Laju, Maju * 0.4f);
            for (int i = 0; i < jumlah; i++)
            {
                float x = (i - (jumlah - 1) / 2f) * jarak;
                g[i].localPosition = AlatDunia.Snap(new Vector2(x, y + 0.12f * Maju * Mathf.Sin(fase * 1.7f + i)));
            }
        }
    }

    // Nada yang merambat sebagai gelombang: y = A sin 2 pi (x / panjang - t / periode).
    internal class Gelombang : BagianAnomali
    {
        private readonly string path;
        private readonly int jumlah;
        private readonly float lebar;
        private readonly bool orbit;
        private Transform[] g;
        private float waktu;

        public Gelombang(string path, int jumlah, float lebar, bool orbit = false)
        {
            this.path = path;
            this.jumlah = jumlah;
            this.lebar = lebar;
            this.orbit = orbit;
        }

        protected override void Bangun()
        {
            g = new Transform[jumlah];
            for (int i = 0; i < jumlah; i++) g[i] = Gambar(path, Vector2.zero, null, 80, true).transform;
            Gerak(0f);
        }

        protected override void Gerak(float dt)
        {
            waktu += dt * Laju;
            for (int i = 0; i < jumlah; i++)
            {
                Vector2 p;
                if (orbit)
                {
                    float a = i * Mathf.PI * 2f / jumlah + waktu * 0.9f;
                    p = new Vector2(Mathf.Cos(a) * lebar / 2f, Mathf.Sin(a) * lebar / 5f) * Mathf.Max(0.35f, Maju);
                }
                else
                {
                    float x = Mathf.Repeat(i * lebar / jumlah + waktu * 1.6f, lebar) - lebar / 2f;
                    p = new Vector2(x, (float)FisikaWaktu.Gelombang(0.7 * Maju, 3.2, 2.0, x, waktu));
                }

                g[i].localPosition = AlatDunia.Snap(p);
            }
        }
    }
}
