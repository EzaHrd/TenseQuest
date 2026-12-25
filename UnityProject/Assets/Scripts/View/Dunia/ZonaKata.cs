using System.Collections.Generic;
using TenseQuest.Model;
using TMPro;
using UnityEngine;

namespace TenseQuest.View
{
    // Kumpulkan huruf sesuai urutan untuk mengeja bentuk kata kerja.
    internal partial class ZonaEja : ZonaView
    {
        private class Huruf
        {
            public Transform T;
            public TextMeshPro Teks;
            public char Isi;
            public Vector2 Posisi;
            public float Fase;
            public float Jeda;
        }

        private const int JumlahKata = 3;
        private readonly List<Huruf> huruf = new List<Huruf>();
        private KataKerja kata;
        private string bentuk;
        private string jawaban;
        private int ke;
        private int nomor;
        private int salah;

        protected override string Petunjuk => "Eja kata kerjanya: sentuh kristal huruf sesuai urutan.";
        protected override string Ikon => "UI/Rune";

        protected override void Hias(Transform induk) => Keliling(induk, AwalanProp + (Dunia.IdDunia == "PRESENT" ? "Bunga" : Dunia.IdDunia == "LOST" ? "Jamur" : "Semak"), 7, 10f, 170f, 8.4f, 6.3f);

        protected override void Siapkan()
        {
            nomor = 0;
            bentuk = KalimatKilat.BentukDunia(Dunia.IdDunia);
            KataBaru();
        }

        private void KataBaru()
        {
            foreach (Huruf h in huruf) if (h.T != null) Destroy(h.T.gameObject);
            huruf.Clear();
            kata = KalimatKilat.KataTakBeraturan(Acak);
            jawaban = KalimatKilat.Bentuk(kata, bentuk);
            ke = 0;
            salah = 0;
            string semua = jawaban;
            for (int i = 0; i < 3; i++) semua += "aeioutnrsl"[Acak.Next(10)];
            var tempat = new List<int>();
            for (int i = 0; i < semua.Length; i++) tempat.Add(i);
            KalimatKilat.Kocok(tempat, Acak);
            for (int i = 0; i < semua.Length; i++)
            {
                // Spiral sudut emas menyebar huruf merata tanpa saling menimpa.
                float a = tempat[i] * 2.39996f, r = Mathf.Sqrt((tempat[i] + 0.8f) / semua.Length);
                var h = new Huruf { Isi = semua[i], Posisi = Q(Mathf.Cos(a) * r * 7.4f, Mathf.Sin(a) * r * 4.8f + 0.6f), Fase = i };
                h.T = new GameObject("Huruf").transform;
                h.T.SetParent(Isi, false);
                AlatDunia.Bayangan(h.T, Vector3.zero, 0.8f);
                AlatDunia.Kristal(h.T, new Vector3(0f, 0.75f, 0f), UiKode.Cyan, 1.25f);
                h.Teks = Tulisan(h.T, new Vector3(0f, 1.62f, 0f), semua[i].ToString(), Color.white, new Vector2(1.4f, 1.2f), 8f, false);
                h.Teks.fontStyle = FontStyles.Bold;
                huruf.Add(h);
            }
        }

        private string Soal => bentuk == "V1" ? $"kata kerja dasar untuk <color=#ffd76a>{kata.Arti}</color>" : $"bentuk <color=#ffd76a>{bentuk}</color> dari <color=#7fe3ff>{kata.V1}</color> ({kata.Arti})";

        protected override void Jalan(float dt)
        {
            string tampil = $"<color=#8df0a0>{jawaban.Substring(0, ke)}</color>";
            for (int i = ke; i < jawaban.Length; i++) tampil += " _";
            Strip($"{nomor + 1}/{JumlahKata}   Eja {Soal}:   {tampil}");
            for (int i = huruf.Count - 1; i >= 0; i--)
            {
                Huruf h = huruf[i];
                h.Jeda -= dt;
                h.T.position = AlatDunia.D(h.Posisi, 0.12f + 0.12f * Mathf.Sin(Time.time * 2.4f + h.Fase));
                h.Teks.color = h.Jeda > 0f ? UiKode.Merah : Color.white;
                if (h.Jeda > 0f || Vector2.Distance(Pemain.Posisi, h.Posisi) > 0.95f || Pemain.DiUdara) continue;
                if (h.Isi != jawaban[ke])
                {
                    h.Jeda = 1.2f;
                    salah++;
                    Salah(h.T.position);
                    continue;
                }

                ke++;
                Suara.Sfx(JenisSfx.RuneKlik);
                Partikel.Ledak(h.T.position + Vector3.up, 12, UiKode.Cyan, 3f);
                Destroy(h.T.gameObject);
                huruf.RemoveAt(i);
                if (ke < jawaban.Length) continue;
                Benar(Pemain.transform.position, jawaban + "!");
                Suara.Ucap(NaskahSuara.Narator, NaskahSuara.TigaBentuk(kata));
                if (++nomor >= JumlahKata) Menang($"Ejaan sempurna! Kata terakhir: {jawaban}.");
                else KataBaru();
                return;
            }
        }
    }

    // Dua gerbang, satu kalimat: berlari melewati gerbang dengan jawaban yang benar.
    internal partial class ZonaGerbang : ZonaView
    {
        private const int Target = 5;
        private const float LamaSoal = 16f;
        private readonly TextMeshPro[] label = new TextMeshPro[2];
        private readonly SpriteRenderer[] tirai = new SpriteRenderer[2];
        private SoalKilat soal;
        private int benar;
        private int percobaan;
        private float sisa;
        private bool siap;

        protected override string Petunjuk => "Baca kalimatnya, lalu lari melewati gerbang dengan kata yang tepat.";
        protected override string Ikon => "UI/Ikon_Tanya";

        protected override void Hias(Transform induk) => Keliling(induk, AwalanProp + (Dunia.IdDunia == "PAST" ? "Obor" : "Lampu"), 3, 50f, 130f, 8f, 5.8f);

        protected override void Siapkan()
        {
            benar = 0;
            for (int i = 0; i < 2; i++)
            {
                float x = i == 0 ? -5.4f : 5.4f;
                for (int s = -1; s <= 1; s += 2)
                {
                    AlatDunia.Bentuk(Isi, PrimitiveType.Cylinder, P(x, 0.4f + s * 1.9f, 1.4f), new Vector3(0.36f, 1.4f, 0.36f), "Batu" + Akhiran, true);
                    AlatDunia.Bentuk(Isi, PrimitiveType.Sphere, P(x, 0.4f + s * 1.9f, 3f), Vector3.one * 0.6f, "Pijar" + Akhiran);
                }

                AlatDunia.Bentuk(Isi, PrimitiveType.Cube, P(x, 0.4f, 2.9f), new Vector3(0.3f, 0.26f, 4.2f), "Emas" + Akhiran);
                tirai[i] = AlatDunia.Pendar(Isi, "Efek/LingkaranSihir", P(x, 0.4f, 0.06f), UiKode.Cyan * 0.7f, 3.6f, true);
                tirai[i].gameObject.AddComponent<Berputar>().Laju = 30f;
                label[i] = Tulisan(Isi, P(x, 0.4f, 3.9f), string.Empty, Color.white, new Vector2(5f, 1.4f), 8f);
            }

            AlatDunia.Pendar(Isi, "Efek/Cincin", P(0f, 0.4f, 0.05f), UiKode.Emas * 0.8f, 3f, true);
            Baru();
        }

        private void Baru()
        {
            soal = KalimatKilat.Buat(Dunia.TenseLatihan(), Acak, 2);
            for (int i = 0; i < 2; i++) label[i].text = soal.Opsi[i];
            percobaan = 1;
            sisa = LamaSoal;
        }

        protected override void Jalan(float dt)
        {
            Vector2 p = Relatif;
            if (Mathf.Abs(p.x) < 2.6f) siap = true;
            sisa -= dt;
            if (sisa <= 0f)
            {
                Salah(Pemain.transform.position, "Waktu habis");
                Baru();
            }

            Strip($"{benar}/{Target}   " + soal.Kalimat.Replace("____", "<color=#ffd76a>_____</color>"), sisa / LamaSoal);
            for (int i = 0; i < 2; i++) label[i].color = siap ? Color.white : UiKode.Redup;
            if (!siap || Mathf.Abs(p.x) < 5.2f || Mathf.Abs(p.y - 0.4f) > 1.9f) return;
            siap = false;
            int pilih = p.x < 0f ? 0 : 1;
            Vector3 g = P(pilih == 0 ? -5.4f : 5.4f, 0.4f);
            if (soal.Opsi[pilih] != soal.Jawaban)
            {
                percobaan++;
                Salah(g, "Bukan itu");
                Dunia.Hud.Toast(soal.Alasan, 5f);
                Pemain.Serang(g + new Vector3(pilih == 0 ? -2f : 2f, 0f, 0f), 11f);
                return;
            }

            Benar(g, soal.Jawaban);
            Partikel.Gelombang(g, UiKode.Hijau, 4f);
            Catat(soal.Tense, soal.Pola, percobaan);
            if (++benar >= Target) Menang("Lima gerbang terlewati!");
            else Baru();
        }
    }

    // Tembak hanya balon dengan bentuk kata yang diminta. Balon naik dengan gaya apung dan bergoyang tertiup angin.
    internal partial class ZonaBalon : ZonaView
    {
        private class Balon
        {
            public Transform T;
            public Vector3 Laju;
            public float Fase;
            public bool Tepat;
            public string Kata;
        }

        private const int Target = 8;
        private const float Lama = 70f;
        private static readonly Color[] Rona = { new Color(1f, 0.45f, 0.4f), new Color(1f, 0.78f, 0.3f), new Color(0.45f, 0.8f, 1f), new Color(0.6f, 0.9f, 0.5f), new Color(0.85f, 0.55f, 1f) };
        private readonly List<Balon> balon = new List<Balon>();
        private string bentuk;
        private int benar;
        private float tunggu;
        private float bonus;

        protected override string Petunjuk => $"Tembak balon yang berisi {NamaBentuk}. Hindari yang lain!";
        protected override string Ikon => "UI/Ikon_Bintang";

        private string NamaBentuk => bentuk == "V1" ? "kata kerja dasar (V1)" : bentuk == "V2" ? "bentuk lampau (V2)" : bentuk == "V3" ? "bentuk ketiga (V3)" : "bentuk -ing";

        protected override void Hias(Transform induk) => Keliling(induk, AwalanProp + (Dunia.IdDunia == "PRESENT" ? "Jerami" : Dunia.IdDunia == "PAST" ? "Tong" : Dunia.IdDunia == "FUTURE" ? "Baterai" : "Batu"), 5, 15f, 165f, 8.2f, 6f);

        private void Awake() => bentuk = "V2";

        protected override void Siapkan()
        {
            Pemain.Pakai(JenisSenjata.Tongkat); // sasarannya jauh atau tinggi
            bentuk = KalimatKilat.BentukDunia(Dunia.IdDunia);
            Dunia.Hud.Toast(Petunjuk, 6f);
            balon.Clear();
            benar = 0;
            tunggu = 0f;
            bonus = 0f;
        }

        private void Terbang()
        {
            KataKerja k;
            string isi;
            bool tepat = Acak.Next(100) < 45;
            do
            {
                k = KalimatKilat.KataTakBeraturan(Acak);
                string[] lain = { "V1", "V2", "V3", "V-ing", "V1s" };
                isi = tepat ? KalimatKilat.Bentuk(k, bentuk) : KalimatKilat.Bentuk(k, lain[Acak.Next(5)]);
            }
            while (k.V2 == k.V3 || !tepat && isi == KalimatKilat.Bentuk(k, bentuk)); // V2 = V3 tidak bisa dibedakan di balon

            var b = new Balon { T = new GameObject("Balon").transform, Fase = Random.value * 6.28f, Tepat = tepat, Kata = isi };
            b.T.SetParent(Isi, false);
            b.T.position = P(Random.Range(-7f, 7f), Random.Range(0.5f, 4.5f), 0.2f);
            Color c = Rona[Acak.Next(Rona.Length)];
            GameObject badan = AlatDunia.Bentuk(b.T, PrimitiveType.Sphere, Vector3.zero, new Vector3(1.75f, 2f, 1.75f), "Putih" + Akhiran);
            AlatDunia.Cat(badan.GetComponent<Renderer>(), c);
            AlatDunia.Bentuk(b.T, PrimitiveType.Cylinder, new Vector3(0f, -1.5f, 0f), new Vector3(0.03f, 0.55f, 0.03f), "Putih" + Akhiran);
            Tulisan(b.T, new Vector3(0f, 0.05f, -0.98f), isi, Color.white, new Vector2(1.7f, 1f), 6.4f);
            var s = b.T.gameObject.AddComponent<SasaranUmum>();
            s.Tinggi = 0f;
            s.Besar = 1.1f;
            s.Saat = (_, __) => Pecah(b, c);
            balon.Add(b);
        }

        private void Pecah(Balon b, Color c)
        {
            if (!balon.Remove(b)) return;
            Partikel.Ledak(b.T.position, 26, c, 6f, 8f, 0.8f, "Serpih", 0.32f);
            Partikel.Gelombang(b.T.position, c, 1.6f, 0.25f);
            Suara.Sfx(JenisSfx.Benturan);
            if (b.Tepat)
            {
                benar++;
                bonus += 1.5f;
                Benar(b.T.position, b.Kata);
            }
            else
            {
                benar = Mathf.Max(0, benar - 1);
                Salah(b.T.position, b.Kata + "?");
            }

            Destroy(b.T.gameObject);
        }

        protected override void Jalan(float dt)
        {
            tunggu -= dt;
            if (tunggu <= 0f && balon.Count < 9)
            {
                tunggu = 0.75f;
                Terbang();
            }

            for (int i = balon.Count - 1; i >= 0; i--)
            {
                Balon b = balon[i];
                // Gaya apung melawan hambatan udara: cepat mencapai laju akhir, lalu naik tenang.
                var angin = new Vector3(Mathf.Sin(Time.time * 0.8f + b.Fase) * 0.7f, 0f, 0f);
                b.Laju += (Vector3.up * 1.5f + angin - b.Laju * 2.2f) * dt;
                b.T.position += b.Laju * dt;
                b.T.rotation = Quaternion.Euler(0f, 0f, -b.Laju.x * 14f);
                if (b.T.position.y < AlatDunia.Tanah(Pusat) + 7f) continue;
                Destroy(b.T.gameObject);
                balon.RemoveAt(i);
            }

            float sisa = Lama + bonus - Waktu;
            Strip($"{benar}/{Target}   Tembak <color=#ffd76a>{NamaBentuk}</color>", sisa / Lama);
            if (benar >= Target) Menang("Langit bersih! Delapan balon tepat.");
            else if (sisa <= 0f) Kalah($"Waktu habis. {benar} dari {Target} balon.");
        }
    }

    // Kartu batu di lantai: balik dua kartu, cocokkan kata dasar dengan bentuk duniamu.
    internal partial class ZonaPasangan : ZonaView
    {
        private class Ubin
        {
            public Transform T;
            public TextMeshPro Teks;
            public string Kata;
            public int Pasangan;
            public bool Terbuka;
            public bool Cocok;
            public float Sudut;
        }

        private readonly List<Ubin> ubin = new List<Ubin>();
        private Ubin pertama;
        private Ubin kedua;
        private float tutup;
        private int langkah;
        private string bentuk;

        protected override string Petunjuk => "Berdiri di atas ubin dan tekan [E] untuk membaliknya. Temukan pasangan katanya.";
        protected override string Ikon => "UI/Ikon_Bintang";

        protected override void Hias(Transform induk) => Keliling(induk, AwalanProp + (Dunia.IdDunia == "PAST" ? "Rak" : "Bangku"), 2, 60f, 120f, 7f, 6.2f);

        protected override void Siapkan()
        {
            ubin.Clear();
            pertama = kedua = null;
            langkah = 0;
            bentuk = KalimatKilat.BentukDunia(Dunia.IdDunia);
            var kata = new List<(string, int)>();
            var dipakai = new HashSet<string>();
            while (dipakai.Count < 4)
            {
                KataKerja k = KalimatKilat.KataTakBeraturan(Acak);
                if (!dipakai.Add(k.V1)) continue;
                kata.Add((k.V1, dipakai.Count));
                kata.Add((bentuk == "V1" ? k.Arti : KalimatKilat.Bentuk(k, bentuk), dipakai.Count));
            }

            KalimatKilat.Kocok(kata, Acak);
            for (int i = 0; i < 8; i++)
            {
                Vector2 p = Q((i % 4 - 1.5f) * 3.1f, 2.6f - i / 4 * 3.2f);
                var u = new Ubin { T = new GameObject("Ubin").transform, Kata = kata[i].Item1, Pasangan = kata[i].Item2 };
                u.T.SetParent(Isi, false);
                u.T.position = AlatDunia.D(p, 0.09f);
                AlatDunia.Bentuk(u.T, PrimitiveType.Cube, Vector3.zero, new Vector3(2.5f, 0.14f, 2.1f), "Batu" + Akhiran);
                AlatDunia.Bentuk(u.T, PrimitiveType.Cube, new Vector3(0f, 0.06f, 0f), new Vector3(2.2f, 0.06f, 1.8f), "Biru" + Akhiran);
                AlatDunia.Bentuk(u.T, PrimitiveType.Cube, new Vector3(0f, -0.06f, 0f), new Vector3(2.2f, 0.06f, 1.8f), "Emas" + Akhiran);
                u.Teks = Tulisan(Isi, AlatDunia.D(p, 1.15f), u.Kata, UiKode.Emas, new Vector2(3f, 0.9f), 6f);
                u.Teks.gameObject.SetActive(false);
                Titik(() => p, 1.35f, 1.7f, () => u.Terbuka || kedua != null ? null : "Balik", () => Balik(u));
                ubin.Add(u);
            }
        }

        private void Balik(Ubin u)
        {
            u.Terbuka = true;
            u.Teks.gameObject.SetActive(true);
            u.Teks.color = UiKode.Emas;
            Suara.Sfx(JenisSfx.RuneKlik);
            Partikel.Debu(u.T.position, 8, new Color(1f, 0.95f, 0.8f, 0.5f), 1.6f);
            if (pertama == null)
            {
                pertama = u;
                return;
            }

            langkah++;
            if (pertama.Pasangan == u.Pasangan)
            {
                foreach (Ubin x in new[] { pertama, u })
                {
                    x.Cocok = true;
                    x.Teks.color = UiKode.Hijau;
                    Benar(x.T.position);
                }

                pertama = null;
                if (ubin.TrueForAll(x => x.Cocok)) Menang($"Semua pasangan ditemukan dalam {langkah} langkah!");
                return;
            }

            kedua = u;
            tutup = 1.1f;
            Suara.Sfx(JenisSfx.JawabanSalah);
        }

        protected override void Jalan(float dt)
        {
            if (kedua != null && (tutup -= dt) <= 0f)
            {
                foreach (Ubin x in new[] { pertama, kedua })
                {
                    x.Terbuka = false;
                    x.Teks.gameObject.SetActive(false);
                }

                pertama = kedua = null;
            }

            int cocok = 0;
            foreach (Ubin u in ubin)
            {
                if (u.Cocok) cocok++;
                float lama = u.Sudut;
                u.Sudut = Mathf.MoveTowards(u.Sudut, u.Terbuka ? 180f : 0f, dt * 620f);
                if (lama == u.Sudut) continue;
                u.T.localRotation = Quaternion.Euler(u.Sudut, 0f, 0f);
                Vector3 p = u.T.position;
                p.y = AlatDunia.Tanah(AlatDunia.Datar(p)) + 0.09f + Mathf.Sin(u.Sudut * Mathf.Deg2Rad) * 0.8f;
                u.T.position = p;
            }

            Strip($"{cocok / 2}/4 pasang   " + (bentuk == "V1" ? "Cocokkan kata Inggris dengan artinya" : $"Cocokkan V1 dengan {bentuk}"));
        }
    }
}
