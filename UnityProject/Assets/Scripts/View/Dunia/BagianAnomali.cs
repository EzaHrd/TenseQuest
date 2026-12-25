using System.Collections.Generic;
using TenseQuest.Model;
using UnityEngine;

namespace TenseQuest.View
{
    // Satu bagian objek misi. Tense menentukan CARA bagian ini bergerak:
    //   Laju  = seberapa cepat ia bergerak sekarang (Continuous bergerak terus, Simple berulang, Perfect sudah diam)
    //   Maju  = seberapa jauh ia menuju bentuk akhirnya (Perfect sudah selesai, Continuous baru separuh, Future masih rancangan)
    // Turunan hanya menerjemahkan kedua angka itu menjadi gerak dengan rumus fisika.
    internal abstract class BagianAnomali
    {
        private static readonly Color Beku = new Color(0.5f, 0.58f, 0.8f);
        private readonly List<Rupa> gambar = new List<Rupa>();

        protected Transform Akar;
        protected EfekWaktu Efek { get; private set; } = EfekWaktu.Beku;
        protected float T { get; private set; }
        protected float Laju { get; private set; }
        protected float Maju { get; private set; }
        protected bool Pulih { get; private set; }

        public Vector3 PusatDunia => Akar.position;

        public void Siapkan(Transform induk, Vector3 posisi)
        {
            Akar = new GameObject(GetType().Name).transform;
            Akar.SetParent(induk, false);
            Akar.localPosition = (posisi);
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

            foreach (Rupa s in gambar) s.Warna = new Color(c.r, c.g, c.b, c.a * AlfaTambahan());
        }

        protected virtual float AlfaTambahan() => 1f;

        protected Rupa Gambar(string path, Vector3 lokal, Transform induk = null, bool terang = false, float skala = 1f)
        {
            Transform t = induk != null ? induk : Akar;
            GameObject go = AlatDunia.Benda(t, path, lokal, skala, terang);
            if (path.StartsWith("Bangunan/") || path.StartsWith("Prop/")) BentukTabrak.Pasang(go);
            if (go.GetComponent<Tokoh3D>() != null) go.transform.localRotation = Quaternion.Euler(0f, 180f, 0f);
            return Daftarkan(go);
        }

        protected Rupa Daftarkan(GameObject go)
        {
            var r = new Rupa(go);
            gambar.Add(r);
            return r;
        }

        protected Transform Poros(Vector3 lokal)
        {
            var t = new GameObject("Poros").transform;
            t.SetParent(Akar, false);
            t.localPosition = (lokal);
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
            // Model menggantung dari titik nolnya; sumbu putar sampai pusat massanya = panjang bandul.
            float tali = Mathf.Max(0.05f, panjang - 0.45f);
            Gambar(path, new Vector3(0f, -tali, 0f), poros);
            Daftarkan(AlatDunia.Bentuk(poros, PrimitiveType.Cylinder, new Vector3(0f, -tali / 2f, 0f), new Vector3(0.035f, tali / 2f, 0.035f), "Besi_P"));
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
                Partikel.Ledak(poros.position + Vector3.down * panjang, 8, UiKode.Emas, 2.2f, 1f, 0.9f, "Nada", 0.4f);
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
            float kaki = Akar.position.y - AlatDunia.Tanah(AlatDunia.Datar(Akar.position));
            Gambar("Objek/DudukanRoda", new Vector3(0f, -kaki, 0f));
            for (int i = 0; i < jumlah; i++) roda[i] = Gambar("Objek/Roda", new Vector3(i * 1.55f, i % 2 == 0 ? 0f : 0.35f, 0f)).T;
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
            float kaki = Akar.position.y - AlatDunia.Tanah(AlatDunia.Datar(Akar.position));
            Transform tiang = Gambar("Objek/TiangJam", new Vector3(0f, -kaki, 0.05f)).T;
            tiang.localScale = new Vector3(1.15f, (kaki - 0.68f) / 2f, 1.15f);
            Gambar("Objek/MukaJam", Vector3.zero);
            jam = Gambar("Objek/JarumJam", Vector3.zero).T;
            menit = Gambar("Objek/JarumMenit", Vector3.zero).T;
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
                SpriteRenderer s = AlatDunia.Gambar(Akar, "Butir", "Efek/" + rupa, Vector3.zero, true, 0.34f / AsetHD.Gambar("Efek/" + rupa).bounds.size.y);
                s.sharedMaterial = AsetHD.Bahan("EfekBiasa");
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
                float a = i * 2.39996f, r = sebar * (0.55f + 0.45f * (i % 3) / 2f) * t / durasi;
                butir[i].localPosition = new Vector3(Mathf.Cos(a) * r, (float)FisikaWaktu.Ketinggian(0, v0, t), Mathf.Sin(a) * r);
            }
        }
    }

    // Tokoh atau hewan yang melakukan sesuatu bersama: menari, bekerja, bernyanyi, atau terbang rendah.
    // Laju mengatur jam gerakannya, sehingga saat waktu beku mereka diam di tengah gerakan.
    internal class Rombongan : BagianAnomali
    {
        private readonly string[] path;
        private readonly float jarak;
        private readonly string gerakan;
        private readonly bool terbang;
        private Rupa[] orang;
        private float fase;

        public Rombongan(string[] path, float jarak, string gerakan = "Dance_Loop", bool terbang = false)
        {
            this.path = path;
            this.jarak = jarak;
            this.gerakan = gerakan;
            this.terbang = terbang;
        }

        // Paduan suara: mulut ikut bergerak selama waktu berjalan.
        public bool Bernyanyi { get; set; }

        protected override void Bangun()
        {
            orang = new Rupa[path.Length];
            for (int i = 0; i < path.Length; i++)
            {
                orang[i] = Gambar(path[i], Tempat(i));
                if (orang[i].Satwa != null) orang[i].T.localRotation = Quaternion.Euler(0f, 150f + 47f * i, 0f);
                else orang[i].Tokoh.Gerak(gerakan, 0f, 0f, true);
            }
        }

        private Vector3 Tempat(int i) => new Vector3((i - (path.Length - 1) / 2f) * jarak, 0f, i % 2 == 0 ? 0f : -0.7f);

        protected override void Gerak(float dt)
        {
            fase += dt * Laju;
            for (int i = 0; i < orang.Length; i++)
            {
                Rupa o = orang[i];
                if (o.Satwa == null)
                {
                    o.Tokoh.Gerak(gerakan, Laju * (0.95f + 0.05f * i), 0.2f);
                    o.Tokoh.Bicara = Bernyanyi && Laju > 0.2f;
                    if (Laju > 0.5f) o.Tokoh.AturEkspresi(Ekspresi.Senang, 0.3f);
                    continue;
                }

                o.Satwa.Kecepatan = terbang ? Mathf.Max(Laju, 0.02f) : Laju;
                o.Satwa.Terbang = terbang && Maju > 0.05f;
                o.Satwa.Duduk = !terbang;
                if (!terbang) continue;
                // Terbang mengitari pusat; ketinggian mengikuti Maju.
                float a = (fase * 1.6f + i * 0.31f) * 1.1f + i * 1.3f;
                Vector3 lalu = o.T.localPosition;
                o.T.localPosition = Tempat(i) + new Vector3(Mathf.Cos(a) * 2.2f, 1.9f + Mathf.Sin(a * 1.7f) * 0.5f, Mathf.Sin(a) * 1.4f) * Maju;
                if (Maju > 0.05f) o.Hadap(o.T.localPosition - lalu, dt, 12f);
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
        private Rupa[] awal;
        private Rupa[] akhir;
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
            awal = new Rupa[jumlah];
            akhir = new Rupa[jumlah];
            for (int i = 0; i < jumlah; i++)
            {
                var p = new Vector3((i - (jumlah - 1) / 2f) * jarak, i * naik, 0f);
                akhir[i] = Gambar(ke, p);
                if (dari != null) awal[i] = Gambar(dari, p);
            }

            Gerak(0f);
        }

        protected override void Gerak(float dt)
        {
            for (int i = 0; i < jumlah; i++)
            {
                // Muncul berurutan dari kiri ke kanan.
                bool jadi = Maju * jumlah >= i + 0.9f;
                akhir[i].Tampak = jadi;
                if (awal[i] != null) awal[i].Tampak = !jadi;
            }

            bool semua = Maju > 0.95f;
            if (semua && !sudah && dt > 0f) Partikel.Ledak(PusatDunia + Vector3.up * 0.6f, 22, UiKode.Emas, 2.6f, 4f);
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
        private Rupa g;
        private float waktu;
        private float hitungAsap;

        public Lintasan(string path, float jarak, float percepatan, float laju, float busur = 0f, bool asap = false)
        {
            this.path = path;
            this.jarak = jarak;
            this.percepatan = percepatan;
            this.laju = laju;
            this.busur = busur;
            this.asap = asap;
        }

        protected override void Bangun()
        {
            g = Gambar(path, Vector3.zero);
            if (g.Tokoh == null) return;
            g.T.localRotation = Quaternion.Euler(0f, 90f, 0f);
            g.Tokoh.Gerak("Jog_Fwd_Loop", 0f, 0f, true);
        }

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
            float goyang = percepatan > 0f && Laju > 0.1f ? Mathf.Abs(Mathf.Sin(waktu * 14f)) * 0.03f : 0f;
            g.T.localPosition = new Vector3(x, y + goyang, 0f);
            if (busur > 0f && Laju > 0.1f && tepi > 0.3f) Partikel.Pancar(g.T.position, Random.insideUnitSphere * 0.4f, 0f, 0.7f, new Color(1f, 0.6f, 0.25f, 0.8f), "Pendar", 0.9f);
            if (g.Tokoh != null) g.Tokoh.Gerak("Jog_Fwd_Loop", Laju * Mathf.Max(0.62f, laju / Tokoh3D.LajuJog), 0.2f);
            else if (busur > 0f) g.T.localRotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(-2f * busur * x, jarak * jarak) * Mathf.Rad2Deg);
            alfa = tepi;
            hitungAsap -= dt * Laju;
            if (asap && hitungAsap <= 0f && Laju > 0.1f)
            {
                hitungAsap = 0.16f;
                Partikel.Pancar(g.T.position + new Vector3(1.66f, 3.2f, 0f), new Vector3(-1.2f, 1.7f, 0f), -0.5f, 1.8f, new Color(0.95f, 0.95f, 1f, 0.75f), "Asap", 0.5f, 1.9f, float.NaN, 0.8f, 0.6f);
            }
        }

        private float alfa = 1f;

        protected override float AlfaTambahan() => alfa;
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
            g = Gambar(path, Vector3.zero).T;
            panjang = KatalogDekor.Tinggi(path);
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
                    KameraDunia.Aktif?.Getar(0.12f);
                    Partikel.Debu(PusatDunia + Vector3.right * panjang * 0.6f, 22, new Color(0.85f, 0.78f, 0.66f, 0.8f), 2.6f);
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
        private const float DasarTabung = 0.65f;
        private const float TinggiTabung = 1.78f;
        private readonly string path;
        private readonly int jumlah;
        private Rupa[] isi;
        private float energi;

        public Pengisi(string path, int jumlah)
        {
            this.path = path;
            this.jumlah = jumlah;
        }

        protected override void Bangun()
        {
            isi = new Rupa[jumlah];
            for (int i = 0; i < jumlah; i++)
            {
                float x = (i - (jumlah - 1) / 2f) * 1.9f;
                Gambar(path, new Vector3(x, 0f, 0f));
                isi[i] = new Rupa(AlatDunia.Bentuk(Akar, PrimitiveType.Cylinder, new Vector3(x, DasarTabung, 0f), Vector3.one, "Pijar_F"));
            }
        }

        protected override void Gerak(float dt)
        {
            energi = Mathf.MoveTowards(energi, Maju, dt * (float)FisikaWaktu.Isi(0.45, 1));
            for (int i = 0; i < jumlah; i++)
            {
                float f = Mathf.Clamp01(energi * jumlah - i);
                float h = Mathf.Max(0.02f, f * TinggiTabung);
                isi[i].T.localScale = new Vector3(1.05f, h / 2f, 1.05f);
                isi[i].T.localPosition = new Vector3(isi[i].T.localPosition.x, DasarTabung + h / 2f, 0f);
                Color c = Efek == EfekWaktu.Rencana && !Pulih ? new Color(0.4f, 0.92f, 1f) : Color.Lerp(UiKode.Merah, UiKode.Hijau, f);
                isi[i].Warna = c;
            }
        }
    }

    // Sumber cahaya: lampu, api, atau menara. Suhunya mendingin menurut hukum Newton saat dimatikan.
    internal class Nyala : BagianAnomali
    {
        private readonly Vector3[] titik;
        private readonly Color warna;
        private readonly float radius;
        private readonly bool percik;
        private Light[] cahaya;
        private Rupa[] badan;
        private SpriteRenderer[] inti;
        private float hitung;

        // Benda sumber cahayanya (obor, tiang lampu). Kosong bila sudah ada di gambar lain.
        public string Rupa { get; set; }

        public Nyala(Color warna, float radius, bool percik, params Vector3[] titik)
        {
            this.titik = titik;
            this.warna = warna;
            this.radius = radius;
            this.percik = percik;
        }

        protected override void Bangun()
        {
            cahaya = new Light[titik.Length];
            inti = new SpriteRenderer[titik.Length];
            for (int i = 0; i < titik.Length; i++)
            {
                cahaya[i] = AlatDunia.Lampu(Akar, titik[i], warna, radius, 0f);
                inti[i] = AlatDunia.Pendar(Akar, "Efek/Pendar", titik[i] + new Vector3(0f, 0f, -0.15f), Color.clear, 1.5f);
                if (Rupa == null) continue;
                badan ??= new Rupa[titik.Length];
                badan[i] = new Rupa(AlatDunia.Model(Akar, Rupa, new Vector3(titik[i].x, 0f, titik[i].z)));
            }
        }

        protected override void Gerak(float dt)
        {
            for (int i = 0; i < titik.Length; i++)
            {
                float urut = Mathf.Clamp01(Maju * titik.Length - i);
                float kedip = Mathf.FloorToInt(Time.time * 8f + i * 3) % 6 == 0 ? 0.85f : 1f;
                float k = urut * kedip * (Efek == EfekWaktu.Andai && !Pulih ? 0.5f : 1f);
                cahaya[i].intensity = k * 3.2f;
                if (badan != null) badan[i].Warna = Color.Lerp(new Color(0.42f, 0.42f, 0.52f), Color.white, urut);
                inti[i].color = new Color(warna.r, warna.g, warna.b, k * 0.7f);
            }

            hitung -= dt * Laju;
            if (percik && hitung <= 0f && Maju > 0.3f)
            {
                hitung = 0.14f;
                Vector3 p = Akar.TransformPoint(titik[Random.Range(0, titik.Length)]);
                Partikel.Pancar(p, new Vector3(Random.Range(-0.4f, 0.4f), 1.2f, Random.Range(-0.3f, 0.3f)), -0.4f, 0.9f, warna, "Pendar", 0.16f);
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
                var p = new Vector3((i * 0.618f % 1f - 0.5f) * area.x, (i * 0.383f % 1f) * area.y, (i * 0.27f % 1f - 0.5f) * area.x * 0.6f);
                SpriteRenderer s = AlatDunia.Gambar(Akar, "Beku", "Efek/" + rupa, p, true, (rupa == "Asap" ? 1.1f : 0.4f) / AsetHD.Gambar("Efek/" + rupa).bounds.size.y);
                s.sharedMaterial = AsetHD.Bahan("EfekBiasa");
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
            bool hujan = arah.y < 0f;
            hitung = hujan ? 0.02f : 0.09f;
            Vector3 mulai = Akar.position + new Vector3(Random.Range(-0.5f, 0.5f) * area.x, hujan ? area.y : Random.value * 0.4f, Random.Range(-0.3f, 0.3f) * area.x);
            Partikel.Pancar(mulai, new Vector3(arah.x + Random.Range(-0.2f, 0.2f), arah.y, 0f), 0f, Mathf.Abs(area.y / Mathf.Max(0.5f, Mathf.Abs(arah.y))), warna, rupa, hujan ? 0.3f : 0.6f, hujan ? 0.3f : 1.5f, float.NaN, 0f, hujan ? 0f : 0.5f);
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
                var p = new Vector3((i - (jumlah - 1) / 2f) * jarak, 0f, 0f);
                AlatDunia.Bayangan(Akar, p, KatalogDekor.Lebar(path) * 0.7f);
                g[i] = Gambar(path, p).T;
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
                g[i].localPosition = (new Vector3(x, y + 0.12f * Maju * Mathf.Sin(fase * 1.7f + i), 0f));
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
            for (int i = 0; i < jumlah; i++) g[i] = Gambar(path, Vector3.zero, null, true, path.StartsWith("Efek/") ? 0.42f / AsetHD.Gambar(path).bounds.size.x : path.StartsWith("UI/") ? 0.5f / AsetHD.Gambar(path).bounds.size.x : 1f).T;
            if (path.StartsWith("Objek/")) foreach (Transform t in g) t.gameObject.AddComponent<Berputar>().Sumbu = Vector3.up;
            Gerak(0f);
        }

        protected override void Gerak(float dt)
        {
            waktu += dt * Laju;
            for (int i = 0; i < jumlah; i++)
            {
                Vector3 p;
                if (orbit)
                {
                    float a = i * Mathf.PI * 2f / jumlah + waktu * 0.9f;
                    p = new Vector3(Mathf.Cos(a) * lebar / 2f, Mathf.Sin(a * 2f) * 0.25f, Mathf.Sin(a) * lebar / 3f) * Mathf.Max(0.35f, Maju);
                }
                else
                {
                    float x = Mathf.Repeat(i * lebar / jumlah + waktu * 1.6f, lebar) - lebar / 2f;
                    p = new Vector3(x, (float)FisikaWaktu.Gelombang(0.7 * Maju, 3.2, 2.0, x, waktu), 0f);
                }

                g[i].localPosition = (p);
            }
        }
    }
}
