using System.Collections;
using System.Collections.Generic;
using TenseQuest.Model;
using UnityEngine;

namespace TenseQuest.View
{
    // Satu zona anomali di peta dunia. Lapisan rusak (selubung ungu + retakan waktu) menutup area zona
    // dan memudar saat zona dipulihkan. Tidak berisi aturan game: Presenter yang memutuskan kapan pulih.
    public class ZonaAnomaliView : MonoBehaviour
    {
        private static readonly Color WarnaRusak = new Color(0.30f, 0.12f, 0.45f, 0.40f);
        private static readonly Color WarnaKilat = new Color(1f, 0.97f, 0.80f, 0.70f);
        private const float DurasiPulih = 1.6f;

        // string.GetHashCode() berbeda tiap proses; hash sederhana ini menjaga retakan tetap sama.
        private static int HashStabil(string teks)
        {
            unchecked
            {
                int h = 17;
                foreach (char c in teks)
                {
                    h = h * 31 + c;
                }

                return h;
            }
        }

        [SerializeField] private string idMisi = "PRESENT_M1";
        [SerializeField] private Vector2 ukuran = new Vector2(12f, 9f);
        [SerializeField] private int jumlahRetakan = 4;

        private SpriteRenderer selubung;
        private Sprite spritePolos;
        private readonly List<SpriteRenderer> retakan = new List<SpriteRenderer>();
        private float waktuGlitch;

        public string IdMisi => idMisi;
        public bool Pulih { get; private set; }

        public void Atur(string id, Vector2 ukuranZona)
        {
            idMisi = id;
            ukuran = ukuranZona;
        }

        private void Awake()
        {
            spritePolos = Sprite.Create(Texture2D.whiteTexture, new Rect(0, 0, 4, 4), new Vector2(0.5f, 0.5f), 4f);
            var objek = new GameObject("LapisanRusak");
            objek.transform.SetParent(transform, false);
            objek.transform.localScale = new Vector3(ukuran.x, ukuran.y, 1f);
            selubung = objek.AddComponent<SpriteRenderer>();
            selubung.sprite = spritePolos;
            selubung.color = WarnaRusak;
            selubung.sortingOrder = -2;

            Sprite aset = Resources.Load<Sprite>("Art/Retakan_Waktu");
            if (aset == null)
            {
                return;
            }

            // Posisi retakan deterministik (berdasarkan id) agar tampak sama tiap dimuat.
            var acak = new System.Random(HashStabil(idMisi));
            for (int i = 0; i < jumlahRetakan; i++)
            {
                var go = new GameObject("Retakan");
                go.transform.SetParent(transform, false);
                go.transform.localPosition = new Vector3(
                    (float)(acak.NextDouble() - 0.5) * (ukuran.x - 2f),
                    (float)(acak.NextDouble() - 0.5) * (ukuran.y - 2f),
                    0f);
                var sr = go.AddComponent<SpriteRenderer>();
                sr.sprite = aset;
                sr.sortingOrder = -1;
                retakan.Add(sr);
            }
        }

        private void Update()
        {
            if (Pulih || selubung == null)
            {
                return;
            }

            // Glitch acak sesekali, hanya terdengar bila kamera dekat dengan zona.
            if (Time.unscaledTime > waktuGlitch)
            {
                waktuGlitch = Time.unscaledTime + 7f + (float)(new System.Random(Time.frameCount).NextDouble() * 9.0);
                Camera kamera = Camera.main;
                if (kamera != null && Vector2.Distance(kamera.transform.position, transform.position) < Mathf.Max(ukuran.x, ukuran.y))
                {
                    Suara.Sfx(JenisSfx.GlitchAcak);
                }
            }

            // Berkedip pelan agar zona rusak terasa tidak stabil.
            Color c = WarnaRusak;
            c.a = WarnaRusak.a + 0.08f * Mathf.Sin(Time.time * 3f + transform.position.x);
            selubung.color = c;
        }

        // animasi=false dipakai saat memuat save: zona langsung tampil pulih.
        public void Pulihkan(bool animasi = true)
        {
            if (Pulih)
            {
                return;
            }

            Pulih = true;
            if (!animasi || !isActiveAndEnabled)
            {
                Sembunyikan();
                return;
            }

            Suara.Sfx(JenisSfx.RetakanMemudar);
            Suara.Sfx(JenisSfx.Mekar);
            EfekPartikel.Mekar(transform.position, ukuran);
            StartCoroutine(JalankanPulih());
        }

        private IEnumerator JalankanPulih()
        {
            for (float t = 0f; t < DurasiPulih; t += Time.unscaledDeltaTime)
            {
                float k = t / DurasiPulih;
                selubung.color = Color.Lerp(WarnaKilat, new Color(1f, 1f, 1f, 0f), k);
                foreach (SpriteRenderer r in retakan)
                {
                    r.color = new Color(1f, 1f, 1f, 1f - k);
                }

                yield return null;
            }

            Sembunyikan();
        }

        private void Sembunyikan()
        {
            if (selubung != null)
            {
                selubung.gameObject.SetActive(false);
            }

            foreach (SpriteRenderer r in retakan)
            {
                r.gameObject.SetActive(false);
            }
        }

        private void OnDestroy()
        {
            if (spritePolos != null)
            {
                Destroy(spritePolos);
            }
        }
    }
}
