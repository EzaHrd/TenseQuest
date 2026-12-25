using System;
using System.Collections;
using System.Collections.Generic;
using TenseQuest.Model;
using TMPro;
using UnityEngine;
using Random = UnityEngine.Random;

namespace TenseQuest.View
{
    // Dasar zona tantangan: papan nama, hiasan, mulai, ulang, dan menang. Isi tiap permainan ada di kelas turunannya.
    // Zona selalu bisa diulang; keluar dari arena menghentikannya tanpa hukuman.
    internal abstract partial class ZonaView : MonoBehaviour
    {
        private const float JarakTidur = 60f;

        protected DuniaView Dunia;
        protected ZonaDunia Data;
        protected Vector2 Pusat;
        protected Transform Isi;
        protected PemainDuniaView Pemain;
        protected float Waktu;
        private readonly List<object> titik = new List<object>();
        private Transform tetap;
        private TextMeshPro papan;
        private SpriteRenderer tanda;
        private SpriteRenderer lingkaran;

        public static ZonaView Aktif { get; private set; }
        public bool Berjalan { get; private set; }
        public ZonaDunia Zona => Data;
        protected bool Selesai => Dunia.ZonaSelesai(Data);
        protected System.Random Acak => Dunia.AcakSoal;
        protected virtual float Batas => 15f;
        protected abstract string Petunjuk { get; }
        protected abstract string Ikon { get; }

        public static ZonaView Buat(DuniaView dunia, ZonaDunia z)
        {
            var go = new GameObject($"{z.Id} {z.Jenis}");
            go.transform.SetParent(dunia.transform, false);
            ZonaView v;
            switch (z.Jenis)
            {
                case JenisZona.Sarang: v = go.AddComponent<ZonaSarang>(); break;
                case JenisZona.Balok: v = go.AddComponent<ZonaBalok>(); break;
                case JenisZona.Timbangan: v = go.AddComponent<ZonaTimbangan>(); break;
                case JenisZona.Bandul: v = go.AddComponent<ZonaBandul>(); break;
                case JenisZona.Ketapel: v = go.AddComponent<ZonaKetapel>(); break;
                case JenisZona.Balapan: v = z.Id == "ZONA5" ? go.AddComponent<ZonaBalapan>() : (ZonaView)go.AddComponent<ZonaKejar>(); break;
                case JenisZona.Reruntuhan: v = go.AddComponent<ZonaReruntuhan>(); break;
                case JenisZona.Eja: v = go.AddComponent<ZonaEja>(); break;
                case JenisZona.Gerbang: v = go.AddComponent<ZonaGerbang>(); break;
                case JenisZona.Balon: v = go.AddComponent<ZonaBalon>(); break;
                default: v = go.AddComponent<ZonaPasangan>(); break;
            }

            v.Dunia = dunia;
            v.Data = z;
            v.Pusat = AlatDunia.V(z.Pusat);
            v.Pemain = dunia.Pemain;
            v.BuatTetap();
            return v;
        }

        protected string Akhiran => Dunia.IdDunia == "PAST" ? "_A" : Dunia.IdDunia == "FUTURE" ? "_F" : Dunia.IdDunia == "LOST" ? "_L" : "_P";
        protected string AwalanProp => Dunia.IdDunia == "PAST" ? "Prop/Past_" : Dunia.IdDunia == "FUTURE" ? "Prop/Future_" : Dunia.IdDunia == "LOST" ? "Prop/Lost_" : "Prop/Present_";
        protected Vector3 P(float x, float y, float tinggi = 0f) => AlatDunia.D(Pusat + new Vector2(x, y), tinggi);
        protected Vector2 Q(float x, float y) => Pusat + new Vector2(x, y);
        protected Vector2 Relatif => Pemain.Posisi - Pusat;

        // Papan nama di sisi selatan, tempat pemain datang.
        private void BuatTetap()
        {
            tetap = new GameObject("Tetap").transform;
            tetap.SetParent(transform, false);
            Vector2 p = Q(-6.9f, -5.6f);
            AlatDunia.Bentuk(tetap, PrimitiveType.Cylinder, AlatDunia.D(p + new Vector2(-1.1f, 0f), 0.75f), new Vector3(0.14f, 0.75f, 0.14f), "Kayu" + Akhiran, true);
            AlatDunia.Bentuk(tetap, PrimitiveType.Cylinder, AlatDunia.D(p + new Vector2(1.1f, 0f), 0.75f), new Vector3(0.14f, 0.75f, 0.14f), "Kayu" + Akhiran, true);
            AlatDunia.Bentuk(tetap, PrimitiveType.Cube, AlatDunia.D(p, 1.55f), new Vector3(3.1f, 0.95f, 0.14f), "Kayu" + Akhiran, true);
            AlatDunia.Bentuk(tetap, PrimitiveType.Cube, AlatDunia.D(p, 1.55f) + new Vector3(0f, 0f, -0.05f), new Vector3(2.9f, 0.76f, 0.1f), "Biru" + Akhiran);
            papan = Tulisan(tetap, AlatDunia.D(p, 1.55f) + new Vector3(0f, 0f, -0.13f), Data.Nama, UiKode.Emas, new Vector2(2.7f, 0.72f), 4.4f, true);
            tanda = AlatDunia.Gambar(tetap, "Tanda", Ikon, AlatDunia.D(p, 2.55f), true, 1.1f);
            tanda.gameObject.AddComponent<NaikTurun>().Target = tanda.transform;
            AlatDunia.Lampu(tetap, AlatDunia.D(p, 2.1f) + new Vector3(0f, 0f, -1f), UiKode.Emas, 5f, 1.6f);
            lingkaran = AlatDunia.Pendar(tetap, "Efek/LingkaranSihir", P(0f, 0f, 0.04f), Color.clear, 9f, true);
            lingkaran.gameObject.AddComponent<Berputar>().Laju = 6f;
            Hias(tetap);
            Dunia.TambahTitik(p + new Vector2(0f, -0.4f), 2.4f, 3.2f, () => Berjalan ? "Ulangi dari awal" : Selesai ? $"Main lagi: {Data.Nama}" : $"Mulai: {Data.Nama}", Mulai);
            SegarkanTanda();
        }

        private void SegarkanTanda()
        {
            tanda.color = Selesai ? Color.white : new Color(1f, 0.95f, 0.7f);
            if (Selesai) tanda.sprite = AsetHD.Gambar("UI/Ikon_Centang");
            Color c = Berjalan ? UiKode.Emas : Selesai ? Dunia.Warna : new Color(0.5f, 0.5f, 0.6f);
            lingkaran.color = c * (Berjalan ? 0.75f : 0.3f);
        }

        // Hiasan tetap di tepi arena, terlihat juga saat zona belum dimainkan.
        protected virtual void Hias(Transform induk) { }

        protected void Keliling(Transform induk, string kunci, int jumlah, float awal = 20f, float akhir = 160f, float rx = 8.4f, float ry = 6.4f, float skala = 1f)
        {
            for (int i = 0; i < jumlah; i++)
            {
                float a = Mathf.Lerp(awal, akhir, jumlah == 1 ? 0.5f : i / (jumlah - 1f)) * Mathf.Deg2Rad;
                AlatDunia.Padat(induk, kunci, P(Mathf.Cos(a) * rx, Mathf.Sin(a) * ry), i * 57f % 40f - 20f, skala);
            }
        }

        public static TextMeshPro Tulisan(Transform induk, Vector3 posisi, string isi, Color warna, Vector2 luas, float maks, bool judul = false)
        {
            TextMeshPro t = TeksMelayang.Papan(induk, posisi, isi, warna, maks, judul);
            t.rectTransform.sizeDelta = luas;
            t.textWrappingMode = TextWrappingModes.Normal;
            t.enableAutoSizing = true;
            t.fontSizeMin = 0.8f;
            t.fontSizeMax = maks;
            return t;
        }

        public void Mulai()
        {
            if (Aktif != null) Aktif.Berhenti();
            Aktif = this;
            Berjalan = true;
            Waktu = 0f;
            Isi = new GameObject("Isi").transform;
            Isi.SetParent(transform, false);
            Suara.Sfx(JenisSfx.CodexTerbuka);
            Partikel.Gelombang(P(0f, 0f), UiKode.Emas, 9f, 0.8f);
            Dunia.Hud.Toast(Petunjuk, 6f);
            Siapkan();
            SegarkanTanda();
        }

        protected abstract void Siapkan();
        protected abstract void Jalan(float dt);
        protected virtual void Bongkar() { }

        public void Berhenti()
        {
            if (!Berjalan) return;
            Berjalan = false;
            StopAllCoroutines();
            Bongkar();
            foreach (object t in titik) Dunia.LepasTitik(t);
            titik.Clear();
            Destroy(Isi.gameObject);
            if (Aktif == this) Aktif = null;
            Dunia.Kamera.Fokus(null);
            Dunia.Sibuk = false;
            Dunia.Hud.TutupStrip();
            SegarkanTanda();
        }

        public void Perbarui(float dt)
        {
            float d = Vector2.Distance(Pemain.Posisi, Pusat);
            bool dekat = d < JarakTidur || Berjalan;
            if (tetap.gameObject.activeSelf != dekat) tetap.gameObject.SetActive(dekat);
            if (!Berjalan) return;
            if (TerlaluJauh(d))
            {
                Dunia.Hud.Toast($"{Data.Nama} dihentikan. Kembali kapan saja untuk mencoba lagi.");
                Berhenti();
                return;
            }

            Waktu += dt;
            Jalan(dt);
        }

        protected virtual bool TerlaluJauh(float jarak) => jarak > Batas;

        protected object Titik(Func<Vector2> posisi, float radius, float tinggi, Func<string> label, Action aksi, bool sentuh = false)
        {
            object t = Dunia.PasangTitik(posisi, radius, tinggi, label, aksi, sentuh);
            titik.Add(t);
            return t;
        }

        protected void LepasTitik(object t)
        {
            titik.Remove(t);
            Dunia.LepasTitik(t);
        }

        protected void Strip(string isi, float bagian = -1f) => Dunia.Hud.Strip(Data.Nama, isi, bagian);

        protected static void Benar(Vector3 p, string teks = null)
        {
            Suara.Sfx(JenisSfx.JawabanBenar);
            Partikel.Pusaran(p, 18, UiKode.Hijau);
            if (teks != null) TeksMelayang.Tampil(p + Vector3.up * 1.6f, teks, UiKode.Hijau);
        }

        protected static void Salah(Vector3 p, string teks = null)
        {
            Suara.Sfx(JenisSfx.JawabanSalah);
            Partikel.Ledak(p + Vector3.up * 0.6f, 12, UiKode.Merah, 3f);
            KameraDunia.Aktif?.Getar(0.05f);
            if (teks != null) TeksMelayang.Tampil(p + Vector3.up * 1.6f, teks, UiKode.Merah);
        }

        protected static void Catat(string tense, string pola, int percobaan) =>
            SesiGame.Kampanye.CatatLatihan(new CatatanLatihan { Tense = tense, Pola = pola, Percobaan = percobaan });

        protected void Kalah(string pesan)
        {
            Suara.Sfx(JenisSfx.JawabanSalah);
            Dunia.Hud.Toast(pesan + " Coba lagi lewat papan nama.");
            Berhenti();
        }

        protected void Menang(string pesan = null)
        {
            if (!Berjalan) return;
            bool baru = SesiGame.Kampanye.SelesaikanZona(Dunia.IdDunia, Data.Id);
            Berhenti();
            Dunia.Hud.Toast((pesan ?? $"{Data.Nama} selesai!") + (baru ? $"  +{ProgresKampanyeModel.XpZona} XP" : string.Empty), 5f);
            Suara.Sfx(baru ? JenisSfx.NaikRank : JenisSfx.Combo);
            if (baru) SaatPertama();
            Dunia.SegarkanHud();
            SesiGame.Simpan();
            StartCoroutine(Rayakan());
        }

        protected virtual void SaatPertama() { }

        private IEnumerator Rayakan()
        {
            Pemain.AturPose("Sorak");
            KameraDunia.Aktif?.Getar(0.08f);
            Color[] c = { UiKode.Emas, UiKode.Cyan, UiKode.Hijau, new Color(1f, 0.5f, 0.85f) };
            for (int i = 0; i < 8; i++)
            {
                Vector3 p = Pemain.transform.position + new Vector3(Random.Range(-5f, 5f), Random.Range(2.5f, 5f), Random.Range(0f, 4f));
                Partikel.Ledak(p, 20, c[i % 4], 5f, 4f, 1.1f);
                if (i == 4) Pemain.AturPose(null);
                yield return new WaitForSeconds(0.18f);
            }

            Pemain.AturPose(null);
        }

        private void OnDestroy()
        {
            if (Aktif == this) Aktif = null;
        }
    }
}
