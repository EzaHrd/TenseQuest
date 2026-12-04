using UnityEngine;

namespace TenseQuest.View
{
    // Kamera 2D Top-Down yang mengikuti pemain secara halus dan tertahan di dalam batas peta (mis. 40x30).
    [RequireComponent(typeof(Camera))]
    public class CameraFollow2DView : MonoBehaviour
    {
        [SerializeField] private Transform target;
        [SerializeField] private Rect batasDunia = new Rect(-20f, -15f, 40f, 30f);
        [SerializeField] private float waktuHalus = 0.14f;

        private Camera kamera;
        private Vector2 kecepatanSaatIni;

        private void Awake()
        {
            kamera = GetComponent<Camera>();
        }

        private void LateUpdate()
        {
            if (target == null || kamera == null)
            {
                return;
            }

            Vector2 posisiTarget = Vector2.SmoothDamp(
                transform.position,
                target.position,
                ref kecepatanSaatIni,
                waktuHalus);

            posisiTarget = BatasiKeDunia(posisiTarget);
            transform.position = new Vector3(posisiTarget.x, posisiTarget.y, transform.position.z);
        }

        public void LompatKeTarget()
        {
            if (target == null)
            {
                return;
            }

            if (kamera == null)
            {
                kamera = GetComponent<Camera>();
            }

            kecepatanSaatIni = Vector2.zero;
            Vector2 p = BatasiKeDunia(target.position);
            transform.position = new Vector3(p.x, p.y, transform.position.z);
        }

        private Vector2 BatasiKeDunia(Vector2 posisi)
        {
            if (kamera == null || !kamera.orthographic)
            {
                return posisi;
            }

            float setengahTinggi = kamera.orthographicSize;
            float setengahLebar = setengahTinggi * kamera.aspect;

            float minX = batasDunia.xMin + setengahLebar;
            float maxX = batasDunia.xMax - setengahLebar;
            float minY = batasDunia.yMin + setengahTinggi;
            float maxY = batasDunia.yMax - setengahTinggi;

            posisi.x = minX <= maxX ? Mathf.Clamp(posisi.x, minX, maxX) : batasDunia.center.x;
            posisi.y = minY <= maxY ? Mathf.Clamp(posisi.y, minY, maxY) : batasDunia.center.y;
            return posisi;
        }
    }
}
