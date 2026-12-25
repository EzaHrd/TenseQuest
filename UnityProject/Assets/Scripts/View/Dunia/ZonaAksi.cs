using System.Collections.Generic;
using TenseQuest.Model;
using TMPro;
using UnityEngine;

namespace TenseQuest.View
{
    // Tiga gelombang makhluk glitch. Sarang yang bersih berubah menjadi tempat jam teleport.
    internal partial class ZonaSarang : ZonaView
    {
        private static readonly JenisMakhluk[][] Susunan =
        {
            new[] { JenisMakhluk.Lendir }, new[] { JenisMakhluk.Ngengat, JenisMakhluk.Lendir }, new[] { JenisMakhluk.Weker, JenisMakhluk.Ngengat }
        };

        private readonly List<MakhlukView> hidup = new List<MakhlukView>();
        private int gelombang;
        private float jeda;

        protected override string Petunjuk => "Sarang glitch! Buat makhluknya pusing dengan sihir, lalu pulihkan dengan kalimat.";
        protected override string Ikon => "UI/Ikon_Tanda";
        protected override float Batas => 18f;

        protected override void Hias(Transform induk)
        {
            Keliling(induk, "Prop/Lost_Kristal", 5, 15f, 165f, 8.6f, 6.4f, 1.1f);
            for (int i = 0; i < 5; i++) AlatDunia.Lampu(induk, P(Mathf.Cos(i * 0.65f + 0.27f) * 8f, Mathf.Sin(i * 0.65f + 0.27f) * 6f, 1.2f), new Color(0.85f, 0.3f, 1f), 6f, 2.2f);
        }

        protected override void Siapkan()
        {
            gelombang = 0;
            jeda = 1f;
            hidup.Clear();
        }

        protected override void Jalan(float dt)
        {
            if (Random.value < 0.25f)
            {
                float a = Random.value * 6.28f;
                Partikel.Pancar(P(Mathf.Cos(a) * 8.6f, Mathf.Sin(a) * 6.6f, 0.1f), Vector3.up * 2.2f, 0f, 1.1f, new Color(0.8f, 0.3f, 1f), "Serpih", 0.3f, 0.05f, float.NaN, 0f, 3f);
            }

            if (hidup.Count > 0)
            {
                Strip($"Gelombang {gelombang} dari {Susunan.Length}. Makhluk tersisa: {hidup.Count}");
                return;
            }

            if (gelombang >= Susunan.Length)
            {
                Menang($"{Data.Nama} bersih! Jam teleport baru terbuka.");
                return;
            }

            Strip(gelombang == 0 ? "Bersiap..." : "Gelombang berikutnya datang...");
            jeda -= dt;
            if (jeda > 0f) return;
            jeda = 1.6f;
            JenisMakhluk[] isi = Susunan[gelombang++];
            for (int i = 0; i < isi.Length; i++)
            {
                Vector2 p = Q((i - (isi.Length - 1) / 2f) * 6f, 3.2f);
                Partikel.Pusaran(AlatDunia.D(p), 26, new Color(0.85f, 0.3f, 1f));
                MakhlukView m = Dunia.MunculkanMakhluk(p, isi[i]);
                m.JarakSadar = 30f;
                m.Hilang += x => hidup.Remove(x);
                hidup.Add(m);
            }

            Suara.Sfx(JenisSfx.GlitchAcak);
        }

        protected override void SaatPertama() => Dunia.BukaTeleportSarang(Data, true);

        protected override void Bongkar()
        {
            foreach (MakhlukView m in hidup.ToArray()) if (m != null) m.Buang();
            hidup.Clear();
        }
    }

    // Balapan gerbang cahaya. Tiap gerbang menambahkan satu bagian kalimat, jadi garis akhirnya adalah kalimat utuh.
    internal partial class ZonaBalapan : ZonaView
    {
        private readonly List<Vector2> jalur = new List<Vector2>();
        private readonly List<Transform> gerbang = new List<Transform>();
        private readonly List<string> bagian = new List<string>();
        private SoalKilat soal;
        private float batas;
        private int ke;

        protected override string Petunjuk => "Lewati semua gerbang sebelum waktu habis. [Shift] lari, [Spasi] lompati palang!";
        protected override string Ikon => "UI/Ikon_Panah";
        protected override bool TerlaluJauh(float jarak) => false;

        protected override void Hias(Transform induk) => Keliling(induk, AwalanProp + (Dunia.IdDunia == "PAST" ? "Obor" : "Lampu"), 4, 25f, 155f, 7.8f, 5.6f);

        protected override void Siapkan()
        {
            jalur.Clear();
            gerbang.Clear();
            bagian.Clear();
            foreach (Titik t in Data.Jalur) jalur.Add(AlatDunia.V(t));
            ke = 0;
            soal = KalimatKilat.Buat(Dunia.TenseLatihan(), Acak);
            string[] kata = soal.Utuh.Split(' ');
            for (int i = 0; i < jalur.Count; i++)
            {
                int a = i * kata.Length / jalur.Count, b = (i + 1) * kata.Length / jalur.Count;
                bagian.Add(string.Join(" ", kata, a, b - a));
            }

            float panjang = Vector2.Distance(Pemain.Posisi, jalur[0]);
            for (int i = 1; i < jalur.Count; i++) panjang += Vector2.Distance(jalur[i - 1], jalur[i]);
            batas = panjang * 1.25f / 6.4f + 7f; // jalan berkelok, jadi jaraknya dilebihkan
            for (int i = 0; i < jalur.Count; i++)
            {
                Vector2 arah = (i + 1 < jalur.Count ? jalur[i + 1] - jalur[i] : jalur[i] - jalur[i - 1]).normalized;
                gerbang.Add(BuatGerbang(jalur[i], arah));
                if (i % 2 == 1 && i + 1 < jalur.Count) BuatPalang((jalur[i] + jalur[i + 1]) * 0.5f, arah);
            }
        }

        private Transform BuatGerbang(Vector2 p, Vector2 arah)
        {
            var g = new GameObject("Gerbang").transform;
            g.SetParent(Isi, false);
            g.position = AlatDunia.D(p);
            float sudut = Mathf.Abs(arah.x) > Mathf.Abs(arah.y) ? 90f : 0f;
            for (int s = -1; s <= 1; s += 2)
            {
                Transform t = AlatDunia.Bentuk(g, PrimitiveType.Cylinder, Quaternion.Euler(0f, sudut, 0f) * new Vector3(s * 1.9f, 1.5f, 0f), new Vector3(0.22f, 1.5f, 0.22f), "Emas" + Akhiran).transform;
                AlatDunia.Bentuk(g, PrimitiveType.Sphere, t.localPosition + Vector3.up * 1.6f, Vector3.one * 0.45f, "Pijar" + Akhiran);
            }

            AlatDunia.Pendar(g, "Efek/LingkaranSihir", new Vector3(0f, 1.6f, 0f), UiKode.Cyan * 0.6f, 3f).gameObject.AddComponent<Berputar>().Laju = 40f;
            return g;
        }

        private void BuatPalang(Vector2 p, Vector2 arah)
        {
            if (Dunia.Peta.PadatDi(new Titik(p.x, p.y))) return;
            float sudut = Mathf.Atan2(arah.x, arah.y) * Mathf.Rad2Deg;
            GameObject b = AlatDunia.Bentuk(Isi, PrimitiveType.Cylinder, AlatDunia.D(p, 0.32f), new Vector3(0.42f, 1.7f, 0.42f), "Kayu" + Akhiran, true);
            b.transform.localRotation = Quaternion.Euler(0f, sudut, 90f);
        }

        protected override void Jalan(float dt)
        {
            float sisa = 1f - Waktu / batas;
            string terkumpul = ke == 0 ? "Kejar gerbang pertama!" : string.Join(" ", bagian.GetRange(0, ke));
            Strip($"{ke}/{jalur.Count}   {terkumpul}", sisa);
            Dunia.TujuanSementara = jalur[Mathf.Min(ke, jalur.Count - 1)];
            for (int i = 0; i < gerbang.Count; i++) gerbang[i].localScale = Vector3.one * (i < ke ? 0.001f : i == ke ? 1f + 0.06f * Mathf.Sin(Time.time * 6f) : 0.7f);
            if (sisa <= 0f)
            {
                Kalah("Waktu habis!");
                return;
            }

            if (Vector2.Distance(Pemain.Posisi, jalur[ke]) > 2.5f) return;
            Partikel.Pusaran(AlatDunia.D(jalur[ke]), 24, UiKode.Emas);
            TeksMelayang.Tampil(Pemain.Dada + Vector3.up, bagian[ke], UiKode.Emas, 1.2f);
            Suara.Sfx(ke % 2 == 0 ? JenisSfx.RuneKlik : JenisSfx.Combo);
            if (++ke < jalur.Count) return;
            Catat(soal.Tense, soal.Pola, 1);
            Menang($"\"{soal.Utuh}\" selesai dalam {Waktu:0.0} detik!");
        }

        protected override void Bongkar() => Dunia.TujuanSementara = null;
    }

    // Weker nakal mencuri kata kerja dan kabur sepanjang jalan. Kejar sambil berlari, lalu kembalikan kata yang benar.
    internal partial class ZonaKejar : ZonaView
    {
        private const float LajuKabur = 6.1f;
        private readonly List<Vector2> jalur = new List<Vector2>();
        private Transform pencuri;
        private Satwa wujud;
        private float hadap;
        private SoalKilat soal;
        private float jarak;
        private float panjang;
        private float terpeleset;
        private bool tertangkap;

        protected override string Petunjuk => "Weker itu mencuri kata kerja! Tahan [Shift] untuk mengejar. Sihir membuatnya terpeleset.";
        protected override string Ikon => "UI/Ikon_Panah";
        protected override bool TerlaluJauh(float d) => false;

        protected override void Hias(Transform induk) => Keliling(induk, AwalanProp + (Dunia.IdDunia == "LOST" ? "Jamur" : "Semak"), 5, 20f, 160f, 8f, 5.9f);

        protected override void Siapkan()
        {
            Pemain.Pakai(JenisSenjata.Tongkat); // sasarannya jauh atau tinggi
            jalur.Clear();
            jalur.Add(Q(0f, 0f));
            foreach (Titik t in Data.Jalur) jalur.Add(AlatDunia.V(t));
            panjang = 0f;
            for (int i = 1; i < jalur.Count; i++) panjang += Vector2.Distance(jalur[i - 1], jalur[i]);
            jarak = 2f;
            terpeleset = 0f;
            tertangkap = false;
            soal = KalimatKilat.Buat(Dunia.TenseLatihan(), Acak);
            pencuri = new GameObject("Pencuri").transform;
            pencuri.SetParent(Isi, false);
            wujud = Satwa.Buat(pencuri, "Weker", Vector3.zero, 1.1f);
            Tulisan(pencuri, new Vector3(0f, 2.1f, 0f), soal.Jawaban, UiKode.Emas, new Vector2(4f, 0.8f), 5f);
            pencuri.gameObject.AddComponent<SasaranUmum>().Saat = (_, titikKena) =>
            {
                if (tertangkap) return;
                terpeleset = 0.55f;
                Partikel.Ledak(titikKena, 14, UiKode.Emas, 4f);
                Suara.Sfx(JenisSfx.BossHit);
            };
        }

        private Vector2 Letak(float s)
        {
            for (int i = 1; i < jalur.Count; i++)
            {
                float d = Vector2.Distance(jalur[i - 1], jalur[i]);
                if (s <= d) return Vector2.Lerp(jalur[i - 1], jalur[i], s / d);
                s -= d;
            }

            return jalur[jalur.Count - 1];
        }

        protected override void Jalan(float dt)
        {
            if (tertangkap) return;
            terpeleset -= dt;
            Vector2 lama = Letak(jarak);
            float renggang = Vector2.Distance(Pemain.Posisi, lama);
            // Ia menunggu sebentar bila pemain tertinggal jauh, supaya kejar-kejarannya tetap terasa mungkin.
            float laju = terpeleset > 0f ? 0f : LajuKabur * (renggang > 11f ? 0.55f : renggang < 3f ? 1.1f : 1f);
            jarak += laju * dt;
            Vector2 p = Letak(jarak);
            pencuri.position = AlatDunia.D(p);
            wujud.Laju = laju;
            wujud.Pusing = laju <= 0f;
            Vector2 arah = p - lama;
            if (arah.sqrMagnitude > 0.000001f) hadap = Mathf.LerpAngle(hadap, Mathf.Atan2(arah.x, arah.y) * Mathf.Rad2Deg, 1f - Mathf.Exp(-10f * dt));
            wujud.transform.localRotation = Quaternion.Euler(laju > 0f ? 0f : -62f, hadap, 0f);
            if (Time.frameCount % 4 == 0) Partikel.Debu(pencuri.position, 1, new Color(1f, 0.95f, 0.85f, 0.5f));
            Dunia.TujuanSementara = p;
            Strip($"Kejar! Kata yang dicuri: <color=#ffd76a>{soal.Jawaban}</color>", 1f - jarak / panjang);
            if (jarak >= panjang)
            {
                Kalah("Wekernya lolos!");
                return;
            }

            if (renggang > 1.5f) return;
            tertangkap = true;
            Partikel.Ledak(pencuri.position + Vector3.up, 24, UiKode.Emas, 5f);
            Jeda.Henti(0.08f);
            wujud.Pusing = true;
            wujud.Laju = 0f;
            wujud.transform.localRotation = Quaternion.Euler(0f, hadap, 0f);
            Tanya();
        }

        private void Tanya()
        {
            Dunia.Kilat.Tampilkan(soal, "Tertangkap! Kembalikan kata kerja yang tepat", n =>
            {
                Catat(soal.Tense, soal.Pola, n);
                Menang("Kata yang dicuri sudah kembali!");
            }, null, Berhenti);
        }

        protected override void Bongkar() => Dunia.TujuanSementara = null;
    }

    // Empat obor bertulisan waktu: nyalakan dari yang paling lampau ke yang paling depan untuk membuka kisah lama.
    internal partial class ZonaReruntuhan : ZonaView
    {
        private class Obor
        {
            public Transform T;
            public string Kata;
            public bool Menyala;
            public Light Cahaya;
            public SpriteRenderer Api;
        }

        private readonly List<Obor> obor = new List<Obor>();
        private string[] urut;
        private int ke;
        private bool dibaca;

        protected override string Petunjuk => "Nyalakan obor dengan sihir, urut dari waktu paling lampau ke paling depan.";
        protected override string Ikon => "UI/Ikon_Tanya";

        protected override void Hias(Transform induk)
        {
            Keliling(induk, "Prop/Past_Kolom", 6, 12f, 168f, 8.6f, 6.5f);
            AlatDunia.Bentuk(induk, PrimitiveType.Cylinder, P(0f, 4.4f, 0.35f), new Vector3(2.4f, 0.35f, 2.4f), "Batu" + Akhiran, true);
            AlatDunia.Bentuk(induk, PrimitiveType.Cube, P(0f, 4.4f, 0.95f), new Vector3(0.9f, 0.6f, 0.7f), "Batu" + Akhiran, true);
        }

        protected override void Siapkan()
        {
            Pemain.Pakai(JenisSenjata.Tongkat); // sasarannya jauh atau tinggi
            obor.Clear();
            ke = 0;
            dibaca = false;
            urut = DataZona.AmbilUrut(Acak, 4);
            string[] acak = (string[])urut.Clone();
            do KalimatKilat.Kocok(acak, Acak);
            while (string.Join(",", acak) == string.Join(",", urut));
            for (int i = 0; i < 4; i++)
            {
                float x = (i - 1.5f) * 4f, y = i == 0 || i == 3 ? 0.6f : 2.2f;
                var o = new Obor { T = new GameObject("Obor").transform, Kata = acak[i] };
                o.T.SetParent(Isi, false);
                o.T.position = P(x, y);
                AlatDunia.Bentuk(o.T, PrimitiveType.Cylinder, new Vector3(0f, 0.45f, 0f), new Vector3(0.5f, 0.45f, 0.5f), "Batu" + Akhiran, true);
                AlatDunia.Bentuk(o.T, PrimitiveType.Cylinder, new Vector3(0f, 0.95f, 0f), new Vector3(1.05f, 0.1f, 1.05f), "Besi" + Akhiran);
                o.Api = AlatDunia.Pendar(o.T, "Efek/Pendar", new Vector3(0f, 1.35f, 0f), new Color(1f, 0.6f, 0.2f), 1.9f);
                o.Api.enabled = false;
                o.Cahaya = AlatDunia.Lampu(o.T, new Vector3(0f, 1.6f, -0.4f), new Color(1f, 0.62f, 0.25f), 8f, 0f);
                Tulisan(o.T, new Vector3(0f, 2.45f, 0f), o.Kata, Color.white, new Vector2(3.8f, 1f), 6.4f);
                var s = o.T.gameObject.AddComponent<SasaranUmum>();
                s.Tinggi = 1f;
                s.Boleh = () => !o.Menyala;
                s.Saat = (_, __) => Nyalakan(o);
                obor.Add(o);
            }
        }

        private void Nyalakan(Obor o)
        {
            if (o.Kata != urut[ke])
            {
                Salah(o.T.position, "Belum waktunya");
                foreach (Obor x in obor) Atur(x, false);
                ke = 0;
                return;
            }

            Atur(o, true);
            Benar(o.T.position, (ke + 1).ToString());
            if (++ke < 4) return;
            Suara.Sfx(JenisSfx.Gembok);
            KameraDunia.Aktif?.Getar(0.2f);
            Partikel.Pusaran(P(0f, 4.4f, 1.2f), 40, UiKode.Emas);
            AlatDunia.Model(Isi, "Objek/Surat", P(0f, 4.4f, 2f), 0f, 1.5f).AddComponent<NaikTurun>();
            Titik(() => Q(0f, 4f), 3f, 2.8f, () => dibaca ? null : "Baca kisah", Baca);
        }

        private static void Atur(Obor o, bool nyala)
        {
            o.Menyala = nyala;
            o.Api.enabled = nyala;
            o.Cahaya.intensity = nyala ? 4f : 0f;
        }

        private void Baca()
        {
            dibaca = true;
            CeritaReruntuhan c = DataZona.Cerita(Dunia.IdDunia, Data.Id);
            Dunia.Dialog.Tampilkan(c.Judul, "Objek/Surat", c.En, c.Id, () => Menang($"Kisah \"{c.Judul}\" ditemukan!"));
        }

        protected override void Jalan(float dt)
        {
            foreach (Obor o in obor)
            {
                if (!o.Menyala) continue;
                o.Cahaya.intensity = 3.6f + Mathf.PerlinNoise(Time.time * 8f, o.T.position.x) * 1.4f;
                if (Random.value < 0.5f) Partikel.Pancar(o.T.position + new Vector3(Random.Range(-0.3f, 0.3f), 1.05f, 0f), new Vector3(0f, 2f, 0f), -1.5f, 0.55f, new Color(1f, Random.Range(0.35f, 0.75f), 0.15f), "Pendar", 0.55f, 0.05f);
            }

            Strip(ke >= 4 ? "Terbuka! Dekati batu di utara dan baca kisahnya." : $"Obor menyala: {ke}/4. Mulai dari yang paling lampau.");
        }
    }

    // Sasaran sihir serbaguna: papan, balon, obor, dan pencuri kata.
    internal class SasaranUmum : Sasaran
    {
        public System.Action<Vector3, Vector3> Saat;
        public System.Func<bool> Boleh;
        public float Tinggi = 0.6f;
        public float Besar = 0.8f;

        public override Vector3 Pusat => transform.position + Vector3.up * Tinggi;
        public override float Jari => Besar;
        public override bool Bisa => base.Bisa && (Boleh == null || Boleh());
        public override void Kena(Vector3 arah, Vector3 titik) => Saat?.Invoke(arah, titik);
    }
}
