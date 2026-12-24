using System.Collections.Generic;
using UnityEngine;

namespace TenseQuest.View
{
    // Hewan dan makhluk glitch 3D. Gerakannya dihitung langsung dari kecepatan: panjang langkah tetap,
    // jadi frekuensi langkah = laju / panjang langkah dan telapak tidak tampak meluncur.
    [DefaultExecutionOrder(55)]
    internal class Satwa : MonoBehaviour
    {
        private readonly Dictionary<string, Transform> tulang = new Dictionary<string, Transform>();
        private readonly List<Transform> semua = new List<Transform>();
        private readonly List<Quaternion> diam = new List<Quaternion>();
        private readonly List<Vector3> letak = new List<Vector3>();
        private readonly List<Transform> ekor = new List<Transform>();
        private readonly List<Transform> tetes = new List<Transform>();
        private Renderer wujud;
        private float fase, acak, jarumLaju, sudutJarum, hadapLalu, belok, duduk, terbang, menganga, tinju;
        private float patuk = 3f;
        private Vector3 tempatLalu, lentur, lajuLentur;

        public Tokoh3D Rupa { get; private set; }
        public string Jenis { get; private set; }
        public float Laju { get; set; }              // m/detik di tanah
        public bool Duduk { get; set; }
        public bool Terbang { get; set; }
        public bool Pusing { get; set; }
        public float Serang { get; set; }            // 0..1, ancang-ancang sampai menyerang
        public float Kecepatan { get; set; } = 1f;   // 0 = waktu membeku

        public static Satwa Buat(Transform induk, string jenis, Vector3 posisi, float skala = 1f)
        {
            Tokoh3D t = Tokoh3D.Buat(induk, "Satwa/" + jenis, posisi, skala, false);
            var s = t.gameObject.AddComponent<Satwa>();
            s.Rupa = t;
            s.Jenis = jenis;
            s.Kumpulkan();
            return s;
        }

        private void Kumpulkan()
        {
            wujud = GetComponentInChildren<Renderer>();
            acak = Random.value * 10f;
            foreach (Transform t in GetComponentsInChildren<Transform>())
            {
                if (t == transform) continue;
                tulang[t.name] = t;
                semua.Add(t);
                diam.Add(t.localRotation);
                letak.Add(t.localPosition);
                if (t.name.StartsWith("Ekor_")) ekor.Add(t);
                if (t.name.StartsWith("Tetes_")) tetes.Add(t);
            }

            tempatLalu = transform.position;
        }

        private Transform B(string nama) => tulang.TryGetValue(nama, out Transform t) ? t : null;

        // Putaran terhadap sumbu makhluk: x = menunduk, y = menoleh ke kanan, z = miring ke kiri.
        private void Putar(string nama, float x, float y = 0f, float z = 0f) => Putar(B(nama), x, y, z);

        private void Putar(Transform t, float x, float y = 0f, float z = 0f)
        {
            if (t == null) return;
            t.rotation = Quaternion.AngleAxis(y, transform.up) * Quaternion.AngleAxis(x, transform.right) * Quaternion.AngleAxis(z, transform.forward) * t.rotation;
        }

        private void LateUpdate()
        {
            float dt = Time.deltaTime * Kecepatan;
            if (dt <= 0f || wujud == null || !wujud.isVisible) return;
            for (int i = 0; i < semua.Count; i++)
            {
                semua[i].localRotation = diam[i];
                semua[i].localPosition = letak[i];
            }

            float hadap = transform.eulerAngles.y;
            belok = Mathf.Lerp(belok, Mathf.Clamp(Mathf.DeltaAngle(hadapLalu, hadap) / dt * 0.12f, -28f, 28f), 1f - Mathf.Exp(-6f * dt));
            hadapLalu = hadap;
            switch (Jenis)
            {
                case "Merpati":
                case "Gagak": Burung(dt); break;
                case "Lendir": Lendir(dt); break;
                case "Ngengat": Ngengat(dt); break;
                case "Weker": Weker(dt); break;
                case "KucingTidur":
                    float n = Mathf.Sin(Time.time * 1.5f + acak);
                    B("Badan").localScale = Vector3.one * (1f + 0.022f * n);
                    Putar("Kepala", n * 1.2f);
                    break;
                default: KakiEmpat(dt); break;
            }
        }

        private void KakiEmpat(float dt)
        {
            float t = Time.time + acak, s = transform.lossyScale.y;
            float tinggi = (Jenis == "Kucing" ? 0.29f : 0.38f) * s;
            bool lari = Laju > 1.9f;
            float ayun = Laju < 0.05f ? 0f : lari ? 38f : 27f;
            // Panjang satu putaran langkah = 4 L sin(ayun).
            float langkah = 4f * tinggi * Mathf.Sin((lari ? 38f : 27f) * Mathf.Deg2Rad);
            fase = Mathf.Repeat(fase + dt * Laju / langkah, 1f);
            duduk = Mathf.MoveTowards(duduk, Duduk && Laju < 0.05f ? 1f : 0f, dt * 2.2f);
            float d = duduk * duduk * (3f - 2f * duduk), naik = 36f * d;
            Transform badan = B("Badan");
            badan.position += transform.up * (Mathf.Abs(Mathf.Sin(fase * Mathf.PI * 2f)) * (lari ? 0.05f : 0.014f) * s * Mathf.Clamp01(Laju) - d * 0.165f * s);
            Putar(badan, -naik + (lari ? Mathf.Sin(fase * Mathf.PI * 2f) * 7f : 0f), 0f, 0f);
            Putar("Dada", 0f, belok * 0.4f);
            for (int i = 0; i < 4; i++)
            {
                bool depan = i < 2, kiri = i % 2 == 0;
                // Jalan: urutan belakang-depan tiap sisi. Lari: kaki menyilang bersamaan.
                float beda = lari ? (depan == kiri ? 0f : 0.5f) : (kiri ? 0f : 0.5f) + (depan ? 0.25f : 0f);
                float a = (fase + beda) * Mathf.PI * 2f;
                string nm = (depan ? "KakiD" : "KakiB") + (kiri ? "K" : "N");
                float atas = -ayun * Mathf.Sin(a), bawah = Mathf.Max(0f, Mathf.Cos(a)) * ayun * (depan ? 1.7f : 1.3f);
                if (d > 0f)
                {
                    atas = Mathf.Lerp(atas, depan ? naik : -30f, d);
                    bawah = Mathf.Lerp(bawah, depan ? 0f : 92f, d);
                }

                Putar(nm + "_0", atas);
                Putar(nm + "_1", bawah);
            }

            float tengok = Mathf.PerlinNoise(t * 0.22f, acak) * 90f - 45f;
            Putar("Leher", naik * 0.5f + Mathf.Sin(fase * Mathf.PI * 4f) * 3f * Mathf.Clamp01(Laju), belok * 0.5f + (Laju < 0.05f ? tengok * 0.4f : 0f));
            Putar("Kepala", naik * 0.4f + Mathf.Sin(t * 1.3f) * 2f, belok * 0.5f + (Laju < 0.05f ? tengok * 0.6f : 0f));
            // Ekor: gelombang merambat dari pangkal ke ujung.
            bool anjing = Jenis == "RoboAnjing";
            for (int i = 0; i < ekor.Count; i++)
                Putar(ekor[i], Mathf.Sin(t * 1.4f - i * 0.8f) * 5f + (i == 0 ? naik * 0.9f + (lari ? 22f : 0f) : 0f), Mathf.Sin(t * (anjing ? 11f : 2.1f) - i * 0.75f) * (anjing ? 16f : 13f) - belok * 0.5f);
        }

        private void Burung(float dt)
        {
            float t = Time.time + acak;
            terbang = Mathf.MoveTowards(terbang, Terbang ? 1f : 0f, dt * 4f);
            float f = terbang, l = 1f - f;
            fase += dt * (Terbang ? 7.5f : Laju / 0.16f);
            patuk -= dt;
            if (patuk < -0.9f) patuk = Random.Range(1.5f, 6f);
            float cari = Laju < 0.05f && patuk < 0f && !Terbang ? Mathf.Abs(Mathf.Sin(patuk / 0.9f * Mathf.PI * 3f)) * Mathf.Sin(-patuk / 0.9f * Mathf.PI) : 0f;
            float kepak = Mathf.Sin(fase * Mathf.PI * 2f), jalan = Mathf.Clamp01(Laju * 3f) * l;
            Transform badan = B("Badan");
            badan.position += transform.up * ((Mathf.Abs(Mathf.Sin(fase * Mathf.PI)) * 0.018f * jalan - 0.028f * kepak * f) * transform.lossyScale.y);
            Putar(badan, cari * 34f + f * 4f, 0f, belok * -0.5f * f);
            Putar("Leher", cari * 40f - f * 26f, Laju < 0.05f ? Mathf.Round(Mathf.PerlinNoise(t * 0.5f, 3f) * 4f - 2f) * 16f * l : 0f);
            Putar("Kepala", cari * 14f + f * 22f + Mathf.Sin(fase * Mathf.PI * 2f) * 9f * jalan);
            Putar("EkorB", -8f * cari + f * 6f);
            for (int k = -1; k <= 1; k += 2)
            {
                string n = k < 0 ? "SayapK" : "SayapN";   // sayap kiri burung ada di -X permainan
                // Terlipat di punggung, terbentang saat terbang.
                Transform a = B(n + "_0"), b = B(n + "_1");
                float g = Mathf.SmoothStep(0f, 1f, f);
                Putar(b, 0f, 18f * k * (1f - g), k * (Mathf.Sin(fase * Mathf.PI * 2f - 0.9f) * 24f * g));
                Putar(a, 0f, 0f, k * (kepak * 46f * g));
                a.rotation = Quaternion.AngleAxis(-62f * k * (1f - g), transform.forward) * Quaternion.AngleAxis(74f * k * (1f - g), transform.up) * a.rotation;
                a.localScale = Vector3.one * Mathf.Lerp(0.78f, 1f, g);
            }
        }

        private void Jarum(float dt, float laju)
        {
            // Jarum tersendat-sendat: waktunya memang rusak.
            jarumLaju = Mathf.Lerp(jarumLaju, laju * (Mathf.PerlinNoise(Time.time * 2.3f, acak) * 3f - 1f), 1f - Mathf.Exp(-9f * dt));
            sudutJarum += jarumLaju * dt;
            for (int i = 0; i < 2; i++)
            {
                Transform j = B("Jarum_" + i);
                if (j == null) continue;
                j.rotation = Quaternion.AngleAxis(sudutJarum * (i == 0 ? 1f : 0.31f), transform.forward) * j.rotation;
            }
        }

        // Badan kenyal: pegas teredam yang tertinggal dari gerakan pusatnya.
        private void Lentur(float dt, float kaku, float redam)
        {
            Vector3 v = (transform.position - tempatLalu) / Mathf.Max(0.001f, dt);
            if (v.sqrMagnitude > 900f) v = Vector3.zero;
            tempatLalu = transform.position;
            Vector3 lokal = transform.InverseTransformDirection(v);
            lajuLentur += (-lokal * 2.2f - lentur * kaku - lajuLentur * redam) * dt;
            lentur += lajuLentur * dt;
            lentur = Vector3.ClampMagnitude(lentur, 1f);
        }

        private void Lendir(float dt)
        {
            Lentur(dt, 95f, 7f);
            float t = Time.time + acak, p = Pusing ? 1f : 0f;
            float miringX = lentur.z * 160f + Mathf.Sin(t * 2.2f) * 3f + p * Mathf.Sin(t * 4f) * 9f - Serang * 13f, miringZ = -lentur.x * 160f + Mathf.Sin(t * 1.7f) * 3f + p * Mathf.Cos(t * 4f) * 9f;
            Putar("Tengah", Mathf.Clamp(miringX, -26f, 26f), 0f, Mathf.Clamp(miringZ, -26f, 26f));
            Putar("Atas", Mathf.Clamp(miringX * 1.3f, -32f, 32f), 0f, Mathf.Clamp(miringZ * 1.3f, -32f, 32f));
            float n = 1f + 0.03f * Mathf.Sin(t * 3.1f);
            B("Tengah").localScale = new Vector3(n, n, 1f);
            menganga = Mathf.Lerp(menganga, Pusing ? 0.25f : Serang, 1f - Mathf.Exp(-14f * dt));
            Transform m = B("Mulut");
            m.localScale = Vector3.one * (1f + menganga * 0.75f + 0.05f * Mathf.Sin(t * 5f));
            Jarum(dt, Pusing ? 40f : 160f + 500f * Serang);
            for (int i = 0; i < tetes.Count; i++)
            {
                float a = t * (0.7f + 0.13f * i) + i * 1.2566f, r = 0.60f + 0.06f * Mathf.Sin(t * 1.9f + i);
                tetes[i].position = transform.TransformPoint(new Vector3(Mathf.Cos(a) * r, 0.42f + 0.22f * Mathf.Sin(t * 1.3f + i * 2.1f), Mathf.Sin(a) * r));
            }
        }

        private void Ngengat(float dt)
        {
            float t = Time.time + acak;
            Lentur(dt, 60f, 8f);
            float frek = Pusing ? 1.6f : 6.5f + Serang * 5f;
            fase += dt * frek;
            float kepak = Mathf.Sin(fase * Mathf.PI * 2f), besar = Pusing ? 14f : 42f;
            Putar("Badan", Mathf.Clamp(-lentur.z * 130f, -24f, 24f) + Serang * 20f, 0f, Mathf.Clamp(-lentur.x * 130f, -26f, 26f));
            Putar("Kepala", -Serang * 14f + (Pusing ? 24f : Mathf.Sin(t * 1.7f) * 5f), Mathf.Sin(t * 0.9f) * 9f);
            for (int k = -1; k <= 1; k += 2)
            {
                string n = k < 0 ? "K" : "N";
                // Mengepak ke belakang mengelilingi sumbu tegak; sayap bawah sedikit tertinggal.
                Putar("SayapA" + n, 0f, k * (22f + kepak * besar), k * (Pusing ? -26f : 0f));
                Putar("SayapB" + n, 0f, k * (20f + Mathf.Sin(fase * Mathf.PI * 2f - 0.7f) * besar * 0.85f), k * (Pusing ? -14f : 0f));
                for (int i = 0; i < 3; i++) Putar("Sungut" + n + "_" + i, Mathf.Sin(t * 3.4f - i * 0.6f) * 7f - lentur.z * 60f, 0f, Mathf.Sin(t * 2.3f - i * 0.5f + k) * 6f);
            }
        }

        private void Weker(float dt)
        {
            float t = Time.time + acak;
            Lentur(dt, 80f, 8f);
            fase = Mathf.Repeat(fase + dt * Laju / 0.72f, 1f);
            float a = fase * Mathf.PI * 2f, jalan = Mathf.Clamp01(Laju * 1.5f), s = transform.lossyScale.y;
            tinju = Mathf.Lerp(tinju, Pusing ? 0f : Serang, 1f - Mathf.Exp(-12f * dt));
            Transform badan = B("Badan");
            badan.position += transform.up * (Mathf.Abs(Mathf.Sin(a)) * 0.06f * jalan * s);
            Putar(badan, Mathf.Clamp(Laju * 1.6f, 0f, 14f) + tinju * 12f, 0f, Mathf.Sin(a) * 7f * jalan + (Pusing ? Mathf.Sin(t * 4.4f) * 10f : 0f));
            Putar("KakiK", -Mathf.Sin(a) * 38f * jalan);
            Putar("KakiN", Mathf.Sin(a) * 38f * jalan);
            // Bel bergetar saat berdering.
            float dering = Serang > 0.02f && !Pusing ? Mathf.Sin(t * 75f) * 9f : Mathf.Sin(t * 9f) * 2f * jalan;
            Putar("BelK", 0f, 0f, dering);
            Putar("BelN", 0f, 0f, -dering);
            Putar("Atas", 0f, 0f, dering * 0.5f);
            for (int k = -1; k <= 1; k += 2)
            {
                Transform g = B(k < 0 ? "TinjuK" : "TinjuN");
                float ayun = Mathf.Sin(a + (k < 0 ? 0f : Mathf.PI)) * 0.16f * jalan, melayang = Mathf.Sin(t * 2.6f + k) * 0.035f;
                Vector3 geser = new Vector3(-k * 0.16f * tinju, melayang + 0.10f * tinju - (Pusing ? 0.30f : 0f), ayun + tinju * (0.42f + 0.10f * Mathf.Sin(t * 22f + k * 1.5f))) + new Vector3(-lentur.x, -lentur.y, -lentur.z) * -0.5f;
                g.position += transform.TransformVector(geser);
                Putar(g, -20f * tinju + Mathf.Sin(t * 1.9f + k) * 6f, 0f, k * 8f * Mathf.Sin(t * 1.6f));
            }

            Jarum(dt, Pusing ? 60f : 240f + 700f * Serang);
        }
    }
}
