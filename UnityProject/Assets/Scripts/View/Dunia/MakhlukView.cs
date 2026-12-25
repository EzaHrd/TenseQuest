using System;
using TenseQuest.Model;
using UnityEngine;
using Random = UnityEngine.Random;

namespace TenseQuest.View
{
    internal enum JenisMakhluk { Lendir, Ngengat, Weker }

    // Makhluk glitch: hewan atau benda yang waktunya rusak. Sihir hanya membuatnya pusing; kalimat yang tepat memulihkannya.
    //   Lendir  : melompat ke arah pemain, mendarat dengan gelombang kejut (lompati gelombangnya).
    //   Ngengat : terbang mengitari pemain dan menembak (berguling untuk menghindar).
    //   Weker   : berdering, lalu menabrak lurus; pusing sendiri bila menabrak dinding.
    internal class MakhlukView : Sasaran
    {
        private enum Keadaan { Santai, Kejar, Ancang, Serang, Pulihkan, Pusing, Sembuh }

        private const float LamaPusing = 14f;
        private const float JedaGiliran = 0.9f; // makhluk menyerang bergantian, tidak mengeroyok
        private static float giliran;
        private static readonly Color Glitch = new Color(1f, 0.35f, 0.85f);

        private PetaDunia peta;
        private PemainDuniaView pemain;
        private JenisMakhluk jenis;
        private Keadaan keadaan;
        private Satwa wujud;
        private SpriteRenderer tandaBahaya;
        private readonly SpriteRenderer[] nyawaTitik = new SpriteRenderer[4];
        private Transform bintang;
        private float skala = 1f;
        private float hadap;
        private float ancang;
        private Vector2 rumah;
        private Vector2 posisi;
        private Vector2 laju;
        private Vector2 arahSerang;
        private float tinggi;
        private float lajuTinggi;
        private float waktu;
        private float jedaSerang;
        private float kilat;
        private float fase;
        private float gepeng;
        private int nyawa;
        private int tembakan;
        private bool menabrak;

        public Action<MakhlukView> Hilang;     // sembuh atau dibuang
        public Vector2 Posisi => posisi;
        public JenisMakhluk Jenis => jenis;
        public bool Pusing => keadaan == Keadaan.Pusing;
        public bool Menyerang => keadaan == Keadaan.Kejar || keadaan == Keadaan.Ancang || keadaan == Keadaan.Serang;
        public string Tense { get; set; }
        public float JarakSadar { get; set; } = 9.5f;

        public override Vector3 Pusat => transform.position + Vector3.up * (tinggi + 0.55f);
        public override bool Bisa => base.Bisa && keadaan != Keadaan.Pusing && keadaan != Keadaan.Sembuh;

        private int NyawaPenuh => jenis == JenisMakhluk.Weker ? 4 : jenis == JenisMakhluk.Lendir ? 3 : 2;

        public static MakhlukView Buat(Transform induk, PetaDunia peta, PemainDuniaView pemain, Vector2 posisi, JenisMakhluk jenis, string tense)
        {
            var go = new GameObject("Glitch " + jenis);
            go.transform.SetParent(induk, false);
            go.transform.position = AlatDunia.D(posisi);
            var m = go.AddComponent<MakhlukView>();
            m.peta = peta;
            m.pemain = pemain;
            m.jenis = jenis;
            m.Tense = tense;
            m.rumah = m.posisi = posisi;
            m.nyawa = m.NyawaPenuh;
            m.fase = Random.value * 10f;
            m.skala = jenis == JenisMakhluk.Weker ? 1.05f : 1.15f;
            m.wujud = Satwa.Buat(go.transform, jenis.ToString(), Vector3.zero, m.skala);
            m.hadap = Random.Range(0f, 360f);
            m.wujud.Rupa.TepiLarut = new Color(0.35f, 1.6f, 2f);
            m.tandaBahaya = AlatDunia.Pendar(go.transform, "Efek/Cincin", new Vector3(0f, 0.06f, 0f), Color.white, 1f, true);
            m.tandaBahaya.enabled = false;
            for (int i = 0; i < m.NyawaPenuh; i++)
            {
                m.nyawaTitik[i] = AlatDunia.Gambar(go.transform, "Nyawa", "UI/Ikon_Titik", new Vector3((i - (m.NyawaPenuh - 1) / 2f) * 0.2f, 1.5f, 0f), true, 0.35f);
                m.nyawaTitik[i].enabled = false;
            }

            m.bintang = new GameObject("BintangPusing").transform;
            m.bintang.SetParent(go.transform, false);
            for (int i = 0; i < 3; i++)
            {
                float a = i * Mathf.PI * 2f / 3f;
                AlatDunia.Gambar(m.bintang, "Bintang", "UI/Ikon_Bintang", new Vector3(Mathf.Cos(a) * 0.5f, 0f, Mathf.Sin(a) * 0.5f), true, 0.5f);
            }

            m.bintang.gameObject.SetActive(false);
            return m;
        }

        public override void Kena(Vector3 arah, Vector3 titik)
        {
            nyawa--;
            kilat = 1f;
            gepeng = 0.35f;
            Vector2 d = AlatDunia.Datar(arah).normalized;
            laju = Vector2.ClampMagnitude(laju + d * 5.5f, 7f);
            Suara.Di(JenisSfx.MantraKena, titik, 0.8f);
            Suara.Di(Bunyi(JenisSfx.LendirSakit, JenisSfx.NgengatSakit, JenisSfx.WekerSakit), Pusat, 0.9f);
            Partikel.Ledak(titik, 10, Glitch, 4f, 6f, 0.5f, "Serpih", 0.24f);
            for (int i = 0; i < NyawaPenuh; i++)
            {
                nyawaTitik[i].enabled = nyawa > 0;
                nyawaTitik[i].color = i < nyawa ? UiKode.Merah : new Color(0.2f, 0.2f, 0.28f, 0.8f);
            }

            if (nyawa <= 0) MulaiPusing();
            else if (keadaan == Keadaan.Santai) Ganti(Keadaan.Kejar);
        }

        public override void KenaKuat(Vector3 arah, Vector3 titik, int kuat)
        {
            nyawa -= kuat - 1;
            Kena(arah, titik);
            laju = Vector2.ClampMagnitude(laju + AlatDunia.Datar(arah).normalized * (kuat * 1.6f), 9f);
        }

        private JenisSfx Bunyi(JenisSfx lendir, JenisSfx ngengat, JenisSfx weker) => jenis == JenisMakhluk.Lendir ? lendir : jenis == JenisMakhluk.Ngengat ? ngengat : weker;

        // Musik pertarungan masuk selama ada makhluk yang memburu pemain.
        public static bool AdaYangMengejar
        {
            get
            {
                foreach (Sasaran s in Semua)
                    if (s is MakhlukView m && (m.keadaan == Keadaan.Kejar || m.keadaan == Keadaan.Ancang || m.keadaan == Keadaan.Serang || m.keadaan == Keadaan.Pulihkan)) return true;
                return false;
            }
        }

        private void MulaiPusing()
        {
            Ganti(Keadaan.Pusing);
            lajuTinggi = 4f;
            bintang.gameObject.SetActive(true);
            Jeda.Henti(0.07f);
            KameraDunia.Aktif?.Getar(0.14f);
            Suara.Sfx(JenisSfx.PerisaiRetak);
            Partikel.Ledak(Pusat, 26, Glitch, 6f);
            Partikel.Gelombang(transform.position, UiKode.Emas, 2.4f);
            TeksMelayang.Tampil(Pusat + Vector3.up * 0.7f, "Pusing!", UiKode.Emas);
        }

        // Dipanggil setelah kalimat yang tepat dirapalkan.
        public void Sembuh()
        {
            Ganti(Keadaan.Sembuh);
            bintang.gameObject.SetActive(false);
            Suara.Di(JenisSfx.MakhlukPulih, Pusat);
            Partikel.Pusaran(transform.position, 40, UiKode.Cyan);
            Partikel.Ledak(Pusat, 30, Color.white, 5f, 2f);
        }

        // Disingkirkan tanpa dipulihkan, misalnya saat zona sarang diulang.
        public void Buang()
        {
            Partikel.Ledak(Pusat, 12, Glitch, 3f);
            Hilang?.Invoke(this);
            Hilang = null;
            Destroy(gameObject);
        }

        private void Ganti(Keadaan k)
        {
            keadaan = k;
            waktu = 0f;
            tandaBahaya.enabled = k == Keadaan.Ancang;
        }

        private void Update()
        {
            float dt = Time.deltaTime;
            if (dt <= 0f) return;
            Vector2 kePemain = pemain.Posisi - posisi;
            float jarak = kePemain.magnitude;
            if (jarak > 48f && keadaan == Keadaan.Santai) return;
            waktu += dt;
            fase += dt;
            jedaSerang -= dt;
            kilat = Mathf.MoveTowards(kilat, 0f, dt * 6f);
            gepeng = Mathf.Lerp(gepeng, 0f, 1f - Mathf.Exp(-9f * dt));
            bool lihat = !pemain.Dikunci;

            switch (keadaan)
            {
                case Keadaan.Santai:
                    Santai(dt);
                    if (lihat && jarak < JarakSadar)
                    {
                        Ganti(Keadaan.Kejar);
                        jedaSerang = 0.8f;
                        gepeng = -0.25f;
                        Suara.Di(Bunyi(JenisSfx.LendirSadar, JenisSfx.NgengatSadar, JenisSfx.WekerSadar), Pusat);
                        TeksMelayang.Tampil(Pusat + Vector3.up * 0.8f, "!", UiKode.Merah, 1.6f);
                    }

                    break;
                case Keadaan.Kejar:
                    if (!lihat) laju = Vector2.Lerp(laju, Vector2.zero, dt * 5f);
                    else if (jarak > JarakSadar * 2f || Vector2.Distance(posisi, rumah) > 22f) Ganti(Keadaan.Santai);
                    else Kejar(dt, kePemain, jarak);
                    break;
                case Keadaan.Ancang: Ancang(dt, kePemain); break;
                case Keadaan.Serang: Serang(dt, jarak); break;
                case Keadaan.Pulihkan:
                    laju = Vector2.Lerp(laju, Vector2.zero, dt * 5f);
                    if (waktu > (jenis == JenisMakhluk.Weker ? 0.9f : 0.5f)) Ganti(Keadaan.Kejar);
                    break;
                case Keadaan.Pusing:
                    laju = Vector2.Lerp(laju, Vector2.zero, dt * 4f);
                    bintang.localPosition = new Vector3(0f, 1.35f + tinggi, 0f);
                    bintang.Rotate(0f, 200f * dt, 0f);
                    foreach (Transform b in bintang) b.rotation = Quaternion.identity;
                    if (waktu > LamaPusing && lihat)
                    {
                        nyawa = NyawaPenuh;
                        for (int i = 0; i < NyawaPenuh; i++) nyawaTitik[i].enabled = false;
                        bintang.gameObject.SetActive(false);
                        Ganti(Keadaan.Kejar);
                    }

                    break;
                case Keadaan.Sembuh:
                    if (waktu > 0.55f)
                    {
                        Hilang?.Invoke(this);
                        Destroy(gameObject);
                        return;
                    }

                    break;
            }

            Bergerak(dt);
            Gambar(kePemain);
        }

        private void Santai(float dt)
        {
            float a = Mathf.PerlinNoise(fase * 0.13f, rumah.x) * 12f;
            Vector2 arah = new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * 0.9f;
            Vector2 pulang = rumah - posisi;
            if (pulang.magnitude > 5f) arah = pulang.normalized * 1.6f;
            laju = Vector2.Lerp(laju, arah, dt * 2f);
            if (jenis == JenisMakhluk.Lendir) Lompat(1.1f, 2.6f);
        }

        private void Lompat(float tiap, float kuat)
        {
            if (tinggi > 0.01f || lajuTinggi > 0f) return;
            laju *= 0.86f;
            if (fase < tiap) return;
            fase = 0f;
            lajuTinggi = kuat;
            gepeng = -0.3f;
        }

        private void Kejar(float dt, Vector2 ke, float jarak)
        {
            Vector2 arah = ke / Mathf.Max(jarak, 0.01f);
            switch (jenis)
            {
                case JenisMakhluk.Lendir:
                    if (tinggi <= 0.01f) Lompat(0.5f, 3.4f);
                    else laju = Vector2.Lerp(laju, arah * 4.2f, dt * 6f);
                    if (jedaSerang <= 0f && jarak < 5.5f && tinggi <= 0.01f) MulaiAncang(arah);
                    break;
                case JenisMakhluk.Ngengat:
                    // Mengitari pemain pada jarak nyaman.
                    Vector2 samping = new Vector2(-arah.y, arah.x) * (Mathf.Sin(rumah.x) > 0f ? 1f : -1f);
                    laju = Vector2.Lerp(laju, (samping * 2.6f + arah * Mathf.Clamp((jarak - 6f) * 1.4f, -4f, 4f)), dt * 3f);
                    if (jedaSerang <= 0f && jarak < 10f) MulaiAncang(arah);
                    break;
                default:
                    laju = Vector2.Lerp(laju, arah * 2.6f, dt * 4f);
                    if (jedaSerang <= 0f && jarak < 7.5f) MulaiAncang(arah);
                    break;
            }
        }

        private void MulaiAncang(Vector2 arah)
        {
            if (Time.time < giliran && Time.time > giliran - JedaGiliran - 0.01f) return;
            giliran = Time.time + JedaGiliran;
            Ganti(Keadaan.Ancang);
            arahSerang = arah;
            tembakan = 0;
            if (jenis == JenisMakhluk.Weker) Suara.Di(JenisSfx.WekerDering, Pusat);
        }

        private float LamaAncang => jenis == JenisMakhluk.Weker ? 0.75f : 0.55f;

        // Setiap serangan memberi tanda lebih dulu, supaya menghindar terasa adil.
        private void Ancang(float dt, Vector2 ke)
        {
            float t = Mathf.Clamp01(waktu / LamaAncang);
            laju = Vector2.Lerp(laju, Vector2.zero, dt * 10f);
            if (t < 0.7f) arahSerang = ke.normalized;
            gepeng = Mathf.Lerp(0f, jenis == JenisMakhluk.Lendir ? 0.38f : 0.16f, t);
            Color c = Color.Lerp(new Color(1f, 0.8f, 0.3f, 0.2f), new Color(1f, 0.25f, 0.3f, 0.95f), t);
            tandaBahaya.color = c;
            float s = (jenis == JenisMakhluk.Lendir ? 3.6f : 2f) * Mathf.Lerp(0.3f, 1f, t) / AsetHD.Gambar("Efek/Cincin").bounds.size.x;
            tandaBahaya.transform.localScale = new Vector3(s, s, s);
            if (t < 1f) return;

            Ganti(Keadaan.Serang);
            gepeng = -0.35f;
            if (jenis == JenisMakhluk.Lendir)
            {
                // Lompatan balistik: jarak = laju x lama terbang.
                float lama = 2f * 7.2f / Gravitasi;
                laju = ke.magnitude > 0.1f ? ke / lama : Vector2.zero;
                lajuTinggi = 7.2f;
                Suara.Di(JenisSfx.LendirLompat, Pusat);
            }
            else if (jenis == JenisMakhluk.Weker) laju = arahSerang * 11.5f;
        }

        private const float Gravitasi = 21f;

        private void Serang(float dt, float jarak)
        {
            if (jenis == JenisMakhluk.Ngengat)
            {
                if (waktu > tembakan * 0.22f)
                {
                    tembakan++;
                    Vector3 dari = Pusat;
                    Vector3 arah = (pemain.Dada - dari).normalized;
                    arah = Quaternion.Euler(0f, (tembakan - 2) * 9f, 0f) * arah;
                    SihirView.Lepas(dari + arah * 0.4f, arah, true, Glitch, 8.5f);
                    Suara.Di(JenisSfx.NgengatTembak, dari);
                    laju -= AlatDunia.Datar(arah) * 1.4f;
                }

                if (tembakan < 3) return;
                jedaSerang = Random.Range(2f, 3f);
                Ganti(Keadaan.Pulihkan);
                return;
            }

            if (jenis == JenisMakhluk.Weker)
            {
                laju = arahSerang * 11.5f;
                Partikel.Debu(transform.position, 1, new Color(1f, 0.9f, 0.8f, 0.4f));
                if (jarak < 1.05f && Mathf.Abs(pemain.transform.position.y - transform.position.y) < 0.9f && pemain.Serang(transform.position, 10f)) waktu = 9f;
                if (waktu < 0.75f && !menabrak) return;
                if (menabrak)
                {
                    // Menabrak dinding: kesempatan bagus bagi pemain.
                    Kena(-new Vector3(arahSerang.x, 0f, arahSerang.y), Pusat);
                    if (keadaan == Keadaan.Pusing) return;
                    KameraDunia.Aktif?.Getar(0.12f);
                }

                jedaSerang = Random.Range(1.6f, 2.4f);
                Ganti(Keadaan.Pulihkan);
            }
        }

        private void Bergerak(float dt)
        {
            // Terpental dari petak padat; menabrak = tertahan dinding bingkai ini.
            menabrak = false;
            Vector2 baru = posisi + laju * dt;
            if (Padat(new Vector2(baru.x, posisi.y)))
            {
                laju.x *= -0.4f;
                baru.x = posisi.x;
                menabrak = true;
            }

            if (Padat(new Vector2(baru.x, baru.y)))
            {
                laju.y *= -0.4f;
                baru.y = posisi.y;
                menabrak = true;
            }

            posisi = baru;
            if (jenis == JenisMakhluk.Ngengat && keadaan != Keadaan.Pusing)
            {
                tinggi = Mathf.Lerp(tinggi, 1.05f + 0.22f * Mathf.Sin(fase * 3f), dt * 3f);
                lajuTinggi = 0f;
            }
            else if (tinggi > 0f || lajuTinggi > 0f)
            {
                lajuTinggi -= Gravitasi * dt;
                tinggi += lajuTinggi * dt;
                if (tinggi <= 0f) Mendarat();
            }

            transform.position = AlatDunia.D(posisi);
        }

        private void Mendarat()
        {
            tinggi = 0f;
            bool menyerang = keadaan == Keadaan.Serang && jenis == JenisMakhluk.Lendir;
            lajuTinggi = 0f;
            gepeng = menyerang ? 0.5f : 0.22f;
            Partikel.Debu(transform.position, menyerang ? 12 : 3, new Color(1f, 0.85f, 0.95f, 0.45f), menyerang ? 3f : 1.2f);
            if (!menyerang) return;
            Partikel.Gelombang(transform.position, Glitch, 2.3f, 0.4f);
            KameraDunia.Aktif?.Getar(0.13f);
            Suara.Di(JenisSfx.Benturan, transform.position, 0.9f);
            if (Vector2.Distance(pemain.Posisi, posisi) < 2f && !pemain.DiUdara) pemain.Serang(transform.position, 8f);
            laju = Vector2.zero;
            jedaSerang = Random.Range(1.4f, 2.2f);
            Ganti(Keadaan.Pulihkan);
        }

        private bool Padat(Vector2 p) => peta.PadatDi(Mathf.FloorToInt(p.x), Mathf.FloorToInt(p.y));

        // Menerjemahkan keadaan menjadi gerak tubuh: arah hadap, ancang-ancang, gepeng saat mendarat, dan larut saat pulih.
        private void Gambar(Vector2 kePemain)
        {
            float dt = Time.deltaTime;
            Vector2 arah = keadaan == Keadaan.Santai ? laju : keadaan == Keadaan.Serang ? arahSerang : kePemain;
            if (arah.sqrMagnitude > 0.04f && keadaan != Keadaan.Pusing && keadaan != Keadaan.Sembuh)
                hadap = Mathf.LerpAngle(hadap, Mathf.Atan2(arah.x, arah.y) * Mathf.Rad2Deg, 1f - Mathf.Exp(-(keadaan == Keadaan.Santai ? 3f : 11f) * dt));
            ancang = keadaan == Keadaan.Ancang ? Mathf.Clamp01(waktu / LamaAncang) * 0.8f : keadaan == Keadaan.Serang ? 1f : 0f;
            wujud.Laju = tinggi > 0.05f ? 0f : laju.magnitude;
            wujud.Serang = ancang;
            wujud.Pusing = keadaan == Keadaan.Pusing;

            float geser = keadaan == Keadaan.Ancang && jenis == JenisMakhluk.Weker ? Mathf.Sin(Time.time * 70f) * 0.05f : kilat * Mathf.Sin(Time.time * 90f) * 0.07f;
            Transform t = wujud.transform;
            float dasar = jenis == JenisMakhluk.Ngengat ? tinggi - 0.35f * Mathf.Clamp01(tinggi) : tinggi;
            t.localRotation = Quaternion.Euler(0f, hadap, 0f);
            t.localPosition = new Vector3(0f, dasar, 0f) + t.localRotation * new Vector3(geser, 0f, 0f);
            float sembuh = keadaan == Keadaan.Sembuh ? Mathf.Clamp01(waktu / 0.55f) : 0f;
            // Volume tetap: memendek berarti melebar.
            float tegak = Mathf.Max(0.3f, 1f - gepeng), lebar = 1f / Mathf.Sqrt(tegak);
            t.localScale = new Vector3(lebar, tegak * (1f + sembuh * 0.35f), lebar) * skala;
            wujud.Rupa.Kilat = kilat * 0.8f;
            wujud.Rupa.Larut = sembuh;
            if (keadaan == Keadaan.Pusing || Random.value > 0.06f) return;
            Partikel.Pancar(Pusat + Random.insideUnitSphere * 0.5f, Vector3.up * 0.6f, 0f, 0.5f, Random.value < 0.5f ? Glitch : UiKode.Cyan, "Serpih", 0.16f, -1f, float.NaN, 0f, 4f);
        }
    }
}
