using UnityEngine;
using UnityEngine.InputSystem;

namespace TenseQuest.View
{
    // Menggerakkan karakter secara 2D Top-Down (WASD / tombol panah) dengan Rigidbody2D & Collider2D.
    [RequireComponent(typeof(Rigidbody2D))]
    [RequireComponent(typeof(Collider2D))]
    public class TopDownPlayerView : MonoBehaviour
    {
        [SerializeField] private float kecepatanGerak = 5f;
        [SerializeField] private bool batasiKeLayarKamera = true;

        // Animasi 4 arah: tiap arah punya 3 bingkai (diam, langkah 1, langkah 2). Kosong = tanpa animasi.
        [SerializeField] private Sprite[] spriteBawah;
        [SerializeField] private Sprite[] spriteAtas;
        [SerializeField] private Sprite[] spriteKiri;
        [SerializeField] private Sprite[] spriteKanan;
        [SerializeField] private float kecepatanAnimasi = 8f;

        private Sprite[] arahSaatIni;
        private float waktuAnimasi;
        private Rigidbody2D rb;
        private SpriteRenderer spriteRenderer;
        private InputAction aksiGerak;
        private Vector2 inputArah;
        private bool gerakTerkunci;
        private float waktuLangkah;

        public bool GerakTerkunci => gerakTerkunci;

        private void Awake()
        {
            rb = GetComponent<Rigidbody2D>();
            rb.gravityScale = 0f;
            rb.constraints = RigidbodyConstraints2D.FreezeRotation;

            spriteRenderer = GetComponent<SpriteRenderer>();
            if (InputSystem.actions != null)
            {
                aksiGerak = InputSystem.actions.FindAction("Player/Move", false);
            }
        }

        private void OnEnable()
        {
            aksiGerak?.Enable();
        }

        private void Update()
        {
            if (gerakTerkunci || aksiGerak == null)
            {
                inputArah = Vector2.zero;
                PerbaruiAnimasi();
                return;
            }

            inputArah = Vector2.ClampMagnitude(aksiGerak.ReadValue<Vector2>(), 1f);
            PerbaruiAnimasi();
        }

        private void PerbaruiAnimasi()
        {
            if (spriteRenderer == null)
            {
                return;
            }

            bool bergerak = inputArah.sqrMagnitude > 0.01f;
            if (bergerak)
            {
                Sprite[] baru = Mathf.Abs(inputArah.x) > Mathf.Abs(inputArah.y)
                    ? (inputArah.x > 0f ? spriteKanan : spriteKiri)
                    : (inputArah.y > 0f ? spriteAtas : spriteBawah);
                if (baru != null && baru.Length > 0)
                {
                    arahSaatIni = baru;
                }

                waktuAnimasi += Time.deltaTime * kecepatanAnimasi;

                waktuLangkah -= Time.deltaTime;
                if (waktuLangkah <= 0f)
                {
                    waktuLangkah = 0.36f;
                    Suara.Sfx(TenseQuest.Model.JenisSfx.Langkah);
                }
            }
            else
            {
                waktuAnimasi = 0f;
                waktuLangkah = 0f;
            }

            if (arahSaatIni == null || arahSaatIni.Length == 0)
            {
                return;
            }

            // Urutan langkah: diam, kaki 1, diam, kaki 2.
            int[] urutan = { 1, 0, 2, 0 };
            int indeks = bergerak && arahSaatIni.Length >= 3 ? urutan[(int)waktuAnimasi % 4] : 0;
            spriteRenderer.sprite = arahSaatIni[Mathf.Min(indeks, arahSaatIni.Length - 1)];
        }

        private void FixedUpdate()
        {
            if (gerakTerkunci)
            {
                rb.linearVelocity = Vector2.zero;
                return;
            }

            Vector2 posisiTarget = rb.position + inputArah * (kecepatanGerak * Time.fixedDeltaTime);
            if (batasiKeLayarKamera && Camera.main != null && Camera.main.orthographic)
            {
                posisiTarget = BatasiKeKamera(posisiTarget, Camera.main);
            }

            rb.MovePosition(posisiTarget);
        }

        public void SetMovementLocked(bool terkunci)
        {
            gerakTerkunci = terkunci;
            if (terkunci && rb != null)
            {
                inputArah = Vector2.zero;
                rb.linearVelocity = Vector2.zero;
            }
        }

        private Vector2 BatasiKeKamera(Vector2 posisi, Camera kamera)
        {
            float setengahTinggi = kamera.orthographicSize;
            float setengahLebar = setengahTinggi * kamera.aspect;
            Vector3 pusatKamera = kamera.transform.position;

            Vector2 ekstensi = spriteRenderer != null
                ? (Vector2)spriteRenderer.bounds.extents
                : new Vector2(0.4f, 0.4f);

            float minX = pusatKamera.x - setengahLebar + ekstensi.x;
            float maxX = pusatKamera.x + setengahLebar - ekstensi.x;
            float minY = pusatKamera.y - setengahTinggi + ekstensi.y;
            float maxY = pusatKamera.y + setengahTinggi - ekstensi.y;

            posisi.x = Mathf.Clamp(posisi.x, minX, maxX);
            posisi.y = Mathf.Clamp(posisi.y, minY, maxY);
            return posisi;
        }
    }
}
