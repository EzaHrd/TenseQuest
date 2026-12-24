using System.Collections.Generic;
using TenseQuest.Model;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

namespace TenseQuest.View
{
    // Dorong balok kata ke pelatnya sampai membentuk kalimat. Balok berat bergerak lebih lambat; sihir juga mendorong.
    internal partial class ZonaBalok : ZonaView
    {
        private class Balok
        {
            public Rigidbody Badan;
            public Vector2 Asal;
            public int Tempat;
            public bool Pas;
        }

        private static readonly string[] Peran = { "Subjek", "Kata bantu", "Kata kerja", "Objek" };
        private readonly List<Balok> balok = new List<Balok>();
        private SoalKilat soal;
        private float menang;

        protected override string Petunjuk => "Dorong tiap balok kata ke pelatnya: subjek, kata bantu, kata kerja, lalu objek.";
        protected override string Ikon => "UI/Rune";

        protected override void Hias(Transform induk) => Keliling(induk, AwalanProp + (Dunia.IdDunia == "PRESENT" ? "Gerobak" : Dunia.IdDunia == "FUTURE" ? "Kontainer" : Dunia.IdDunia == "PAST" ? "Peti" : "Batu"), 3, 55f, 125f, 8f, 6.6f);

        private Vector2 Pelat(int i) => Q((i - 1.5f) * 3.7f, 2.9f);

        protected override void Siapkan()
        {
            balok.Clear();
            menang = 0f;
            soal = KalimatKilat.BuatEmpatKeping(Dunia.TenseLatihan(), Acak);
            var urut = new List<int> { 0, 1, 2, 3 };
            do KalimatKilat.Kocok(urut, Acak);
            while (urut[0] == 0 && urut[1] == 1);
            for (int i = 0; i < 4; i++)
            {
                Transform pelat = AlatDunia.Bentuk(Isi, PrimitiveType.Cube, AlatDunia.D(Pelat(i), 0.03f), new Vector3(2.5f, 0.08f, 1.7f), "Emas" + Akhiran).transform;
                pelat.name = "Pelat";
                TextMeshPro t = Tulisan(Isi, AlatDunia.D(Pelat(i) + new Vector2(0f, 1.3f), 0.5f), Peran[i], UiKode.Emas, new Vector2(3.4f, 0.8f), 5.6f);
                t.transform.localRotation = Quaternion.Euler(20f, 0f, 0f);

                int kata = urut[i];
                string isi = soal.Keping[kata];
                if (kata == 0) isi = char.ToUpperInvariant(isi[0]) + isi.Substring(1);
                Vector2 asal = Q((i - 1.5f) * 3.5f, -0.5f - i % 2 * 1.5f);
                GameObject g = AlatDunia.Bentuk(Isi, PrimitiveType.Cube, AlatDunia.D(asal, 0.62f), Vector3.one, "Kayu" + Akhiran, true);
                g.name = "Balok " + isi;
                g.transform.localScale = new Vector3(2.1f, 1.15f, 1.25f);
                var b = g.AddComponent<Rigidbody>();
                b.mass = 16f + 5f * kata; // subjek paling ringan, objek paling berat
                b.linearDamping = 5f;
                b.constraints = RigidbodyConstraints.FreezeRotation | RigidbodyConstraints.FreezePositionY;
                b.interpolation = RigidbodyInterpolation.Interpolate;
                // Tulisan di sisi depan dan atas, diskalakan balik terhadap ukuran balok.
                var tulis = new GameObject("Tulisan").transform;
                tulis.SetParent(g.transform, false);
                tulis.localScale = new Vector3(1f / 2.1f, 1f / 1.15f, 1f / 1.25f);
                // Rupa peti memakai model 3D; kubus aslinya tinggal menjadi badan tabrakan.
                g.GetComponent<MeshRenderer>().enabled = false;
                GameObject peti = AlatDunia.Model(tulis, Dunia.IdDunia == "PAST" ? "Lepas/PetiTua" : Dunia.IdDunia == "FUTURE" ? "Lepas/KotakNeon" : "Lepas/Peti", Vector3.zero);
                Bounds bp = peti.transform.Find("Rinci").GetComponent<MeshFilter>().sharedMesh.bounds;
                Vector3 up = bp.size - Vector3.one * 0.3f; // batas mesh dilebihkan 0,15 m untuk goyangan
                peti.transform.localRotation = Quaternion.identity;
                peti.transform.localScale = new Vector3(2.1f / up.x, 1.15f / up.y, 1.25f / up.z);
                peti.transform.localPosition = Vector3.down * 0.575f;
                AlatDunia.Bentuk(tulis, PrimitiveType.Cube, new Vector3(0f, 0f, -0.62f), new Vector3(1.8f, 0.62f, 0.06f), "Biru" + Akhiran);
                Tulisan(tulis, new Vector3(0f, 0f, -0.67f), isi, Color.white, new Vector2(1.95f, 0.95f), 5f);
                Tulisan(tulis, new Vector3(0f, 0.62f, 0f), isi, Color.white, new Vector2(1.95f, 1.1f), 5f).transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
                balok.Add(new Balok { Badan = b, Asal = asal, Tempat = kata });
            }
        }

        protected override void Jalan(float dt)
        {
            int pas = 0;
            foreach (Balok b in balok)
            {
                if (b.Pas)
                {
                    pas++;
                    Vector3 tuju = AlatDunia.D(Pelat(b.Tempat), 0.68f);
                    b.Badan.transform.position = Vector3.Lerp(b.Badan.transform.position, tuju, 1f - Mathf.Exp(-9f * dt));
                    continue;
                }

                Vector2 p = AlatDunia.Datar(b.Badan.position), r = p - Pusat;
                if (r.x * r.x / 81f + r.y * r.y / 49f > 1f)
                {
                    Partikel.Pusaran(AlatDunia.D(p), 16, Dunia.Warna);
                    b.Badan.linearVelocity = Vector3.zero;
                    b.Badan.position = AlatDunia.D(b.Asal, 0.62f);
                    continue;
                }

                if (b.Badan.linearVelocity.sqrMagnitude > 0.4f && Random.value < 0.2f) Partikel.Debu(b.Badan.position - Vector3.up * 0.5f, 1, new Color(1f, 0.95f, 0.85f, 0.45f));
                if ((p - Pelat(b.Tempat)).magnitude < 0.75f)
                {
                    b.Pas = true;
                    b.Badan.isKinematic = true;
                    KameraDunia.Aktif?.Getar(0.08f);
                    Suara.Sfx(JenisSfx.Gembok);
                    Benar(AlatDunia.D(Pelat(b.Tempat)), "Pas!");
                }
            }

            string penanda = soal.Kalimat.Replace($"{soal.Keping[0]} ____ {soal.Keping[3]}", "[...]").Replace($"{char.ToUpperInvariant(soal.Keping[0][0])}{soal.Keping[0].Substring(1)} ____ {soal.Keping[3]}", "[...]");
            Strip(pas == 4 ? $"<color=#8df0a0>{soal.Utuh}</color>" : $"{pas}/4 balok   {penanda}   ({InfoTense.Nama(soal.Tense)})");
            if (pas < 4 || (menang += dt) < 1.6f) return;
            Catat(soal.Tense, soal.Pola, 1);
            Menang(soal.Utuh);
        }
    }

    // Timbangan kalimat: hanya batu kata kerja yang tepat beratnya sama dengan batu kalimat.
    // Lengan bergerak dengan persamaan rotasi: I a = g r (m kiri - m kanan) - k sudut - c laju sudut.
    internal partial class ZonaTimbangan : ZonaView
    {
        private const int Target = 3;
        private const float Lengan = 2.7f;
        private const float TinggiPoros = 2.9f;
        private readonly Transform[] batu = new Transform[3];
        private readonly Vector2[] tumpuan = new Vector2[3];
        private Transform balok;
        private Transform piringKiri;
        private Transform piringKanan;
        private SoalKilat soal;
        private int dibawa = -1;
        private int ditimbang = -1;
        private int benar;
        private int percobaan;
        private float sudut;
        private float lajuSudut;
        private float lama;

        protected override string Petunjuk => "Ambil batu kata kerja [E], lalu letakkan di piring kanan. Kata yang tepat membuat timbangan seimbang.";
        protected override string Ikon => "UI/Ikon_Tanda";

        protected override void Hias(Transform induk) => Keliling(induk, AwalanProp + (Dunia.IdDunia == "PRESENT" ? "Tong" : Dunia.IdDunia == "FUTURE" ? "Mesin" : Dunia.IdDunia == "PAST" ? "Tong" : "Pilar"), 3, 60f, 120f, 8f, 6.4f);

        protected override void Siapkan()
        {
            benar = 0;
            dibawa = ditimbang = -1;
            sudut = lajuSudut = 0f;
            AlatDunia.Bentuk(Isi, PrimitiveType.Cylinder, P(0f, 2.2f, 0.2f), new Vector3(1.8f, 0.2f, 1.8f), "Batu" + Akhiran, true);
            AlatDunia.Bentuk(Isi, PrimitiveType.Cylinder, P(0f, 2.2f, TinggiPoros / 2f), new Vector3(0.34f, TinggiPoros / 2f, 0.34f), "Besi" + Akhiran, true);
            AlatDunia.Bentuk(Isi, PrimitiveType.Sphere, P(0f, 2.2f, TinggiPoros), Vector3.one * 0.62f, "Emas" + Akhiran);
            balok = new GameObject("Lengan").transform;
            balok.SetParent(Isi, false);
            balok.position = P(0f, 2.2f, TinggiPoros);
            AlatDunia.Bentuk(balok, PrimitiveType.Cube, Vector3.zero, new Vector3(Lengan * 2f + 0.3f, 0.2f, 0.26f), "Emas" + Akhiran);
            piringKiri = Piring();
            piringKanan = Piring();
            AlatDunia.Bentuk(piringKiri, PrimitiveType.Cube, new Vector3(0f, 0.55f, 0f), new Vector3(1.3f, 0.9f, 0.9f), "Batu" + Akhiran);
            Tulisan(piringKiri, new Vector3(0f, 0.55f, -0.47f), "?", UiKode.Emas, new Vector2(1f, 0.8f), 7f, true);
            for (int i = 0; i < 3; i++)
            {
                tumpuan[i] = Q((i - 1) * 4.2f, -2.2f - (i == 1 ? 0.9f : 0f));
                AlatDunia.Bentuk(Isi, PrimitiveType.Cylinder, AlatDunia.D(tumpuan[i], 0.2f), new Vector3(1.3f, 0.2f, 1.3f), "Batu" + Akhiran);
                int n = i;
                Titik(() => tumpuan[n], 1.6f, 1.9f, () => dibawa < 0 && ditimbang < 0 ? "Ambil" : null, () => Ambil(n));
            }

            Titik(() => Q(Lengan, 1.4f), 2.3f, 1.6f, () => dibawa >= 0 ? "Letakkan" : null, Letakkan);
            Baru();
        }

        private Transform Piring()
        {
            var t = new GameObject("Piring").transform;
            t.SetParent(Isi, false);
            AlatDunia.Bentuk(t, PrimitiveType.Cylinder, Vector3.zero, new Vector3(1.9f, 0.07f, 1.5f), "Emas" + Akhiran);
            for (int s = -1; s <= 1; s += 2)
            {
                Transform tali = AlatDunia.Bentuk(t, PrimitiveType.Cylinder, new Vector3(s * 0.42f, 0.75f, 0f), new Vector3(0.05f, 0.86f, 0.05f), "Besi" + Akhiran).transform;
                tali.localRotation = Quaternion.Euler(0f, 0f, s * 29f);
            }

            return t;
        }

        private void Baru()
        {
            soal = KalimatKilat.Buat(Dunia.TenseLatihan(), Acak);
            percobaan = 1;
            for (int i = 0; i < 3; i++)
            {
                if (batu[i] != null) Destroy(batu[i].gameObject);
                batu[i] = new GameObject("Batu " + soal.Opsi[i]).transform;
                batu[i].SetParent(Isi, false);
                AlatDunia.Bentuk(batu[i], PrimitiveType.Cube, Vector3.zero, new Vector3(2.1f, 0.95f, 0.9f), "Batu" + Akhiran);
                AlatDunia.Bentuk(batu[i], PrimitiveType.Cube, new Vector3(0f, 0f, -0.42f), new Vector3(1.9f, 0.75f, 0.12f), "Biru" + Akhiran);
                Tulisan(batu[i], new Vector3(0f, 0f, -0.51f), soal.Opsi[i], Color.white, new Vector2(1.8f, 0.8f), 4.4f);
                batu[i].position = AlatDunia.D(tumpuan[i], 0.86f);
            }
        }

        private void Ambil(int i)
        {
            dibawa = i;
            Suara.Sfx(JenisSfx.RuneKlik);
        }

        private void Letakkan()
        {
            ditimbang = dibawa;
            dibawa = -1;
            lama = 0f;
            Suara.Sfx(JenisSfx.Benturan);
            Partikel.Debu(piringKanan.position, 8, new Color(1f, 0.95f, 0.8f, 0.5f));
        }

        // Batu yang benar sama berat dengan batu kalimat; yang lain terlalu ringan atau terlalu berat.
        private float Massa(int i) => i < 0 ? 0f : soal.Opsi[i] == soal.Jawaban ? 10f : (i + System.Array.IndexOf(soal.Opsi, soal.Jawaban)) % 2 == 0 ? 17f : 4f;

        protected override void Jalan(float dt)
        {
            const float kiri = 10f, g = 9.8f, inersia = 90f;
            float h = Mathf.Min(dt, 0.03f);
            float torsi = g * Lengan * (Massa(ditimbang) - kiri) * Mathf.Cos(sudut);
            lajuSudut += (torsi - 620f * sudut - 210f * lajuSudut) / inersia * h; // sudut positif: kanan turun
            sudut = Mathf.Clamp(sudut + lajuSudut * h, -0.42f, 0.42f);
            balok.localRotation = Quaternion.Euler(0f, 0f, -sudut * Mathf.Rad2Deg);
            Vector3 poros = balok.position, ujung = new Vector3(Mathf.Cos(sudut), -Mathf.Sin(sudut), 0f) * Lengan;
            piringKanan.position = poros + ujung + Vector3.down * 1.5f;
            piringKiri.position = poros - ujung + Vector3.down * 1.5f;

            if (dibawa >= 0) batu[dibawa].position = Vector3.Lerp(batu[dibawa].position, Pemain.transform.position + Vector3.up * 2.45f, 1f - Mathf.Exp(-14f * dt));
            Strip($"{benar}/{Target}   " + (dibawa >= 0 ? $"Letakkan <color=#ffd76a>{soal.Opsi[dibawa]}</color> di piring kanan" : string.Empty) + $"{(dibawa >= 0 ? "\n" : string.Empty)}{soal.Kalimat.Replace("____", "<color=#ffd76a>_____</color>")}");
            if (ditimbang < 0) return;

            batu[ditimbang].position = Vector3.Lerp(batu[ditimbang].position, piringKanan.position + Vector3.up * 0.55f, 1f - Mathf.Exp(-16f * dt));
            lama += dt;
            if (lama < 1.7f) return;
            if (soal.Opsi[ditimbang] == soal.Jawaban)
            {
                Benar(P(0f, 2.2f, 1f), "Seimbang!");
                Catat(soal.Tense, soal.Pola, percobaan);
                ditimbang = -1;
                if (++benar >= Target) Menang("Tiga kalimat seimbang!");
                else Baru();
                return;
            }

            percobaan++;
            Salah(piringKanan.position, Massa(ditimbang) > 10f ? "Terlalu berat" : "Terlalu ringan");
            Dunia.Hud.Toast(soal.Alasan, 5f);
            batu[ditimbang].position = AlatDunia.D(tumpuan[ditimbang], 0.86f);
            ditimbang = -1;
        }
    }

    // Tiga bandul raksasa. Periodenya T = 2 pi akar(L / g): yang bertali panjang berayun lebih lambat.
    // Seberangi sambil mengambil V1, V2, lalu V3 dari kata kerja yang diminta.
    internal partial class ZonaBandul : ZonaView
    {
        private class Kristal
        {
            public Transform T;
            public int Baris;
            public bool Tepat;
        }

        private static readonly float[] Panjang = { 2.6f, 4.1f, 3.2f };
        private static readonly float[] BarisBandul = { -3f, 0.2f, 3.4f };
        private static readonly float[] BarisKristal = { -1.4f, 1.8f, 5.2f };
        private const int Target = 2;
        private readonly Transform[] lengan = new Transform[3];
        private readonly Transform[] bola = new Transform[3];
        private readonly List<Kristal> kristal = new List<Kristal>();
        private KataKerja kata;
        private int ke;
        private int putaran;

        protected override string Petunjuk => "Seberangi bandul dan ambil bentuk V1, V2, lalu V3. Tali panjang berayun lebih lambat!";
        protected override string Ikon => "UI/Ikon_Tanda";

        protected override void Hias(Transform induk)
        {
            for (int i = 0; i < 3; i++)
            {
                float tinggi = Panjang[i] + 1f;
                for (int s = -1; s <= 1; s += 2) AlatDunia.Bentuk(induk, PrimitiveType.Cylinder, P(s * 5.6f, BarisBandul[i], tinggi / 2f), new Vector3(0.34f, tinggi / 2f, 0.34f), "Kayu" + Akhiran, true);
                AlatDunia.Bentuk(induk, PrimitiveType.Cube, P(0f, BarisBandul[i], tinggi), new Vector3(11.6f, 0.26f, 0.3f), "Kayu" + Akhiran);
                lengan[i] = new GameObject("Bandul").transform;
                lengan[i].SetParent(induk, false);
                lengan[i].position = P(0f, BarisBandul[i], tinggi);
                AlatDunia.Bentuk(lengan[i], PrimitiveType.Cylinder, new Vector3(0f, -Panjang[i] / 2f, 0f), new Vector3(0.1f, Panjang[i] / 2f, 0.1f), "Besi" + Akhiran);
                bola[i] = AlatDunia.Bentuk(lengan[i], PrimitiveType.Sphere, new Vector3(0f, -Panjang[i], 0f), Vector3.one * 1.5f, "Besi" + Akhiran).transform;
                AlatDunia.Bentuk(lengan[i], PrimitiveType.Cylinder, new Vector3(0f, -Panjang[i], 0f), new Vector3(1.62f, 0.12f, 1.62f), "Emas" + Akhiran);
            }
        }

        private void Update()
        {
            // Bandul berayun terus, juga sebelum tantangan dimulai.
            if (lengan[0] == null || !lengan[0].gameObject.activeInHierarchy) return;
            for (int i = 0; i < 3; i++)
            {
                float a = (float)FisikaWaktu.SudutBandul(1.02, Panjang[i], Time.time + i * 0.7f);
                lengan[i].localRotation = Quaternion.Euler(0f, 0f, a * Mathf.Rad2Deg);
                if (Dunia.Sibuk || (bola[i].position - Pemain.Dada).sqrMagnitude > 1.75f) continue;
                Pemain.Serang(bola[i].position + new Vector3(0f, 0f, 0.4f), 11f);
            }
        }

        protected override void Siapkan()
        {
            putaran = 0;
            Baru();
        }

        private void Baru()
        {
            foreach (Kristal k in kristal) if (k.T != null) Destroy(k.T.gameObject);
            kristal.Clear();
            do kata = KalimatKilat.KataTakBeraturan(Acak);
            while (kata.V2 == kata.V3);
            ke = 0;
            string[] benar = { kata.V1, kata.V2, kata.V3 }, salah = { kata.V2, kata.V3, kata.V2 };
            for (int b = 0; b < 3; b++)
            {
                int sisi = Acak.Next(2);
                for (int s = 0; s < 2; s++)
                {
                    bool tepat = s == sisi;
                    var k = new Kristal { T = new GameObject("Kristal").transform, Baris = b, Tepat = tepat };
                    k.T.SetParent(Isi, false);
                    k.T.position = P(s == 0 ? -2.6f : 2.6f, BarisKristal[b]);
                    AlatDunia.Bayangan(k.T, Vector3.zero, 0.9f);
                    AlatDunia.Kristal(k.T, new Vector3(0f, 0.85f, 0f), UiKode.Cyan, 1.2f);
                    Tulisan(k.T, new Vector3(0f, 1.75f, 0f), tepat ? benar[b] : salah[b], Color.white, new Vector2(2.6f, 0.8f), 5f);
                    kristal.Add(k);
                }
            }
        }

        protected override void Jalan(float dt)
        {
            Strip($"{putaran + 1}/{Target}   Ambil <color=#ffd76a>V{ke + 1}</color> dari kata kerja yang berarti <color=#7fe3ff>{kata.Arti}</color>" + (ke == 0 ? string.Empty : ke == 1 ? $"   ({kata.V1}, ...)" : $"   ({kata.V1}, {kata.V2}, ...)"));
            foreach (Kristal k in kristal)
            {
                if (k.T == null || k.Baris != ke || Vector2.Distance(AlatDunia.Datar(k.T.position), Pemain.Posisi) > 1f) continue;
                if (!k.Tepat)
                {
                    Salah(k.T.position, "Bukan V" + (ke + 1));
                    Pemain.Serang(k.T.position + new Vector3(0f, 0f, 1f), 7f);
                    return;
                }

                Benar(k.T.position, "V" + (ke + 1));
                Suara.Sfx(JenisSfx.RuneKlik);
                Destroy(k.T.gameObject);
                k.T = null;
                if (++ke < 3) return;
                TeksMelayang.Tampil(Pemain.Dada + Vector3.up * 1.4f, $"{kata.V1}, {kata.V2}, {kata.V3}", UiKode.Emas, 1.2f);
                Suara.Ucap(NaskahSuara.Narator, NaskahSuara.TigaBentuk(kata));
                if (++putaran >= Target) Menang($"Lolos! {kata.V1}, {kata.V2}, {kata.V3}.");
                else Baru();
                return;
            }
        }
    }

    // Ketapel: atur arah dan tenaga, lalu lempar bola ke papan jawaban. Lintasannya parabola: h = h0 + v t - g t^2 / 2.
    internal partial class ZonaKetapel : ZonaView
    {
        private const int Target = 3;
        private const float Gaya = 9.8f;
        private const float Elevasi = 48f;
        private static readonly Vector2[] LetakPapan = { new Vector2(-5.2f, 3.4f), new Vector2(0f, 5f), new Vector2(5.2f, 3.4f) };
        private readonly Transform[] papan = new Transform[3];
        private readonly TextMeshPro[] tulisan = new TextMeshPro[3];
        private readonly float[] rebah = new float[3];
        private readonly List<SpriteRenderer> jejak = new List<SpriteRenderer>();
        private Transform putar;
        private Transform lengan;
        private Transform bola;
        private Vector3 lajuBola;
        private SoalKilat soal;
        private float arah;
        private float tenaga;
        private float ayun;
        private float jeda;
        private int benar;
        private int percobaan;
        private bool memakai;
        private bool terbang;

        protected override string Petunjuk => "Naik ke ketapel dengan [E]. [A/D] arah, [W/S] tenaga, [Spasi] lempar ke papan jawaban.";
        protected override string Ikon => "UI/Ikon_Panah";

        protected override void Hias(Transform induk) => Keliling(induk, AwalanProp + (Dunia.IdDunia == "PAST" ? "Panji" : "Pilar"), 3, 40f, 140f, 8.6f, 6.6f);

        protected override void Siapkan()
        {
            benar = 0;
            arah = 0f;
            tenaga = 8.4f;
            terbang = memakai = false;
            jejak.Clear();
            Vector3 dasar = P(0f, -3.2f);
            putar = new GameObject("Ketapel").transform;
            putar.SetParent(Isi, false);
            putar.position = dasar;
            AlatDunia.Bentuk(putar, PrimitiveType.Cube, new Vector3(0f, 0.35f, 0f), new Vector3(1.5f, 0.3f, 2.2f), "Kayu" + Akhiran);
            for (int s = -1; s <= 1; s += 2)
            {
                AlatDunia.Bentuk(putar, PrimitiveType.Cube, new Vector3(s * 0.6f, 0.95f, 0.2f), new Vector3(0.18f, 1.2f, 0.24f), "Kayu" + Akhiran);
                for (int d = -1; d <= 1; d += 2)
                {
                    Transform r = AlatDunia.Bentuk(putar, PrimitiveType.Cylinder, new Vector3(s * 0.86f, 0.35f, d * 0.75f), new Vector3(0.7f, 0.08f, 0.7f), "Besi" + Akhiran).transform;
                    r.localRotation = Quaternion.Euler(0f, 0f, 90f);
                }
            }

            lengan = new GameObject("Lengan").transform;
            lengan.SetParent(putar, false);
            lengan.localPosition = new Vector3(0f, 1.3f, 0.2f);
            AlatDunia.Bentuk(lengan, PrimitiveType.Cube, new Vector3(0f, 0f, -0.85f), new Vector3(0.18f, 0.18f, 1.9f), "Kayu" + Akhiran);
            AlatDunia.Bentuk(lengan, PrimitiveType.Sphere, new Vector3(0f, 0.08f, -1.8f), new Vector3(0.7f, 0.3f, 0.7f), "Emas" + Akhiran);
            bola = AlatDunia.Bentuk(Isi, PrimitiveType.Sphere, Vector3.zero, Vector3.one * 0.55f, "Batu" + Akhiran).transform;
            for (int i = 0; i < 16; i++) jejak.Add(AlatDunia.Pendar(Isi, "Efek/Pendar", Vector3.zero, Color.clear, 0.42f));
            for (int i = 0; i < 3; i++)
            {
                papan[i] = new GameObject("Papan").transform;
                papan[i].SetParent(Isi, false);
                papan[i].position = P(LetakPapan[i].x, LetakPapan[i].y);
                AlatDunia.Bentuk(papan[i], PrimitiveType.Cylinder, new Vector3(0f, 0.7f, 0.1f), new Vector3(0.2f, 0.7f, 0.2f), "Kayu" + Akhiran);
                AlatDunia.Bentuk(papan[i], PrimitiveType.Cube, new Vector3(0f, 1.7f, 0f), new Vector3(3.1f, 1.15f, 0.18f), "Kayu" + Akhiran);
                AlatDunia.Bentuk(papan[i], PrimitiveType.Cube, new Vector3(0f, 1.7f, -0.06f), new Vector3(2.9f, 0.95f, 0.12f), "Merah" + Akhiran);
                tulisan[i] = Tulisan(papan[i], new Vector3(0f, 1.7f, -0.15f), string.Empty, Color.white, new Vector2(2.7f, 0.9f), 5f);
                AlatDunia.Pendar(Isi, "Efek/Cincin", P(LetakPapan[i].x, LetakPapan[i].y, 0.05f), UiKode.Emas * 0.6f, 3f, true);
            }

            Titik(() => Q(0f, -4.4f), 2.2f, 2.6f, () => memakai ? null : "Pakai ketapel", Naik);
            Baru();
        }

        private void Baru()
        {
            soal = KalimatKilat.Buat(Dunia.TenseLatihan(), Acak);
            percobaan = 1;
            for (int i = 0; i < 3; i++)
            {
                tulisan[i].text = soal.Opsi[i];
                rebah[i] = 0f;
            }
        }

        private void Naik()
        {
            memakai = true;
            jeda = 0.25f;
            Dunia.Sibuk = true;
            Pemain.Pindah(Q(0f, -5f));
            Pemain.Hadap(Q(0f, 5f));
            Dunia.Kamera.Fokus(Q(0f, 0.4f), 1.6f, 16.5f, 27f);
        }

        private void Turun()
        {
            memakai = false;
            Dunia.Sibuk = false;
            Dunia.Kamera.Fokus(null);
        }

        private Vector3 Mulut => putar.position + Vector3.up * 2.1f;
        private Vector3 LajuAwal => Quaternion.Euler(0f, arah, 0f) * new Vector3(0f, Mathf.Sin(Elevasi * Mathf.Deg2Rad), Mathf.Cos(Elevasi * Mathf.Deg2Rad)) * tenaga;

        // Dipakai uji otomatis: mengarahkan ke papan yang benar dengan rumus jangkauan.
        internal void BidikOtomatis()
        {
            int i = System.Array.IndexOf(soal.Opsi, soal.Jawaban);
            Vector2 d = LetakPapan[i] - new Vector2(0f, -3.2f);
            arah = Mathf.Atan2(d.x, d.y) * Mathf.Rad2Deg;
            float e = Elevasi * Mathf.Deg2Rad, x = d.magnitude, h = 1.5f - 2.1f;
            tenaga = Mathf.Sqrt(Gaya * x * x / (2f * Mathf.Cos(e) * Mathf.Cos(e) * (x * Mathf.Tan(e) - h)));
        }

        protected override void Jalan(float dt)
        {
            Strip($"{benar}/{Target}   " + soal.Kalimat.Replace("____", "<color=#ffd76a>_____</color>") + (memakai ? "\n<size=26>[A/D] arah   [W/S] tenaga   [Spasi] lempar   [Esc] turun</size>" : string.Empty));
            jeda -= dt;
            Keyboard k = Keyboard.current;
            if (memakai && !terbang && k != null)
            {
                arah = Mathf.Clamp(arah + ((k.dKey.isPressed || k.rightArrowKey.isPressed ? 1f : 0f) - (k.aKey.isPressed || k.leftArrowKey.isPressed ? 1f : 0f)) * 42f * dt, -58f, 58f);
                tenaga = Mathf.Clamp(tenaga + ((k.wKey.isPressed || k.upArrowKey.isPressed ? 1f : 0f) - (k.sKey.isPressed || k.downArrowKey.isPressed ? 1f : 0f)) * 3.4f * dt, 5f, 12f);
                if (jeda <= 0f && k.spaceKey.wasPressedThisFrame) Lempar();
                else if (k.escapeKey.wasPressedThisFrame) Turun();
            }

            putar.localRotation = Quaternion.Euler(0f, arah, 0f);
            ayun = Mathf.MoveTowards(ayun, terbang ? 95f : 12f + (tenaga - 5f) * -3f, dt * (terbang ? 900f : 160f));
            lengan.localRotation = Quaternion.Euler(ayun, 0f, 0f);
            for (int i = 0; i < 3; i++)
            {
                papan[i].localRotation = Quaternion.Euler(Mathf.MoveTowards(papan[i].localEulerAngles.x, rebah[i], dt * 260f), 0f, 0f);
            }

            for (int i = 0; i < jejak.Count; i++)
            {
                float t = (i + 1) * 0.1f;
                Vector3 p = Mulut + LajuAwal * t + Vector3.down * (0.5f * Gaya * t * t);
                bool ada = memakai && !terbang && p.y > AlatDunia.Tanah(AlatDunia.Datar(p));
                jejak[i].enabled = ada;
                jejak[i].color = UiKode.Emas * (1f - i * 0.045f);
                jejak[i].transform.position = p;
            }

            if (!terbang)
            {
                bola.position = lengan.TransformPoint(new Vector3(0f, 0.35f, -1.8f));
                return;
            }

            lajuBola += Vector3.down * (Gaya * dt);
            bola.position += lajuBola * dt;
            bola.Rotate(420f * dt, 90f * dt, 0f);
            Partikel.Pancar(bola.position, Random.insideUnitSphere * 0.4f, 0f, 0.4f, UiKode.Emas, "Pendar", 0.4f);
            for (int i = 0; i < 3; i++)
            {
                Vector3 d = bola.position - (papan[i].position + Vector3.up * 1.5f);
                if (Mathf.Abs(d.x) < 1.7f && Mathf.Abs(d.y) < 1.1f && Mathf.Abs(d.z) < 0.7f)
                {
                    Kena(i);
                    return;
                }
            }

            if (bola.position.y > AlatDunia.Tanah(AlatDunia.Datar(bola.position)) + 0.25f) return;
            Partikel.Debu(bola.position, 14, new Color(1f, 0.9f, 0.75f, 0.6f), 3f);
            Partikel.Gelombang(bola.position, UiKode.Emas, 1.6f);
            KameraDunia.Aktif?.Getar(0.12f);
            Suara.Sfx(JenisSfx.Benturan);
            terbang = false;
        }

        internal void Lempar()
        {
            terbang = true;
            bola.position = Mulut;
            lajuBola = LajuAwal;
            Suara.Sfx(JenisSfx.MantraCast);
            KameraDunia.Aktif?.Hentak(new Vector3(0f, 0.6f, -1.6f));
        }

        private void Kena(int i)
        {
            terbang = false;
            KameraDunia.Aktif?.Getar(0.2f);
            Partikel.Ledak(bola.position, 24, new Color(1f, 0.7f, 0.35f), 6f);
            Suara.Sfx(JenisSfx.Benturan);
            if (soal.Opsi[i] != soal.Jawaban)
            {
                percobaan++;
                Salah(papan[i].position, "Bukan itu");
                Dunia.Hud.Toast(soal.Alasan, 5f);
                return;
            }

            Benar(papan[i].position, soal.Jawaban);
            Catat(soal.Tense, soal.Pola, percobaan);
            if (++benar >= Target)
            {
                Turun();
                Menang("Tiga sasaran tepat!");
                return;
            }

            rebah[i] = 80f;
            jeda = 0.6f;
            StartCoroutine(Berikut());
        }

        private System.Collections.IEnumerator Berikut()
        {
            yield return new WaitForSeconds(0.7f);
            Baru();
        }
    }
}
