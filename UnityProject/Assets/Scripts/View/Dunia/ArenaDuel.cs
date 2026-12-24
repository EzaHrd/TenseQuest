using System;
using System.Collections;
using TenseQuest.Model;
using UnityEngine;
using Random = UnityEngine.Random;

namespace TenseQuest.View
{
    // Panggung duel di pelataran altar: pemain di kiri, Time Wizard di kanan, langsung di dunia 3D.
    internal class ArenaDuel : MonoBehaviour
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
            a.NamaBoss = NaskahSuara.NamaPembicara(RupaTokoh.Boss(idDunia));
            a.bunyiSerang = PemetaanSuara.SeranganBoss(idDunia);
            a.rumahBoss = PemainDuniaView.AtasTanah(altar + new Vector2(3f, -3.1f));
            Vector2 p = altar + new Vector2(-3f, -3.1f);
            pemain.Pindah(p);
            pemain.Hadap(p + Vector2.right);
            a.rumahPemain = pemain.transform.position;
            boss.transform.position = a.rumahBoss;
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

            KameraDunia.Aktif.Fokus(altar + new Vector2(0f, -3f), -0.35f, 12.2f, 15f);
            return a;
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
            if (boss != null && !menyerang) boss.transform.position = rumahBoss + geserBoss + new Vector3(0f, 0.22f + 0.12f * Mathf.Sin(t * laju), 0f);
            for (int i = 0; i < 2; i++)
            {
                perisai[i].gameObject.SetActive(i < sisaPerisai);
                bahanPerisai[i].SetColor(IdWarna, new Color(0.35f, 1.1f, 1.5f) * (0.6f + 0.15f * Mathf.Sin(t * 3f + i)));
            }

            if (fase >= 2 && Random.value < Time.unscaledDeltaTime * 18f)
            {
                Vector2 q = Random.insideUnitCircle * 5f;
                Partikel.Pancar(rumahBoss + new Vector3(q.x, 0.1f, q.y * 0.5f), Vector3.up * Random.Range(1f, 3f), 0f, 1f, warna, "Serpih", 0.3f);
            }
        }

        // Bola sihir terbang melengkung (parabola) dengan ekor cahaya.
        private IEnumerator Terbang(Vector3 dari, Vector3 ke, float lama, Func<int, Color> rona, float besar, float busur)
        {
            SpriteRenderer inti = AlatDunia.Pendar(transform, "Efek/Bintang", dari, Color.white, besar);
            SpriteRenderer kabut = AlatDunia.Pendar(transform, "Efek/Pendar", dari, rona(0), besar * 2.4f);
            Light l = AlatDunia.Lampu(transform, dari, rona(0), 8f, 5f);
            int n = 0;
            for (float u = 0f; u < 1f; u += Time.unscaledDeltaTime / lama)
            {
                Vector3 p = Vector3.Lerp(dari, ke, u * u * (2f - u)) + new Vector3(0f, 4f * busur * u * (1f - u), 0f);
                inti.transform.position = kabut.transform.position = l.transform.position = p;
                inti.transform.Rotate(0f, 0f, 900f * Time.unscaledDeltaTime);
                for (int i = 0; i < 4; i++) Partikel.Pancar(p + Random.insideUnitSphere * 0.15f, Random.insideUnitSphere * 1.2f, 0.8f, 0.55f, rona(n++), i % 2 == 0 ? "Pendar" : "Bintang", 0.5f);
                yield return null;
            }

            Destroy(inti.gameObject);
            Destroy(kabut.gameObject);
            Destroy(l.gameObject);
        }

        public IEnumerator SerangBoss(int tingkat, string jejak)
        {
            pemain.Sihir(DadaBoss);
            pemain.AturPose("Samping_Sihir");
            Suara.Sfx(JenisSfx.MantraCast);
            Partikel.Pusaran(rumahPemain, 16, JejakMantra.Warna(jejak, 0));
            yield return new WaitForSecondsRealtime(0.18f);
            yield return Terbang(pemain.Dada + new Vector3(0.6f, 0.2f, 0f), DadaBoss, 0.42f, i => JejakMantra.Warna(jejak, i), 0.9f + tingkat * 0.25f, 0.9f);
            pemain.AturPose(null);
            Suara.Sfx(PemetaanSuara.SfxMantraKena(tingkat));
            Partikel.Ledak(DadaBoss, 46 + tingkat * 18, JejakMantra.Warna(jejak, 0), 7f, 7f, 1.1f);
            Partikel.Gelombang(rumahBoss, JejakMantra.Warna(jejak, 0), 4f + tingkat);
            KameraDunia.Aktif.Getar(0.22f + tingkat * 0.08f);
            KameraDunia.Aktif.Hentak(new Vector3(3f, 0f, 0f));
            boss.Sekali(tingkat >= 2 ? "Hit_Head" : "Hit_Chest", 1.1f, 0.05f);
            boss.AturEkspresi(Ekspresi.Kaget, 0.9f);
            Tiup(boss, new Vector3(60f, 18f, 0f));
            Jeda.Henti(0.07f);
            for (float t = 0f; t < 1f; t += Time.unscaledDeltaTime * 2.6f)
            {
                boss.Kilat = Mathf.Clamp01(1f - t * 2.2f);
                geserBoss = new Vector3(0.7f * Mathf.Exp(-3f * t) * Mathf.Cos(t * 16f), 0f, 0f);
                cahaya.intensity = 3f + 6f * (1f - t);
                yield return null;
            }

            boss.Kilat = 0f;
            geserBoss = Vector3.zero;
        }

        public IEnumerator SerangPemain(int sisa)
        {
            menyerang = true;
            Suara.HentiUcap();
            Suara.Sfx(bunyiSerang);
            boss.AturEkspresi(Ekspresi.Marah, 2.4f);
            boss.Sekali("Spell_Simple_Enter", 1.4f, 0.1f);
            for (float t = 0f; t < 1f; t += Time.unscaledDeltaTime * 3f)
            {
                boss.transform.position = rumahBoss + new Vector3(0.5f * Mathf.Sin(t * Mathf.PI), 0.3f + 0.8f * Mathf.Sin(t * Mathf.PI / 2f), 0f);
                Partikel.Pancar(DadaBoss + Random.onUnitSphere * 1.6f, Vector3.zero, 0f, 0.3f, warna, "Pendar", 0.6f);
                Tiup(boss, new Vector3(0f, 26f, 0f));
                yield return null;
            }

            boss.Sekali("Spell_Simple_Shoot", 1.2f, 0.05f);
            yield return Terbang(DadaBoss + new Vector3(-0.8f, 0.4f, 0f), pemain.Dada + new Vector3(0.9f, 0f, 0f), 0.5f, i => i % 3 == 0 ? Color.white : warna, 1.2f, 0.4f);
            Suara.Sfx(JenisSfx.PerisaiRetak);
            Partikel.Ledak(pemain.Dada, 40, UiKode.Cyan, 6f, 6f, 0.9f, "Serpih", 0.4f);
            Partikel.Gelombang(rumahPemain, warna, 3.4f);
            KameraDunia.Aktif.Getar(0.35f);
            KameraDunia.Aktif.Hentak(new Vector3(-4f, 0f, 0f));
            Jeda.Henti(0.08f);
            AturPerisai(sisa);
            pemain.AturPose("Terpental");
            Tiup(pemain.Tokoh, new Vector3(-55f, 14f, 0f));
            yield return new WaitForSecondsRealtime(0.45f);
            pemain.AturPose(null);
            pemain.Hadap(AlatDunia.Datar(rumahBoss));
            boss.Gerak(GayaSiap, 1f, 0.3f);
            menyerang = false;
        }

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
            boss.AturEkspresi(Ekspresi.Marah);
            boss.Sekali("Spell_Simple_Enter", 0.9f, 0.15f);
            Suara.Sfx(JenisSfx.BossGeram);
            for (float u = 0f; u < 1.5f; u += Time.unscaledDeltaTime)
            {
                KameraDunia.Aktif.Getar(0.12f);
                boss.Kilat = 0.4f + 0.4f * Mathf.Sin(u * 30f);
                Tiup(boss, new Vector3(Mathf.Sin(u * 9f) * 20f, 34f, 0f));
                cahaya.intensity = 6f + 3f * Mathf.Sin(u * 24f);
                if (Random.value < 0.35f) Partikel.Ledak(rumahBoss + new Vector3(Random.Range(-1f, 1f), Random.Range(0.3f, 2.6f), 0f), 6, warna);
                yield return null;
            }

            Partikel.Gelombang(rumahBoss, warna, 8f, 0.9f);
            boss.Kilat = 0f;
            cahaya.intensity = 3f + fase;
        }

        // ucapan = dipanggil saat boss menyerah dan mulai bicara; sihirnya baru luruh setelah kalimatnya selesai.
        public IEnumerator Kalahkan(Action ucapan)
        {
            menyerang = true;
            boss.AturEkspresi(Ekspresi.Kaget);
            for (int i = 0; i < 7; i++)
            {
                Partikel.Ledak(rumahBoss + new Vector3(Random.Range(-0.9f, 0.9f), Random.Range(0.4f, 2.6f), -0.1f), 22, i % 2 == 0 ? warna : Color.white, 6f);
                Suara.Sfx(JenisSfx.BossHit);
                KameraDunia.Aktif.Getar(0.2f);
                boss.Kilat = i % 2;
                boss.Sekali(i % 2 == 0 ? "Hit_Chest" : "Hit_Head", 1.6f, 0.04f, 0.6f);
                Tiup(boss, new Vector3(i % 2 == 0 ? 60f : -40f, 20f, 0f));
                yield return new WaitForSecondsRealtime(0.16f);
            }

            boss.Kilat = 0f;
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
