using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace TenseQuest.View
{
    // Efek visual zona: rusak (selubung ungu gelap yang berkedip/glitch + retakan waktu di lantai)
    // berubah menjadi pulih (cerah). Dibuat lewat kode supaya tidak perlu mengedit scene.
    // Selubung memakai sprite polos; retakan memakai aset Resources/Art/Retakan_Waktu.
    public class EfekZonaView : MonoBehaviour
    {
        // Posisi dunia retakan: dipilih agar tidak menimpa NPC, papan, lonceng, altar, peti, dan monumen.
        private static readonly Vector2[] PosisiRetakan =
        {
            new Vector2(-3f, 1.8f), new Vector2(2.6f, -1.9f), new Vector2(-1.2f, -2.8f),
            new Vector2(6.2f, 2.6f), new Vector2(-7.2f, 0.6f)
        };

        private readonly List<SpriteRenderer> retakan = new List<SpriteRenderer>();

        private static readonly Color WarnaRusak = new Color(0.30f, 0.12f, 0.45f, 0.50f);
        private static readonly Color WarnaKilat = new Color(1f, 0.97f, 0.80f, 0.85f);
        private const float DurasiPulih = 1.6f;

        private SpriteRenderer selubung;
        private Camera kamera;
        private bool pulih;
        private float jitterSampai;
        private Vector2 jitter;

        private Sprite sprite;

        // Membuat objek efek dalam keadaan rusak.
        public static EfekZonaView Buat()
        {
            var objek = new GameObject("EfekZona");
            var efek = objek.AddComponent<EfekZonaView>();
            efek.Siapkan();
            return efek;
        }

        private void Siapkan()
        {
            kamera = Camera.main;
            selubung = gameObject.AddComponent<SpriteRenderer>();
            sprite = Sprite.Create(Texture2D.whiteTexture, new Rect(0, 0, 4, 4), new Vector2(0.5f, 0.5f), 4f);
            selubung.sprite = sprite;
            selubung.color = WarnaRusak;
            selubung.sortingOrder = 100;
            PasangKeKamera(Vector2.zero);
            SiapkanRetakan();
        }

        // Retakan waktu di lantai (aset Art/Retakan_Waktu); hilang bersama efek saat zona pulih.
        private void SiapkanRetakan()
        {
            Sprite aset = Resources.Load<Sprite>("Art/Retakan_Waktu");
            if (aset == null)
            {
                return;
            }

            foreach (Vector2 p in PosisiRetakan)
            {
                // Sengaja objek root, bukan anak efek: selubung berskala sebesar kamera dan akan melarkan anaknya.
                var objekRetakan = new GameObject("Retakan");
                objekRetakan.transform.position = p;
                var gambar = objekRetakan.AddComponent<SpriteRenderer>();
                gambar.sprite = aset;
                gambar.sortingOrder = -4;
                retakan.Add(gambar);
            }
        }

        private void AturAlfaRetakan(float alfa)
        {
            foreach (SpriteRenderer r in retakan)
            {
                if (r != null)
                {
                    r.color = new Color(1f, 1f, 1f, alfa);
                }
            }
        }

        // Efek pemulihan: kilat terang lalu selubung memudar sampai hilang.
        public void Pulihkan()
        {
            if (pulih)
            {
                return;
            }

            pulih = true;
            StartCoroutine(JalankanPulih());
        }

        private void LateUpdate()
        {
            if (selubung == null)
            {
                return;
            }

            if (!pulih)
            {
                // Berkedip pelan, sesekali "glitch": selubung bergeser dan terang sesaat.
                float denyut = 0.5f + 0.1f * Mathf.Sin(Time.time * 3f);
                bool glitch = Time.time < jitterSampai;
                if (!glitch && Random.value < 0.01f)
                {
                    jitterSampai = Time.time + 0.08f;
                    jitter = new Vector2(Random.Range(-0.15f, 0.15f), Random.Range(-0.15f, 0.15f));
                }

                Color warna = WarnaRusak;
                warna.a = glitch ? 0.62f : denyut;
                selubung.color = warna;
                PasangKeKamera(glitch ? jitter : Vector2.zero);
            }
            else
            {
                PasangKeKamera(Vector2.zero);
            }
        }

        private IEnumerator JalankanPulih()
        {
            selubung.color = WarnaKilat;
            // Waktu tanpa timeScale agar fade tetap jalan bila game dijeda kelak.
            for (float t = 0f; t < DurasiPulih; t += Time.unscaledDeltaTime)
            {
                float kemajuan = t / DurasiPulih;
                selubung.color = Color.Lerp(WarnaKilat, new Color(1f, 1f, 1f, 0f), kemajuan);
                AturAlfaRetakan(1f - kemajuan);
                yield return null;
            }

            // Efek selesai: hapus objek agar LateUpdate berhenti dan tidak tersisa di scene.
            Destroy(gameObject);
        }

        private void OnDestroy()
        {
            foreach (SpriteRenderer r in retakan)
            {
                if (r != null)
                {
                    Destroy(r.gameObject);
                }
            }

            // Sprite hasil Sprite.Create bukan aset, jadi harus dibuang manual.
            if (sprite != null)
            {
                Destroy(sprite);
            }
        }

        private void PasangKeKamera(Vector2 geser)
        {
            if (kamera == null)
            {
                kamera = Camera.main;
                if (kamera == null)
                {
                    return;
                }
            }

            float tinggi = kamera.orthographicSize * 2f + 1f;
            float lebar = tinggi * kamera.aspect + 1f;
            Vector3 pusat = kamera.transform.position;
            transform.position = new Vector3(pusat.x + geser.x, pusat.y + geser.y, 0f);
            transform.localScale = new Vector3(lebar, tinggi, 1f);
        }
    }
}
