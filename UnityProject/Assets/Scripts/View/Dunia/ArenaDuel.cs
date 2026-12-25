using System;
using System.Collections;
using TenseQuest.Model;
using UnityEngine;
using Random = UnityEngine.Random;

namespace TenseQuest.View
{
    // Panggung duel di pelataran altar: pemain di kiri, Time Wizard di kanan, langsung di dunia 3D.
    // Jawaban benar memainkan serangan pemain (pedang atau tongkat jam), jawaban keliru memainkan jurus khas boss (ArenaDuel.Jurus).
    internal partial class ArenaDuel : MonoBehaviour
    {
        public const float SkalaBoss = 1.3f;
        private static readonly int IdWarna = Shader.PropertyToID("_Warna");

        private PemainDuniaView pemain;
        private Tokoh3D boss;
        private Material[] bahanPerisai;
        private Transform[] perisai;
        private SpriteRenderer lingkaran;
        private Light cahaya;
        private Vector3 rumahBoss;
        private Vector3 rumahPemain;
        private Color warna;
        private int fase = 1;
        private int sisaPerisai = 2;
        private bool menyerang;
        private JenisSfx bunyiSerang;
        private Vector3 geserBoss;
        private Vector3 tempat;        // pusat melayang boss saat ini
        private Vector2 altar;
        private string dunia;
        private int hitungSerang, hitungJurus;
        private float tungguGaya = 3f;
        private Color warnaPedang = new Color(0.32f, 0.85f, 1.25f);

        public string NamaBoss { get; private set; }

        public Vector3 DadaBoss => boss.transform.position + new Vector3(0f, 1.05f * SkalaBoss, 0f);

        public static ArenaDuel Buat(Transform induk, Vector2 altar, PemainDuniaView pemain, Tokoh3D boss, Color warna, string idDunia)
        {
            var go = new GameObject("ArenaDuel");
            go.transform.SetParent(induk, false);
            var a = go.AddComponent<ArenaDuel>();
            a.pemain = pemain;
            a.boss = boss;
            a.warna = warna;
            a.altar = altar;
            a.dunia = idDunia;
            a.NamaBoss = NaskahSuara.NamaPembicara(RupaTokoh.Boss(idDunia));
            a.bunyiSerang = PemetaanSuara.SeranganBoss(idDunia);
            a.rumahBoss = PemainDuniaView.AtasTanah(altar + new Vector2(3f, -3.1f));
            Vector2 p = altar + new Vector2(-3f, -3.1f);
            pemain.Pindah(p);
            pemain.Hadap(p + Vector2.right);
            a.rumahPemain = pemain.transform.position;
            boss.transform.position = a.tempat = a.rumahBoss;
            pemain.TanganPenuh = true;
            pemain.Pakai(JenisSenjata.Pedang, false);
            boss.transform.rotation = Quaternion.LookRotation(a.rumahPemain - a.rumahBoss);
            boss.Tatap = pemain.Dada;
            boss.TepiLarut = new Color(warna.r, warna.g, warna.b, 1f) * 2f;
            boss.Gerak(GayaSiap, 1f, 0.4f);
            a.lingkaran = AlatDunia.Pendar(go.transform, "Efek/LingkaranSihir", a.rumahBoss + Vector3.up * 0.06f, warna, 5f, true);
            a.cahaya = AlatDunia.Lampu(go.transform, a.rumahBoss + new Vector3(0f, 2f, -1.5f), warna, 9f, 3f);
            a.perisai = new Transform[2];
            a.bahanPerisai = new Material[2];
            for (int i = 0; i < 2; i++)
            {
                GameObject b = AlatDunia.Bentuk(go.transform, PrimitiveType.Sphere, a.rumahPemain + Vector3.up, Vector3.one * (2.5f + i * 0.5f), "Perisai");
                a.bahanPerisai[i] = new Material(AsetHD.Bahan("Perisai"));
                b.GetComponent<Renderer>().sharedMaterial = a.bahanPerisai[i];
                a.perisai[i] = b.transform;
            }

            a.Kamera(false);
            return a;
        }

        // Saat menjawab, panggung berada di atas papan kata; saat adegan serangan, kamera turun dan mendekat.
        public void Kamera(bool adegan, float geser = 0f)
        {
            if (adegan) KameraDunia.Aktif.Fokus(altar + new Vector2(geser, -3.1f), 1.35f, 8.9f, 9f, geser * 5f);
            else KameraDunia.Aktif.Fokus(altar + new Vector2(0f, -3f), -0.35f, 12.2f, 15f);
        }

        private void OnDestroy()
        {
            if (pemain == null) return;
            pemain.TanganPenuh = false;
            if (pemain.Adegan) pemain.Adegan = false;
        }

        private const string GayaSiap = "Spell_Simple_Idle_Loop";

        // Kain dan rambut terdorong oleh ledakan.
        private static void Tiup(Tokoh3D t, Vector3 dorong)
        {
            if (t.Kain != null) t.Kain.Tiupan = dorong;
        }

        public void AturPerisai(int sisa) => sisaPerisai = sisa;

        private void Update()
        {
            if (boss != null) boss.Bicara = Suara.Pembicara == NamaBoss;
            float t = Time.unscaledTime, laju = fase >= 2 ? 3.2f : 1.9f;
            lingkaran.transform.localRotation = Quaternion.Euler(90f, 0f, t * 20f * fase);
            lingkaran.color = warna * (0.75f + 0.25f * Mathf.Sin(t * laju));
            if (boss != null && !menyerang)
            {
                // Boss tidak pernah diam: melayang pelan mengitari tempatnya, dan sesekali memamerkan sihir.
                var ayun = new Vector3(0.32f * Mathf.Sin(t * 0.7f), 0.24f + 0.13f * Mathf.Sin(t * laju), 0.28f * Mathf.Sin(t * 0.53f + 1f));
                boss.transform.position = Vector3.Lerp(boss.transform.position, tempat + geserBoss + ayun, 1f - Mathf.Exp(-9f * Time.unscaledDeltaTime));
                HadapkanBoss(6f);
                tungguGaya -= Time.unscaledDeltaTime;
                if (tungguGaya <= 0f && !boss.Bicara)
                {
                    tungguGaya = Random.Range(3.5f, 6f) / fase;
                    boss.Sekali(Random.value < 0.5f ? "Spell_Simple_Enter" : "Spell_Simple_Shoot", 0.9f, 0.2f);
                    Pamer();
                }
            }

            lingkaran.transform.position = PemainDuniaView.AtasTanah(AlatDunia.Datar(boss.transform.position)) + Vector3.up * 0.06f;
            cahaya.transform.position = boss.transform.position + new Vector3(0f, 2f, -1.5f);
            for (int i = 0; i < 2; i++)
            {
                // Perisai dilepas selama pemain melesat menyerang.
                perisai[i].gameObject.SetActive(i < sisaPerisai && !pemain.Adegan);
                bahanPerisai[i].SetColor(IdWarna, new Color(0.35f, 1.1f, 1.5f) * (0.6f + 0.15f * Mathf.Sin(t * 3f + i)));
            }

            if (fase >= 2 && Random.value < Time.unscaledDeltaTime * 18f)
            {
                Vector2 q = Random.insideUnitCircle * 5f;
                Partikel.Pancar(rumahBoss + new Vector3(q.x, 0.1f, q.y * 0.5f), Vector3.up * Random.Range(1f, 3f), 0f, 1f, warna, "Serpih", 0.3f);
            }
        }

        private void HadapkanBoss(float cepat)
        {
            Vector3 d = pemain.transform.position - boss.transform.position;
            d.y = 0f;
            if (d.sqrMagnitude > 0.01f) boss.transform.rotation = Quaternion.Slerp(boss.transform.rotation, Quaternion.LookRotation(d), 1f - Mathf.Exp(-cepat * Time.unscaledDeltaTime));
        }

        // Percik kecil di tangan boss saat menunggu jawaban.
        private void Pamer()
        {
            Vector3 p = boss.Tulang(HumanBodyBones.LeftHand).position;
            Partikel.Pancar(p, Vector3.zero, 0f, 0.35f, warna, "Pusar", 0.4f, 1.5f, float.NaN, 0f, 9f);
            for (int i = 0; i < 14; i++) Partikel.Pancar(p, Random.insideUnitSphere * 1.6f, -1f, 0.7f, warna, i % 2 == 0 ? "Pendar" : "Bintang", 0.3f);
        }

        private static WaitForSecondsRealtime Tunggu(float detik) => new WaitForSecondsRealtime(detik);

        // Boss lenyap menjadi percikan lalu muncul di tempat lain.
        private IEnumerator Berpindah(Vector3 ke, float lama = 0.2f)
        {
            Suara.Sfx(JenisSfx.BossLenyap);
            Vector3 dari = DadaBoss;
            Partikel.Pancar(dari, Vector3.zero, 0f, 0.3f, warna, "Pusar", 2.6f, 0.4f, float.NaN, 0f, 12f);
            for (int i = 0; i < 26; i++) Partikel.Pancar(dari + Random.insideUnitSphere * 0.9f, (ke - rumahBoss) * 0.8f + Random.insideUnitSphere * 2f, 0f, 0.5f, warna, i % 2 == 0 ? "Goresan" : "Pendar", 0.4f);
            for (float u = 0f; u < 1f; u += Time.unscaledDeltaTime / lama)
            {
                boss.Larut = u;
                yield return null;
            }

            tempat = ke;
            boss.transform.position = ke + Vector3.up * 0.24f;
            HadapkanBoss(1000f);
            Partikel.Pancar(DadaBoss, Vector3.zero, 0f, 0.3f, warna, "Pusar", 0.5f, 2.8f, float.NaN, 0f, -12f);
            Partikel.Gelombang(ke, warna, 1.8f, 0.4f);
            for (float u = 1f; u > 0f; u -= Time.unscaledDeltaTime / lama)
            {
                boss.Larut = u;
                yield return null;
            }

            boss.Larut = 0f;
        }

        private Vector3 TempatBaru()
        {
            Vector2[] pilihan = { new Vector2(3f, -3.1f), new Vector2(2.4f, -2.6f), new Vector2(2.5f, -3.9f), new Vector2(3.5f, -3.8f) };
            Vector3 p = tempat;
            for (int i = 0; i < 6 && (p - tempat).sqrMagnitude < 0.3f; i++) p = PemainDuniaView.AtasTanah(altar + pilihan[Random.Range(0, pilihan.Length)]);
            return p + Vector3.up * (fase >= 2 ? Random.Range(0.1f, 0.55f) : 0f);
        }

        // Bola sihir terbang melengkung (parabola) dengan ekor cahaya.
        private IEnumerator Terbang(Vector3 dari, Vector3 ke, float lama, Func<int, Color> rona, float besar, Vector3 busur)
        {
            SpriteRenderer inti = AlatDunia.Pendar(transform, "Efek/Bintang", dari, Color.white, besar);
            SpriteRenderer kabut = AlatDunia.Pendar(transform, "Efek/Pendar", dari, rona(0), besar * 2.4f);
            Light l = AlatDunia.Lampu(transform, dari, rona(0), 8f, 4f);
            int n = 0;
            Vector3 tadi = dari;
            for (float u = 0f; u < 1f; u += Time.unscaledDeltaTime / lama)
            {
                Vector3 p = Vector3.Lerp(dari, ke, u * u * (2f - u)) + busur * (4f * u * (1f - u));
                inti.transform.position = kabut.transform.position = l.transform.position = p;
                inti.transform.Rotate(0f, 0f, 900f * Time.unscaledDeltaTime);
                Partikel.Pancar(p, (p - tadi).normalized * 2f, 0f, 0.24f, rona(n), "Goresan", besar * 1.5f, 0.2f);
                tadi = p;
                for (int i = 0; i < 3; i++) Partikel.Pancar(p + Random.insideUnitSphere * 0.15f, Random.insideUnitSphere * 1.2f, 0.8f, 0.5f, rona(n++), i % 2 == 0 ? "Pendar" : "Bintang", 0.45f);
                yield return null;
            }

            Destroy(inti.gameObject);
            Destroy(kabut.gameObject);
            Destroy(l.gameObject);
        }

        // Memindahkan pemain sepanjang lintasan lengkung sambil meninggalkan bayangan.
        private IEnumerator Melesat(Vector3 ke, float lama, float lompat)
        {
            Vector3 dari = pemain.transform.position;
            int n = 0;
            for (float u = 0f; u < 1f; u += Time.unscaledDeltaTime / lama)
            {
                float m = u * u * (3f - 2f * u);
                pemain.Letakkan(Vector3.Lerp(dari, ke, m) + Vector3.up * (4f * lompat * u * (1f - u)));
                if (n++ % 2 == 0) BayangTokoh.Tinggalkan(pemain.Tokoh, warnaPedang);
                Partikel.Pancar(pemain.Dada + Random.insideUnitSphere * 0.5f, (dari - ke).normalized * 4f, 0f, 0.25f, warnaPedang, "Goresan", 0.45f, 0.1f);
                yield return null;
            }

            pemain.Letakkan(ke);
        }

        // Boss terkena: gerakan, kilatan, percikan, dan hentakan kamera.
        private void BossKena(Vector3 arah, Color c, float besar, bool keras)
        {
            Vector3 p = DadaBoss - arah * 0.35f + Random.insideUnitSphere * 0.2f;
            EfekTempur.Kena(p, arah, c, besar);
            Partikel.Ledak(p, keras ? 40 : 14, c, keras ? 7f : 4.5f, 7f, 1f);
            boss.Sekali(keras ? "Hit_Head" : "Hit_Chest", keras ? 1.1f : 1.7f, 0.04f);
            boss.AturEkspresi(Ekspresi.Kaget, 0.9f);
            Tiup(boss, arah * 55f + Vector3.up * 18f);
            kilatBoss = 1f;
            geserBoss = arah * (keras ? 0.8f : 0.22f);
            KameraDunia.Aktif.Getar(keras ? 0.3f : 0.12f);
            KameraDunia.Aktif.Hentak(arah * (keras ? 4f : 1.6f));
            Jeda.Henti(keras ? 0.09f : 0.045f);
        }

        private float kilatBoss;

        private void LateUpdate()
        {
            float dt = Time.unscaledDeltaTime;
            kilatBoss = Mathf.MoveTowards(kilatBoss, 0f, dt * 5f);
            if (kilatBoss > 0f || boss.gameObject.activeSelf) boss.Kilat = Mathf.Max(kilatBoss * kilatBoss * 0.8f, kilatFase);
            geserBoss *= Mathf.Exp(-5f * dt);
            cahaya.intensity = 2.5f + fase + 6f * kilatBoss;
        }

        private float kilatFase;

        public IEnumerator SerangBoss(int tingkat, string jejak)
        {
            Kamera(true, 0.5f);
            hitungSerang++;
            yield return Tunggu(0.22f);
            pemain.Adegan = true;
            bool pedang = hitungSerang % 2 == 1;
            // Combo tinggi memakai kedua senjata sekaligus.
            if (!pedang || tingkat >= 2) yield return SeranganTongkat(tingkat, jejak, pedang);
            if (pedang) yield return SeranganPedang(tingkat);
            pemain.Letakkan(rumahPemain);
            pemain.Adegan = false;
            Suara.Sfx(PemetaanSuara.SfxMantraKena(tingkat));
            yield return Tunggu(0.28f);
            StartCoroutine(Berpindah(TempatBaru()));
            Kamera(false);
        }

        private IEnumerator SeranganPedang(int tingkat)
        {
            Vector3 d = boss.transform.position - rumahPemain;
            d.y = 0f;
            d.Normalize();
            Vector3 depan = PemainDuniaView.AtasTanah(AlatDunia.Datar(boss.transform.position - d * 1.55f));
            pemain.Pakai(JenisSenjata.Pedang);
            pemain.HadapSegera(boss.transform.position);
            LingkaranJam.Buat(transform, rumahPemain, 1.2f, warnaPedang).Sisa = 0.35f;
            Suara.Sfx(JenisSfx.TebasKuat);
            pemain.Peragakan("Sprint_Loop", 1.6f);
            yield return Melesat(depan, 0.2f, 0f);
            int n = 2 + Mathf.Min(1, tingkat);
            for (int i = 0; i < n; i++)
            {
                bool akhir = i == n - 1;
                int k = akhir ? 2 : i % 2;
                pemain.HadapSegera(boss.transform.position);
                pemain.PeragakanAyun(JenisSenjata.Pedang, k, DadaBoss);
                yield return Tunggu(akhir ? 0.17f : 0.12f);
                if (akhir) EfekTempur.Tusuk(pemain.Dada + d * 0.4f, d, 4.2f, warnaPedang);
                else EfekTempur.Sabit(pemain.Dada, d, i % 2 == 0 ? 34f : -30f, i % 2 == 0, 2.3f, warnaPedang);
                Suara.Sfx(JenisSfx.PedangKena);
                BossKena(d, warnaPedang, akhir ? 1.5f + 0.2f * tingkat : 1f, akhir);
                if (akhir) EfekTempur.Retak(PemainDuniaView.AtasTanah(AlatDunia.Datar(boss.transform.position)), 1.3f, warnaPedang);
                yield return Tunggu(akhir ? 0.2f : 0.11f);
            }

            pemain.Peragakan("Jump_Loop", 1f);
            yield return Melesat(rumahPemain, 0.34f, 1.3f);
            pemain.Peragakan("Jump_Land", 1.7f, 0.6f);
            Partikel.Debu(rumahPemain, 14, new Color(1f, 0.97f, 0.9f, 0.55f), 2f);
        }

        private IEnumerator SeranganTongkat(int tingkat, string jejak, bool pembuka)
        {
            Color c = JejakMantra.Warna(jejak, 0);
            pemain.Pakai(JenisSenjata.Tongkat);
            pemain.HadapSegera(boss.transform.position);
            LingkaranJam l = LingkaranJam.Buat(transform, rumahPemain, 1.6f, UiKode.Emas);
            l.Laju = 2.5f;
            l.Sisa = pembuka ? 0.6f : 1.3f;
            int n = pembuka ? 1 : 2;
            for (int i = 0; i < n; i++)
            {
                pemain.PeragakanAyun(JenisSenjata.Tongkat, i, DadaBoss);
                yield return Tunggu(0.16f);
                Suara.Sfx(JenisSfx.MantraCast);
                Vector3 ujung = pemain.Pegangan.Ujung;
                Partikel.Pancar(ujung, Vector3.zero, 0f, 0.16f, c, "Semburan", 1.3f, 2f);
                var busur = new Vector3(0f, i == 0 ? 0.9f : 0.3f, i == 0 ? -0.7f : 0.9f);
                yield return Terbang(ujung, DadaBoss, 0.26f, j => JejakMantra.Warna(jejak, j), 0.8f, busur);
                BossKena(ArahKeBoss, c, 1f, false);
            }

            if (pembuka) yield break;
            pemain.PeragakanAyun(JenisSenjata.Tongkat, 2, DadaBoss);
            Suara.Sfx(JenisSfx.IsiDaya);
            for (float u = 0f; u < 1f; u += Time.unscaledDeltaTime / 0.24f)
            {
                l.Isi = u;
                Vector3 o = pemain.Dada + Random.onUnitSphere * 1.6f;
                Partikel.Pancar(o, (pemain.Dada + ArahKeBoss * 0.7f - o) * 4f, 0f, 0.24f, UiKode.Emas, "Goresan", 0.5f, 0.1f);
                yield return null;
            }

            Vector3 dari = pemain.Dada + ArahKeBoss * 0.7f;
            KameraDunia.Aktif.Sorot(6f, 0.4f);
            Suara.Sfx(JenisSfx.LaserTembak);
            EfekTempur.Sinar(dari, DadaBoss + ArahKeBoss * 0.8f, 0.8f + 0.25f * tingkat, UiKode.Emas, 0.45f);
            EfekTempur.Cincin(dari + ArahKeBoss * 0.5f, ArahKeBoss, 0.8f, UiKode.Emas, 0.3f);
            yield return Tunggu(0.08f);
            Suara.Sfx(JenisSfx.LedakDaya);
            BossKena(ArahKeBoss, UiKode.Emas, 1.5f + 0.2f * tingkat, true);
            Partikel.Gelombang(tempat, UiKode.Emas, 3.4f + tingkat);
            yield return Tunggu(0.36f);
        }

        private Vector3 ArahKeBoss => (DadaBoss - pemain.Dada).normalized;

        public GameObject PanggilOliver()
        {
            Vector3 p = rumahPemain + new Vector3(-1.7f, 0f, 0.3f);
            Tokoh3D o = Tokoh3D.Buat(transform, "Tokoh/Oliver", p);
            o.transform.rotation = Quaternion.LookRotation(rumahBoss - rumahPemain);
            o.Tatap = DadaBoss;
            o.Gerak("Idle_Talking_Loop", 1f, 0f);
            o.Bicara = true;
            Suara.Sfx(JenisSfx.OliverSelamat);
            Partikel.Pusaran(p, 30, UiKode.Emas);
            AturPerisai(2);
            return o.gameObject;
        }

        public IEnumerator FaseBaru(int f)
        {
            fase = f;
            menyerang = true;
            Kamera(true, 0.9f);
            boss.AturEkspresi(Ekspresi.Marah);
            boss.Sekali("Spell_Simple_Enter", 0.7f, 0.15f);
            Suara.Sfx(JenisSfx.BossGeram);
            LingkaranJam l = LingkaranJam.Buat(transform, tempat, 3f, warna);
            l.Laju = 3f;
            Vector3 a = boss.transform.position;
            float kilat = 0f;
            for (float u = 0f; u < 1.5f; u += Time.unscaledDeltaTime)
            {
                boss.transform.position = Vector3.Lerp(a, tempat + Vector3.up * 1.1f, Mathf.SmoothStep(0f, 1f, u * 1.3f));
                KameraDunia.Aktif.Getar(0.10f);
                kilatFase = 0.25f + 0.25f * Mathf.Sin(u * 30f);
                l.Isi = u / 1.5f;
                Tiup(boss, new Vector3(Mathf.Sin(u * 9f) * 20f, 34f, 0f));
                kilat -= Time.unscaledDeltaTime;
                if (kilat <= 0f)
                {
                    kilat = 0.22f;
                    float s = Random.value * 6.28f;
                    EfekTempur.Petir(tempat + new Vector3(Mathf.Cos(s) * 2.2f, 0f, Mathf.Sin(s) * 1.6f), 5f, warna);
                }

                yield return null;
            }

            kilatFase = 0f;
            l.Padam = true;
            Suara.Sfx(JenisSfx.LedakDaya);
            EfekTempur.LedakanWaktu(tempat, 5.5f, warna);
            KameraDunia.Aktif.Getar(0.35f);
            pemain.Tokoh.Sekali("Hit_Chest", 1f, 0.05f);
            Tiup(pemain.Tokoh, new Vector3(-60f, 16f, 0f));
            yield return Tunggu(0.5f);
            menyerang = false;
            Kamera(false);
        }

        // ucapan = dipanggil saat boss menyerah dan mulai bicara; sihirnya baru luruh setelah kalimatnya selesai.
        public IEnumerator Kalahkan(Action ucapan)
        {
            menyerang = true;
            Kamera(true, 0.8f);
            boss.AturEkspresi(Ekspresi.Kaget);
            tempat = rumahBoss;
            Vector3 awal = boss.transform.position;
            for (float u = 0f; u < 1f; u += Time.unscaledDeltaTime * 4f)
            {
                boss.transform.position = Vector3.Lerp(awal, rumahBoss + Vector3.up * 0.3f, u);
                yield return null;
            }

            // Serangan penutup: pemain melesat bolak-balik menembus boss, lalu satu tebasan lambat.
            pemain.Adegan = true;
            pemain.Pakai(JenisSenjata.Pedang);
            Vector3[] titik = { new Vector3(1.9f, 0f, -0.5f), new Vector3(-1.7f, 0f, 0.7f), new Vector3(1.6f, 0f, 0.9f), new Vector3(-1.9f, 0f, -0.6f) };
            for (int i = 0; i < titik.Length; i++)
            {
                Vector3 sisi = rumahBoss + titik[i];
                pemain.HadapSegera(sisi);
                pemain.PeragakanAyun(JenisSenjata.Pedang, i % 2, DadaBoss);
                yield return Melesat(sisi, 0.11f, 0.15f);
                Vector3 d = (DadaBoss - pemain.Dada).normalized;
                EfekTempur.Sabit(DadaBoss - Vector3.forward * 0.6f, Vector3.forward, Random.Range(-80f, 80f), i % 2 == 0, 2.1f, i % 2 == 0 ? warnaPedang : UiKode.Emas);
                Suara.Sfx(JenisSfx.PedangKena);
                BossKena(d, i % 2 == 0 ? warnaPedang : UiKode.Emas, 1.2f, false);
                yield return Tunggu(0.07f);
            }

            Vector3 depan = rumahBoss + new Vector3(-1.7f, 0f, -0.3f);
            pemain.HadapSegera(rumahBoss);
            Suara.Sfx(JenisSfx.IsiDaya);
            LingkaranJam.Buat(transform, rumahBoss, 2.6f, UiKode.Emas).Sisa = 0.9f;
            yield return Melesat(depan, 0.14f, 0f);
            pemain.HadapSegera(rumahBoss);
            pemain.PeragakanAyun(JenisSenjata.Pedang, 2, DadaBoss);
            yield return Tunggu(0.16f);
            Suara.Sfx(JenisSfx.LedakDaya);
            Suara.Sfx(JenisSfx.TebasKuat);
            EfekTempur.Tusuk(pemain.Dada, ArahKeBoss, 5f, UiKode.Emas);
            BossKena(ArahKeBoss, UiKode.Emas, 2f, true);
            EfekTempur.LedakanWaktu(rumahBoss, 4.6f, UiKode.Emas);
            KameraDunia.Aktif.Sorot(13f, 1f);
            KameraDunia.Aktif.Getar(0.45f);
            Jeda.Lambat(0.14f, 0.85f);
            yield return Tunggu(1.05f);
            pemain.Peragakan("Jump_Loop", 1f);
            yield return Melesat(rumahPemain, 0.36f, 1.2f);
            pemain.HadapSegera(rumahBoss);
            pemain.Adegan = false;
            pemain.TanganPenuh = false;
            for (float u = 0f; u < 1f; u += Time.unscaledDeltaTime * 3f)
            {
                boss.transform.position = Vector3.Lerp(boss.transform.position, rumahBoss, u);
                yield return null;
            }

            boss.HentikanSekali();
            boss.AturEkspresi(Ekspresi.Biasa);
            boss.Gerak("Idle_Talking_Loop", 0.8f, 0.4f);
            yield return new WaitForSecondsRealtime(0.4f);
            ucapan?.Invoke();
            yield return new WaitForSecondsRealtime(2.2f);
            for (float t = 0f; t < 6f && Suara.Pembicara == NamaBoss; t += Time.unscaledDeltaTime) yield return null;
            yield return new WaitForSecondsRealtime(0.3f);
            for (float u = 0f; u < 1f; u += Time.unscaledDeltaTime * 0.8f)
            {
                boss.Larut = u;
                Partikel.Pancar(rumahBoss + new Vector3(Random.Range(-0.8f, 0.8f), Random.Range(0.2f, 2.6f), 0f), new Vector3(0f, 2f, 0f), -1f, 1.2f, warna, "Bintang", 0.4f);
                yield return null;
            }

            boss.gameObject.SetActive(false);
            lingkaran.enabled = false;
            Suara.Sfx(JenisSfx.Menang);
            pemain.AturPose("Sorak");
            KameraDunia.Aktif.Fokus(altar + new Vector2(0f, -3f), 0.6f, 11.4f, 12f);
            GameObject kristal = AlatDunia.Kristal(transform, DadaBoss, warna, 1f, "Objek/Kristal");
            AlatDunia.Pendar(kristal.transform, "Efek/Pendar", Vector3.zero, warna, 4f);
            AlatDunia.Lampu(kristal.transform, new Vector3(0f, 0f, -0.8f), warna, 12f, 6f);
            Vector3 dari = DadaBoss, ke = rumahPemain + new Vector3(3.6f, 3.1f, 0f);
            for (float u = 0f; u < 1f; u += Time.unscaledDeltaTime * 0.9f)
            {
                kristal.transform.position = Vector3.Lerp(dari, ke, u) + new Vector3(0f, 2.4f * u * (1f - u) * 2f, 0f);
                Partikel.Pancar(kristal.transform.position, Random.insideUnitSphere * 0.5f, 0.5f, 0.8f, warna, "Bintang", 0.35f);
                yield return null;
            }

            Suara.Sfx(JenisSfx.KristalDidapat);
            Partikel.Ledak(ke, 90, warna, 8f, 4f, 1.6f);
            for (int i = 0; i < 4; i++) Partikel.Gelombang(AlatDunia.D(AlatDunia.Datar(ke), 0.1f), warna, 6f + i * 5f, 0.8f + i * 0.4f);
        }
    }
}
