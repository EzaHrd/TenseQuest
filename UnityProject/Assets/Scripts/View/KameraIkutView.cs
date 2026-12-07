using TenseQuest.Model;
using UnityEngine;

namespace TenseQuest.View
{
    // Kamera 2D mengikuti target dengan peredaman halus, dibatasi tepi peta, dan dibulatkan ke grid piksel
    // (1/PPU) agar sprite tidak bergetar. Ukuran tampilan dibaca dari kamera, jadi benar di 16:9 maupun rasio lain.
    [RequireComponent(typeof(Camera))]
    public class KameraIkutView : MonoBehaviour
    {
        [SerializeField] private Transform target;
        [SerializeField] private Vector2 ukuranPeta = new Vector2(40f, 30f);
        [SerializeField] private Vector2 pusatPeta = Vector2.zero;
        [SerializeField] private float redaman = 12f;
        [SerializeField] private float pixelsPerUnit = 16f;

        private Camera kamera;

        public void Atur(Transform sasaran, Vector2 ukuran, Vector2 pusat)
        {
            target = sasaran;
            ukuranPeta = ukuran;
            pusatPeta = pusat;
        }

        // Posisi kamera yang sah untuk sebuah titik fokus: tidak memperlihatkan area di luar peta.
        private void Awake()
        {
            kamera = GetComponent<Camera>();
        }

        private void Start()
        {
            if (target != null)
            {
                Pasang(Tujuan(), true);
            }
        }

        private void LateUpdate()
        {
            if (target == null)
            {
                return;
            }

            Pasang(Tujuan(), false);
        }

        private Vector2 Tujuan()
        {
            float setengahTinggi = kamera.orthographicSize;
            var setengah = new Vector2(setengahTinggi * kamera.aspect, setengahTinggi);
            return new Vector2(
                BatasKamera.Batasi(target.position.x, setengah.x, ukuranPeta.x, pusatPeta.x),
                BatasKamera.Batasi(target.position.y, setengah.y, ukuranPeta.y, pusatPeta.y));
        }

        private void Pasang(Vector2 tujuan, bool langsung)
        {
            Vector2 sekarang = transform.position;
            Vector2 baru = langsung ? tujuan : Vector2.Lerp(sekarang, tujuan, 1f - Mathf.Exp(-redaman * Time.deltaTime));
            float langkah = 1f / pixelsPerUnit;
            baru.x = Mathf.Round(baru.x / langkah) * langkah;
            baru.y = Mathf.Round(baru.y / langkah) * langkah;
            transform.position = new Vector3(baru.x, baru.y, transform.position.z);
        }
    }
}
