using System;
using System.Collections;
using TenseQuest.Model;
using UnityEngine;
using Random = UnityEngine.Random;

namespace TenseQuest.View
{
    // Jurus khas keempat Time Wizard. Tiap boss punya dua jurus yang bergantian, dan satu jurus besar saat sudah terdesak (fase 2 ke atas).
    internal partial class ArenaDuel
    {
        public IEnumerator SerangPemain(int sisa)
        {
            menyerang = true;
            Suara.HentiUcap();
            Suara.Sfx(bunyiSerang);
            Kamera(true, -0.4f);
            boss.AturEkspresi(Ekspresi.Marah, 3f);
            boss.Sekali("Spell_Simple_Enter", 1.1f, 0.1f);
            LingkaranJam l = LingkaranJam.Buat(transform, PemainDuniaView.AtasTanah(AlatDunia.Datar(tempat)), 1.7f, warna);
            l.Laju = -2.5f;
            l.Sisa = 1.6f;
            Vector3 a = boss.transform.position, b = tempat + Vector3.up * 0.95f;
            for (float u = 0f; u < 1f; u += Time.unscaledDeltaTime / 0.42f)
            {
                boss.transform.position = Vector3.Lerp(a, b, Mathf.SmoothStep(0f, 1f, u));
                HadapkanBoss(10f);
                l.Isi = u;
                Vector3 o = DadaBoss + Random.onUnitSphere * 1.8f;
                Partikel.Pancar(o, (DadaBoss - o) * 3.2f, 0f, 0.3f, warna, "Goresan", 0.5f, 0.1f);
                Tiup(boss, new Vector3(0f, 26f, 0f));
                yield return null;
            }

            boss.Sekali("Spell_Simple_Shoot", 0.75f, 0.06f);
            bool besar = fase >= 2 && hitungJurus % 3 == 0;
            int ragam = hitungJurus++ % 2;
            switch (dunia)
            {
                case "PAST": yield return besar ? KolomRuntuh() : ragam == 0 ? BadaiPasir() : BatuPuing(); break;
                case "FUTURE": yield return besar ? SinarOrbit() : ragam == 0 ? DroneLaser() : SapuanLaser(); break;
                case "LOST": yield return besar ? LubangBesar() : ragam == 0 ? HujanKristal() : LubangHitam(); break;
                default: yield return besar ? JamRaksasa() : ragam == 0 ? HujanJarum() : RodaGigi(); break;
            }

            // Perisai pecah dan pemain terdorong, lalu kembali bersiap.
            Suara.Sfx(JenisSfx.PerisaiRetak);
            EfekTempur.Kena(pemain.Dada + Vector3.right * 0.7f, Vector3.left, UiKode.Cyan, besar ? 1.9f : 1.4f);
            Partikel.Ledak(pemain.Dada, besar ? 60 : 40, UiKode.Cyan, 6f, 6f, 0.9f, "Serpih", 0.4f);
            Partikel.Gelombang(rumahPemain, warna, besar ? 5f : 3.4f);
            KameraDunia.Aktif.Getar(besar ? 0.5f : 0.34f);
            KameraDunia.Aktif.Hentak(new Vector3(-4f, 0f, 0f));
            Jeda.Henti(0.09f);
            AturPerisai(sisa);
            pemain.Adegan = true;
            pemain.HadapSegera(boss.transform.position);
            pemain.Tokoh.Sekali("Hit_Knockback", 1.2f, 0.05f);
            pemain.Tokoh.AturEkspresi(Ekspresi.Kaget, 1f);
            Tiup(pemain.Tokoh, new Vector3(-55f, 14f, 0f));
            Vector3 mundur = rumahPemain + new Vector3(besar ? -1.3f : -0.9f, 0f, 0f);
            for (float u = 0f; u < 1f; u += Time.unscaledDeltaTime / 0.34f)
            {
                float m = 1f - (1f - u) * (1f - u);
                pemain.Letakkan(Vector3.Lerp(rumahPemain, mundur, m) + Vector3.up * (1.1f * u * (1f - u)));
                if (Time.frameCount % 3 == 0) Partikel.Debu(pemain.transform.position, 2, new Color(1f, 0.97f, 0.9f, 0.5f), 1f);
                yield return null;
            }

            yield return Tunggu(0.22f);
            for (float u = 0f; u < 1f; u += Time.unscaledDeltaTime / 0.3f)
            {
                pemain.Letakkan(Vector3.Lerp(mundur, rumahPemain, Mathf.SmoothStep(0f, 1f, u)));
                yield return null;
            }

            pemain.Letakkan(rumahPemain);
            pemain.Adegan = false;
            pemain.Hadap(AlatDunia.Datar(rumahBoss));
            boss.Gerak(GayaSiap, 1f, 0.3f);
            menyerang = false;
            tempat = TempatBaru();
            Kamera(false);
        }

        // ---------- Alat ----------
        private Vector3 SekitarPemain(float jari)
        {
            Vector2 q = Random.insideUnitCircle * jari;
            return PemainDuniaView.AtasTanah(AlatDunia.Datar(rumahPemain) + new Vector2(q.x, q.y * 0.7f));
        }

        private GameObject Buat(string kunci, Vector3 p, float skala, Quaternion putar)
        {
            GameObject g = AlatDunia.Model(transform, kunci, Vector3.zero, 0f, skala);
            g.transform.SetPositionAndRotation(p, putar);
            return g;
        }

        // Benda melayang dari a ke b, dengan busur dan putaran, lalu menjalankan akhirnya.
        private IEnumerator Lempar(Transform t, Vector3 ke, float lama, float busur, Vector3 putar, Color ekor, Action<Vector3> akhir, bool hancur = true)
        {
            Vector3 dari = t.position;
            for (float u = 0f; u < 1f; u += Time.unscaledDeltaTime / lama)
            {
                if (t == null) yield break;
                Vector3 p = Vector3.Lerp(dari, ke, u * u * (1.6f - 0.6f * u)) + Vector3.up * (4f * busur * u * (1f - u));
                Partikel.Pancar(p, (p - t.position) * 6f, 0f, 0.28f, ekor, "Goresan", 0.6f, 0.1f);
                Partikel.Pancar(p + Random.insideUnitSphere * 0.2f, Random.insideUnitSphere * 0.4f, 0f, 0.4f, ekor, "Pendar", 0.4f);
                t.position = p;
                t.Rotate(putar * Time.unscaledDeltaTime, Space.World);
                yield return null;
            }

            akhir?.Invoke(ke);
            if (hancur && t != null) Destroy(t.gameObject);
        }

        private static IEnumerator Muncul(Transform t, float skala, float lama)
        {
            for (float u = 0f; u < 1f && t != null; u += Time.unscaledDeltaTime / lama)
            {
                t.localScale = Vector3.one * (skala * Mathf.SmoothStep(0f, 1f, u) * (1f + 0.25f * Mathf.Sin(u * Mathf.PI)));
                yield return null;
            }

            if (t != null) t.localScale = Vector3.one * skala;
        }

        // ---------- PRESENT: Lyra, sihir jam ----------
        private IEnumerator HujanJarum()
        {
            const int N = 9;
            for (int i = 0; i < N; i++)
            {
                bool akhir = i == N - 1;
                Vector3 kaki = akhir ? rumahPemain + Vector3.right * 0.6f : SekitarPemain(2.6f), atas = kaki + new Vector3(1.6f, 5.4f, 0f);
                Partikel.Pancar(atas, Vector3.zero, 0f, 0.4f, warna, "Cincin", 0.4f, 1.9f);
                GameObject g = Buat(i % 2 == 0 ? "Objek/JarumJam" : "Objek/JarumMenit", atas, akhir ? 3.2f : 2.1f, Quaternion.LookRotation(Vector3.forward, kaki - atas));
                StartCoroutine(Lempar(g.transform, kaki + Vector3.up * 0.75f, 0.3f, 0f, Vector3.zero, warna, p =>
                {
                    Suara.Sfx(JenisSfx.JarumTancap);
                    EfekTempur.Retak(kaki, akhir ? 1.5f : 0.7f, warna);
                    KameraDunia.Aktif.Getar(0.10f);
                    Destroy(g, 0.7f);
                }, false));
                yield return Tunggu(akhir ? 0.31f : 0.085f);
            }
        }

        private IEnumerator RodaGigi()
        {
            for (int i = 0; i < 4; i++)
            {
                float z = (i - 1.5f) * 0.9f;
                Vector3 dari = tempat + new Vector3(-0.6f, 0.75f, z), ke = rumahPemain + new Vector3(i == 3 ? 0.6f : -1.4f, 0.75f, i == 3 ? 0f : z * 1.1f);
                GameObject g = Buat("Objek/Roda", dari, 0.75f, Quaternion.identity);
                bool akhir = i == 3;
                StartCoroutine(Lempar(g.transform, ke, 0.46f, i % 2 == 0 ? 0f : 0.35f, new Vector3(0f, 0f, 1100f), UiKode.Emas, p =>
                {
                    Suara.Sfx(JenisSfx.BenturLogam);
                    EfekTempur.Kena(p, Vector3.left, UiKode.Emas, akhir ? 1.2f : 0.8f);
                }));
                for (int j = 0; j < 8; j++) Partikel.Pancar(dari - Vector3.up * 0.6f, new Vector3(Random.Range(1f, 5f), Random.Range(1f, 5f), Random.Range(-1f, 1f)), 9f, 0.4f, UiKode.Emas, "Goresan", 0.4f);
                yield return Tunggu(akhir ? 0.46f : 0.14f);
            }
        }

        // Muka jam raksasa jatuh dari langit.
        private IEnumerator JamRaksasa()
        {
            LingkaranJam l = LingkaranJam.Buat(transform, rumahPemain, 3f, warna);
            l.Laju = 5f;
            l.Sisa = 1f;
            GameObject g = Buat("Objek/MukaJam", rumahPemain + Vector3.up * 4.1f, 0.01f, Quaternion.Euler(52f, 0f, 0f));
            StartCoroutine(Muncul(g.transform, 1.5f, 0.3f));
            Suara.Sfx(JenisSfx.IsiDaya);
            for (float u = 0f; u < 1f; u += Time.unscaledDeltaTime / 0.55f)
            {
                l.Isi = u;
                g.transform.Rotate(0f, 0f, 260f * Time.unscaledDeltaTime, Space.Self);
                Partikel.Pancar(g.transform.position + Random.insideUnitSphere * 2f, Vector3.up * 2f, 0f, 0.4f, warna, "Bintang", 0.4f);
                yield return null;
            }

            yield return Lempar(g.transform, rumahPemain + Vector3.up * 1.9f, 0.2f, 0f, Vector3.zero, warna, null);
            Hantam(rumahPemain, 4.6f);
        }

        // ---------- PAST: Malakor, pasir dan reruntuhan ----------
        private IEnumerator BadaiPasir()
        {
            Suara.Sfx(JenisSfx.Mekar);
            var pasir = new Color(1f, 0.62f, 0.28f, 0.5f);
            var batu = new Transform[5];
            for (int i = 0; i < batu.Length; i++) batu[i] = Buat("Objek/Reruntuhan", tempat, 0.45f + 0.12f * i, Random.rotation).transform;
            for (float u = 0f; u < 1f; u += Time.unscaledDeltaTime / 1.05f)
            {
                Vector3 pusat = Vector3.Lerp(tempat + Vector3.left * 0.9f, rumahPemain + Vector3.right * 0.5f, u * u);
                float t = Time.unscaledTime * 9f;
                for (int i = 0; i < 9; i++)
                {
                    float h = Random.value, a = t + h * 7f + i * 0.7f, r = 0.35f + h * 1.5f;
                    Vector3 p = pusat + new Vector3(Mathf.Cos(a) * r, h * 4.2f, Mathf.Sin(a) * r);
                    Partikel.Pancar(p, new Vector3(-Mathf.Sin(a), 0.25f, Mathf.Cos(a)) * 5f, 0f, 0.42f, pasir, i % 3 == 0 ? "Tanah" : "AsapTebal", 0.7f, 1.7f, float.NaN, 2f, 4f);
                }

                for (int i = 0; i < batu.Length; i++)
                {
                    float a = t * 0.8f + i * 1.257f, h = 0.5f + 0.7f * i;
                    batu[i].position = pusat + new Vector3(Mathf.Cos(a) * (0.7f + 0.28f * i), h, Mathf.Sin(a) * (0.7f + 0.28f * i));
                    batu[i].Rotate(300f * Time.unscaledDeltaTime, 200f * Time.unscaledDeltaTime, 0f);
                }

                KameraDunia.Aktif.Getar(0.05f + 0.10f * u);
                Tiup(pemain.Tokoh, new Vector3(-30f * u, 8f, 0f));
                yield return null;
            }

            foreach (Transform b in batu)
            {
                EfekTempur.Kena(b.position, Vector3.left, warna, 0.6f);
                Destroy(b.gameObject);
            }

            Suara.Sfx(JenisSfx.BatuHantam);
            Partikel.Debu(rumahPemain, 34, pasir, 5f);
        }

        private IEnumerator BatuPuing()
        {
            var batu = new Transform[5];
            for (int i = 0; i < batu.Length; i++)
            {
                float a = i * 1.257f;
                Vector3 dasar = PemainDuniaView.AtasTanah(AlatDunia.Datar(tempat) + new Vector2(Mathf.Cos(a) * 1.7f, Mathf.Sin(a) * 1.2f));
                batu[i] = Buat(i % 2 == 0 ? "Objek/Reruntuhan" : "Prop/Past_Batu", dasar - Vector3.up * 0.5f, i % 2 == 0 ? 0.95f : 0.42f, Random.rotation).transform;
                EfekTempur.Retak(dasar, 0.6f, warna);
                StartCoroutine(Lempar(batu[i], dasar + Vector3.up * (1.5f + 0.4f * i), 0.34f, 0f, Random.onUnitSphere * 160f, warna, null, false));
            }

            Suara.Sfx(JenisSfx.BenturBatu);
            yield return Tunggu(0.46f);
            for (int i = 0; i < batu.Length; i++)
            {
                bool akhir = i == batu.Length - 1;
                Vector3 ke = akhir ? pemain.Dada + Vector3.right * 0.5f : SekitarPemain(1.8f) + Vector3.up * 0.3f;
                StartCoroutine(Lempar(batu[i], ke, 0.3f, 0.5f, Random.onUnitSphere * 700f, warna, p =>
                {
                    Suara.Sfx(JenisSfx.BatuHantam);
                    EfekTempur.Retak(PemainDuniaView.AtasTanah(AlatDunia.Datar(p)), 0.9f, warna);
                    KameraDunia.Aktif.Getar(0.14f);
                }));
                yield return Tunggu(akhir ? 0.3f : 0.12f);
            }
        }

        private IEnumerator KolomRuntuh()
        {
            Suara.Sfx(JenisSfx.IsiDaya);
            LingkaranJam l = LingkaranJam.Buat(transform, rumahPemain, 2.8f, warna);
            l.Laju = -4f;
            l.Sisa = 1.1f;
            for (int i = 0; i < 5; i++)
            {
                bool akhir = i == 4;
                Vector3 kaki = akhir ? rumahPemain + Vector3.right * 0.9f : rumahPemain + new Vector3(2.9f - i * 0.75f, 0f, (i % 2 == 0 ? 1f : -1f) * 1.25f);
                kaki = PemainDuniaView.AtasTanah(AlatDunia.Datar(kaki));
                GameObject g = Buat("Prop/Past_Kolom", kaki + Vector3.up * 6.5f, akhir ? 1.15f : 0.75f, Quaternion.Euler(Random.Range(-9f, 9f), Random.value * 360f, Random.Range(-9f, 9f)));
                StartCoroutine(Lempar(g.transform, kaki, 0.3f, 0f, Vector3.zero, warna, p =>
                {
                    Suara.Sfx(JenisSfx.BatuHantam);
                    EfekTempur.Retak(kaki, akhir ? 2.2f : 1.2f, warna);
                    KameraDunia.Aktif.Getar(0.2f);
                    Destroy(g, akhir ? 0.5f : 0.9f);
                }, false));
                l.Isi = (i + 1) / 5f;
                yield return Tunggu(akhir ? 0.31f : 0.15f);
            }

            Hantam(rumahPemain, 4.6f);
        }

        // ---------- FUTURE: Vega, laser dan drone ----------
        private IEnumerator DroneLaser()
        {
            var drone = new Transform[3];
            for (int i = 0; i < 3; i++)
            {
                Vector3 p = rumahPemain + new Vector3(2.7f - 0.5f * i, 2f + 0.55f * i, (i - 1) * 1.3f);
                drone[i] = Buat("Objek/Drone", p + new Vector3(2.5f, 1.4f, 0f), 0.75f, Quaternion.LookRotation(p - pemain.Dada)).transform;
                StartCoroutine(Lempar(drone[i], p, 0.3f, 0.2f, Vector3.zero, warna, null, false));
            }

            Suara.Sfx(JenisSfx.BossLenyap);
            yield return Tunggu(0.42f);
            for (int i = 0; i < 3; i++)
            {
                Vector3 ke = i == 2 ? pemain.Dada : SekitarPemain(1.1f), arah = (ke - drone[i].position).normalized, moncong = drone[i].position + arah * 0.35f;
                drone[i].rotation = Quaternion.LookRotation(-arah);
                Partikel.Pancar(moncong, Vector3.zero, 0f, 0.14f, warna, "Kilat", 0.4f, 1.4f);
                yield return Tunggu(0.09f);
                Suara.Sfx(JenisSfx.LaserTembak);
                EfekTempur.Sinar(moncong, ke, 0.42f, warna, 0.24f, 0.1f);
                EfekTempur.Kena(ke, arah, warna, 0.9f);
                KameraDunia.Aktif.Getar(0.12f);
                yield return Tunggu(0.12f);
            }

            foreach (Transform d in drone) StartCoroutine(Lempar(d, d.position + new Vector3(3f, 4f, 0f), 0.5f, 0f, Vector3.zero, warna, null));
        }

        // Sinar dari tangan boss menyapu tanah sampai ke pemain.
        private IEnumerator SapuanLaser()
        {
            Suara.Sfx(JenisSfx.IsiDaya);
            yield return Tunggu(0.12f);
            Suara.Sfx(JenisSfx.LaserTembak);
            float retak = 0f;
            for (float u = 0f; u < 1f; u += Time.unscaledDeltaTime / 0.75f)
            {
                Vector3 tangan = boss.Tulang(HumanBodyBones.LeftHand).position;
                Vector3 p = PemainDuniaView.AtasTanah(AlatDunia.Datar(Vector3.Lerp(tempat + new Vector3(-1.4f, 0f, -1f), rumahPemain + Vector3.right * 0.4f, u)) + new Vector2(0f, Mathf.Sin(u * 9f) * 0.8f * (1f - u)));
                EfekTempur.Sinar(tangan, p, 0.4f, warna, 0.07f, 0.01f);
                Partikel.Pancar(p + Vector3.up * 0.1f, new Vector3(Random.Range(-3f, 3f), Random.Range(3f, 8f), Random.Range(-2f, 2f)), 12f, 0.4f, warna, "Goresan", 0.5f, 0.1f);
                retak -= Time.unscaledDeltaTime;
                if (retak <= 0f)
                {
                    retak = 0.07f;
                    EfekTempur.Retak(p, 0.55f, warna);
                    KameraDunia.Aktif.Getar(0.12f);
                }

                yield return null;
            }
        }

        private IEnumerator SinarOrbit()
        {
            Suara.Sfx(JenisSfx.IsiDaya);
            LingkaranJam l = LingkaranJam.Buat(transform, rumahPemain, 2.6f, warna);
            l.Laju = 6f;
            l.Sisa = 1.5f;
            for (float u = 0f; u < 1f; u += Time.unscaledDeltaTime / 0.7f)
            {
                l.Isi = u;
                l.Jari = Mathf.Lerp(3.2f, 1.9f, u);
                float a = u * 14f;
                for (int i = 0; i < 3; i++)
                {
                    float s = a + i * 2.094f, r = Mathf.Lerp(3f, 0.4f, u);
                    Vector3 p = rumahPemain + new Vector3(Mathf.Cos(s) * r, 0f, Mathf.Sin(s) * r * 0.8f);
                    EfekTempur.Sinar(p + Vector3.up * 9f, p, 0.12f, warna, 0.06f, 0.01f);
                }

                yield return null;
            }

            Suara.Sfx(JenisSfx.LaserTembak);
            EfekTempur.Sinar(rumahPemain + Vector3.up * 14f, rumahPemain, 2.8f, warna, 0.65f, 0.08f);
            yield return Tunggu(0.07f);
            Hantam(rumahPemain, 4.8f);
        }

        // ---------- LOST: Paradox, kristal dan lubang hitam ----------
        private IEnumerator HujanKristal()
        {
            const int N = 8;
            var k = new Transform[N];
            for (int i = 0; i < N; i++)
            {
                float a = i * Mathf.PI / (N - 1);
                Vector3 p = DadaBoss + new Vector3(0.5f, Mathf.Sin(a) * 1.9f, Mathf.Cos(a) * 1.9f);
                k[i] = Buat("Objek/Serpihan", p, 0.01f, Quaternion.FromToRotation(Vector3.up, pemain.Dada - p)).transform;
                AlatDunia.WarnaiKristal(k[i].gameObject, warna);
                StartCoroutine(Muncul(k[i], 0.85f, 0.2f));
                Partikel.Pancar(p, Vector3.zero, 0f, 0.25f, warna, "Kilat", 0.3f, 1.1f);
                yield return Tunggu(0.04f);
            }

            yield return Tunggu(0.14f);
            for (int i = 0; i < N; i++)
            {
                bool akhir = i == N - 1;
                Vector3 ke = akhir ? pemain.Dada : SekitarPemain(1.5f) + Vector3.up * Random.Range(0.1f, 1f);
                k[i].rotation = Quaternion.FromToRotation(Vector3.up, ke - k[i].position);
                StartCoroutine(Lempar(k[i], ke, 0.24f, 0f, Vector3.zero, warna, p =>
                {
                    Suara.Sfx(JenisSfx.JarumTancap);
                    EfekTempur.Kena(p, Vector3.left, warna, 0.7f);
                    Partikel.Ledak(p, 8, warna, 4f, 8f, 0.6f, "Serpih", 0.3f);
                }));
                yield return Tunggu(akhir ? 0.24f : 0.07f);
            }
        }

        private IEnumerator LubangHitam()
        {
            Suara.Sfx(JenisSfx.LubangHitam);
            Vector3 p = Vector3.Lerp(DadaBoss, pemain.Dada, 0.35f) + Vector3.up * 0.5f;
            Transform t = EfekTempur.LubangHitam(transform, p, 1.35f, warna, 1.35f);
            yield return Hisap(t, p, pemain.Dada + Vector3.right * 0.9f, 1.15f);
            EfekTempur.Kena(t != null ? t.position : pemain.Dada, Vector3.left, warna, 1.6f);
            EfekTempur.Dinding(rumahPemain, 3.2f, 1.6f, warna, 0.5f);
        }

        // Benda di sekitar tersedot berputar ke lubang.
        private IEnumerator Hisap(Transform t, Vector3 dari, Vector3 ke, float lama)
        {
            for (float u = 0f; u < 1f; u += Time.unscaledDeltaTime / lama)
            {
                Vector3 c = Vector3.Lerp(dari, ke, u * u);
                if (t != null) t.position = c;
                for (int i = 0; i < 4; i++)
                {
                    Vector3 o = Random.onUnitSphere * Random.Range(1.6f, 3.4f);
                    Vector3 putar = Vector3.Cross(o, Vector3.forward).normalized;
                    Partikel.Pancar(c + o, -o * 2.2f + putar * 2.6f, 0f, 0.42f, i == 0 ? Color.white : warna, i < 2 ? "Goresan" : "Serpih", 0.42f, 0.05f);
                }

                Tiup(pemain.Tokoh, (c - pemain.Dada).normalized * (30f * u) + Vector3.up * 8f);
                KameraDunia.Aktif.Getar(0.04f + 0.10f * u);
                yield return null;
            }
        }

        private IEnumerator LubangBesar()
        {
            Suara.Sfx(JenisSfx.LubangHitam);
            Vector3 p = rumahPemain + new Vector3(0.5f, 3.5f, 0.3f);
            Transform t = EfekTempur.LubangHitam(transform, p, 2.6f, warna, 1.75f);
            StartCoroutine(Hisap(t, p, p, 1.5f));
            for (int i = 0; i < 6; i++)
            {
                yield return Tunggu(0.2f);
                Vector3 kaki = SekitarPemain(2.4f);
                EfekTempur.Petir(kaki, 3.4f, warna);
                EfekTempur.Retak(kaki, 0.7f, warna);
                Suara.Sfx(JenisSfx.JarumTancap);
            }

            yield return Tunggu(0.25f);
            Hantam(rumahPemain, 5f);
        }

        // Akhir jurus besar.
        private void Hantam(Vector3 kaki, float jari)
        {
            Suara.Sfx(JenisSfx.LedakDaya);
            EfekTempur.LedakanWaktu(kaki, jari, warna);
            KameraDunia.Aktif.Sorot(8f, 0.4f);
        }
    }
}
