using UnityEngine;
using UnityEngine.InputSystem;

namespace TenseQuest.View
{
    // Menggerakkan karakter dengan WASD atau tombol panah, hanya di dalam lantai.
    [RequireComponent(typeof(SpriteRenderer))]
    public class PemainView : MonoBehaviour
    {
        [SerializeField] private SpriteRenderer lantai;
        [SerializeField] private float kecepatan = 5f;

        private SpriteRenderer gambar;
        private InputAction gerak;

        private void Awake()
        {
            gambar = GetComponent<SpriteRenderer>();
            gerak = InputSystem.actions.FindAction("Player/Move", true);
        }

        private void Update()
        {
            // Panjang arah dibatasi 1 supaya gerak diagonal tidak lebih cepat.
            Vector2 arah = Vector2.ClampMagnitude(gerak.ReadValue<Vector2>(), 1f);
            Vector3 posisi = transform.position + (Vector3)(arah * (kecepatan * Time.deltaTime));
            transform.position = BatasiKeLantai(posisi);
        }

        // Sisi kiri dan kanan karakter, serta kakinya, tetap di dalam lantai.
        // Kepala boleh menutupi latar, seperti tampak samping.
        private Vector3 BatasiKeLantai(Vector3 posisi)
        {
            Bounds area = lantai.bounds;
            Vector3 sisiBawahKiri = gambar.bounds.min - transform.position;
            Vector3 sisiAtasKanan = gambar.bounds.max - transform.position;

            posisi.x = Mathf.Clamp(posisi.x, area.min.x - sisiBawahKiri.x, area.max.x - sisiAtasKanan.x);
            posisi.y = Mathf.Clamp(posisi.y, area.min.y - sisiBawahKiri.y, area.max.y - sisiBawahKiri.y);
            return posisi;
        }
    }
}
