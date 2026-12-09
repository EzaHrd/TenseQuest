using UnityEngine;
using UnityEngine.InputSystem;

namespace TenseQuest.View
{
    // Menggerakkan karakter secara 2D Top-Down (WASD / tombol panah) dengan Rigidbody2D & Collider2D.
    [RequireComponent(typeof(Rigidbody2D))]
    [RequireComponent(typeof(Collider2D))]
    public class TopDownPlayerView : MonoBehaviour
    {
        [SerializeField] private float kecepatanGerak = 5.4f;
        [SerializeField] private bool batasiKeLayarKamera = true;

        // Animasi 4 arah (mode piksel cadangan): tiap arah punya 3 bingkai. Kosong = pakai mode HD atau statis.
        [SerializeField] private Sprite[] spriteBawah;
        [SerializeField] private Sprite[] spriteAtas;
        [SerializeField] private Sprite[] spriteKiri;
        [SerializeField] private Sprite[] spriteKanan;
        [SerializeField] private float kecepatanAnimasi = 8f;

        // Mode visual HD-2D: anak Visual dengan gerakan langkah halus, miring, flipX, dan partikel debu pijakan.
        [SerializeField] private Transform visualKarakter;
        [SerializeField] private SpriteRenderer spriteKarakterHD;
        [SerializeField] private ParticleSystem debuLangkah;

        private Sprite[] arahSaatIni;
        private float waktuAnimasi;
        private Rigidbody2D rb;
        private SpriteRenderer spriteRenderer;
        private InputAction aksiGerak;
        private Vector2 inputArah;
        private bool gerakTerkunci;
        private float waktuLangkah;
        private Vector3 posisiLokalVisualAwal;
        private Vector3 skalaVisualAwal = Vector3.one;
        private float faseLangkahHD;
        private float waktuDebuBerikutnya;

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

            if (spriteKarakterHD == null && visualKarakter != null)
            {
                spriteKarakterHD = visualKarakter.GetComponent<SpriteRenderer>();
            }

            if (visualKarakter != null)
            {
                posisiLokalVisualAwal = visualKarakter.localPosition;
                skalaVisualAwal = visualKarakter.localScale;
            }

            spriteRenderer = spriteKarakterHD != null ? spriteKarakterHD : GetComponent<SpriteRenderer>();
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
            bool bergerak = inputArah.sqrMagnitude > 0.01f;
            if (bergerak)
            {
                waktuLangkah -= Time.deltaTime;
                if (waktuLangkah <= 0f)
                {
                    waktuLangkah = 0.36f;
                    Suara.Sfx(TenseQuest.Model.JenisSfx.Langkah);
                }
            }
            else
            {
                waktuLangkah = 0f;
            }

            if (visualKarakter != null)
            {
                PerbaruiVisualHD(bergerak);
                return;
            }

            if (spriteRenderer == null)
            {
                return;
            }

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
            }
            else
            {
                waktuAnimasi = 0f;
            }

            if (arahSaatIni == null || arahSaatIni.Length == 0)
            {
                return;
            }

            int[] urutan = { 1, 0, 2, 0 };
            int indeks = bergerak && arahSaatIni.Length >= 3 ? urutan[(int)waktuAnimasi % 4] : 0;
            spriteRenderer.sprite = arahSaatIni[Mathf.Min(indeks, arahSaatIni.Length - 1)];
        }

        private void PerbaruiVisualHD(bool bergerak)
        {
            if (spriteKarakterHD != null && Mathf.Abs(inputArah.x) > 0.08f)
            {
                spriteKarakterHD.flipX = inputArah.x < -0.08f;
            }

            if (bergerak)
            {
                faseLangkahHD += Time.deltaTime * 11.5f * Mathf.Clamp(inputArah.magnitude, 0.55f, 1f);
                float loncat = Mathf.Abs(Mathf.Sin(faseLangkahHD)) * 0.075f;
                float miring = Mathf.Sin(faseLangkahHD) * 4.2f;
                float regang = Mathf.Sin(faseLangkahHD * 2f) * 0.032f;

                visualKarakter.localPosition = new Vector3(
                    posisiLokalVisualAwal.x,
                    posisiLokalVisualAwal.y + loncat,
                    posisiLokalVisualAwal.z);
                visualKarakter.localRotation = Quaternion.Euler(0f, 0f, miring);
                visualKarakter.localScale = new Vector3(
                    skalaVisualAwal.x * (1f - regang * 0.6f),
                    skalaVisualAwal.y * (1f + regang),
                    skalaVisualAwal.z);

                if (debuLangkah != null && Time.time >= waktuDebuBerikutnya)
                {
                    debuLangkah.Emit(2);
                    waktuDebuBerikutnya = Time.time + 0.24f;
                }
            }
            else
            {
                faseLangkahHD = 0f;
                float napas = Mathf.Sin(Time.time * 1.8f * Mathf.PI) * 0.022f;
                visualKarakter.localPosition = Vector3.Lerp(visualKarakter.localPosition, posisiLokalVisualAwal, Time.deltaTime * 12f);
                visualKarakter.localRotation = Quaternion.Lerp(visualKarakter.localRotation, Quaternion.identity, Time.deltaTime * 12f);
                visualKarakter.localScale = new Vector3(
                    skalaVisualAwal.x * (1f - napas * 0.45f),
                    skalaVisualAwal.y * (1f + napas),
                    skalaVisualAwal.z);
            }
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
