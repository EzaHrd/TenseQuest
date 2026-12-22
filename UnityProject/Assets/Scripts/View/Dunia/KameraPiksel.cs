using TenseQuest.Model;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace TenseQuest.View
{
    // Kamera ortografik piksel: 32 px per tile, minimal 640x360 piksel seni, dibesarkan bilangan bulat.
    internal class KameraPiksel : MonoBehaviour
    {
        private Transform target;
        private Vector2? fokus;
        private Vector2 posisi;
        private float getar;
        private Camera kamera;

        public static KameraPiksel Aktif { get; private set; }

        public Vector2 Setengah => new Vector2(Screen.width, Screen.height) / (SkalaPiksel.Zoom * 64f);

        public static KameraPiksel Pasang(Camera kamera, Transform target)
        {
            var pp = kamera.gameObject.AddComponent<PixelPerfectCamera>();
            pp.assetsPPU = Aset32.Ppu;
            pp.refResolutionX = 640;
            pp.refResolutionY = 360;
            pp.gridSnapping = PixelPerfectCamera.GridSnapping.UpscaleRenderTexture;
            var k = kamera.gameObject.AddComponent<KameraPiksel>();
            k.kamera = kamera;
            k.target = target;
            k.posisi = target.position;
            Aktif = k;
            return k;
        }

        // Mengarahkan kamera ke satu titik (misalnya anomali saat merapal); null kembali mengikuti pemain.
        public void Fokus(Vector2? titik) => fokus = titik;

        // Geser pandangan ke atas saat pemain berada di zona misi, supaya objeknya tidak tertutup HUD.
        public float Angkat { get; set; } = 0.6f;

        public void Getar(float kuat) => getar = Mathf.Max(getar, kuat);

        public void Lompat()
        {
            posisi = (Vector2)target.position + new Vector2(0f, Angkat);
            Terapkan();
        }

        public Vector2 KeLayar(Vector2 dunia) => kamera.WorldToScreenPoint(dunia);

        private void LateUpdate()
        {
            if (target == null) return;
            Vector2 tujuan = fokus ?? (Vector2)target.position + new Vector2(0f, Angkat);
            posisi = Vector2.Lerp(posisi, tujuan, 1f - Mathf.Exp(-(fokus.HasValue ? 4f : 7f) * Time.deltaTime));
            Terapkan();
        }

        private void Terapkan()
        {
            Vector2 s = Setengah;
            float x = Mathf.Clamp(posisi.x, PetaDunia.X0 + 1 + s.x, -PetaDunia.X0 - 1 - s.x);
            float y = Mathf.Clamp(posisi.y, PetaDunia.Y0 + 1 + s.y, -PetaDunia.Y0 - 1 - s.y);
            if (getar > 0.01f)
            {
                x += Random.Range(-getar, getar);
                y += Random.Range(-getar, getar);
                getar = Mathf.MoveTowards(getar, 0f, Time.deltaTime * 0.6f);
            }

            Vector3 p = AlatDunia.Snap(new Vector2(x, y));
            transform.position = new Vector3(p.x, p.y, -10f);
        }

        private void OnDestroy()
        {
            if (Aktif == this) Aktif = null;
        }
    }
}
