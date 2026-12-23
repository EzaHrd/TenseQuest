using System.Collections;
using System.Collections.Generic;
using TenseQuest.Model;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace TenseQuest.View
{
    // Satu zona anomali di peta dunia. Mendukung mode lapisan piksel bawaan maupun mode visual HD-2D
    // (bingkai batu, bangunan utama, Light2D dinamis, dan partikel pemulihan).
    public class ZonaAnomaliView : MonoBehaviour
    {
        private static readonly Color WarnaRusak = new Color(0.30f, 0.12f, 0.45f, 0.40f);
        private static readonly Color WarnaKilat = new Color(1f, 0.97f, 0.80f, 0.70f);
        private const float DurasiPulih = 1.6f;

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

        [Header("Mode Visual HD-2D / Diorama 3D (Opsional)")]
        [SerializeField] private bool modeVisualHD;
        [SerializeField] private SpriteRenderer bingkaiPelataranHD;
        [SerializeField] private SpriteRenderer bangunanUtamaHD;
        [SerializeField] private Light2D lampuZonaHD;
        [SerializeField] private Light lampuZona3D;
        [SerializeField] private Renderer cincinAura3D;
        [SerializeField] private GameObject efekRusakHD;
        [SerializeField] private GameObject efekPulihHD;
        [SerializeField] private Color warnaBingkaiRusakHD = new Color(0.76f, 0.58f, 0.98f, 0.88f);
        [SerializeField] private Color warnaBingkaiPulihHD = new Color(1.00f, 0.90f, 0.62f, 0.95f);
        [SerializeField] private Color warnaBangunanRusakHD = new Color(0.78f, 0.74f, 0.94f, 1f);
        [SerializeField] private Color warnaBangunanPulihHD = Color.white;
        [SerializeField] private Color warnaCahayaRusakHD = new Color(0.84f, 0.38f, 1.00f, 1f);
        [SerializeField] private Color warnaCahayaPulihHD = new Color(1.00f, 0.86f, 0.46f, 1f);
        [SerializeField] private float intensitasCahayaRusakHD = 1.10f;
        [SerializeField] private float intensitasCahayaPulihHD = 1.45f;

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
            if (modeVisualHD)
            {
                TerapkanStatusHD(pulih: false);
                return;
            }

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
            if (Pulih)
            {
                return;
            }

            if (Time.unscaledTime > waktuGlitch)
            {
                waktuGlitch = Time.unscaledTime + 7f + (float)(new System.Random(Time.frameCount).NextDouble() * 9.0);
                Camera kamera = Camera.main;
                if (kamera != null)
                {
                    float jarak = kamera.orthographic
                        ? Vector2.Distance(kamera.transform.position, transform.position)
                        : Vector3.Distance(kamera.transform.position, transform.position);
                    if (jarak < Mathf.Max(ukuran.x, ukuran.y) * (kamera.orthographic ? 1f : 2.2f))
                    {
                        Suara.Sfx(JenisSfx.GlitchAcak);
                    }
                }
            }

            if (modeVisualHD)
            {
                if (lampuZonaHD != null)
                {
                    lampuZonaHD.intensity = intensitasCahayaRusakHD + 0.14f * Mathf.Sin(Time.time * 2.6f + transform.position.x);
                }

                if (lampuZona3D != null)
                {
                    lampuZona3D.intensity = 2.35f + 0.40f * Mathf.Sin(Time.time * 2.6f + transform.position.x);
                }

                return;
            }

            if (selubung == null)
            {
                return;
            }

            Color c = WarnaRusak;
            c.a = WarnaRusak.a + 0.08f * Mathf.Sin(Time.time * 3f + transform.position.x);
            selubung.color = c;
        }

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
            if (modeVisualHD)
            {
                if (efekRusakHD != null) efekRusakHD.SetActive(false);
                if (efekPulihHD != null) efekPulihHD.SetActive(true);

                for (float t = 0f; t < DurasiPulih; t += Time.unscaledDeltaTime)
                {
                    float k = t / DurasiPulih;
                    if (bingkaiPelataranHD != null)
                        bingkaiPelataranHD.color = Color.Lerp(warnaBingkaiRusakHD, warnaBingkaiPulihHD, k);
                    if (bangunanUtamaHD != null)
                        bangunanUtamaHD.color = Color.Lerp(warnaBangunanRusakHD, warnaBangunanPulihHD, k);
                    if (lampuZonaHD != null)
                    {
                        lampuZonaHD.color = Color.Lerp(warnaCahayaRusakHD, warnaCahayaPulihHD, k);
                        lampuZonaHD.intensity = Mathf.Lerp(intensitasCahayaRusakHD + 0.5f, intensitasCahayaPulihHD, k);
                    }

                    if (lampuZona3D != null)
                    {
                        lampuZona3D.color = Color.Lerp(warnaCahayaRusakHD, warnaCahayaPulihHD, k);
                        lampuZona3D.intensity = Mathf.Lerp(3.6f, 2.85f, k);
                    }

                    yield return null;
                }

                TerapkanStatusHD(pulih: true);
                yield break;
            }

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
            if (modeVisualHD)
            {
                TerapkanStatusHD(pulih: true);
                return;
            }

            if (selubung != null)
            {
                selubung.gameObject.SetActive(false);
            }

            foreach (SpriteRenderer r in retakan)
            {
                r.gameObject.SetActive(false);
            }
        }

        private void TerapkanStatusHD(bool pulih)
        {
            if (bingkaiPelataranHD != null)
                bingkaiPelataranHD.color = pulih ? warnaBingkaiPulihHD : warnaBingkaiRusakHD;
            if (bangunanUtamaHD != null)
                bangunanUtamaHD.color = pulih ? warnaBangunanPulihHD : warnaBangunanRusakHD;
            if (lampuZonaHD != null)
            {
                lampuZonaHD.color = pulih ? warnaCahayaPulihHD : warnaCahayaRusakHD;
                lampuZonaHD.intensity = pulih ? intensitasCahayaPulihHD : intensitasCahayaRusakHD;
            }

            if (lampuZona3D != null)
            {
                lampuZona3D.color = pulih ? warnaCahayaPulihHD : warnaCahayaRusakHD;
                lampuZona3D.intensity = pulih ? 2.85f : 2.35f;
            }

            if (cincinAura3D != null)
            {
                cincinAura3D.gameObject.SetActive(!pulih);
            }

            if (efekRusakHD != null) efekRusakHD.SetActive(!pulih);
            if (efekPulihHD != null) efekPulihHD.SetActive(pulih);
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
