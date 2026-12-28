using TenseQuest.Model;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering.Universal;

namespace TenseQuest.View
{
    // Kamera di belakang pemain. Tetikus memutar pandangan, roda tetikus mengatur jarak, dan kursor muncul sendiri saat ada panel.
    [DefaultExecutionOrder(300)]
    internal class KameraDunia : MonoBehaviour
    {
        private const float SudutPandang = 50f;
        private const float JariKamera = 0.22f;
        private static readonly RaycastHit[] kena = new RaycastHit[12];

        private Transform target;
        private Camera kamera;
        private Vector2? fokus;
        private float tinggiFokus, jarakFokus, pitchFokus, putarFokus;
        private Vector3 titik;
        private float jarak, jarakBebas, pitch, putar;
        private float putarPemain, pitchPemain = 13f;
        private float getar;
        private float zoom = 0.38f;
        private float diamTikus = 9f;
        private Vector3 lajuPegas;
        private Vector3 pegas;
        private Vector3 tadiTarget;

        public static KameraDunia Aktif { get; private set; }

        public Camera Kamera => kamera;
        public Vector3 Titik => titik;
        public float Mendekat { get; set; } // 0..1, dipakai saat bertarung
        public bool Terkunci => Cursor.lockState == CursorLockMode.Locked;

        // Arah pandang datar; gerak pemain dihitung dari sini.
        public float Yaw => putar;
        public Vector3 Depan => Quaternion.Euler(0f, putar, 0f) * Vector3.forward;

        public static KameraDunia Pasang(Camera kamera, Transform target)
        {
            kamera.orthographic = false;
            kamera.fieldOfView = SudutPandang;
            kamera.nearClipPlane = 0.12f;
            kamera.farClipPlane = 330f;
            kamera.clearFlags = CameraClearFlags.Skybox;
            kamera.allowHDR = true;
            var data = kamera.GetUniversalAdditionalCameraData();
            data.SetRenderer(1);
            data.renderPostProcessing = true;
            data.antialiasing = AntialiasingMode.SubpixelMorphologicalAntiAliasing;
            data.antialiasingQuality = AntialiasingQuality.Medium;
            data.renderShadows = true;
            var batas = new float[32];
            batas[PetaView.LapisKecil] = 46f;
            batas[BendaLepas.Lapis] = 46f;
            batas[PetaView.LapisSedang] = 105f;
            kamera.layerCullDistances = batas;
            kamera.layerCullSpherical = true;
            var k = kamera.gameObject.GetComponent<KameraDunia>();
            if (k == null) k = kamera.gameObject.AddComponent<KameraDunia>();
            k.kamera = kamera;
            k.target = target;
            k.tadiTarget = target.position;
            Aktif = k;
            return k;
        }

        // Mengarahkan kamera ke satu titik peta; null kembali mengikuti pemain.
        public void Fokus(Vector2? p, float tinggi = 1.6f, float jauh = 15f, float sudut = 14f, float arah = 0f)
        {
            fokus = p;
            tinggiFokus = tinggi;
            // Angka jarak lama dibuat untuk lensa 38 derajat.
            jarakFokus = jauh * 0.74f;
            pitchFokus = sudut;
            putarFokus = arah;
        }

        // Memalingkan pandangan pemain, misalnya saat muncul di tempat baru.
        public void Pandang(float yaw, float naik = 13f)
        {
            putarPemain = yaw;
            pitchPemain = naik;
        }

        public float Zoom { get => zoom; set => zoom = Mathf.Clamp01(value); }

        public void Getar(float kuat)
        {
            if (kuat >= 0.2f) CahayaDunia.Kaburkan(Mathf.Min(0.6f, kuat * 1.5f), 0.2f); // pukulan besar dan jurus boss
            if (SesiGame.Pengaturan != null) kuat *= SesiGame.Pengaturan.KuatGuncangan;
            getar = Mathf.Max(getar, kuat);
        }

        // Hentakan searah serangan, kembali dengan pegas teredam.
        public void Hentak(Vector3 arah) => lajuPegas += arah * (SesiGame.Pengaturan != null ? SesiGame.Pengaturan.KuatGuncangan : 1f);

        private float sorot, sorotTuju, sisaSorot;

        // Mendekat sebentar dengan menyempitkan lensa, untuk jurus dan pukulan penting.
        public void Sorot(float derajat, float lama)
        {
            if (SesiGame.Pengaturan != null && SesiGame.Pengaturan.KurangiGerak) return;
            sorotTuju = derajat;
            sisaSorot = lama;
        }

        public void Lompat()
        {
            Hitung(out Vector3 t, out float j, out float p, out float y);
            titik = t;
            jarak = jarakBebas = j;
            pitch = p;
            putar = y;
            tadiTarget = target.position;
            Terapkan(0f);
        }

        public Vector2 KeLayar(Vector3 dunia)
        {
            Vector3 p = kamera.WorldToScreenPoint(dunia);
            return p.z < 0f ? new Vector2(-9999f, -9999f) : (Vector2)p;
        }

        private void Hitung(out Vector3 t, out float j, out float p, out float y)
        {
            if (fokus.HasValue)
            {
                t = AlatDunia.D(fokus.Value, tinggiFokus);
                j = jarakFokus;
                p = pitchFokus;
                y = putarFokus;
                return;
            }

            float z = Mathf.Clamp01(zoom + Mendekat * 0.16f);
            t = target.position + new Vector3(0f, Mathf.Lerp(1.22f, 1.5f, z), 0f);
            j = Mathf.Lerp(2.3f, 10.5f, z);
            p = pitchPemain + z * 5f;
            y = putarPemain;
        }

        private void AturKursor()
        {
            Keyboard k = Keyboard.current;
            bool bebas = PanelDunia.AdaTerbuka || !Application.isFocused || k != null && k.altKey.isPressed;
            CursorLockMode mau = bebas ? CursorLockMode.None : CursorLockMode.Locked;
            if (Cursor.lockState != mau) Cursor.lockState = mau;
            if (Cursor.visible != bebas) Cursor.visible = bebas;
        }

        private void Masukan(float dt)
        {
            Mouse m = Mouse.current;
            if (PanelDunia.AdaTerbuka || m == null || fokus.HasValue) return;
            float roda = m.scroll.ReadValue().y;
            zoom = Mathf.Clamp01(zoom - roda * (Mathf.Abs(roda) < 10f ? 0.07f : 0.0006f));
            Vector2 d = Terkunci ? m.delta.ReadValue() : Vector2.zero;
            diamTikus = d.sqrMagnitude > 0.2f ? 0f : diamTikus + dt;
            float peka = SesiGame.Pengaturan != null ? SesiGame.Pengaturan.KepekaanTetikus : 1f;
            putarPemain += d.x * 0.11f * peka;
            pitchPemain = Mathf.Clamp(pitchPemain - d.y * 0.085f * peka, -24f, 62f);

            // Bila tetikus tidak disentuh, pandangan perlahan ikut berbelok ke arah lari (nyaman untuk papan sentuh).
            Vector3 v = (target.position - tadiTarget) / Mathf.Max(dt, 0.001f);
            v.y = 0f;
            if (diamTikus > 0.9f && v.sqrMagnitude > 2f && v.sqrMagnitude < 400f)
            {
                float beda = Mathf.DeltaAngle(putarPemain, Mathf.Atan2(v.x, v.z) * Mathf.Rad2Deg);
                putarPemain += Mathf.Sin(beda * Mathf.Deg2Rad) * 42f * dt * Mathf.Clamp01(diamTikus - 0.9f);
                pitchPemain = Mathf.Lerp(pitchPemain, 13f, 1f - Mathf.Exp(-0.5f * dt));
            }
        }

        private void LateUpdate()
        {
            if (target == null) return;
            float dt = Time.unscaledDeltaTime;
            AturKursor();
            Masukan(dt);
            tadiTarget = target.position;
            Hitung(out Vector3 t, out float j, out float p, out float y);
            bool ikut = !fokus.HasValue;
            float k = 1f - Mathf.Exp(-(ikut ? 16f : 3.6f) * dt), l = 1f - Mathf.Exp(-(ikut ? 6f : 3.2f) * dt), r = 1f - Mathf.Exp(-(ikut ? 26f : 3.4f) * dt);
            if ((titik - t).sqrMagnitude > 9f && ikut) k = r = 1f - Mathf.Exp(-5f * dt); // kembali dari fokus misi tanpa menghentak
            titik = Vector3.Lerp(titik, t, k);
            jarakBebas = Mathf.Lerp(jarakBebas, j, l);
            pitch = Mathf.Lerp(pitch, p, r);
            putar = Mathf.LerpAngle(putar, y, r);

            // Pegas teredam: a = -k x - c v.
            float h = Mathf.Min(dt, 0.033f);
            lajuPegas += (-190f * pegas - 20f * lajuPegas) * h;
            pegas += lajuPegas * h;
            sisaSorot -= dt;
            sorot = Mathf.Lerp(sorot, sisaSorot > 0f ? sorotTuju : 0f, 1f - Mathf.Exp(-(sisaSorot > 0f ? 14f : 5f) * dt));
            kamera.fieldOfView = SudutPandang - sorot;
            Terapkan(dt);
        }

        private void Terapkan(float dt)
        {
            Quaternion arah = Quaternion.Euler(pitch, putar, 0f);
            Vector3 t = titik, mundur = arah * Vector3.back;
            float bebas = Halang(t, mundur, jarakBebas);
            jarak = bebas < jarak || dt <= 0f ? bebas : Mathf.Lerp(jarak, bebas, 1f - Mathf.Exp(-5f * dt));
            Vector3 p = t + mundur * jarak + pegas;
            p.y = Mathf.Max(p.y, AlatDunia.Tanah(AlatDunia.Datar(p)) + 0.35f);
            if (getar > 0.002f)
            {
                float f = Time.unscaledTime * 31f;
                p += arah * new Vector3(Mathf.PerlinNoise(f, 1f) - 0.5f, Mathf.PerlinNoise(2f, f) - 0.5f, 0f) * (getar * 1.5f);
                getar = Mathf.Lerp(getar, 0f, 1f - Mathf.Exp(-7f * Time.unscaledDeltaTime));
            }

            transform.SetPositionAndRotation(p, arah);
        }

        // Kamera maju bila tertutup dinding. Benda kurus (tiang, batang pohon) dilewati; shader yang membuatnya tembus.
        private float Halang(Vector3 dari, Vector3 arah, float jauh)
        {
            if (fokus.HasValue) return jauh;
            int n = Physics.SphereCastNonAlloc(dari, JariKamera, arah, kena, jauh, ~(1 << 2 | 1 << PetaView.LapisBatas | 1 << BendaLepas.Lapis), QueryTriggerInteraction.Ignore);
            float hasil = jauh;
            for (int i = 0; i < n; i++)
            {
                if (kena[i].distance <= 0.001f || kena[i].rigidbody != null) continue;
                Vector3 s = kena[i].collider.bounds.size;
                if (Mathf.Min(s.x, s.z) < 1.3f && Mathf.Max(s.x, s.z) < 2.2f) continue;
                hasil = Mathf.Min(hasil, Mathf.Max(0.9f, kena[i].distance - 0.05f));
            }

            return hasil;
        }

        private void OnDestroy()
        {
            if (Aktif == this) Aktif = null;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
    }

    // Gambar datar (pendar, tanda, ikon) selalu menghadap kamera.
    [DefaultExecutionOrder(310)]
    internal class HadapKamera : MonoBehaviour
    {
        public bool Tegak = true;
        private Renderer r;

        private void Awake() => r = GetComponent<Renderer>();

        private void LateUpdate()
        {
            if (KameraDunia.Aktif == null || r != null && !r.isVisible) return;
            Vector3 roll = transform.localEulerAngles;
            transform.rotation = (Tegak ? Quaternion.Euler(0f, KameraDunia.Aktif.Yaw, 0f) : KameraDunia.Aktif.transform.rotation) * Quaternion.Euler(0f, 0f, roll.z);
        }
    }
}
