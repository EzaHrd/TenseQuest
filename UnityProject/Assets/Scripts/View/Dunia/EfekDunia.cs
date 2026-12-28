using System.Collections.Generic;
using TenseQuest.Model;
using UnityEngine;

namespace TenseQuest.View
{
    // Hal kecil yang membuat dunia hidup dan tunduk pada angin yang sama: asap cerobong, api obor, pancuran, daun gugur, kunang-kunang,
    // dan pohon yang bergoyang seperti pegas saat terkena sihir atau tertabrak.
    internal class EfekDunia : MonoBehaviour
    {
        private class Sumber
        {
            public Transform T;
            public char Jenis; // S = asap, A = api, P = pancuran, T = air terjun
            public float Hitung;
        }

        private class Pohon
        {
            public Transform T;
            public Quaternion Awal;
            public Vector2 Sudut, Laju; // derajat, derajat per detik
            public float Tajuk;         // tinggi tajuk (meter)
            public bool Diam = true;
            public float Semak;         // jari-jari semak yang bisa ditembus (0 = pohon)
        }

        private static EfekDunia aktif;
        private readonly List<Sumber> semua = new List<Sumber>();
        private readonly List<Sumber> dekat = new List<Sumber>();
        private readonly List<Pohon> pohon = new List<Pohon>();
        private readonly List<Pohon> pohonDekat = new List<Pohon>();
        private readonly List<Pohon> goyang = new List<Pohon>();
        private Transform pemain;
        private string dunia;
        private float hitungDekat, hitungDaun, hitungKunang, hitungDebu;

        // 1 = bebas, lebih kecil = pemain sedang menerobos semak.
        public static float Hambatan { get; private set; } = 1f;

        public static void Buat(Transform induk, string idDunia, Transform pemain, IEnumerable<Transform> pohonDunia, IEnumerable<Transform> semakDunia)
        {
            var go = new GameObject("EfekDunia");
            go.transform.SetParent(induk, false);
            aktif = go.AddComponent<EfekDunia>();
            aktif.dunia = idDunia;
            aktif.pemain = pemain;
            foreach (Transform t in induk.GetComponentsInChildren<Transform>())
            {
                char j = t.name == "Asap" ? 'S' : t.name == "Api" ? 'A' : t.name == "Pancur" ? 'P' : '\0';
                if (j != '\0') aktif.semua.Add(new Sumber { T = t, Jenis = j });
            }

            if (idDunia == "PRESENT")
            {
                var kaki = new GameObject("AirTerjun").transform;
                kaki.SetParent(go.transform, false);
                kaki.position = KakiAirTerjun(induk);
                aktif.semua.Add(new Sumber { T = kaki, Jenis = 'T' });
            }

            foreach (Transform t in pohonDunia)
            {
                var l = t.GetComponent<LODGroup>();
                aktif.pohon.Add(new Pohon { T = t, Awal = t.rotation, Tajuk = l != null ? l.size * t.lossyScale.y * 0.62f : 3.5f });
            }

            foreach (Transform t in semakDunia) aktif.pohon.Add(new Pohon { T = t, Awal = t.rotation, Tajuk = 1.1f * t.lossyScale.y, Semak = 0.95f * t.lossyScale.x });
        }

        // Tempat api (A), pancuran (P), atau air terjun (T) terdekat, untuk suaranya.
        public static Vector3? Terdekat(char jenis, Vector3 p)
        {
            Vector3? hasil = null;
            float d = float.MaxValue;
            if (aktif != null)
            {
                foreach (Sumber s in aktif.dekat)
                {
                    if (s.Jenis != jenis || s.T == null || (s.T.position - p).sqrMagnitude >= d) continue;
                    d = (s.T.position - p).sqrMagnitude;
                    hasil = s.T.position;
                }
            }

            return hasil;
        }

        private static Vector3 KakiAirTerjun(Transform induk)
        {
            foreach (Renderer r in induk.GetComponentsInChildren<Renderer>())
            {
                if (r.name.StartsWith("Kota_WaterfallFoam")) return new Vector3(r.bounds.center.x, r.bounds.min.y + 0.07f, r.bounds.min.z);
            }

            return new Vector3(0f, -999f, 0f);
        }

        // Pohon terdekat dari titik benturan berayun menjauhi arah pukulan, lalu kembali seperti pegas teredam.
        public static bool Guncang(Vector3 titik, Vector3 arah, float kuat)
        {
            if (aktif == null) return false;
            Pohon p = null;
            float d = 1.5f * 1.5f;
            foreach (Pohon q in aktif.pohonDekat)
            {
                if (q.T == null) continue;
                float e = (AlatDunia.Datar(q.T.position) - AlatDunia.Datar(titik)).sqrMagnitude;
                if (e >= d) continue;
                d = e;
                p = q;
            }

            if (p == null) return false;
            var a = new Vector2(arah.x, arah.z).normalized;
            p.Laju += a * (kuat * 55f / Mathf.Max(1f, p.Tajuk * 0.3f));
            if (p.Diam)
            {
                p.Diam = false;
                aktif.goyang.Add(p);
            }

            for (int i = 0; i < 9 * kuat; i++) aktif.Daun(p);
            return true;
        }

        private void Update()
        {
            float dt = Time.deltaTime;
            hitungDekat -= dt;
            if (hitungDekat <= 0f)
            {
                hitungDekat = 0.5f;
                Vector3 p = pemain.position;
                dekat.Clear();
                foreach (Sumber s in semua)
                {
                    float batas = s.Jenis == 'S' || s.Jenis == 'T' ? 62f : 34f;
                    if (s.T != null && s.T.gameObject.activeInHierarchy && (s.T.position - p).sqrMagnitude < batas * batas) dekat.Add(s);
                }

                pohonDekat.Clear();
                foreach (Pohon q in pohon) if (q.T != null && (q.T.position - p).sqrMagnitude < 26f * 26f) pohonDekat.Add(q);
            }

            float hemat = MutuGambar.Ringan ? 2f : 1f;
            foreach (Sumber s in dekat)
            {
                s.Hitung -= dt;
                if (s.Hitung > 0f || s.T == null) continue;
                s.Hitung = Semburkan(s) * hemat;
            }

            TerobosSemak(dt);
            for (int i = goyang.Count - 1; i >= 0; i--)
            {
                Pohon q = goyang[i];
                if (q.T == null)
                {
                    goyang.RemoveAt(i);
                    continue;
                }

                // x'' = -k x - c x', dengan k = 95 (sekitar 1,5 ayunan per detik).
                q.Laju += (q.Sudut * -95f - q.Laju * 3.2f) * dt;
                q.Sudut += q.Laju * dt;
                q.T.rotation = Quaternion.Euler(q.Sudut.y, 0f, -q.Sudut.x) * q.Awal;
                if (q.Sudut.sqrMagnitude > 0.0004f || q.Laju.sqrMagnitude > 0.01f) continue;
                q.T.rotation = q.Awal;
                q.Sudut = q.Laju = Vector2.zero;
                q.Diam = true;
                goyang.RemoveAt(i);
            }

            hitungDaun -= dt * (1f + 5f * CahayaDunia.Hembusan(pemain.position));
            if (hitungDaun <= 0f && pohonDekat.Count > 0)
            {
                hitungDaun = 0.5f * hemat;
                Daun(pohonDekat[Random.Range(0, pohonDekat.Count)]);
            }

            hitungKunang -= dt;
            if (hitungKunang <= 0f) Kunang(hemat);
            hitungDebu -= dt;
            if (hitungDebu <= 0f) Melayang(hemat);
        }

        private Vector3 pemainTadi;
        private float hitungGemerisik;

        // Semak tersibak ke arah jalan pemain, daunnya berguguran, dan langkah pemain melambat.
        private void TerobosSemak(float dt)
        {
            Vector3 p = pemain.position, v = dt > 0f ? (p - pemainTadi) / dt : Vector3.zero;
            pemainTadi = p;
            v.y = 0f;
            float tuju = 1f;
            hitungGemerisik -= dt;
            foreach (Pohon q in pohonDekat)
            {
                if (q.Semak <= 0f || q.T == null) continue;
                Vector3 d = p - q.T.position;
                if (d.y > 1.1f || d.y < -1f || d.x * d.x + d.z * d.z > q.Semak * q.Semak) continue;
                tuju = 0.55f;
                if (v.sqrMagnitude < 0.5f) continue;
                q.Laju += Vector2.ClampMagnitude(new Vector2(v.x, v.z), 8f) * (95f * dt);
                q.Laju = Vector2.ClampMagnitude(q.Laju, 130f);
                if (q.Diam)
                {
                    q.Diam = false;
                    goyang.Add(q);
                }

                if (hitungGemerisik > 0f) continue;
                hitungGemerisik = 0.24f;
                Daun(q);
                Suara.Di(JenisSfx.LangkahRumput, p, 1f, 14f);
            }

            Hambatan = Mathf.MoveTowards(Hambatan, tuju, dt * 5f);
        }

        private static Vector3 Angin()
        {
            Vector4 a = Shader.GetGlobalVector("_TQ_Angin");
            return new Vector3(a.x, 0f, a.y) * a.z;
        }

        // Kembalian: jeda sampai semburan berikutnya (detik).
        private float Semburkan(Sumber s)
        {
            Vector3 p = s.T.position, angin = Angin() * (1f + 1.4f * CahayaDunia.Hembusan(p));
            float malam = CahayaDunia.Aktif != null ? CahayaDunia.Aktif.Malam : 0f;
            switch (s.Jenis)
            {
                case 'S':
                    Color abu = Color.Lerp(new Color(0.93f, 0.92f, 0.92f, 0.3f), new Color(0.42f, 0.42f, 0.55f, 0.26f), malam);
                    Partikel.Pancar(p, new Vector3(angin.x * 0.35f, Random.Range(0.9f, 1.3f), angin.z * 0.35f) + Random.insideUnitSphere * 0.12f, -0.12f, Random.Range(2.8f, 4f), abu, "Asap", 0.42f, 2.1f, float.NaN, 0.18f, Random.Range(-0.6f, 0.6f));
                    return 0.24f;
                case 'A':
                    Partikel.Pancar(p + Random.insideUnitSphere * 0.07f, new Vector3(angin.x * 0.3f, Random.Range(0.9f, 1.5f), angin.z * 0.3f), -0.8f, Random.Range(0.3f, 0.5f), new Color(1f, Random.Range(0.42f, 0.62f), 0.16f, 0.55f), "Pendar", 0.42f, 0.08f);
                    if (Random.value < 0.14f) Partikel.Pancar(p, new Vector3(angin.x + Random.Range(-0.5f, 0.5f), Random.Range(1.6f, 2.6f), angin.z), -0.3f, 1.1f, new Color(1f, 0.6f, 0.2f), "Pendar", 0.07f, 0.02f, float.NaN, 0.7f);
                    return 0.07f;
                case 'P':
                    float a = Random.value * 6.28f;
                    var c = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a));
                    Partikel.Pancar(p + c * 0.1f, c * Random.Range(0.6f, 1.1f) + new Vector3(angin.x * 0.2f, Random.Range(1.6f, 2.5f), angin.z * 0.2f), 9.8f, 0.85f, new Color(0.86f, 0.96f, 1f, 0.75f), "Tetes", 0.14f, 0.1f, p.y - 1.6f);
                    if (Random.value < 0.25f) Partikel.Gelombang(p + c * Random.Range(0.7f, 1.4f) - Vector3.up * 1.55f, new Color(0.8f, 0.95f, 1f, 0.14f), 0.35f, 0.7f);
                    return 0.045f;
                default: // kaki air terjun: kabut air dan percikan
                    var q = p + new Vector3(Random.Range(-1.6f, 1.6f), 0f, Random.Range(-0.5f, 0.1f));
                    Partikel.Pancar(q, new Vector3(angin.x * 0.3f, Random.Range(0.4f, 1f), Random.Range(-1f, -0.3f)), 0.05f, Random.Range(1f, 1.7f), new Color(0.92f, 0.98f, 1f, 0.3f), "Asap", 0.5f, 1.7f, float.NaN, 0.8f, Random.Range(-0.8f, 0.8f));
                    for (int i = 0; i < 2; i++) Partikel.Pancar(q, new Vector3(Random.Range(-0.8f, 0.8f), Random.Range(1.2f, 2.8f), Random.Range(-1.4f, -0.2f)), 9.8f, 0.6f, new Color(0.9f, 0.98f, 1f, 0.8f), "Tetes", 0.13f, 0.08f);
                    if (Random.value < 0.3f) Partikel.Gelombang(q - Vector3.forward * 0.6f, new Color(0.85f, 0.97f, 1f, 0.1f), 0.8f, 1.1f);
                    return 0.06f;
            }
        }

        private void Daun(Pohon p)
        {
            if (p.T == null) return;
            Vector2 r = Random.insideUnitCircle * (p.Semak > 0f ? p.Semak * 0.8f : 1.5f);
            Vector3 q = p.T.position + new Vector3(r.x, p.Tajuk * Random.Range(0.55f, 0.85f), r.y), angin = Angin();
            Color w = dunia == "PAST" ? Color.Lerp(new Color(0.9f, 0.55f, 0.16f), new Color(0.95f, 0.78f, 0.3f), Random.value) : dunia == "LOST" ? Color.Lerp(new Color(0.95f, 0.6f, 0.88f), new Color(0.75f, 0.6f, 1f), Random.value) :
                dunia == "FUTURE" ? new Color(0.4f, 0.95f, 0.8f, 0.9f) : Color.Lerp(new Color(0.45f, 0.7f, 0.25f), new Color(0.75f, 0.85f, 0.4f), Random.value);
            float gelap = CahayaDunia.Aktif != null ? Mathf.Lerp(1f, 0.55f, CahayaDunia.Aktif.Malam) : 1f;
            w = new Color(w.r * gelap, w.g * gelap, w.b * gelap, 0.95f);
            // Daun ringan: hambatan udara besar, jadi cepat mencapai laju jatuh tetap sekitar 0,9 m/dtk.
            Partikel.Pancar(q, new Vector3(angin.x, -0.4f, angin.z) + Random.insideUnitSphere * 0.5f, 1.4f, Random.Range(3f, 4.6f), w, "Daun", Random.Range(0.16f, 0.26f), 0.16f, p.T.position.y + 0.04f, 1.5f, Random.Range(-3.5f, 3.5f));
        }

        // Isi udara khas tiap dunia: serbuk bunga di Present, debu dan bara di Past, titik data di Future, serpih waktu di Lost.
        private void Melayang(float hemat)
        {
            hitungDebu = 0.11f * hemat;
            float malam = CahayaDunia.Aktif != null ? CahayaDunia.Aktif.Malam : 0f;
            Vector3 angin = Angin(), p = AlatDunia.D(AlatDunia.Datar(pemain.position) + Random.insideUnitCircle * 13f, Random.Range(0.4f, 4f));
            Vector3 acak = Random.insideUnitSphere * 0.25f;
            switch (dunia)
            {
                case "PAST":
                    Partikel.Pancar(p, angin * 0.7f + acak, -0.02f, Random.Range(3f, 5f), new Color(1f, 0.82f, 0.5f, 0.34f), "Pendar", Random.Range(0.05f, 0.1f), 0.05f);
                    if (Random.value < 0.22f) Partikel.Pancar(p, angin + Vector3.up * Random.Range(0.5f, 1.1f) + acak, -0.1f, Random.Range(1.8f, 3f), new Color(1f, 0.45f, 0.14f, 0.95f), "Pendar", 0.09f, 0.02f, float.NaN, 0.3f);
                    break;
                case "FUTURE":
                    // Titik data naik lurus, sebagian disertai garis pendek.
                    Color data = Random.value < 0.3f ? new Color(1f, 0.45f, 0.85f, 0.8f) : new Color(0.4f, 0.92f, 1f, 0.8f);
                    Partikel.Pancar(p, Vector3.up * Random.Range(0.35f, 0.9f), 0f, Random.Range(2f, 3.4f), data, Random.value < 0.35f ? "Goresan" : "Pendar", Random.Range(0.06f, 0.11f), 0.05f);
                    break;
                case "LOST":
                    // Serpih waktu berputar pelan dan sesekali melayang mundur melawan angin.
                    Partikel.Pancar(p, angin * -0.35f + Vector3.up * Random.Range(-0.1f, 0.3f) + acak, 0f, Random.Range(3f, 5f), Color.Lerp(new Color(0.8f, 0.68f, 1f, 0.6f), new Color(1f, 0.75f, 0.92f, 0.6f), Random.value), "Serpih", Random.Range(0.1f, 0.2f), 0.06f, float.NaN, 0f, Random.Range(-1.4f, 1.4f));
                    break;
                default:
                    if (malam > 0.6f) return; // malam hari digantikan kunang-kunang
                    Partikel.Pancar(p, angin * 0.45f + acak + Vector3.up * 0.05f, 0.01f, Random.Range(3.5f, 5.5f), new Color(1f, 0.97f, 0.8f, 0.42f), "Pendar", Random.Range(0.05f, 0.1f), 0.05f);
                    break;
            }
        }

        // Titik cahaya yang melayang rendah pada malam hari; debu mimpi di Lost Timeline selalu ada.
        private void Kunang(float hemat)
        {
            float malam = CahayaDunia.Aktif != null ? CahayaDunia.Aktif.Malam : 0f;
            hitungKunang = 0.16f * hemat;
            if (malam < 0.5f) return;
            Vector2 r = Random.insideUnitCircle * 15f;
            Vector2 q = AlatDunia.Datar(pemain.position) + r;
            Color w = dunia == "LOST" ? new Color(0.85f, 0.6f, 1f) : dunia == "FUTURE" ? new Color(0.35f, 0.9f, 1f) : dunia == "PAST" ? new Color(1f, 0.72f, 0.3f) : new Color(0.8f, 1f, 0.4f);
            Partikel.Pancar(AlatDunia.D(q, Random.Range(0.3f, 1.8f)), new Vector3(Random.Range(-0.3f, 0.3f), Random.Range(0.02f, 0.28f), Random.Range(-0.3f, 0.3f)), 0f, Random.Range(2.4f, 4.2f), w * 0.9f, "Pendar", Random.Range(0.08f, 0.16f), 0.05f);
        }

        private void OnDestroy()
        {
            Hambatan = 1f;
            if (aktif == this) aktif = null;
        }
    }
}
