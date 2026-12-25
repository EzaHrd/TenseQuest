using System.Collections.Generic;
using TenseQuest.Model;
using UnityEngine;

namespace TenseQuest.View
{
    // Apa pun yang bisa ditembak: makhluk glitch, balon kata, sasaran ketapel.
    internal abstract class Sasaran : MonoBehaviour
    {
        public static readonly List<Sasaran> Semua = new List<Sasaran>();

        public virtual Vector3 Pusat => transform.position + Vector3.up * 0.6f;
        public virtual float Jari => 0.75f;
        public virtual bool Bisa => isActiveAndEnabled;
        public abstract void Kena(Vector3 arah, Vector3 titik);

        // kuat: 1 = sihir biasa, 2 ke atas = pedang, tusukan, dan jurus.
        public virtual void KenaKuat(Vector3 arah, Vector3 titik, int kuat) => Kena(arah, titik);

        protected virtual void OnEnable() => Semua.Add(this);
        protected virtual void OnDisable() => Semua.Remove(this);

        // Sasaran terbaik di dalam kerucut: jarak dekat dan sudut kecil lebih diutamakan.
        public static Sasaran Cari(Vector3 dari, Vector3 arah, float jauh, float sudut)
        {
            Sasaran hasil = null;
            float nilai = float.MaxValue;
            foreach (Sasaran s in Semua)
            {
                if (!s.Bisa) continue;
                Vector3 d = s.Pusat - dari;
                float j = d.magnitude, a = Vector3.Angle(new Vector3(d.x, 0f, d.z), new Vector3(arah.x, 0f, arah.z));
                if (j > jauh || a > sudut) continue;
                float n = j + a * 0.12f;
                if (n >= nilai) continue;
                nilai = n;
                hasil = s;
            }

            return hasil;
        }
    }

    // Semua peluru sihir di dunia, milik pemain maupun makhluk. Geraknya lurus dengan belokan halus ke sasaran.
    internal class SihirView : MonoBehaviour
    {
        private class Peluru
        {
            public Transform T;
            public SpriteRenderer Inti;
            public SpriteRenderer Cincin;
            public Light Cahaya;
            public Vector3 Arah;
            public float Laju;
            public float Sisa;
            public bool Lawan;
            public Sasaran Kunci;
            public string Jejak;
            public Color Warna;
            public int N;
            public int Kuat;
        }

        private static SihirView aktif;
        private readonly List<Peluru> semua = new List<Peluru>();
        private PemainDuniaView pemain;

        public static void Buat(Transform induk, PemainDuniaView pemain)
        {
            var go = new GameObject("Sihir");
            go.transform.SetParent(induk, false);
            aktif = go.AddComponent<SihirView>();
            aktif.pemain = pemain;
        }

        public static void Lepas(Vector3 dari, Vector3 arah, bool lawan, Color warna, float laju = 21f, string jejak = null, int kuat = 1)
        {
            if (aktif == null) return;
            Peluru p = aktif.semua.Find(x => x.Sisa <= 0f) ?? aktif.Baru();
            p.T.gameObject.SetActive(true);
            p.T.position = dari;
            p.Arah = arah.normalized;
            p.Laju = laju;
            p.Sisa = lawan ? 2.6f : 0.95f;
            p.Lawan = lawan;
            p.Kuat = kuat;
            p.T.localScale = Vector3.one * (kuat > 1 ? 1.9f : 1f);
            p.Jejak = jejak;
            p.Warna = warna;
            p.Kunci = lawan ? null : Sasaran.Cari(dari, arah, 18f, 12f);
            p.Inti.color = Color.Lerp(warna, Color.white, 0.55f);
            p.Cincin.color = warna;
            p.Cahaya.color = warna;
            if (!lawan)
            {
                Partikel.Gelombang(dari, warna, 0.5f, 0.2f);
                for (int i = 0; i < 6; i++) Partikel.Pancar(dari, arah * 5f + Random.insideUnitSphere * 2.5f, 0f, 0.25f, warna, "Pendar", 0.3f);
            }
        }

        private Peluru Baru()
        {
            var go = new GameObject("Peluru");
            go.transform.SetParent(transform, false);
            var p = new Peluru { T = go.transform };
            p.Cincin = AlatDunia.Pendar(go.transform, "Efek/Pendar", Vector3.zero, Color.white, 1.5f);
            p.Inti = AlatDunia.Pendar(go.transform, "Efek/Bintang", new Vector3(0f, 0f, -0.02f), Color.white, 0.75f);
            p.Cahaya = AlatDunia.Lampu(go.transform, Vector3.zero, Color.white, 5f, 2.6f);
            semua.Add(p);
            return p;
        }

        private void Update()
        {
            float dt = Time.deltaTime;
            foreach (Peluru p in semua)
            {
                if (p.Sisa <= 0f) continue;
                p.Sisa -= dt;
                if (p.Kunci != null && p.Kunci.Bisa) p.Arah = Vector3.RotateTowards(p.Arah, (p.Kunci.Pusat - p.T.position).normalized, 7f * dt, 0f);
                Vector3 a = p.T.position, langkah = p.Arah * (p.Laju * dt);
                bool habis = p.Sisa <= 0f, kena = false;
                if (Physics.Raycast(a, p.Arah, out RaycastHit h, langkah.magnitude + 0.1f, ~(1 << 2), QueryTriggerInteraction.Ignore))
                {
                    langkah = h.point - a;
                    habis = kena = true;
                    if (h.rigidbody != null && !h.rigidbody.isKinematic) h.rigidbody.AddForceAtPosition(p.Arah * Mathf.Min(140f, h.rigidbody.mass * 7f), h.point, ForceMode.Impulse);
                    else EfekDunia.Guncang(h.point, p.Arah, 1f);
                    BendaLepas.Ledak(h.point, 1.8f, 3.5f);
                    Suara.Di(JenisSfx.MantraKena, h.point, 0.7f);
                }

                Vector3 b = a + langkah;
                p.T.position = b;
                p.Inti.transform.Rotate(0f, 0f, 720f * dt);
                p.Cincin.transform.localScale = Vector3.one * (1.5f / AsetHD.Gambar("Efek/Pendar").bounds.size.x * (1f + 0.15f * Mathf.Sin(Time.time * 40f)));
                Partikel.Pancar(b, p.Arah * 1.5f, 0f, 0.2f, p.Warna, "Goresan", p.Kuat > 1 ? 1.5f : 0.8f, 0.2f);
                for (int i = 0; i < 2; i++)
                {
                    Color c = p.Jejak != null ? JejakMantra.Warna(p.Jejak, p.N++) : p.Warna;
                    Partikel.Pancar(Vector3.Lerp(a, b, Random.value) + Random.insideUnitSphere * 0.08f, Random.insideUnitSphere * 0.5f, p.Lawan ? 0f : 0.6f, 0.38f, c, i == 0 ? "Pendar" : "Bintang", i == 0 ? 0.42f : 0.22f);
                }

                if (p.Lawan)
                {
                    if ((pemain.Dada - b).sqrMagnitude < 0.6f && pemain.Serang(b, 7f)) habis = kena = true;
                }
                else if (!kena)
                {
                    foreach (Sasaran s in Sasaran.Semua)
                    {
                        if (!s.Bisa || (Terdekat(a, b, s.Pusat) - s.Pusat).sqrMagnitude > s.Jari * s.Jari) continue;
                        habis = kena = true;
                        s.KenaKuat(p.Arah, b, p.Kuat);
                        KameraDunia.Aktif?.Getar(0.07f + 0.05f * p.Kuat);
                        break;
                    }
                }

                if (!habis) continue;
                p.Sisa = 0f;
                p.T.gameObject.SetActive(false);
                if (kena)
                {
                    EfekTempur.Kena(b, p.Arah, p.Warna, p.Kuat > 1 ? 1.25f : 0.7f);
                }
            }
        }

        private static Vector3 Terdekat(Vector3 a, Vector3 b, Vector3 p)
        {
            Vector3 d = b - a;
            float t = d.sqrMagnitude < 1e-6f ? 0f : Mathf.Clamp01(Vector3.Dot(p - a, d) / d.sqrMagnitude);
            return a + d * t;
        }
    }
}
