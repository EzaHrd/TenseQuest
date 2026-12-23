using System;
using TenseQuest.Model;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using Random = UnityEngine.Random;

namespace TenseQuest.View
{
    // Pemain: WASD atau panah, Shift lari, Spasi lompat, Ctrl atau klik kanan berguling, J atau klik kiri menembak sihir.
    // Gerak memakai percepatan, lompat memakai v^2 = 2 g h. Pemain tidak bisa mati, hanya terpental.
    internal class PemainDuniaView : MonoBehaviour
    {
        private const float LajuJalan = 4.9f;
        private const float LajuLari = 8f;
        private const float TinggiLompat = 1.55f;
        private const float Gravitasi = 21f;
        private const float LajuGuling = 12.5f;
        private const float LamaGuling = 0.36f;

        private static readonly int IdKilat = Shader.PropertyToID("_Kilat");
        private static readonly int IdKostum = Shader.PropertyToID("_Kostum");

        private CharacterController cc;
        private SpriteRenderer gambar;
        private Material bahan;
        private Transform bayangan;
        private Vector2 arah;
        private Vector3 laju;
        private Vector3 dorongan;
        private string sisi = "Depan";
        private float fase;
        private int langkahTerakhir;
        private float sisaGuling, jedaGuling, sisaSihir, jedaSihir, sisaTerpental, kebal, toleransi, tekanLompat, gepeng, kilat;
        private Vector2 arahGuling;
        private bool dikunci;
        private bool diUdara;
        private string pose;

        public Action Tembak;            // diisi DuniaView: melepas sihir ke arah Bidik
        public Action Terkena;
        public Vector3 Bidik { get; private set; } = Vector3.back;
        public float PengaliLaju { get; set; } = 1f;

        public static PemainDuniaView Buat(Transform induk, Vector2 posisi)
        {
            var go = new GameObject("Pemain") { layer = 2 };
            go.transform.SetParent(induk, false);
            go.transform.position = AlatDunia.D(posisi, 0.3f);
            var p = go.AddComponent<PemainDuniaView>();
            p.cc = go.AddComponent<CharacterController>();
            p.cc.radius = 0.3f;
            p.cc.height = 1.6f;
            p.cc.center = new Vector3(0f, 0.84f, 0f);
            p.cc.stepOffset = 0.45f;
            p.cc.slopeLimit = 52f;
            p.cc.skinWidth = 0.04f;
            p.cc.minMoveDistance = 0f;
            p.bayangan = AlatDunia.Bayangan(induk, Vector3.zero, 1f).transform;
            p.gambar = AlatDunia.Gambar(go.transform, "Gambar", "Tokoh/Pemain_Depan_0", Vector3.zero);
            p.bahan = new Material(p.gambar.sharedMaterial);
            p.gambar.sharedMaterial = p.bahan;
            p.GantiKostum(SesiGame.Kampanye.Kostum);
            return p;
        }

        public bool Dikunci
        {
            get => dikunci;
            set
            {
                dikunci = value;
                if (!value) return;
                arah = Vector2.zero;
                sisaGuling = 0f;
            }
        }

        public Vector2 Posisi => AlatDunia.Datar(transform.position);
        public Vector3 Dada => transform.position + Vector3.up * 1.05f;
        public bool Bergerak => arah.sqrMagnitude > 0.01f;
        public bool DiUdara => diUdara;
        public bool Kebal => kebal > 0f || sisaGuling > 0f || dikunci;
        public Vector3 Kecepatan => cc.velocity;

        public void GantiKostum(string id)
        {
            bahan.SetVector(IdKostum, RonaKostum(id));
        }

        // Hanya kain birunya yang berganti rona: (rona tujuan, kejenuhan, terang, aktif).
        private static Vector4 RonaKostum(string id) => id == "merah" ? new Vector4(0.99f, 1.15f, 0.95f, 1f) : id == "hijau" ? new Vector4(0.36f, 0.95f, 0.9f, 1f) :
                id == "ungu" ? new Vector4(0.77f, 1f, 1f, 1f) : id == "fajar" ? new Vector4(0.91f, 0.95f, 1.15f, 1f) : id == "perak" ? new Vector4(0.6f, 0.12f, 1.45f, 1f) : id == "emas" ? new Vector4(0.115f, 1.15f, 1.35f, 1f) : Vector4.zero;

        public static Material BahanKostum(string id)
        {
            var m = new Material(AsetHD.Bahan("KostumUI"));
            m.SetVector(IdKostum, RonaKostum(id));
            return m;
        }

        public void Pindah(Vector2 posisi)
        {
            cc.enabled = false;
            transform.position = AtasTanah(posisi);
            cc.enabled = true;
            laju = dorongan = Vector3.zero;
        }

        // Di dalam kota ada teras dan tangga, jadi ketinggian dicek dengan sinar lebih dulu.
        public static Vector3 AtasTanah(Vector2 p)
        {
            Vector3 a = AlatDunia.D(p, 0.05f);
            if (Physics.Raycast(a + Vector3.up * 1.6f, Vector3.down, out RaycastHit h, 6f, ~(1 << 2), QueryTriggerInteraction.Ignore)) a.y = h.point.y + 0.05f;
            return a;
        }

        public void Hadap(Vector2 titik)
        {
            PilihSisi(titik - Posisi);
            Pasang(sisi + "_0");
        }

        // Memaksa satu pose, misalnya bersorak saat zona pulih. Null = kembali normal.
        public void AturPose(string p) => pose = p;

        public void Sihir(Vector3 ke)
        {
            Bidik = (ke - Dada).normalized;
            PilihSisi(AlatDunia.Datar(Bidik));
            sisaSihir = 0.35f;
        }

        // Kembalian true bila serangan mengenai (pemain tidak sedang berguling atau kebal).
        public bool Serang(Vector3 dari, float kuat = 9f)
        {
            if (Kebal || sisaTerpental > 0f) return false;
            Vector3 d = transform.position - dari;
            d.y = 0f;
            d = d.sqrMagnitude < 0.01f ? Vector3.back : d.normalized;
            dorongan = d * kuat;
            laju.y = 5.5f;
            sisaTerpental = 0.42f;
            kebal = 1.5f;
            kilat = 1f;
            Suara.Sfx(JenisSfx.Benturan);
            Partikel.Ledak(Dada, 18, UiKode.Merah, 5f);
            KameraDunia.Aktif?.Getar(0.22f);
            KameraDunia.Aktif?.Hentak(d * 4f);
            Jeda.Henti(0.06f);
            Terkena?.Invoke();
            return true;
        }

        public void Lontar(float v)
        {
            laju.y = v;
            diUdara = true;
        }

        private void PilihSisi(Vector2 d)
        {
            if (d.sqrMagnitude < 0.0001f) return;
            if (Mathf.Abs(d.x) > Mathf.Abs(d.y) * 0.9f)
            {
                sisi = "Samping";
                gambar.flipX = d.x < 0f;
            }
            else
            {
                sisi = d.y > 0f ? "Belakang" : "Depan";
                gambar.flipX = false;
            }
        }

        private void Pasang(string nama) => gambar.sprite = AsetHD.Gambar("Tokoh/Pemain_" + nama);

        private static bool DiAtasUi => EventSystem.current != null && EventSystem.current.IsPointerOverGameObject();

        private void Update()
        {
            float dt = Time.deltaTime;
            if (dt <= 0f) return;
            Keyboard k = Keyboard.current;
            Mouse m = Mouse.current;
            arah = Vector2.zero;
            bool lari = false, lompat = false, tahanLompat = false, guling = false, tembak = false, denganTikus = false;
            if (!dikunci && k != null && sisaTerpental <= 0f)
            {
                if (k.aKey.isPressed || k.leftArrowKey.isPressed) arah.x -= 1f;
                if (k.dKey.isPressed || k.rightArrowKey.isPressed) arah.x += 1f;
                if (k.sKey.isPressed || k.downArrowKey.isPressed) arah.y -= 1f;
                if (k.wKey.isPressed || k.upArrowKey.isPressed) arah.y += 1f;
                arah = Vector2.ClampMagnitude(arah, 1f);
                lari = k.shiftKey.isPressed;
                lompat = k.spaceKey.wasPressedThisFrame;
                tahanLompat = k.spaceKey.isPressed;
                bool tikus = m != null && !DiAtasUi;
                guling = k.ctrlKey.wasPressedThisFrame || k.kKey.wasPressedThisFrame || tikus && m.rightButton.wasPressedThisFrame;
                denganTikus = tikus && m.leftButton.isPressed;
                tembak = k.jKey.isPressed || denganTikus;
            }

            sisaSihir -= dt;
            jedaSihir -= dt;
            jedaGuling -= dt;
            sisaTerpental -= dt;
            kebal -= dt;
            toleransi = cc.isGrounded ? 0.12f : toleransi - dt;
            tekanLompat = lompat ? 0.13f : tekanLompat - dt;

            if (guling && sisaGuling <= 0f && jedaGuling <= 0f)
            {
                arahGuling = Bergerak ? arah.normalized : ArahHadap();
                sisaGuling = LamaGuling;
                jedaGuling = 0.62f;
                Suara.Sfx(JenisSfx.Mekar);
                Partikel.Debu(transform.position, 10, new Color(1f, 0.97f, 0.9f, 0.55f), 2f);
            }

            if (tembak && jedaSihir <= 0f && sisaGuling <= 0f && Tembak != null)
            {
                jedaSihir = 0.27f;
                sisaSihir = 0.3f;
                Bidik = CariBidik(denganTikus, m);
                PilihSisi(AlatDunia.Datar(Bidik));
                dorongan -= Bidik * 1.6f;
                Tembak();
            }

            Gerak(dt, lari, tahanLompat);
            Animasi(dt, lari);
        }

        public Vector2 ArahHadap() => sisi == "Samping" ? new Vector2(gambar.flipX ? -1f : 1f, 0f) : new Vector2(0f, sisi == "Belakang" ? 1f : -1f);

        // Bidikan dibantu: sasaran terdekat di sekitar arah yang dituju mendapat prioritas.
        private Vector3 CariBidik(bool denganTikus, Mouse m)
        {
            Vector3 d = AlatDuniaArah(Bergerak ? arah.normalized : ArahHadap());
            if (denganTikus)
            {
                Ray r = KameraDunia.Aktif.Kamera.ScreenPointToRay(m.position.ReadValue());
                if (new Plane(Vector3.up, Dada).Raycast(r, out float j) && j < 90f)
                {
                    Vector3 q = r.GetPoint(j) - Dada;
                    if (q.sqrMagnitude > 0.2f) d = q.normalized;
                }
            }

            Sasaran s = Sasaran.Cari(Dada, d, 17f, denganTikus ? 16f : 65f);
            return s != null ? (s.Pusat - Dada).normalized : d;
        }

        private static Vector3 AlatDuniaArah(Vector2 d) => new Vector3(d.x, 0f, d.y);

        private void Gerak(float dt, bool lari, bool tahanLompat)
        {
            Vector2 tuju = arah * ((lari ? LajuLari : LajuJalan) * PengaliLaju);
            if (sisaGuling > 0f)
            {
                sisaGuling -= dt;
                tuju = arahGuling * (LajuGuling * Mathf.Lerp(0.5f, 1f, sisaGuling / LamaGuling));
                if (Time.frameCount % 3 == 0) Bayang();
            }

            if (sisaTerpental > 0f) tuju = Vector2.zero;
            float a = 1f - Mathf.Exp(-(sisaGuling > 0f ? 40f : cc.isGrounded ? 15f : 6f) * dt);
            laju.x = Mathf.Lerp(laju.x, tuju.x, a);
            laju.z = Mathf.Lerp(laju.z, tuju.y, a);

            if (tekanLompat > 0f && toleransi > 0f && sisaGuling <= 0f)
            {
                laju.y = Mathf.Sqrt(2f * Gravitasi * TinggiLompat);
                tekanLompat = toleransi = 0f;
                gepeng = -0.16f;
                Suara.Sfx(JenisSfx.Langkah);
                Partikel.Debu(transform.position, 8, new Color(1f, 0.97f, 0.9f, 0.5f), 1.4f);
            }

            float g = Gravitasi * (laju.y > 0f && !tahanLompat ? 1.7f : laju.y < 0f ? 1.35f : 1f);
            laju.y = cc.isGrounded && laju.y < 0f ? -3f : Mathf.Max(-26f, laju.y - g * dt);
            dorongan *= Mathf.Exp(-6.5f * dt);
            bool tadi = diUdara;
            float jatuh = laju.y;
            cc.Move((laju + dorongan) * dt);
            diUdara = !cc.isGrounded && toleransi <= 0f;
            if (tadi && !diUdara && jatuh < -5f)
            {
                gepeng = Mathf.Clamp(-jatuh * 0.02f, 0.08f, 0.26f);
                Partikel.Debu(transform.position, 12, new Color(1f, 0.97f, 0.9f, 0.55f), 1.8f);
                Suara.Sfx(JenisSfx.Langkah);
            }

            if (transform.position.y < -7f) Pindah(AlatDunia.V(AlatDunia.Peta.Mulai)); // jaga-jaga bila keluar dari medan
        }

        // Balok teka-teki terdorong: massa besar bergerak lebih lambat.
        private void OnControllerColliderHit(ControllerColliderHit h)
        {
            Rigidbody b = h.rigidbody;
            if (b == null || b.isKinematic || h.moveDirection.y < -0.4f) return;
            Vector3 d = Mathf.Abs(h.moveDirection.x) > Mathf.Abs(h.moveDirection.z) ? new Vector3(Mathf.Sign(h.moveDirection.x), 0f, 0f) : new Vector3(0f, 0f, Mathf.Sign(h.moveDirection.z));
            Vector3 v = d * Mathf.Min(3f, 46f / b.mass);
            b.linearVelocity = new Vector3(v.x, b.linearVelocity.y, v.z);
        }

        private void Bayang()
        {
            SpriteRenderer s = AlatDunia.Gambar(transform.parent, "Bayang", "Tokoh/Pemain_Depan_0", gambar.transform.position, true);
            s.sprite = gambar.sprite;
            s.flipX = gambar.flipX;
            s.transform.localRotation = gambar.transform.localRotation;
            s.color = new Color(0.55f, 0.85f, 1f, 0.55f);
            s.gameObject.AddComponent<MemudarLaluHilang>().Umur = 0.28f;
        }

        private void Animasi(float dt, bool lari)
        {
            float condong = 0f, naik = 0f;
            if (Bergerak && sisaSihir <= 0f && sisaGuling <= 0f) PilihSisi(arah);
            if (pose != null) Pasang(pose);
            else if (sisaTerpental > 0f)
            {
                Pasang("Terpental");
                condong = 14f;
            }
            else if (sisaGuling > 0f)
            {
                Pasang("Guling");
                gambar.flipX = arahGuling.x < -0.1f || arahGuling.x < 0.1f && gambar.flipX;
                condong = -360f * (1f - sisaGuling / LamaGuling) * (gambar.flipX ? -1f : 1f);
            }
            else if (sisaSihir > 0f) Pasang(sisi + "_Sihir");
            else if (diUdara)
            {
                if (sisi == "Belakang") Pasang("Belakang_1"); else Pasang("Lompat");
                condong = -laju.x * 1.1f;
            }
            else if (Bergerak)
            {
                float v = new Vector2(cc.velocity.x, cc.velocity.z).magnitude;
                fase += dt * Mathf.Clamp(v, 2f, 9f) * 1.55f;
                int f = Mathf.FloorToInt(fase) % 4;
                bool cepat = lari && v > 6f;
                if (sisi == "Samping") Pasang(cepat && f % 2 == 0 ? "Lari" : "Samping_" + (1 + f));
                else Pasang(sisi + (f == 0 ? "_1" : f == 2 ? "_2" : "_0"));
                naik = Mathf.Abs(Mathf.Sin(fase * Mathf.PI / 2f)) * (cepat ? 0.09f : 0.045f);
                condong = -laju.x * (cepat ? 1.3f : 0.6f);
                if (f != langkahTerakhir && f % 2 == 1)
                {
                    Suara.Sfx(JenisSfx.Langkah);
                    if (cepat || Random.value < 0.6f) Partikel.Debu(transform.position - AlatDuniaArah(arah) * 0.2f, cepat ? 4 : 2, new Color(1f, 0.97f, 0.9f, 0.4f), 0.8f);
                }

                langkahTerakhir = f;
            }
            else
            {
                fase = 0f;
                Pasang(sisi + "_0");
                naik = 0f;
            }

            gepeng = Mathf.Lerp(gepeng, 0f, 1f - Mathf.Exp(-11f * dt));
            float napas = Bergerak || diUdara ? 0f : Mathf.Sin(Time.time * 2.3f) * 0.012f;
            float poros = sisaGuling > 0f ? 0.8f : 0f;
            Quaternion q = Quaternion.Euler(0f, 0f, condong);
            gambar.transform.localScale = new Vector3(1f + gepeng - napas, 1f - gepeng + napas, 1f);
            gambar.transform.localRotation = q;
            gambar.transform.localPosition = new Vector3(0f, naik + poros, 0f) - q * new Vector3(0f, poros, 0f);
            kilat = Mathf.MoveTowards(kilat, 0f, dt * 5f);
            bahan.SetFloat(IdKilat, kilat * kilat * 0.6f);
            gambar.color = new Color(1f, 1f, 1f, kebal > 0f && sisaTerpental <= 0f && Mathf.Sin(Time.time * 32f) > 0f ? 0.45f : 1f);

            Vector3 t = AtasTanah(Posisi);
            float tinggi = Mathf.Max(0f, transform.position.y - t.y);
            bayangan.position = new Vector3(t.x, Mathf.Min(t.y, transform.position.y) + 0.03f, t.z);
            bayangan.localScale = Vector3.one * (1f / AsetHD.Gambar("Efek/Bayangan").bounds.size.x * Mathf.Lerp(1f, 0.55f, tinggi / 2.5f));
        }
    }

    // Jejak bayangan yang memudar.
    internal class MemudarLaluHilang : MonoBehaviour
    {
        public float Umur = 0.3f;
        private float t;
        private SpriteRenderer s;
        private Color awal;

        private void Start()
        {
            s = GetComponent<SpriteRenderer>();
            awal = s.color;
        }

        private void Update()
        {
            t += Time.deltaTime / Umur;
            s.color = new Color(awal.r, awal.g, awal.b, awal.a * (1f - t));
            if (t >= 1f) Destroy(gameObject);
        }
    }

    // Waktu berhenti sekejap saat benturan keras, supaya pukulan terasa.
    internal class Jeda : MonoBehaviour
    {
        private static Jeda aktif;
        private float sisa;
        private float semula = 1f;

        public static void Henti(float detik)
        {
            if (SesiGame.Pengaturan.KurangiGerak) return;
            if (aktif == null) aktif = new GameObject("Jeda").AddComponent<Jeda>();
            if (aktif.sisa <= 0f) aktif.semula = Time.timeScale;
            aktif.sisa = Mathf.Max(aktif.sisa, detik);
            Time.timeScale = 0.04f * aktif.semula;
        }

        private void Update()
        {
            if (sisa <= 0f) return;
            sisa -= Time.unscaledDeltaTime;
            if (sisa <= 0f) Time.timeScale = semula;
        }

        private void OnDestroy()
        {
            if (sisa > 0f) Time.timeScale = semula;
        }
    }
}
