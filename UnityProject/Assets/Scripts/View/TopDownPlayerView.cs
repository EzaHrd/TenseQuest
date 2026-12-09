using UnityEngine;
using UnityEngine.InputSystem;

namespace TenseQuest.View
{
    // Menggerakkan karakter secara 2D Top-Down (WASD / tombol panah) dengan Rigidbody2D, animasi langkah halus, dan debu pijakan.
    [RequireComponent(typeof(Rigidbody2D))]
    [RequireComponent(typeof(Collider2D))]
    public class TopDownPlayerView : MonoBehaviour
    {
        [SerializeField] private float kecepatanGerak = 5.4f;
        [SerializeField] private bool batasiKeLayarKamera = true;
        [SerializeField] private Transform visualKarakter;
        [SerializeField] private SpriteRenderer spriteKarakter;
        [SerializeField] private ParticleSystem debuLangkah;

        private Rigidbody2D rb;
        private InputAction aksiGerak;
        private Vector2 inputArah;
        private bool gerakTerkunci;
        private Vector3 posisiLokalVisualAwal;
        private Vector3 skalaVisualAwal = Vector3.one;
        private float faseLangkah;
        private float waktuEmisiDebuBerikutnya;

        public bool GerakTerkunci => gerakTerkunci;

        private void Awake()
        {
            rb = GetComponent<Rigidbody2D>();
            rb.gravityScale = 0f;
            rb.constraints = RigidbodyConstraints2D.FreezeRotation;

            if (visualKarakter == null)
            {
                Transform anakVisual = transform.Find("Visual");
                if (anakVisual != null)
                {
                    visualKarakter = anakVisual;
                }
            }

            if (spriteKarakter == null)
            {
                spriteKarakter = visualKarakter != null
                    ? visualKarakter.GetComponent<SpriteRenderer>()
                    : GetComponent<SpriteRenderer>();
            }

            if (visualKarakter != null)
            {
                posisiLokalVisualAwal = visualKarakter.localPosition;
                skalaVisualAwal = visualKarakter.localScale;
            }
            else
            {
                skalaVisualAwal = transform.localScale;
            }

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
            }
            else
            {
                inputArah = Vector2.ClampMagnitude(aksiGerak.ReadValue<Vector2>(), 1f);
            }

            PerbaruiVisualKarakter();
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

        private void PerbaruiVisualKarakter()
        {
            bool sedangBerjalan = inputArah.sqrMagnitude > 0.01f;

            if (spriteKarakter != null && Mathf.Abs(inputArah.x) > 0.08f)
            {
                spriteKarakter.flipX = inputArah.x < -0.08f;
            }

            if (visualKarakter == null)
            {
                return;
            }

            if (sedangBerjalan)
            {
                faseLangkah += Time.deltaTime * 11.5f * Mathf.Clamp(inputArah.magnitude, 0.55f, 1f);
                float loncat = Mathf.Abs(Mathf.Sin(faseLangkah)) * 0.075f;
                float miring = Mathf.Sin(faseLangkah) * 4.2f;
                float regang = Mathf.Sin(faseLangkah * 2f) * 0.032f;

                visualKarakter.localPosition = new Vector3(
                    posisiLokalVisualAwal.x,
                    posisiLokalVisualAwal.y + loncat,
                    posisiLokalVisualAwal.z);
                visualKarakter.localRotation = Quaternion.Euler(0f, 0f, miring);
                visualKarakter.localScale = new Vector3(
                    skalaVisualAwal.x * (1f - regang * 0.6f),
                    skalaVisualAwal.y * (1f + regang),
                    skalaVisualAwal.z);

                if (debuLangkah != null && Time.time >= waktuEmisiDebuBerikutnya)
                {
                    debuLangkah.Emit(2);
                    waktuEmisiDebuBerikutnya = Time.time + 0.24f;
                }
            }
            else
            {
                faseLangkah = 0f;
                float napas = Mathf.Sin(Time.time * 1.8f * Mathf.PI) * 0.022f;
                visualKarakter.localPosition = Vector3.Lerp(
                    visualKarakter.localPosition,
                    posisiLokalVisualAwal,
                    Time.deltaTime * 12f);
                visualKarakter.localRotation = Quaternion.Lerp(
                    visualKarakter.localRotation,
                    Quaternion.identity,
                    Time.deltaTime * 12f);
                visualKarakter.localScale = new Vector3(
                    skalaVisualAwal.x * (1f - napas * 0.45f),
                    skalaVisualAwal.y * (1f + napas),
                    skalaVisualAwal.z);
            }
        }

        private Vector2 BatasiKeKamera(Vector2 posisi, Camera kamera)
        {
            float setengahTinggi = kamera.orthographicSize;
            float setengahLebar = setengahTinggi * kamera.aspect;
            Vector3 pusatKamera = kamera.transform.position;

            Vector2 ekstensi = spriteKarakter != null
                ? (Vector2)spriteKarakter.bounds.extents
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
