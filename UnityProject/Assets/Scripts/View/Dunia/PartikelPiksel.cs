using UnityEngine;

namespace TenseQuest.View
{
    // Partikel piksel: sprite kecil tanpa rotasi dan tanpa skala, digerakkan gravitasi, dan selalu menempel pada grid piksel.
    internal class PartikelPiksel : MonoBehaviour
    {
        private const int Jumlah = 420;

        private struct Butir
        {
            public SpriteRenderer Gambar;
            public Vector2 Posisi;
            public Vector2 Laju;
            public float Gravitasi;
            public float Umur;
            public float Sisa;
            public float Tanah;
            public bool Aktif;
        }

        private static PartikelPiksel aktif;
        private readonly Butir[] butir = new Butir[Jumlah];
        private int berikut;

        public static void Buat(Transform induk)
        {
            var go = new GameObject("Partikel");
            go.transform.SetParent(induk, false);
            aktif = go.AddComponent<PartikelPiksel>();
            for (int i = 0; i < Jumlah; i++)
            {
                SpriteRenderer sr = AlatDunia.Gambar(go.transform, "Butir", "Efek/Kotak1", Vector2.zero, AlatDunia.UrutAtas, true);
                sr.enabled = false;
                aktif.butir[i].Gambar = sr;
            }
        }

        // tanah: ketinggian tempat butir memantul dan kehilangan energi (NaN = tidak ada lantai).
        public static void Pancar(Vector2 posisi, Vector2 laju, float gravitasi, float umur, Color warna, string rupa = "Kotak1", float tanah = float.NaN, int urut = AlatDunia.UrutAtas)
        {
            if (aktif == null) return;
            ref Butir b = ref aktif.butir[aktif.berikut];
            aktif.berikut = (aktif.berikut + 1) % Jumlah;
            b.Posisi = posisi;
            b.Laju = laju;
            b.Gravitasi = gravitasi;
            b.Umur = b.Sisa = umur;
            b.Tanah = tanah;
            b.Aktif = true;
            b.Gambar.sprite = Aset32.Gambar("Efek/" + rupa);
            b.Gambar.color = warna;
            b.Gambar.sortingOrder = urut;
            b.Gambar.enabled = true;
            b.Gambar.transform.position = AlatDunia.Snap(posisi);
        }

        public static void Ledak(Vector2 posisi, int jumlah, Color warna, float laju = 4f, float gravitasi = 6f, float umur = 0.9f)
        {
            for (int i = 0; i < jumlah; i++)
            {
                float a = Random.value * Mathf.PI * 2f;
                float v = laju * Random.Range(0.35f, 1f);
                Pancar(posisi, new Vector2(Mathf.Cos(a), Mathf.Sin(a) * 0.8f + 0.4f) * v, gravitasi, umur * Random.Range(0.6f, 1.2f),
                    Color.Lerp(warna, Color.white, Random.value * 0.5f), "Kotak" + Random.Range(1, 4));
            }
        }

        // Percikan berputar naik, dipakai saat mantra berhasil dan teleport.
        public static void Pusaran(Vector2 posisi, int jumlah, Color warna)
        {
            for (int i = 0; i < jumlah; i++)
            {
                float a = i * Mathf.PI * 2f / jumlah;
                Pancar(posisi + new Vector2(Mathf.Cos(a) * 1.1f, Mathf.Sin(a) * 0.5f), new Vector2(-Mathf.Sin(a) * 1.4f, 2.2f + Random.value), -1.5f, 0.9f,
                    warna, "Kotak" + (1 + i % 3));
            }
        }

        private void Update()
        {
            float dt = Time.deltaTime;
            for (int i = 0; i < Jumlah; i++)
            {
                ref Butir b = ref butir[i];
                if (!b.Aktif) continue;
                b.Sisa -= dt;
                if (b.Sisa <= 0f)
                {
                    b.Aktif = false;
                    b.Gambar.enabled = false;
                    continue;
                }

                b.Laju.y -= b.Gravitasi * dt;
                b.Posisi += b.Laju * dt;
                if (b.Posisi.y < b.Tanah)
                {
                    b.Posisi.y = b.Tanah;
                    b.Laju = new Vector2(b.Laju.x * 0.5f, -b.Laju.y * 0.35f); // koefisien restitusi 0,35
                }

                b.Gambar.transform.position = AlatDunia.Snap(b.Posisi);
                if (b.Sisa < b.Umur * 0.35f)
                {
                    // Berkedip sebelum hilang, bukan memudar halus: tetap terbaca sebagai piksel.
                    b.Gambar.enabled = Mathf.FloorToInt(b.Sisa * 24f) % 2 == 0;
                }
            }
        }

        private void OnDestroy()
        {
            if (aktif == this) aktif = null;
        }
    }
}
