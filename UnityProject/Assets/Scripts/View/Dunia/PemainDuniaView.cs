using TenseQuest.Model;
using UnityEngine;
using UnityEngine.InputSystem;

namespace TenseQuest.View
{
    // Pemain: WASD atau panah, Shift untuk lari. Rigidbody2D di bidang X-Y, animasi 4 bingkai per arah.
    internal class PemainDuniaView : MonoBehaviour
    {
        private const float Laju = 5.4f;
        private const float PengaliLari = 1.55f;

        private readonly Sprite[] depan = new Sprite[4];
        private readonly Sprite[] belakang = new Sprite[4];
        private readonly Sprite[] samping = new Sprite[4];
        private Rigidbody2D rb;
        private SpriteRenderer gambar;
        private Vector2 arah;
        private Sprite[] hadap;
        private float fase;
        private int bingkaiLangkah = -1;
        private bool dikunci;

        public static PemainDuniaView Buat(Transform induk, Vector2 posisi)
        {
            var go = new GameObject("Pemain");
            go.transform.SetParent(induk, false);
            go.transform.position = posisi;
            var p = go.AddComponent<PemainDuniaView>();
            p.rb = go.AddComponent<Rigidbody2D>();
            p.rb.gravityScale = 0f;
            p.rb.constraints = RigidbodyConstraints2D.FreezeRotation;
            p.rb.interpolation = RigidbodyInterpolation2D.Interpolate;
            p.rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
            var c = go.AddComponent<CapsuleCollider2D>();
            c.direction = CapsuleDirection2D.Horizontal;
            c.size = new Vector2(0.56f, 0.36f);
            c.offset = new Vector2(0f, 0.18f);
            c.sharedMaterial = new PhysicsMaterial2D("Licin") { friction = 0f, bounciness = 0f };
            AlatDunia.Bayangan(go.transform, new Vector2(0f, 0.06f));
            p.gambar = AlatDunia.Gambar(go.transform, "Gambar", "Tokoh/Pemain_Depan_0", Vector2.zero, 0);
            p.GantiKostum(SesiGame.Kampanye.Kostum);
            return p;
        }

        public bool Dikunci
        {
            get => dikunci;
            set
            {
                dikunci = value;
                if (value) arah = rb.linearVelocity = Vector2.zero;
            }
        }

        public Vector2 Posisi => transform.position;
        public bool Bergerak => arah.sqrMagnitude > 0.01f;

        public void GantiKostum(string id)
        {
            // Kostum lain memakai folder yang sama dengan akhiran warna; bila belum ada, kembali ke biru.
            string akar = id != "biru" && Aset32.Coba($"Kostum/{id}_Depan_0") != null ? $"Kostum/{id}_" : "Tokoh/Pemain_";
            for (int i = 0; i < 4; i++)
            {
                depan[i] = Aset32.Gambar($"{akar}Depan_{i}");
                belakang[i] = Aset32.Gambar($"{akar}Belakang_{i}");
                samping[i] = Aset32.Gambar($"{akar}Samping_{i}");
            }

            hadap = depan;
            gambar.sprite = hadap[0];
        }

        public void Pindah(Vector2 posisi)
        {
            rb.position = posisi;
            transform.position = posisi;
        }

        public void Hadap(Vector2 titik)
        {
            Vector2 d = titik - Posisi;
            PilihHadap(d);
            gambar.sprite = hadap[0];
        }

        private void PilihHadap(Vector2 d)
        {
            if (Mathf.Abs(d.x) > Mathf.Abs(d.y) * 0.95f)
            {
                hadap = samping;
                gambar.flipX = d.x < 0f;
            }
            else
            {
                hadap = d.y > 0f ? belakang : depan;
                gambar.flipX = false;
            }
        }

        private void Update()
        {
            Keyboard k = Keyboard.current;
            arah = Vector2.zero;
            bool lari = false;
            if (!dikunci && k != null)
            {
                if (k.aKey.isPressed || k.leftArrowKey.isPressed) arah.x -= 1f;
                if (k.dKey.isPressed || k.rightArrowKey.isPressed) arah.x += 1f;
                if (k.sKey.isPressed || k.downArrowKey.isPressed) arah.y -= 1f;
                if (k.wKey.isPressed || k.upArrowKey.isPressed) arah.y += 1f;
                arah = Vector2.ClampMagnitude(arah, 1f);
                lari = k.shiftKey.isPressed;
            }

            if (Bergerak)
            {
                PilihHadap(arah);
                fase += Time.deltaTime * (lari ? 12f : 8f);
                int f = Mathf.FloorToInt(fase) % 4;
                gambar.sprite = hadap[f];
                if (f != bingkaiLangkah && f % 2 == 1)
                {
                    Suara.Sfx(JenisSfx.Langkah);
                    PartikelPiksel.Pancar(Posisi + new Vector2(Random.Range(-0.15f, 0.15f), 0.05f), -arah * 0.6f + Vector2.up * 0.5f, 1.5f, 0.35f,
                        new Color(1f, 0.96f, 0.86f, 0.55f), "Kotak2", float.NaN, AlatDunia.UrutBayangan + 1);
                }

                bingkaiLangkah = f;
            }
            else
            {
                fase = 0f;
                bingkaiLangkah = -1;
                gambar.sprite = hadap[0];
            }

            rb.linearVelocity = arah * (Laju * (lari ? PengaliLari : 1f));
            gambar.sortingOrder = AlatDunia.Urut(transform.position.y);
            gambar.transform.position = AlatDunia.Snap(transform.position);
        }
    }
}
