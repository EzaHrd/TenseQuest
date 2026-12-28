using System.Collections.Generic;
using TenseQuest.Model;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace TenseQuest.View
{
    // Matahari, langit, kabut, lampu, dan angin. Tiap dunia punya waktu khas:
    // Present berputar siang-malam, Past selalu senja, Future malam neon, Lost mataharinya tersendat mundur.
    internal class CahayaDunia : MonoBehaviour
    {
        private const int JumlahLampu = 8;
        private const float LamaHari = 300f; // satu hari di Present World (detik)

        private struct Suasana
        {
            public Color Surya, AmbienAtas, AmbienBawah, Kabut, Atas, Tengah, Ufuk;
            public float Kuat, Malam, Bintang, Pantul, Arah;
            public string Foto, FotoB;   // foto langit; FotoB dan Berganti hanya terisi saat dua waktu dipadukan
            public float ArahB, Berganti;

            public static Suasana Campur(Suasana a, Suasana b, float t) => new Suasana
            {
                Surya = Color.Lerp(a.Surya, b.Surya, t), AmbienAtas = Color.Lerp(a.AmbienAtas, b.AmbienAtas, t), AmbienBawah = Color.Lerp(a.AmbienBawah, b.AmbienBawah, t),
                Kabut = Color.Lerp(a.Kabut, b.Kabut, t), Atas = Color.Lerp(a.Atas, b.Atas, t), Tengah = Color.Lerp(a.Tengah, b.Tengah, t), Ufuk = Color.Lerp(a.Ufuk, b.Ufuk, t),
                Foto = a.Foto, FotoB = b.Foto, Arah = a.Arah, ArahB = b.Arah, Berganti = t, Pantul = Mathf.Lerp(a.Pantul, b.Pantul, t),
                Kuat = Mathf.Lerp(a.Kuat, b.Kuat, t), Malam = Mathf.Lerp(a.Malam, b.Malam, t), Bintang = Mathf.Lerp(a.Bintang, b.Bintang, t)
            };
        }

        private static readonly int IdPemain = Shader.PropertyToID("_TQ_Pemain"), IdAngin = Shader.PropertyToID("_TQ_Angin"), IdMalam = Shader.PropertyToID("_TQ_Malam"),
            IdZona = Shader.PropertyToID("_TQ_Zona"), IdRusak = Shader.PropertyToID("_TQ_WarnaRusak"), IdAtas = Shader.PropertyToID("_TQ_AmbienAtas"),
            IdBawah = Shader.PropertyToID("_TQ_AmbienBawah"), IdSurya = Shader.PropertyToID("_TQ_ArahSurya"),
            IdLangitAtas = Shader.PropertyToID("_TQ_LangitAtas"), IdLangitUfuk = Shader.PropertyToID("_TQ_LangitUfuk"), IdAwan = Shader.PropertyToID("_TQ_AwanSet"), IdAwanTex = Shader.PropertyToID("_TQ_AwanTex");

        private static readonly Vector4[] zona = new Vector4[4];
        private readonly Light[] lampu = new Light[JumlahLampu];
        private readonly Vector3[] tempat = new Vector3[JumlahLampu];
        private IReadOnlyList<Vector3> titikLampu;
        private Transform pemain;
        private Light surya;
        private Material langit;
        private ColorAdjustments warna;
        private MotionBlur kabur;
        private float kontras, jenuh, genang, sisaKabur, kuatKabur;
        private string dunia;
        private float jam = 0.36f; // 0 = tengah malam, 0,5 = tengah hari
        private float hitungLampu;
        private float pulih;
        private float tersendat;

        public static CahayaDunia Aktif { get; private set; }

        // 0..1 menurut Timeline Stability; dunia yang pulih lebih cerah dan berwarna.
        public float Pulih { get; set; }
        public float Malam { get; private set; }
        public float Jam { get => jam; set => jam = Mathf.Repeat(value, 1f); }

        public static void AturZona(int i, Vector2 pusat, float jari, float rusak)
        {
            if (i >= 0 && i < zona.Length) zona[i] = new Vector4(pusat.x, jari, pusat.y, rusak);
            Shader.SetGlobalVectorArray(IdZona, zona);
        }

        public static CahayaDunia Buat(Transform induk, string idDunia, Transform pemain, IReadOnlyList<Vector3> titikLampu)
        {
            var go = new GameObject("Cahaya");
            go.transform.SetParent(induk, false);
            var c = go.AddComponent<CahayaDunia>();
            c.dunia = idDunia;
            c.pemain = pemain;
            c.titikLampu = titikLampu;
            for (int i = 0; i < zona.Length; i++) AturZona(i, Vector2.zero, 1f, 0f);
            Shader.SetGlobalVector(IdRusak, UiKode.Warna(idDunia == "PAST" ? "#b9a9d8" : idDunia == "FUTURE" ? "#d79be8" : idDunia == "LOST" ? "#8fb4d8" : "#a79be0"));

            var s = new GameObject("Surya");
            s.transform.SetParent(go.transform, false);
            c.surya = s.AddComponent<Light>();
            c.surya.type = LightType.Directional;
            c.surya.shadows = LightShadows.Soft;
            c.surya.shadowStrength = 0.92f;
            c.surya.shadowBias = 0.05f;
            c.surya.shadowNormalBias = 0.4f;
            RenderSettings.sun = c.surya;

            for (int i = 0; i < JumlahLampu; i++)
            {
                c.lampu[i] = AlatDunia.Lampu(go.transform, Vector3.zero, LampuWarna(idDunia), 9f, 0f);
                c.tempat[i] = new Vector3(9999f, 0f, 9999f);
            }

            c.langit = new Material(AsetHD.Bahan("Langit_" + idDunia));
            LangitFoto.Lupakan();
            RenderSettings.skybox = c.langit;
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.Linear;
            RenderSettings.ambientMode = AmbientMode.Trilight;
            Shader.SetGlobalTexture(IdAwanTex, c.langit.GetTexture("_Derau"));
            c.BuatVolume();
            Aktif = c;
            c.Terapkan();
            return c;
        }

        private static Color LampuWarna(string id) => UiKode.Warna(id == "PAST" ? "#ff9a4a" : id == "FUTURE" ? "#63dcff" : id == "LOST" ? "#cf9bff" : "#ffbf6e");

        private void BuatVolume()
        {
            var v = gameObject.AddComponent<Volume>();
            v.isGlobal = true;
            v.priority = 50f;
            var p = ScriptableObject.CreateInstance<VolumeProfile>();
            v.profile = p;
            Rias r = Riasan(dunia);
            jenuh = r.Jenuh;
            genang = r.Genang;
            var bloom = p.Add<Bloom>();
            bloom.intensity.Override(r.Pendar);
            bloom.threshold.Override(1.05f);
            bloom.scatter.Override(0.66f);
            bloom.tint.Override(r.WarnaPendar);
            bloom.highQualityFiltering.Override(!MutuGambar.Ringan);
            p.Add<Tonemapping>().mode.Override(TonemappingMode.Neutral);

            // Riasan warna khas tiap dunia. Teks dan panel digambar setelahnya, jadi tidak ikut berubah.
            warna = p.Add<ColorAdjustments>();
            kontras = r.Kontras;
            warna.contrast.Override(kontras);
            warna.saturation.Override(0f);
            warna.postExposure.Override(0.12f);
            var putih = p.Add<WhiteBalance>();
            putih.temperature.Override(r.Hangat);
            putih.tint.Override(r.Rona);
            var belah = p.Add<SplitToning>();
            belah.shadows.Override(r.Teduh);
            belah.highlights.Override(r.Terang);
            belah.balance.Override(r.Imbang);

            var vin = p.Add<Vignette>();
            vin.intensity.Override(0.2f);
            vin.smoothness.Override(0.55f);
            vin.color.Override(new Color(0.05f, 0.03f, 0.12f));
            if (MutuGambar.Ringan) return;

            var dof = p.Add<DepthOfField>();
            dof.mode.Override(DepthOfFieldMode.Gaussian);
            dof.gaussianStart.Override(48f);
            dof.gaussianEnd.Override(135f);
            dof.gaussianMaxRadius.Override(1f);
            kabur = p.Add<MotionBlur>();
            kabur.mode.Override(MotionBlurMode.CameraAndObjects);
            kabur.quality.Override(MotionBlurQuality.Medium);
            kabur.clamp.Override(0.045f);
            kabur.intensity.Override(0f);
#if URP_SCREEN_SPACE_REFLECTION
            var pantul = p.Add<ScreenSpaceReflectionVolumeSettings>();
            pantul.mode.Override(ScreenSpaceReflectionVolumeSettings.ReflectionMode.OpaquesOnly);
            pantul.resolution.Override(ScreenSpaceReflectionVolumeSettings.Resolution.Half);
            pantul.upscalingMethod.Override(ScreenSpaceReflectionVolumeSettings.UpscalingMethod.Bilateral);
            pantul.marchingMethod.Override(ScreenSpaceReflectionVolumeSettings.MarchingMethod.Hierarchical);
            pantul.roughnessFilter.Override(ScreenSpaceReflectionVolumeSettings.RoughReflectionsQuality.GaussianBlur);
            pantul.maxRayLength.Override(45f);
            pantul.maxRaySteps.Override(56);
            pantul.objectThickness.Override(0.02f);
            pantul.minimumSmoothness.Override(0.38f);
            pantul.smoothnessFadeStart.Override(0.55f);
            pantul.clampReflectedColor.Override(true); // lampu yang sangat terang tidak berkedip di pantulan
            pantul.maxColorValue.Override(4f);
            pantul.reflectSky.Override(false);         // langit diambil dari foto HDRI
#endif
        }

        private struct Rias
        {
            public float Pendar, Kontras, Jenuh, Hangat, Rona, Imbang, Genang;
            public Color WarnaPendar, Teduh, Terang;
        }

        private static Rias Riasan(string id)
        {
            switch (id)
            {
                case "PAST": return new Rias { Pendar = 0.6f, WarnaPendar = C("#ffdcae"), Kontras = 10f, Jenuh = 0f, Genang = 0.62f, Hangat = 4f, Rona = 2f, Teduh = C("#6f6a86"), Terang = C("#a08a5c"), Imbang = 10f };
                case "FUTURE": return new Rias { Pendar = 0.9f, WarnaPendar = C("#d8e4ff"), Kontras = 12f, Jenuh = 2f, Genang = 0.72f, Hangat = -2f, Rona = 7f, Teduh = C("#66709c"), Terang = C("#ab7a98"), Imbang = -5f };
                case "LOST": return new Rias { Pendar = 0.72f, WarnaPendar = C("#f4dcff"), Kontras = 9f, Jenuh = 0f, Genang = 0f, Hangat = 2f, Rona = 3f, Teduh = C("#6e66a0"), Terang = C("#a48aa0"), Imbang = 0f };
                default: return new Rias { Pendar = 0.55f, WarnaPendar = C("#fff2dc"), Kontras = 11f, Jenuh = 12f, Genang = 0.66f, Hangat = 4f, Rona = -1f, Teduh = C("#76808c"), Terang = C("#8c867a"), Imbang = 0f };
            }
        }

        // Blur gerak hanya menyala saat gerakan cepat: menghindar, tebasan, Ledakan Waktu, dan jurus boss.
        public static void Kaburkan(float kuat, float lama)
        {
            if (Aktif == null || Aktif.kabur == null) return;
            Aktif.kuatKabur = Mathf.Max(Aktif.kuatKabur, kuat);
            Aktif.sisaKabur = Mathf.Max(Aktif.sisaKabur, lama);
        }

        private void AturKabur()
        {
            if (kabur == null) return;
            sisaKabur -= Time.unscaledDeltaTime;
            bool boleh = sisaKabur > 0f && !PanelDunia.AdaTerbuka && !(SesiGame.Pengaturan != null && SesiGame.Pengaturan.KurangiGerak);
            float tuju = boleh ? kuatKabur : 0f;
            if (sisaKabur <= 0f) kuatKabur = 0f;
            kabur.intensity.Override(Mathf.MoveTowards(kabur.intensity.value, tuju, Time.unscaledDeltaTime * (tuju > 0f ? 8f : 3.5f)));
        }

        private static Color C(string h) => UiKode.Warna(h);

        private static readonly Suasana Siang = new Suasana { Foto = "Siang", Arah = 180f, Pantul = 1f, Surya = C("#fff0d2"), Kuat = 1.7f, AmbienAtas = C("#93acd6"), AmbienBawah = C("#7a7a66"), Kabut = C("#bcd9ec"), Atas = C("#3f86d6"), Tengah = C("#8cc4ee"), Ufuk = C("#e3eef0") };
        private static readonly Suasana Senja = new Suasana { Foto = "Senja", Arah = -51f + 180f, Pantul = 1f, Surya = C("#ff9d5c"), Kuat = 1.35f, AmbienAtas = C("#8a83b8"), AmbienBawah = C("#7b5f58"), Kabut = C("#e8b193"), Atas = C("#4a5aa8"), Tengah = C("#d58fa0"), Ufuk = C("#ffc08a"), Malam = 0.55f, Bintang = 0.15f };
        private static readonly Suasana MalamHari = new Suasana { Foto = "Malam", Arah = 180f, Pantul = 1.1f, Surya = C("#8fa9e8"), Kuat = 0.62f, AmbienAtas = C("#4a5a96"), AmbienBawah = C("#34385c"), Kabut = C("#2c3a6b"), Atas = C("#0e1640"), Tengah = C("#26356f"), Ufuk = C("#4a5590"), Malam = 1f, Bintang = 1f };
        private static readonly Suasana Fajar = new Suasana { Foto = "Fajar", Arah = 50f + 180f, Pantul = 1f, Surya = C("#ffc7a0"), Kuat = 1.15f, AmbienAtas = C("#8f98cc"), AmbienBawah = C("#77697a"), Kabut = C("#e3c2cf"), Atas = C("#5a80c8"), Tengah = C("#c2b0da"), Ufuk = C("#ffd6bd"), Malam = 0.45f, Bintang = 0.1f };
        private static readonly Suasana Purba = new Suasana { Foto = "Purba", Arah = 0f, Pantul = 1f, Surya = C("#ffb878"), Kuat = 2.05f, AmbienAtas = C("#a596b8"), AmbienBawah = C("#8c705c"), Kabut = C("#e6b98e"), Atas = C("#5b5c96"), Tengah = C("#c98a86"), Ufuk = C("#ffc78c"), Malam = 0.6f, Bintang = 0.1f };
        private static readonly Suasana Neon = new Suasana { Foto = "Neon", Arah = 0f, Pantul = 1.3f, Surya = C("#a9b8f0"), Kuat = 0.85f, AmbienAtas = C("#6a72a4"), AmbienBawah = C("#544a78"), Kabut = C("#2a3f78"), Atas = C("#0b1238"), Tengah = C("#24377c"), Ufuk = C("#6a62b0"), Malam = 1f, Bintang = 0.9f };
        private static readonly Suasana Mimpi = new Suasana { Foto = "Mimpi", Arah = 0f, Pantul = 1f, Surya = C("#f3d0ff"), Kuat = 1.2f, AmbienAtas = C("#9a98cc"), AmbienBawah = C("#7a6c94"), Kabut = C("#8d7fc4"), Atas = C("#231d5c"), Tengah = C("#6f5fb4"), Ufuk = C("#f0b8d4"), Malam = 0.7f, Bintang = 0.85f };

        // Hembusan yang sama dengan HembusTQ di shader, supaya kain, daun, dan rumput bergerak bersamaan.
        public static float Hembusan(Vector3 p)
        {
            float h = 0.5f + 0.5f * Mathf.Sin((p.x * 0.9f + p.z * 0.42f) * 0.11f - Time.time * 0.85f);
            return h * h * h * h;
        }

        private Suasana Sekarang(out float tinggiSurya, out float arahSurya)
        {
            switch (dunia)
            {
                case "PAST":
                    tinggiSurya = 24f;
                    arahSurya = -52f + 6f * Mathf.Sin(Time.time * 0.02f);
                    return Purba;
                case "FUTURE":
                    tinggiSurya = 52f;
                    arahSurya = 28f;
                    return Neon;
                case "LOST":
                    // Matahari melompat mundur, seperti jarum jam yang rusak.
                    float t = Time.time * 0.45f, f = Mathf.Floor(t), u = Mathf.Clamp01((t - f) * 6f);
                    tersendat = f + u * u * (3f - 2f * u);
                    arahSurya = 40f - Mathf.Repeat(tersendat * 4f, 80f);
                    tinggiSurya = 38f + 6f * Mathf.Sin(tersendat * 0.7f);
                    return Mimpi;
            }

            // Present: matahari terbit di kanan, terbenam di kiri; malam hari digantikan bulan.
            float naik = Mathf.Sin((jam - 0.25f) * Mathf.PI * 2f);
            bool siang = naik > -0.08f;
            float lintas = siang ? Mathf.InverseLerp(0.23f, 0.77f, jam) : Mathf.Repeat(jam - 0.77f, 1f) / 0.46f;
            tinggiSurya = Mathf.Lerp(16f, 56f, Mathf.Sin(Mathf.Clamp01(lintas) * Mathf.PI));
            arahSurya = Mathf.Lerp(62f, -62f, lintas);
            if (jam < 0.2f || jam >= 0.84f) return MalamHari;
            if (jam < 0.27f) return Suasana.Campur(MalamHari, Fajar, (jam - 0.2f) / 0.07f);
            if (jam < 0.35f) return Suasana.Campur(Fajar, Siang, (jam - 0.27f) / 0.08f);
            if (jam < 0.64f) return Siang;
            if (jam < 0.75f) return Suasana.Campur(Siang, Senja, (jam - 0.64f) / 0.11f);
            return Suasana.Campur(Senja, MalamHari, (jam - 0.75f) / 0.09f);
        }

        private void Terapkan()
        {
            Suasana s = Sekarang(out float tinggi, out float arah);
            float cerah = Mathf.Lerp(0.88f, 1.05f, pulih);
            surya.color = s.Surya;
            // Saat matahari berganti bulan, cahayanya meredup dulu supaya bayangan tidak melompat.
            float ganti = dunia == "PRESENT" ? Mathf.Clamp01(Mathf.Min(Mathf.Abs(jam - 0.23f), Mathf.Abs(jam - 0.77f)) / 0.02f) : 1f;
            surya.intensity = s.Kuat * cerah * ganti;
            surya.transform.rotation = Quaternion.Euler(tinggi, arah, 0f);
            Malam = s.Malam;
            Color atas = (s.AmbienAtas * (0.95f * cerah)).linear, bawah = (s.AmbienBawah * (0.9f * cerah)).linear;
            Shader.SetGlobalColor(IdAtas, atas);
            Shader.SetGlobalColor(IdBawah, bawah);
            Shader.SetGlobalFloat(IdMalam, s.Malam);
            Shader.SetGlobalVector(IdSurya, -surya.transform.forward);
            Shader.SetGlobalColor(IdLangitAtas, Color.Lerp(s.Tengah, s.Atas, 0.6f).linear);
            Shader.SetGlobalColor(IdLangitUfuk, Color.Lerp(s.Ufuk, s.Tengah, 0.45f).linear);
            // Future penuh lampu dan tanpa awan rendah; di dunia lain bayangan awan melintas perlahan.
            Shader.SetGlobalVector(IdAwan, new Vector4(0.0075f, 0.012f, MutuGambar.Ringan || dunia == "FUTURE" ? 0f : Mathf.Lerp(0.5f, 0.22f, s.Malam), 0f));
            Shader.SetGlobalVector(IdAngin, new Vector4(0.9f, 0.42f, dunia == "LOST" ? 0.5f : 0.8f + 0.35f * Mathf.Sin(Time.time * 0.23f), Time.time));
            Vector3 p = pemain != null ? pemain.position : Vector3.zero;
            Shader.SetGlobalVector(IdPemain, new Vector4(p.x, p.y + 0.95f, p.z, 1f));
            RenderSettings.ambientSkyColor = s.AmbienAtas;
            RenderSettings.ambientEquatorColor = s.AmbienAtas * 0.85f;
            RenderSettings.ambientGroundColor = s.AmbienBawah;
            RenderSettings.fogColor = s.Kabut;
            RenderSettings.fogStartDistance = dunia == "LOST" ? 34f : 44f;
            RenderSettings.fogEndDistance = dunia == "LOST" ? 150f : 235f;
            // Di Present foto langit mengikuti jam; di dunia lain fotonya ikut berputar bersama mataharinya.
            float ikut = dunia == "PRESENT" ? 0f : arah + 180f;
            bool tinggiMutu = !MutuGambar.Ringan;
            LangitFoto.Terapkan(langit, s.Foto, s.Arah + ikut, s.FotoB ?? s.Foto, (s.FotoB == null ? s.Arah : s.ArahB) + ikut, s.FotoB == null ? 0f : s.Berganti,
                s.Pantul * cerah, tinggiMutu, tinggiMutu ? genang : 0f);
            langit.SetColor("_Kabut", s.Kabut);
            langit.SetColor("_Surya", s.Surya * (s.Malam > 0.9f ? 1.3f : 3.2f) * ganti);
            langit.SetFloat("_Bintang", s.Bintang);
            langit.SetColor("_Nebula", dunia == "LOST" ? C("#7a3f8c") : dunia == "FUTURE" ? C("#2a3f9a") : Color.black);
            if (warna == null) return;
            // Dunia yang rusak pudar dan datar; makin pulih makin berwarna.
            warna.saturation.Override(Mathf.Lerp(jenuh - 18f, jenuh, pulih));
            warna.contrast.Override(Mathf.Lerp(kontras - 6f, kontras, pulih));
        }

        private void Update()
        {
            if (dunia == "PRESENT") jam = Mathf.Repeat(jam + Time.deltaTime / LamaHari, 1f);
            pulih = Mathf.MoveTowards(pulih, Pulih, Time.deltaTime * 0.25f);
            Terapkan();
            AturKabur();
            AturLampu();
        }

        // Hanya lampu terdekat yang benar-benar bercahaya. Lampu yang bertukar tempat meredup dulu.
        private void AturLampu()
        {
            float kuat = Mathf.Lerp(0.15f, 3.4f, Mathf.InverseLerp(0.1f, 0.8f, Malam)) * (dunia == "FUTURE" ? 1.15f : 1f);
            hitungLampu -= Time.deltaTime;
            if (hitungLampu <= 0f)
            {
                hitungLampu = 0.35f;
                PilihLampu();
            }

            int batasLampu = MutuGambar.Ringan ? 3 : JumlahLampu;
            for (int i = 0; i < JumlahLampu; i++)
            {
                bool pas = (lampu[i].transform.position - tempat[i]).sqrMagnitude < 0.01f;
                float kedip = dunia == "PAST" || dunia == "PRESENT" ? 0.92f + 0.08f * Mathf.PerlinNoise(Time.time * 6f, i * 7.3f) : 1f;
                lampu[i].intensity = Mathf.MoveTowards(lampu[i].intensity, pas && i < batasLampu ? kuat * kedip : 0f, Time.deltaTime * 9f);
                if (!pas && lampu[i].intensity < 0.02f) lampu[i].transform.position = tempat[i];
            }
        }

        private readonly List<KeyValuePair<float, Vector3>> dekat = new List<KeyValuePair<float, Vector3>>();

        private void PilihLampu()
        {
            dekat.Clear();
            Vector3 p = pemain.position + Vector3.forward * 5f;
            foreach (Vector3 t in titikLampu)
            {
                float d = (t - p).sqrMagnitude;
                if (d < 34f * 34f) dekat.Add(new KeyValuePair<float, Vector3>(d, t));
            }

            dekat.Sort((a, b) => a.Key.CompareTo(b.Key));
            int n = Mathf.Min(JumlahLampu, dekat.Count);
            var bebas = new List<int>();
            var sudah = new HashSet<Vector3>();
            for (int i = 0; i < JumlahLampu; i++)
            {
                bool tetap = false;
                for (int k = 0; k < n && !tetap; k++) tetap = dekat[k].Value == tempat[i];
                if (tetap) sudah.Add(tempat[i]); else bebas.Add(i);
            }

            int b0 = 0;
            for (int k = 0; k < n && b0 < bebas.Count; k++)
            {
                if (sudah.Contains(dekat[k].Value)) continue;
                tempat[bebas[b0++]] = dekat[k].Value;
            }

            for (; b0 < bebas.Count; b0++) tempat[bebas[b0]] = new Vector3(9999f, 0f, 9999f);
        }

        private void OnDestroy()
        {
            if (Aktif == this) Aktif = null;
            for (int i = 0; i < zona.Length; i++) AturZona(i, Vector2.zero, 1f, 0f);
            Shader.SetGlobalVector(IdPemain, Vector4.zero);
        }
    }

    // Rumput dan bunga di sekitar pemain. Letaknya pasti (dihitung dari koordinat), jadi tidak berkedip saat pemain bergerak.
    internal class RumputView : MonoBehaviour
    {
        private static int Jari => MutuGambar.Ringan ? 17 : 30;
        private PetaDunia peta;
        private Transform pemain;
        private readonly List<Matrix4x4>[] isi = { new List<Matrix4x4>(), new List<Matrix4x4>(), new List<Matrix4x4>() };
        private readonly Mesh[] mesh = new Mesh[3];
        private readonly Material[] bahan = new Material[3];
        private readonly Matrix4x4[] tumpuk = new Matrix4x4[1023];
        private Vector2 terakhir = new Vector2(9999f, 9999f);

        public static void Buat(Transform induk, PetaDunia peta, Transform pemain)
        {
            var go = new GameObject("Rumput");
            go.transform.SetParent(induk, false);
            var v = go.AddComponent<RumputView>();
            v.peta = peta;
            v.pemain = pemain;
            string d = peta.IdDunia == "PAST" ? "Past" : peta.IdDunia == "FUTURE" ? "Future" : peta.IdDunia == "LOST" ? "Lost" : "Present";
            for (int i = 0; i < 3; i++)
            {
                GameObject m = AsetHD.Model($"Rumput/{d}_{i}");
                v.mesh[i] = m.GetComponent<MeshFilter>().sharedMesh;
                v.bahan[i] = m.GetComponent<MeshRenderer>().sharedMaterial;
            }

            if (peta.IdDunia == "PRESENT") v.CatatBatu(induk);
        }

        // Jalan, tangga, dan jembatan kota adalah mesh, bukan jenis tile; petak setengah meter yang tertutup batu dicatat supaya tidak ditumbuhi rumput.
        private readonly HashSet<int> batu = new HashSet<int>();
        private static int Petak(float x, float y) => Mathf.FloorToInt(x * 2f) * 4096 + Mathf.FloorToInt(y * 2f);

        private void CatatBatu(Transform induk)
        {
            foreach (MeshFilter f in induk.GetComponentsInChildren<MeshFilter>())
            {
                if (!f.name.StartsWith("Kota_Cobble") && !f.name.StartsWith("Kota_Stone") || f.sharedMesh == null || !f.sharedMesh.isReadable) continue;
                Vector3[] p = f.sharedMesh.vertices;
                int[] t = f.sharedMesh.triangles;
                for (int i = 0; i < t.Length; i += 3)
                {
                    Vector3 a = p[t[i]], b = p[t[i + 1]], c = p[t[i + 2]], n = Vector3.Cross(b - a, c - a);
                    if (n.y < 0.3f * n.magnitude || Mathf.Max(a.y, Mathf.Max(b.y, c.y)) < -0.3f) continue; // hanya permukaan yang menghadap ke atas
                    int na = Mathf.Clamp(Mathf.CeilToInt(Mathf.Sqrt(Mathf.Max((b - a).sqrMagnitude, (c - a).sqrMagnitude)) * 3f), 1, 400);
                    for (int s = 0; s <= na; s++)
                    {
                        for (int u = 0; u + s <= na; u++)
                        {
                            Vector3 q = a + (b - a) * (s / (float)na) + (c - a) * (u / (float)na);
                            batu.Add(Petak(q.x, q.z));
                        }
                    }
                }
            }
        }

        private static float Acak(int x, int y, int k)
        {
            uint h = (uint)(x * 374761393 + y * 668265263 + k * 1274126177);
            h = (h ^ (h >> 13)) * 1274126177u;
            return (h ^ (h >> 16)) % 10000 / 10000f;
        }

        private void Hitung(Vector2 c)
        {
            foreach (List<Matrix4x4> l in isi) l.Clear();
            int cx = Mathf.FloorToInt(c.x), cy = Mathf.FloorToInt(c.y) + 6;
            for (int x = cx - Jari; x <= cx + Jari; x++)
            {
                for (int y = cy - 22; y <= cy + Jari; y++)
                {
                    if (!PetaDunia.Dalam(x, y) || peta.TileDi(x, y) != JenisTile.Dasar || peta.AirDi(x, y) || peta.PadatDi(x, y)) continue;
                    float t0 = peta.TinggiDi(x + 0.5f, y - 0.5f), t1 = peta.TinggiDi(x + 0.5f, y + 1.5f), t2 = peta.TinggiDi(x - 0.5f, y + 0.5f), t3 = peta.TinggiDi(x + 1.5f, y + 0.5f);
                    if (Mathf.Abs(t1 - t0) > 1.1f || Mathf.Abs(t3 - t2) > 1.1f) continue; // tebing dan tembok tidak ditumbuhi rumput
                    float rimbun = Mathf.PerlinNoise(x * 0.11f + 50f, y * 0.11f + 50f);
                    int n = rimbun > 0.62f ? 3 : rimbun > 0.42f ? 2 : rimbun > 0.28f ? 1 : 0;
                    for (int k = 0; k < n; k++)
                    {
                        float px = x + Acak(x, y, k), py = y + Acak(x, y, k + 9), u = Acak(x, y, k + 20);
                        if (batu.Count > 0 && batu.Contains(Petak(px, py))) continue;
                        int jenis = u < 0.055f ? 2 : u < 0.4f ? 1 : 0;
                        float s = (jenis == 2 ? 0.8f : 0.75f) + 0.5f * Acak(x, y, k + 30);
                        isi[jenis].Add(Matrix4x4.TRS(new Vector3(px, peta.TinggiDi(px, py) - 0.03f, py), Quaternion.Euler(0f, u * 3600f, 0f), Vector3.one * s));
                    }
                }
            }
        }

        private void LateUpdate()
        {
            Vector2 c = AlatDunia.Datar(pemain.position);
            if ((c - terakhir).sqrMagnitude > 4f)
            {
                terakhir = c;
                Hitung(c);
            }

            for (int i = 0; i < 3; i++)
            {
                for (int s = 0; s < isi[i].Count; s += 1023)
                {
                    int n = Mathf.Min(1023, isi[i].Count - s);
                    isi[i].CopyTo(s, tumpuk, 0, n);
                    Graphics.DrawMeshInstanced(mesh[i], 0, bahan[i], tumpuk, n, null, ShadowCastingMode.Off, true);
                }
            }
        }
    }
}
