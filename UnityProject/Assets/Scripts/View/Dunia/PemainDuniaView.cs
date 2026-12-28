using System;
using TenseQuest.Model;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

namespace TenseQuest.View
{
    // Pemain 3D: WASD atau panah (mengikuti arah kamera), Shift lari, Spasi lompat, Ctrl atau klik kanan berguling,
    // J atau klik kiri menyerang (tahan untuk Ledakan Waktu), Q atau 1/2 mengganti senjata. Bagian bertarungnya ada di PemainTempur.
    // Gerak memakai percepatan, lompat memakai v^2 = 2 g h, badan condong mengikuti percepatan. Pemain tidak bisa mati, hanya terpental.
    internal partial class PemainDuniaView : MonoBehaviour
    {
        private const float LajuJalan = 4.4f;
        private const float LajuLari = 7.6f;
        private const float TinggiLompat = 1.55f;
        private const float Gravitasi = 21f;
        private const float LajuGuling = 11.5f;
        private const float LamaGuling = 0.42f;

        private static readonly int IdKostum = Shader.PropertyToID("_Kostum");

        private CharacterController cc;
        private Tokoh3D tokoh;
        private Transform bayangan;
        private Vector2 arah;
        private Vector3 laju;
        private Vector3 dorongan;
        private Vector2 condong, lajuCondong;
        private Vector3 lajuTadi;
        private float hadap, hadapTuju;
        private float sisaGuling, jedaGuling, sisaSihir, sisaTerpental, kebal, toleransi, tekanLompat, gepeng, kilat, lamaDiam;
        private Vector2 arahGuling;
        private bool dikunci;
        private bool diUdara;
        private string pose;

        public Action<int> Tembak;       // diisi DuniaView: melepas sihir ke arah Bidik dengan kekuatan tertentu
        public Action Terkena;
        public Vector3 Bidik { get; private set; } = Vector3.back;
        public float PengaliLaju { get; set; } = 1f;
        public Tokoh3D Tokoh => tokoh;

        public static PemainDuniaView Buat(Transform induk, Vector2 posisi)
        {
            var go = new GameObject("Pemain") { layer = 2 };
            go.transform.SetParent(induk, false);
            go.transform.position = AlatDunia.D(posisi, 0.3f);
            var p = go.AddComponent<PemainDuniaView>();
            p.cc = go.AddComponent<CharacterController>();
            p.cc.radius = 0.28f;
            p.cc.height = 1.5f;
            p.cc.center = new Vector3(0f, 0.79f, 0f);
            p.cc.stepOffset = 0.45f;
            p.cc.slopeLimit = 52f;
            p.cc.skinWidth = 0.03f;
            p.cc.minMoveDistance = 0f;
            p.bayangan = AlatDunia.Bayangan(induk, Vector3.zero, 1f).transform;
            p.tokoh = Tokoh3D.Buat(go.transform, "Pemain", Vector3.zero);
            p.tokoh.Langkah = p.Jejak;
            KakiFisika.Pasang(p.tokoh, () => p.diUdara || p.sisaGuling > 0f || p.sisaTerpental > 0f ? 0f : 1f);
            p.GantiKostum(SesiGame.Kampanye.Kostum);
            p.SiapkanSenjata();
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
        public Vector3 Dada => transform.position + Vector3.up * 0.98f;
        public bool Bergerak => arah.sqrMagnitude > 0.01f;
        public bool DiUdara => diUdara;
        public bool Kebal => kebal > 0f || sisaGuling > 0f || dikunci;
        public Vector3 Kecepatan => cc.velocity;

        public void GantiKostum(string id) => tokoh.Kostum = RonaKostum(id);

        // Hanya kain birunya yang berganti rona: (rona tujuan, kejenuhan, terang, aktif).
        public static Vector4 RonaKostum(string id) => id == "merah" ? new Vector4(0.99f, 1.15f, 0.95f, 1f) : id == "hijau" ? new Vector4(0.36f, 0.95f, 0.9f, 1f) :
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
            laju = dorongan = lajuTadi = Vector3.zero;
        }

        // Di dalam kota ada teras dan tangga, jadi ketinggian dicek dengan sinar lebih dulu.
        public static Vector3 AtasTanah(Vector2 p)
        {
            Vector3 a = AlatDunia.D(p, 0.05f);
            if (Physics.Raycast(a + Vector3.up * 1.6f, Vector3.down, out RaycastHit h, 6f, ~(1 << 2), QueryTriggerInteraction.Ignore)) a.y = h.point.y + 0.05f;
            return a;
        }

        public void Hadap(Vector2 titik) => Palingkan(titik - Posisi);

        // Memaksa satu pose, misalnya bersorak saat zona pulih. Null = kembali normal.
        public void AturPose(string p)
        {
            pose = p;
            tokoh.AturEkspresi(p == "Sorak" ? Ekspresi.Senang : Ekspresi.Biasa);
        }

        public void Sihir(Vector3 ke)
        {
            Bidik = (ke - Dada).normalized;
            Palingkan(AlatDunia.Datar(Bidik));
            sisaSihir = 0.7f;
            sisaPaksa = 1.1f;
            if (Senjata != JenisSenjata.Tongkat) Pakai(JenisSenjata.Tongkat, false);
            jejakTongkat.Nyala(0.4f);
            tokoh.Atas("Spell_Simple_Shoot", 1.05f, 0.75f);
        }

        // Kembalian true bila serangan mengenai (pemain tidak sedang berguling atau kebal).
        public bool Serang(Vector3 dari, float kuat = 9f)
        {
            if (Kebal || sisaTerpental > 0f) return false;
            BatalSerang();
            Vector3 d = transform.position - dari;
            d.y = 0f;
            d = d.sqrMagnitude < 0.01f ? Vector3.back : d.normalized;
            dorongan = d * kuat;
            laju.y = 5.5f;
            sisaTerpental = 0.42f;
            kebal = 1.5f;
            kilat = 1f;
            Palingkan(-AlatDunia.Datar(d));
            tokoh.Sekali("Hit_Chest", 1.25f, 0.05f);
            tokoh.AturEkspresi(Ekspresi.Kaget, 0.8f);
            if (tokoh.Kain != null) tokoh.Kain.Tiupan = d * 45f;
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

        private void Palingkan(Vector2 d)
        {
            if (d.sqrMagnitude > 0.0001f) hadapTuju = Mathf.Atan2(d.x, d.y) * Mathf.Rad2Deg;
        }

        private static bool DiAtasUi => Cursor.lockState != CursorLockMode.Locked && EventSystem.current != null && EventSystem.current.IsPointerOverGameObject();

        private void Update()
        {
            float dt = Time.deltaTime;
            if (dt <= 0f) return;
            Keyboard k = Keyboard.current;
            Mouse m = Mouse.current;
            arah = Vector2.zero;
            bool lari = false, lompat = false, tahanLompat = false, guling = false, tekan = false, tahan = false, tukar = false;
            int pilih = -1;
            if (!dikunci && k != null && sisaTerpental <= 0f)
            {
                if (k.aKey.isPressed || k.leftArrowKey.isPressed) arah.x -= 1f;
                if (k.dKey.isPressed || k.rightArrowKey.isPressed) arah.x += 1f;
                if (k.sKey.isPressed || k.downArrowKey.isPressed) arah.y -= 1f;
                if (k.wKey.isPressed || k.upArrowKey.isPressed) arah.y += 1f;
                arah = Vector2.ClampMagnitude(arah, 1f);
                if (KameraDunia.Aktif != null) arah = AlatDunia.Datar(Quaternion.Euler(0f, KameraDunia.Aktif.Yaw, 0f) * new Vector3(arah.x, 0f, arah.y));
                lari = k.shiftKey.isPressed;
                lompat = k.spaceKey.wasPressedThisFrame;
                tahanLompat = k.spaceKey.isPressed;
                bool tikus = m != null && !DiAtasUi && !k.altKey.isPressed;
                guling = k.ctrlKey.wasPressedThisFrame || k.kKey.wasPressedThisFrame || tikus && m.rightButton.wasPressedThisFrame;
                tekan = k.jKey.wasPressedThisFrame || tikus && m.leftButton.wasPressedThisFrame;
                tahan = k.jKey.isPressed || tikus && m.leftButton.isPressed;
                tukar = k.qKey.wasPressedThisFrame;
                pilih = k.digit1Key.wasPressedThisFrame ? 0 : k.digit2Key.wasPressedThisFrame ? 1 : -1;
            }

            sisaSihir -= dt;
            jedaGuling -= dt;
            sisaTerpental -= dt;
            kebal -= dt;
            toleransi = cc.isGrounded ? 0.12f : toleransi - dt;
            tekanLompat = lompat ? 0.13f : tekanLompat - dt;

            if (guling && sisaGuling <= 0f && jedaGuling <= 0f)
            {
                BatalSerang();
                arahGuling = Bergerak ? arah.normalized : ArahHadap();
                sisaGuling = LamaGuling;
                CahayaDunia.Kaburkan(0.45f, LamaGuling * 0.8f);
                jedaGuling = 0.66f;
                Palingkan(arahGuling);
                hadap = hadapTuju;
                tokoh.Sekali("Roll", 2.3f, 0.05f, 0.82f);
                Suara.Sfx(JenisSfx.Mekar);
                Partikel.Debu(transform.position, 10, new Color(1f, 0.97f, 0.9f, 0.55f), 2f);
            }

            Tempur(dt, tekan, tahan, tukar, pilih);
            if (!adegan) Gerak(dt, lari, tahanLompat);
            Animasi(dt);
        }

        public Vector2 ArahHadap() => new Vector2(Mathf.Sin(hadap * Mathf.Deg2Rad), Mathf.Cos(hadap * Mathf.Deg2Rad));

        // Bidikan dibantu: sasaran terdekat di sekitar arah pandang kamera mendapat prioritas.
        private Vector3 CariBidik()
        {
            Vector3 d = KameraDunia.Aktif != null ? KameraDunia.Aktif.Depan : AlatDuniaArah(ArahHadap());
            Sasaran s = Sasaran.Cari(Dada, d, 19f, 38f) ?? Sasaran.Cari(Dada, d, 8f, 110f);
            return s != null ? (s.Pusat - Dada).normalized : d;
        }

        private static Vector3 AlatDuniaArah(Vector2 d) => new Vector3(d.x, 0f, d.y);

        // Langkah tertahan selama ayunan pedang dan saat mengumpulkan daya.
        private float HambatSerang => isi > 0f ? 0.3f : sisaAyun > 0f && senjataAyun == JenisSenjata.Pedang ? 0.22f : sisaAyun > 0f ? 0.75f : 1f;

        private void Gerak(float dt, bool lari, bool tahanLompat)
        {
            Vector2 tuju = arah * ((lari ? LajuLari : LajuJalan) * PengaliLaju * (diUdara ? 1f : EfekDunia.Hambatan) * HambatSerang);
            if (sisaGuling > 0f)
            {
                sisaGuling -= dt;
                tuju = arahGuling * (LajuGuling * Mathf.Lerp(0.45f, 1f, sisaGuling / LamaGuling));
                if (Time.frameCount % 4 == 0) BayangTokoh.Tinggalkan(tokoh, new Color(0.35f, 0.75f, 1.3f));
            }

            if (sisaTerpental > 0f) tuju = Vector2.zero;
            float a = 1f - Mathf.Exp(-(sisaGuling > 0f ? 40f : cc.isGrounded ? 13f : 5f) * dt);
            laju.x = Mathf.Lerp(laju.x, tuju.x, a);
            laju.z = Mathf.Lerp(laju.z, tuju.y, a);

            if (tekanLompat > 0f && toleransi > 0f && sisaGuling <= 0f)
            {
                laju.y = Mathf.Sqrt(2f * Gravitasi * TinggiLompat);
                tekanLompat = toleransi = 0f;
                gepeng = -0.07f;
                tokoh.Sekali("Jump_Start", 1.9f, 0.05f, 0.75f);
                Pijak(transform.position, 0.8f);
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
                gepeng = Mathf.Clamp(-jatuh * 0.008f, 0.03f, 0.10f);
                tokoh.HentikanSekali();
                if (!Bergerak) tokoh.Sekali("Jump_Land", 1.5f, 0.06f, 0.7f);
                Partikel.Debu(transform.position, 12, new Color(1f, 0.97f, 0.9f, 0.55f), 1.8f);
                Pijak(transform.position, 1f);
            }

            JagaPijakan(dt);
        }

        private Vector3 aman;
        private float sisaBasah, tungguAman;

        // Tercebur ke air atau jatuh dari pulau: ciprat, lalu kembali ke pijakan terakhir.
        private void JagaPijakan(float dt)
        {
            Vector3 p = transform.position;
            bool diAir = AlatDunia.Peta.AirMenghalangi(Mathf.FloorToInt(p.x), Mathf.FloorToInt(p.z));
            tungguAman -= dt;
            if (cc.isGrounded && !diAir && p.y > -0.5f && tungguAman <= 0f)
            {
                aman = p;
                tungguAman = 0.35f;
            }

            if (sisaBasah <= 0f && diAir && p.y < -0.75f && p.y > -5f)
            {
                sisaBasah = 0.55f;
                laju *= 0.2f;
                var air = new Vector3(p.x, -0.38f, p.z);
                Partikel.Ledak(air, 34, new Color(0.8f, 0.95f, 1f, 0.8f), 4.5f, 9f, 0.9f, "Tetes", 0.3f);
                Partikel.Gelombang(air, new Color(0.8f, 0.95f, 1f), 2.4f);
                Suara.Sfx(JenisSfx.Air);
                tokoh.AturEkspresi(Ekspresi.Kaget, 1.2f);
            }

            bool pulang = p.y < -7f;
            if (sisaBasah > 0f)
            {
                sisaBasah -= dt;
                pulang |= sisaBasah <= 0f;
            }

            if (!pulang) return;
            sisaBasah = 0f;
            kebal = 1f;
            cc.enabled = false;
            transform.position = aman.sqrMagnitude > 0.01f ? aman + Vector3.up * 0.1f : AtasTanah(AlatDunia.V(AlatDunia.Peta.Mulai));
            cc.enabled = true;
            laju = dorongan = lajuTadi = Vector3.zero;
            Partikel.Pusaran(transform.position, 18, UiKode.Cyan);
        }

        // Balok teka-teki terdorong: massa besar bergerak lebih lambat.
        private void OnControllerColliderHit(ControllerColliderHit h)
        {
            if (sisaGuling > 0f && h.normal.y < 0.4f && jedaGuncang <= Time.time && EfekDunia.Guncang(h.point, h.moveDirection, 0.6f)) jedaGuncang = Time.time + 0.4f;
            Rigidbody b = h.rigidbody;
            if (b != null && h.moveDirection.y > -0.4f && b.TryGetComponent(out BendaLepas lepas))
            {
                lepas.Dorong(h.moveDirection, Mathf.Max(1.6f, new Vector2(cc.velocity.x, cc.velocity.z).magnitude) * (sisaGuling > 0f ? 1.5f : 1f), h.point);
                return;
            }

            if (b == null || b.isKinematic || h.moveDirection.y < -0.4f) return;
            Vector3 d = Mathf.Abs(h.moveDirection.x) > Mathf.Abs(h.moveDirection.z) ? new Vector3(Mathf.Sign(h.moveDirection.x), 0f, 0f) : new Vector3(0f, 0f, Mathf.Sign(h.moveDirection.z));
            Vector3 v = d * Mathf.Min(3f, 46f / b.mass);
            b.linearVelocity = new Vector3(v.x, b.linearVelocity.y, v.z);
            sisaDorong = 0.15f;
        }

        private float sisaDorong, jedaGuncang;

        // Dipanggil saat telapak kaki menyentuh tanah pada siklus langkah.
        private void Jejak(Vector3 kaki)
        {
            if (diUdara || sisaGuling > 0f) return;
            float v = new Vector2(cc.velocity.x, cc.velocity.z).magnitude;
            if (v < 1f) return;
            Pijak(kaki, v > 6f ? 0.75f : 0.5f);
            Partikel.Debu(kaki, v > 6f ? 4 : 2, new Color(1f, 0.97f, 0.9f, 0.4f), 0.8f);
        }

        // Bunyi pijakan menurut yang diinjak: rumput, pasir di tepi air, papan kayu, air dangkal, atau batu.
        private static void Pijak(Vector3 p, float keras) => Suara.Di(Permukaan(p), p, keras, 16f);

        internal static JenisSfx Permukaan(Vector3 p)
        {
            if (Physics.Raycast(p + Vector3.up * 0.5f, Vector3.down, out RaycastHit h, 1.6f, ~(1 << 2 | 1 << PetaView.LapisBatas), QueryTriggerInteraction.Ignore))
            {
                Renderer r = h.collider.GetComponent<Renderer>();
                string n = h.collider.name + (r != null && r.sharedMaterial != null ? r.sharedMaterial.name : string.Empty);
                if (n.Contains("Kayu") || n.Contains("Wood") || n.Contains("Dock") || n.Contains("Plank")) return JenisSfx.LangkahKayu;
                if (n.StartsWith("Meadow")) return JenisSfx.LangkahRumput;
                if (!n.StartsWith("Bidang")) return JenisSfx.Langkah;
            }

            PetaDunia peta = AlatDunia.Peta;
            int x = Mathf.FloorToInt(p.x), y = Mathf.FloorToInt(p.z);
            JenisTile t = peta.TileDi(x, y);
            if (t == JenisTile.Lantai || t == JenisTile.Jalan && peta.IdDunia != "PAST") return JenisSfx.Langkah;
            if (t == JenisTile.Jalan) return JenisSfx.LangkahPasir;
            if (peta.AirDi(x, y)) return JenisSfx.LangkahAir;
            bool tepi = peta.AirDi(x + 1, y) || peta.AirDi(x - 1, y) || peta.AirDi(x, y + 1) || peta.AirDi(x, y - 1);
            return tepi || peta.IdDunia == "LOST" ? JenisSfx.LangkahPasir : JenisSfx.LangkahRumput;
        }

        private void Animasi(float dt)
        {
            Vector3 v = new Vector3(lajuBadan.x, 0f, lajuBadan.z);
            float cepat = v.magnitude;
            sisaDorong -= dt;
            tokoh.Bicara = Suara.Pembicara == NaskahSuara.Pemain;
            if (Bergerak && sisaGuling <= 0f && !(sisaAyun > 0f && senjataAyun == JenisSenjata.Pedang)) Palingkan(arah);
            hadap = Mathf.LerpAngle(hadap, hadapTuju, 1f - Mathf.Exp(-(Bergerak ? 13f : 10f) * dt));

            if (pose == "Sorak") tokoh.Gerak("Dance_Loop");
            else if (diUdara) tokoh.Gerak("Jump_Loop", 1f, 0.12f);
            else if (cepat > 0.5f && (Bergerak || cepat > 2f))
            {
                // Laju gerakan disamakan dengan laju badan supaya telapak tidak meluncur di tanah.
                if (sisaDorong > 0f) tokoh.Gerak("Push_Loop", Mathf.Clamp(cepat / 1.3f, 0.6f, 1.6f), 0.15f);
                else if (cepat < 1.7f) tokoh.Gerak("Walk_Loop", Mathf.Clamp(cepat / Tokoh3D.LajuWalk, 0.6f, 1.8f), 0.16f);
                else if (cepat < 5.9f) tokoh.Gerak("Jog_Fwd_Loop", Mathf.Clamp(cepat / Tokoh3D.LajuJog, 0.6f, 1.5f), 0.16f);
                else tokoh.Gerak("Sprint_Loop", Mathf.Clamp(cepat / Tokoh3D.LajuSprint, 0.8f, 1.5f), 0.18f);
            }
            else if (isi > 0f) tokoh.Gerak("Spell_Simple_Idle_Loop", 1.3f, 0.12f);
            else if (!dikunci && sisaSiaga > 0f && Senjata == JenisSenjata.Pedang || TanganPenuh && Senjata == JenisSenjata.Pedang) tokoh.Gerak("Sword_Idle", 1f, 0.2f);
            else if (TanganPenuh) tokoh.Gerak("Spell_Simple_Idle_Loop", 1f, 0.2f);
            else tokoh.Gerak("Idle_Loop", 1f, 0.2f);

            // Badan condong ke arah percepatan: pegas teredam, sudut = atan(a / g).
            Vector3 a = dt > 0f ? (laju - lajuTadi) / dt : Vector3.zero;
            lajuTadi = laju;
            Quaternion q = Quaternion.Euler(0f, hadap, 0f);
            Vector3 al = Quaternion.Inverse(q) * new Vector3(a.x, 0f, a.z);
            float belok = Mathf.DeltaAngle(hadap, hadapTuju) * cepat * 0.030f;
            Vector2 tuju = sisaGuling > 0f || diUdara ? Vector2.zero : new Vector2(Mathf.Clamp(al.z * 0.32f + cepat * 0.55f, -11f, 13f), Mathf.Clamp(-al.x * 0.32f - belok, -15f, 15f));
            float h = Mathf.Min(dt, 0.03f);
            lajuCondong += ((tuju - condong) * 130f - lajuCondong * 17f) * h;
            condong += lajuCondong * h;

            gepeng = Mathf.Lerp(gepeng, 0f, 1f - Mathf.Exp(-11f * dt));
            tokoh.transform.localRotation = q * Quaternion.Euler(condong.x, 0f, condong.y);
            tokoh.transform.localScale = new Vector3(1f + gepeng, 1f - gepeng, 1f + gepeng);

            // Dada berputar ke sasaran saat merapal sambil berlari.
            tokoh.PutarBadan = sisaSihir > 0f ? Mathf.Clamp(Mathf.DeltaAngle(hadap, Mathf.Atan2(Bidik.x, Bidik.z) * Mathf.Rad2Deg), -80f, 80f) : 0f;
            lamaDiam = Bergerak || dikunci ? 0f : lamaDiam + dt;
            tokoh.Tatap = !dikunci && sisaSihir <= 0f && KameraDunia.Aktif != null && lamaDiam < 6f ? Dada + KameraDunia.Aktif.Depan * 9f + Vector3.up * 0.4f : (Vector3?)null;

            kilat = Mathf.MoveTowards(kilat, 0f, dt * 5f);
            tokoh.Kilat = kilat * kilat * 0.6f;
            tokoh.Rona = new Color(1f, 1f, 1f, kebal > 0f && sisaTerpental <= 0f && Mathf.Sin(Time.time * 32f) > 0f ? 0.5f : 1f);

            Vector3 t = AtasTanah(Posisi);
            float tinggi = Mathf.Max(0f, transform.position.y - t.y);
            bayangan.position = new Vector3(t.x, Mathf.Min(t.y, transform.position.y) + 0.03f, t.z);
            bayangan.localScale = Vector3.one * (1f / AsetHD.Gambar("Efek/Bayangan").bounds.size.x * Mathf.Lerp(0.95f, 0.5f, tinggi / 2.5f));
        }
    }

    // Jejak bayangan 3D saat berguling: potret bentuk badan pada satu saat, lalu memudar.
    internal class BayangTokoh : MonoBehaviour
    {
        private Mesh mesh;
        private Material bahan;
        private float t;
        private Color warna;

        public static void Tinggalkan(Tokoh3D asal, Color warna)
        {
            var s = asal.GetComponentInChildren<SkinnedMeshRenderer>();
            if (s == null) return;
            var go = new GameObject("BayangTokoh");
            go.transform.SetPositionAndRotation(s.transform.position, s.transform.rotation);
            var b = go.AddComponent<BayangTokoh>();
            b.mesh = new Mesh();
            s.BakeMesh(b.mesh, false);
            go.AddComponent<MeshFilter>().sharedMesh = b.mesh;
            b.bahan = new Material(asal.Bahan);
            b.warna = warna;
            var r = go.AddComponent<MeshRenderer>();
            r.sharedMaterial = b.bahan;
            r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            b.Update();
        }

        private void Update()
        {
            t += Time.deltaTime / 0.32f;
            float sisa = Mathf.Clamp01(1f - t);
            bahan.SetFloat("_Tembus", sisa * 0.45f);
            bahan.SetFloat("_Garis", 0f);
            bahan.SetColor("_Pijar", warna * (0.4f + sisa));
            if (t >= 1f) Destroy(gameObject);
        }

        private void OnDestroy()
        {
            Destroy(mesh);
            Destroy(bahan);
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

        // Gerak lambat sinematik, misalnya pada pukulan terakhir duel.
        public static void Lambat(float skala, float detik)
        {
            if (SesiGame.Pengaturan.KurangiGerak) return;
            Henti(detik);
            Time.timeScale = skala * aktif.semula;
        }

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
