using System.Collections.Generic;
using TenseQuest.Model;
using UnityEngine;
using Random = UnityEngine.Random;

namespace TenseQuest.View
{
    // Isi petualangan di luar misi: makhluk glitch yang berkeliaran dan zona tantangan.
    public partial class DuniaView
    {
        private readonly List<MakhlukView> makhluk = new List<MakhlukView>();
        private readonly System.Random acakSoal = new System.Random();
        private readonly List<ZonaView> zona = new List<ZonaView>();
        private PanelKilat kilat;
        private float tungguMuncul = 20f;
        private int dipulihkan;
        private bool petunjukTempur;

        internal PanelKilat Kilat => kilat;
        internal System.Random AcakSoal => acakSoal;
        internal string IdDunia => idDunia;
        internal Color Warna => warna;
        internal IReadOnlyList<MakhlukView> Makhluk => makhluk;

        private void BuatPetualangan()
        {
            kilat = new PanelKilat(kanvas);
            foreach (Titik t in peta.Makhluk) MunculkanMakhluk(AlatDunia.V(t));
            foreach (ZonaDunia z in peta.Zona)
            {
                zona.Add(ZonaView.Buat(this, z));
                if (z.Jenis == JenisZona.Sarang && ZonaSelesai(z)) BukaTeleportSarang(z, false);
            }
        }

        internal IReadOnlyList<ZonaView> Zona => zona;
        internal bool ZonaSelesai(ZonaDunia z) => SesiGame.Kampanye.ZonaSelesai(idDunia, z.Id);

        // Titik interaksi yang bisa dilepas lagi, dipakai zona saat dibongkar.
        internal object PasangTitik(System.Func<Vector2> posisi, float radius, float tinggi, System.Func<string> label, System.Action aksi, bool sentuh = false)
        {
            var t = new Titik2 { Posisi = posisi, Radius = radius, TinggiLabel = tinggi, Label = label, Aksi = aksi, Sentuh = sentuh };
            titik.Add(t);
            return t;
        }

        internal void LepasTitik(object t) => titik.Remove(t as Titik2);

        // Sarang yang bersih menjadi tempat jam teleport baru.
        internal void BukaTeleportSarang(ZonaDunia z, bool umumkan)
        {
            var t = new TitikTeleport { Id = z.Id, Nama = z.Nama, Posisi = new Titik(z.Pusat.X, z.Pusat.Y + 3.4f) };
            SesiGame.Kampanye.Teleport.Add(KunciTeleport(t));
            peta.Teleport.Add(t);
            BuatTeleport(t);
            if (umumkan) Partikel.Pusaran(AlatDunia.D(AlatDunia.V(t.Posisi)), 30, warna);
        }

        // Tense yang dilatih: yang zonanya sudah pulih, ditambah satu tense yang sedang dipelajari.
        internal string TenseLatihan()
        {
            var daftar = new List<string>();
            foreach (MisiDuniaView m in misi)
            {
                daftar.Add(m.Data.Tense);
                if (!SesiGame.MisiSelesai.Contains(m.Data.IdMisi)) break;
            }

            return daftar[acakSoal.Next(daftar.Count)];
        }

        internal MakhlukView MunculkanMakhluk(Vector2 p, JenisMakhluk? jenis = null)
        {
            JenisMakhluk j = jenis ?? (JenisMakhluk)Random.Range(0, 3);
            MakhlukView m = MakhlukView.Buat(transform, peta, pemain, p, j, TenseLatihan());
            makhluk.Add(m);
            Titik2 t = null;
            t = new Titik2
            {
                Posisi = () => m != null ? m.Posisi : new Vector2(9999f, 9999f), Radius = 3.4f, TinggiLabel = 2.3f,
                Label = () => m != null && m.Pusing ? "Pulihkan" : null, Aksi = () => PulihkanMakhluk(m)
            };
            titik.Add(t);
            m.Hilang += x =>
            {
                makhluk.Remove(x);
                titik.Remove(t);
            };
            return m;
        }

        private static string NamaMakhluk(JenisMakhluk j) => j == JenisMakhluk.Lendir ? "Lendir Waktu" : j == JenisMakhluk.Ngengat ? "Ngengat Detik" : "Weker Liar";

        private void PulihkanMakhluk(MakhlukView m)
        {
            pemain.Hadap(m.Posisi);
            SoalKilat s = KalimatKilat.Buat(m.Tense, acakSoal);
            kilat.Tampilkan(s, $"{NamaMakhluk(m.Jenis)} pusing! Pulihkan dengan {InfoTense.Nama(m.Tense)}", percobaan =>
            {
                SesiGame.Kampanye.CatatLatihan(new CatatanLatihan { Tense = s.Tense, Pola = s.Pola, Percobaan = percobaan });
                LemparSihir(m.Pusat);
                m.Sembuh();
                dipulihkan++;
                Vector2 p = m.Posisi;
                m.Hilang += _ => Sembuhkan(p);
                if (percobaan == 1) TeksMelayang.Tampil(m.Pusat + Vector3.up, $"+{ProgresKampanyeModel.XpSoalPertama} XP", UiKode.Emas);
                SegarkanHud();
                SesiGame.Simpan();
            }, () => kamera.Getar(0.05f));
        }

        // Makhluk kembali ke wujud aslinya dan tinggal di dunia yang ikut membaik.
        private void Sembuhkan(Vector2 p)
        {
            if (this == null || !isActiveAndEnabled) return;
            string[] hewan = AlatDunia.Hewan(idDunia);
            PenghuniView.BuatHewan(transform, peta, pemain.transform, p, hewan[Random.Range(0, hewan.Length)], 1f);
            Partikel.Ledak(AlatDunia.D(p, 0.6f), 16, UiKode.Hijau, 3f, 1f, 1.2f, idDunia == "FUTURE" ? "Bintang" : "Daun", 0.3f);
        }

        private void PerbaruiPetualangan()
        {
            foreach (ZonaView z in zona) z.Perbarui(Time.deltaTime);
            bool tempur = false;
            foreach (MakhlukView m in makhluk) tempur |= m.Menyerang && Vector2.Distance(m.Posisi, pemain.Posisi) < 13f;
            kamera.Mendekat = tempur ? 1f : 0f;
            if (tempur && !petunjukTempur)
            {
                petunjukTempur = true;
                hud.Toast("Makhluk glitch! Klik untuk menyerang, tahan klik untuk Ledakan Waktu, [Q] ganti senjata, [Ctrl] berguling.", 6f);
            }

            // Makhluk baru muncul jauh dari pandangan, sehingga dunia tidak pernah kosong dari tantangan.
            tungguMuncul -= Time.deltaTime;
            if (tungguMuncul > 0f) return;
            tungguMuncul = 25f;
            if (makhluk.Count >= peta.Makhluk.Count) return;
            Vector2 p = AlatDunia.V(peta.Makhluk[Random.Range(0, peta.Makhluk.Count)]);
            if (Vector2.Distance(p, pemain.Posisi) > 40f) MunculkanMakhluk(p);
        }
    }
}
