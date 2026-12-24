using TenseQuest.Model;
using UnityEngine;

namespace TenseQuest.View
{
    // Zona rusak: warna dunia memudar di dalam lingkaran, dibatasi kubah energi. Saat pulih, warna kembali bersama gelombang kejut.
    internal class KabutWaktu : MonoBehaviour
    {
        private const float Jari = 10f;
        private static readonly int IdWarna = Shader.PropertyToID("_Warna");
        private int nomor;
        private Vector2 pusat;
        private Color warna;
        private Transform kubah;
        private Material bahan;
        private Transform[] serpih;
        private float rusak = 1f;
        private bool pulih;

        public static KabutWaktu Buat(Transform induk, int nomor, Vector2 pusat, Color warnaDunia)
        {
            var go = new GameObject("KabutWaktu");
            go.transform.SetParent(induk, false);
            go.transform.position = AlatDunia.D(pusat);
            var k = go.AddComponent<KabutWaktu>();
            k.nomor = nomor;
            k.pusat = pusat;
            k.warna = warnaDunia;
            GameObject b = AlatDunia.Bentuk(go.transform, PrimitiveType.Sphere, Vector3.zero, Vector3.one * (Jari * 2f), "Perisai");
            k.kubah = b.transform;
            k.bahan = new Material(AsetHD.Bahan("Perisai"));
            k.bahan.SetFloat("_Isi", 0.015f);
            k.bahan.SetFloat("_Tepi", 3.2f);
            k.bahan.SetFloat("_Garis", 0.8f);
            k.bahan.SetFloat("_Glitch", 0.22f);
            b.GetComponent<Renderer>().sharedMaterial = k.bahan;
            char d = AlatDunia.Huruf(SesiGame.Alur.Model.DuniaAktif);
            k.serpih = new Transform[14];
            for (int i = 0; i < k.serpih.Length; i++)
            {
                // Keping batu besar dan pecahan pijar yang ramping, melayang di atas kepala supaya tidak menutupi pandangan.
                float s = 0.12f + i % 4 * 0.07f;
                bool pijar = i % 3 == 0;
                k.serpih[i] = AlatDunia.Bentuk(go.transform, PrimitiveType.Cube, Vector3.zero, pijar ? new Vector3(0.05f, 0.24f, 0.05f) : Vector3.one * s, (pijar ? "Pijar_" : "Batu_") + d).transform;
            }

            CahayaDunia.AturZona(nomor, pusat, Jari, 1f);
            return k;
        }

        public void Pulihkan()
        {
            pulih = true;
            Vector3 p = AlatDunia.D(pusat, 0.3f);
            for (int i = 0; i < 3; i++) Partikel.Gelombang(p, warna, Jari * (0.6f + 0.35f * i), 0.8f + 0.35f * i);
            for (int i = 0; i < 90; i++)
            {
                Vector2 q = pusat + Random.insideUnitCircle * Jari;
                Partikel.Pancar(AlatDunia.D(q, 0.1f), new Vector3(0f, Random.Range(1.4f, 3.6f), 0f), 0.6f, Random.Range(1f, 2.2f), Color.Lerp(warna, Color.white, Random.value * 0.7f), i % 3 == 0 ? "Bintang" : "Pendar", 0.35f);
            }
        }

        private void Update()
        {
            float t = Time.time;
            for (int i = 0; i < serpih.Length; i++)
            {
                float a = i * 2.4f + t * 0.12f, r = 5.6f + i % 5 * 0.8f;
                // Waktu rusak: serpihan melompat, bukan meluncur halus.
                float lompat = Mathf.Floor(t * 3f + i * 0.37f) * 0.7f;
                serpih[i].localPosition = new Vector3(Mathf.Cos(a) * r, 2.6f + i % 4 * 0.7f + 0.25f * Mathf.Sin(lompat), Mathf.Sin(a) * r);
                serpih[i].localRotation = Quaternion.Euler(lompat * 40f, i * 50f, lompat * 25f);
            }

            bahan.SetColor(IdWarna, warna * (0.5f * rusak));
            if (!pulih) return;
            rusak = Mathf.MoveTowards(rusak, 0f, Time.deltaTime * 0.65f);
            CahayaDunia.AturZona(nomor, pusat, Jari * (1f + (1f - rusak) * 0.5f), rusak);
            kubah.localScale = Vector3.one * (Jari * 2f * (1f + (1f - rusak) * 0.5f));
            foreach (Transform s in serpih) s.localScale *= Mathf.Exp(-3f * Time.deltaTime);
            if (rusak <= 0f) Destroy(gameObject);
        }
    }
}
