using TenseQuest.Model;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering.Universal;

namespace TenseQuest.View
{
    // Kamera perspektif gaya diorama. Roda tetikus mengatur jarak: dekat melihat langit, jauh melihat peta.
    internal class KameraDunia : MonoBehaviour
    {
        private Transform target;
        private Camera kamera;
        private Vector2? fokus;
        private float tinggiFokus;
        private float jarakFokus;
        private float pitchFokus;
        private Vector3 titik;
        private float jarak;
        private float pitch;
        private float putar;
        private float getar;
        private float zoom = 0.45f;
        private Vector3 lajuPegas;
        private Vector3 pegas;

        public static KameraDunia Aktif { get; private set; }

        public Camera Kamera => kamera;
        public Vector3 Titik => titik;
        public float Putar { get; set; }
        public float Mendekat { get; set; } // 0..1, dipakai saat bertarung

        public static KameraDunia Pasang(Camera kamera, Transform target)
        {
            kamera.orthographic = false;
            kamera.fieldOfView = 38f;
            kamera.nearClipPlane = 0.4f;
            kamera.farClipPlane = 330f;
            kamera.clearFlags = CameraClearFlags.Skybox;
            kamera.allowHDR = true;
            var data = kamera.GetUniversalAdditionalCameraData();
            data.SetRenderer(1);
            data.renderPostProcessing = true;
            data.antialiasing = AntialiasingMode.FastApproximateAntialiasing;
            data.renderShadows = true;
            var batas = new float[32];
            batas[PetaView.LapisKecil] = 62f;
            batas[PetaView.LapisSedang] = 120f;
            kamera.layerCullDistances = batas;
            kamera.layerCullSpherical = true;
            var k = kamera.gameObject.GetComponent<KameraDunia>();
            if (k == null) k = kamera.gameObject.AddComponent<KameraDunia>();
            k.kamera = kamera;
            k.target = target;
            Aktif = k;
            return k;
        }

        // Mengarahkan kamera ke satu titik peta; null kembali mengikuti pemain.
        public void Fokus(Vector2? p, float tinggi = 1.6f, float jauh = 15f, float sudut = 14f)
        {
            fokus = p;
            tinggiFokus = tinggi;
            jarakFokus = jauh;
            pitchFokus = sudut;
        }

        public void Getar(float kuat)
        {
            if (SesiGame.Pengaturan != null && SesiGame.Pengaturan.KurangiGerak) kuat *= 0.25f;
            getar = Mathf.Max(getar, kuat);
        }

        // Hentakan searah serangan, kembali dengan pegas teredam.
        public void Hentak(Vector3 arah) => lajuPegas += arah;

        public void Lompat()
        {
            Hitung(out Vector3 t, out float j, out float p);
            titik = t;
            jarak = j;
            pitch = p;
            Terapkan();
        }

        public Vector2 KeLayar(Vector3 dunia)
        {
            Vector3 p = kamera.WorldToScreenPoint(dunia);
            return p.z < 0f ? new Vector2(-9999f, -9999f) : (Vector2)p;
        }

        private void Hitung(out Vector3 t, out float j, out float p)
        {
            if (fokus.HasValue)
            {
                t = AlatDunia.D(fokus.Value, tinggiFokus);
                j = jarakFokus;
                p = pitchFokus;
                return;
            }

            float z = Mathf.Clamp01(zoom - Mendekat * 0.12f);
            t = target.position + new Vector3(0f, 1.5f - z * 0.4f, 0f);
            j = Mathf.Lerp(10.5f, 27f, z);
            p = Mathf.Lerp(9f, 36f, z);
        }

        private void LateUpdate()
        {
            if (target == null) return;
            if (!PanelDunia.AdaTerbuka && Mouse.current != null) zoom = Mathf.Clamp01(zoom - Mouse.current.scroll.ReadValue().y * 0.0012f * (Mathf.Abs(Mouse.current.scroll.ReadValue().y) < 10f ? 60f : 1f));
            Hitung(out Vector3 t, out float j, out float p);
            float dt = Time.unscaledDeltaTime;
            float k = 1f - Mathf.Exp(-(fokus.HasValue ? 3.6f : 7.5f) * dt), l = 1f - Mathf.Exp(-3.2f * dt);
            titik = Vector3.Lerp(titik, t, k);
            jarak = Mathf.Lerp(jarak, j, l);
            pitch = Mathf.Lerp(pitch, p, l);
            putar = Mathf.LerpAngle(putar, Putar, l);

            // Pegas teredam: a = -k x - c v.
            float h = Mathf.Min(dt, 0.033f);
            lajuPegas += (-190f * pegas - 20f * lajuPegas) * h;
            pegas += lajuPegas * h;
            Terapkan();
        }

        private void Terapkan()
        {
            Quaternion arah = Quaternion.Euler(pitch, putar, 0f);
            float batasX = -PetaDunia.X0 - 7f, batasZ = -PetaDunia.Y0 - 4f;
            Vector3 t = titik;
            t.x = Mathf.Clamp(t.x, -batasX, batasX);
            t.z = Mathf.Clamp(t.z, -batasZ, batasZ);
            Vector3 p = t - arah * Vector3.forward * jarak + pegas;
            p.y = Mathf.Max(p.y, AlatDunia.Tanah(AlatDunia.Datar(p)) + 1.1f);
            if (getar > 0.002f)
            {
                float f = Time.unscaledTime * 31f;
                p += arah * new Vector3(Mathf.PerlinNoise(f, 1f) - 0.5f, Mathf.PerlinNoise(2f, f) - 0.5f, 0f) * (getar * 2.4f);
                getar = Mathf.Lerp(getar, 0f, 1f - Mathf.Exp(-7f * Time.unscaledDeltaTime));
            }

            transform.SetPositionAndRotation(p, arah);
        }

        private void OnDestroy()
        {
            if (Aktif == this) Aktif = null;
        }
    }
}
