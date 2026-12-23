using System.Collections.Generic;
using TenseQuest.Model;
using UnityEngine;

namespace TenseQuest.View
{
    // Objek besar di tengah pelataran misi. Tersusun dari tiga bagian; mantra ke-n menggerakkan bagian ke-n.
    internal class AnomaliView : MonoBehaviour
    {
        private readonly BagianAnomali[] bagian = new BagianAnomali[3];
        private readonly List<BagianAnomali> pelengkap = new List<BagianAnomali>();
        private float hitungGlitch;
        private float kembaliBeku = -1f;
        private int bagianUji;
        private bool pulih;
        private Color warna;
        private SpriteRenderer cincin;

        public Vector2 Pusat { get; private set; }

        // Bangunan tinggi butuh pandangan yang lebih naik (tile).
        public static float Tinggi(string idMisi) => idMisi == "PAST_M8" || idMisi == "FUTURE_M12" ? 2f : idMisi == "LOST_M14" || idMisi == "LOST_M16" ? 1f : 0f;

        public static AnomaliView Buat(Transform induk, MisiData misi, Vector2 pusat)
        {
            var go = new GameObject("Anomali_" + misi.IdMisi);
            go.transform.SetParent(induk, false);
            go.transform.position = pusat + new Vector2(0f, 0.6f);
            var v = go.AddComponent<AnomaliView>();
            v.Pusat = pusat;
            v.warna = UiKode.WarnaDunia(misi.IdDunia);
            v.cincin = AlatDunia.Gambar(go.transform, "Cincin", "Efek/Cincin", new Vector2(0f, 0f), AlatDunia.UrutLantai, true);
            v.Susun(misi.IdMisi);
            return v;
        }

        private void Tambah(int ke, BagianAnomali b, float x, float y)
        {
            b.Siapkan(transform, new Vector2(x, y));
            if (ke >= 0 && bagian[ke] == null) bagian[ke] = b;
            else
            {
                pelengkap.Add(b);
                ikut.Add(ke);
            }
        }

        private readonly List<int> ikut = new List<int>();

        private void Latar(string path, float x, float y, int geser = -20) =>
            AlatDunia.Gambar(transform, "Latar", path, new Vector2(x, y), AlatDunia.Urut(transform.position.y + y) + geser);

        private static Vector2 P(float x, float y) => new Vector2(x, y);

        private void Susun(string id)
        {
            Color api = UiKode.Warna("#ffb347"), listrik = UiKode.Warna("#7ff0ff"), sihir = UiKode.Warna("#d9b0ff");
            var kotak = new Color(0.75f, 0.9f, 1f, 0.9f);
            switch (id)
            {
                case "PRESENT_M1": // lonceng, roda gigi, jam
                    Latar("Objek/Tiang", -3.2f, 1.6f);
                    Tambah(0, new Bandul("Objek/Lonceng", 1.35f, true), -3.2f, 2.85f);
                    Tambah(1, new RodaGigi(2), 2.2f, 1f);
                    Tambah(2, new JamBesar(), -0.2f, 2.1f);
                    break;
                case "PRESENT_M2": // air mancur, merpati, penari
                    Latar("Prop/Present_Fountain", 0f, -0.5f);
                    Tambah(0, new Pancuran(34, 1.7f, 2.4f, "Tetes", kotak), 0f, 2.3f);
                    Tambah(1, new Rombongan(new[] { "Hewan/Merpati_Diam", "Hewan/Merpati_Diam", "Hewan/Merpati_Diam", "Hewan/Merpati_Diam" }, 0.9f, 0f, new[] { "Hewan/Merpati_A", "Hewan/Merpati_B" }, true), -3.6f, -0.6f);
                    Tambah(2, new Rombongan(new[] { "Tokoh/Petani", "Tokoh/Present_Clara", "Tokoh/Anak" }, 1.2f, 0.45f), 4f, -0.4f);
                    break;
                case "PRESENT_M3": // adonan jadi roti, oven, pembeli
                    Latar("Objek/Oven", -2.4f, 1.1f);
                    Tambah(0, new Jadi("Objek/Adonan", "Objek/Roti", 3, 1.5f), 0.9f, 0.3f);
                    Tambah(1, new Cuaca(P(1.2f, 2.4f), P(0f, 1.4f), new Color(0.2f, 0.18f, 0.22f, 0.8f), "Kotak3", true), -2.4f, 2.2f);
                    Tambah(1, new Nyala(api, 3f, true, P(0f, 0f)), -2.4f, 0.9f);
                    Tambah(2, new Rombongan(new[] { "Tokoh/Anak", "Tokoh/Petani" }, 1.2f, 0.4f), 4f, -0.2f);
                    break;
                case "PRESENT_M4": // jam stasiun, roda, kereta uap
                    Tambah(0, new JamBesar(), -3.6f, 2.1f);
                    Tambah(1, new RodaGigi(2), 2.7f, 0.2f);
                    Tambah(2, new Lintasan("Bangunan/Present_SteamTrain", 3.6f, 0.8f, 3f, 0f, true, 0.55f), 0f, 0.8f);
                    break;
                case "PAST_M5": // panji tumbang, pencuri, lapak berdiri lagi
                    Tambah(0, new Tumbang("Prop/Past_Panji"), -3.2f, 0.2f);
                    Tambah(1, new Lintasan("Tokoh/Pertapa", 3.4f, 0f, 2.2f), 3.8f, -0.8f);
                    Tambah(2, new Jadi("Prop/Past_Peti", "Bangunan/Past_Lapak"), 0.4f, 0f);
                    break;
                case "PAST_M6": // lentera berayun lalu meteor lewat, tamu, semua lentera
                    Latar("Objek/Tiang", 0f, 1.6f);
                    Tambah(0, new Bandul("Objek/Lentera", 1.3f, false), 0f, 2.85f);
                    Tambah(0, new Lintasan("Objek/Meteor", 8f, 0f, 5f, 1.6f), 0f, 4.2f);
                    Tambah(1, new Rombongan(new[] { "Tokoh/Isolde", "Tokoh/Doran", "Tokoh/Anak", "Tokoh/Corvin" }, 1.1f, 0.4f), 4f, -0.4f);
                    Tambah(2, new Nyala(api, 4f, true, P(-4f, 2.6f), P(-2.4f, 3f), P(2.6f, 3.2f), P(6f, 3f)) { Rupa = "Prop/Past_Obor" }, 0f, 0f);
                    break;
                case "PAST_M7": // murid pergi sebelum rak roboh, pintu, rak
                    Tambah(0, new Lintasan("Tokoh/Anak", 3.4f, 0f, 2.6f), -3.4f, -0.8f);
                    Tambah(0, new Tumbang("Prop/Past_Rak"), 0.6f, 0.3f);
                    Tambah(1, new Jadi("Prop/Past_Peti", "Prop/Past_Lengkung"), -3.4f, 0.6f);
                    Tambah(2, new Jadi("Prop/Past_Tong", "Prop/Past_Rak", 2, 1.9f), 3.4f, 0.4f);
                    break;
                case "PAST_M8": // mercusuar, catatan jaga, hujan reda
                    Latar("Bangunan/Past_Mercusuar", 0f, 0f);
                    Tambah(0, new Nyala(api, 7f, true, P(0f, 5.6f)), 0f, 0f);
                    Tambah(1, new Jadi("Prop/Past_Tong", "Tokoh/Isolde"), -2.8f, 0f);
                    Tambah(2, new Cuaca(P(11f, 6f), P(-1f, -7f), new Color(0.6f, 0.78f, 1f, 0.8f), "Tetes", true), 0f, 0.2f);
                    break;
                case "FUTURE_M9": // jembatan rancangan, lampu malam, robot
                    Tambah(0, new Jadi(null, "Prop/Future_Pagar", 6, 1.5f), 0f, 1.6f);
                    Tambah(0, new Jadi(null, "Prop/Future_Panel", 2, 7.6f), 0f, 0.4f);
                    Tambah(1, new Nyala(listrik, 3.4f, false, P(-3.8f, 2f), P(-1.3f, 2.2f), P(1.3f, 2.2f), P(3.8f, 2f)), 0f, 0f);
                    Tambah(2, new Rombongan(new[] { "Tokoh/Robo", "Hewan/Robo_A", "Tokoh/Robo", "Hewan/Robo_B" }, 1.3f, 0.3f), 0f, 0.2f);
                    break;
                case "FUTURE_M10": // trem, jam papan, bel trem
                    Tambah(0, new Lintasan("Prop/Future_Trem", 5f, 0f, 4f, turun: 0.27f), 0f, 0.6f);
                    Tambah(1, new JamBesar(), -3.4f, 3.4f);
                    Latar("Objek/Tiang", 3.6f, 3f);
                    Tambah(2, new Bandul("Objek/Lonceng", 1.35f, true), 3.6f, 4.25f);
                    break;
                case "FUTURE_M11": // baterai, daya kota, lampu
                    Tambah(0, new Pengisi("Prop/Future_Baterai", 3), 0f, 0f);
                    Tambah(1, new Gelombang("Efek/Kotak2", 12, 8f), 0f, 3.9f);
                    Tambah(2, new Nyala(listrik, 4f, true, P(-5f, 4f), P(-3.6f, 3.2f), P(3.6f, 3.2f), P(5f, 4f)) { Rupa = "Prop/Future_Lampu" }, 0f, 0f);
                    break;
                case "FUTURE_M12": // menara surya berputar
                    Latar("Bangunan/Future_MenaraSurya", 0f, 0f);
                    Tambah(0, new Gelombang("Objek/Pecahan", 5, 5f, true), 0f, 5.6f);
                    Tambah(1, new JamBesar(), -4.2f, 3f);
                    Tambah(2, new Nyala(api, 6f, true, P(0f, 5.6f), P(-2f, 1f), P(2f, 1f)), 0f, 0f);
                    break;
                case "LOST_M13": // surat, segel, singgasana
                    Latar("Prop/Lost_Pilar", -3.4f, 0.2f);
                    Latar("Prop/Lost_Pilar", 3.4f, 0.2f);
                    Tambah(0, new Melayang("Prop/Lost_Surat", 1.3f), 0f, 0.4f);
                    Tambah(1, new Nyala(sihir, 4f, true, P(-3.4f, 2.4f), P(3.4f, 2.4f)), 0f, 0f);
                    Tambah(2, new Gelombang("UI/Ikon_Bintang", 6, 5f, true), 0f, 3.4f);
                    break;
                case "LOST_M14": // pulau melayang, batu, bintang
                    Tambah(0, new Melayang("Bangunan/Lost_Pulau", 1.5f), 0f, 0f);
                    Tambah(1, new Melayang("Prop/Lost_Kristal", 1.1f, 2, 7.4f), 0f, -0.2f);
                    Tambah(2, new Gelombang("UI/Ikon_Bintang", 9, 8f, true), 0f, 3.6f);
                    break;
                case "LOST_M15": // jembatan yang tidak pernah ada
                    Tambah(0, new Jadi(null, "Prop/Lost_Jembatan", 4, 1.09f, 0.75f), 0f, 0.4f);
                    Tambah(1, new Tumbang("Prop/Lost_Pilar"), -4.4f, 0.2f);
                    Tambah(2, new Rombongan(new[] { "Tokoh/Dirigen", "Tokoh/Kesatria", "Tokoh/Pertapa" }, 1.4f, 0.3f), 4.2f, 0f);
                    break;
                default: // LOST_M16: paduan suara
                    Latar("Bangunan/Lost_Panggung", 0f, 1f);
                    Tambah(0, new Gelombang("Efek/Kotak3", 16, 10f), 0f, 6f);
                    Tambah(1, new Rombongan(new[] { "Prop/Lost_Penyanyi", "Prop/Lost_Penyanyi", "Prop/Lost_Penyanyi" }, 1.5f, 0.25f), 0f, -0.2f);
                    Tambah(2, new Nyala(sihir, 4f, true, P(-4f, 0.8f), P(-2f, 0.2f), P(2f, 0.2f), P(4f, 0.8f)), 0f, 0f);
                    break;
            }
        }

        private IEnumerable<BagianAnomali> Milik(int ke)
        {
            if (bagian[ke] != null) yield return bagian[ke];
            for (int i = 0; i < pelengkap.Count; i++) if (ikut[i] == ke) yield return pelengkap[i];
        }

        // Memperlihatkan akibat satu mantra. Bila bukan mantra yang tepat, objek kembali beku setelah beberapa detik.
        public void Terapkan(int ke, EfekWaktu efek, bool tepat)
        {
            foreach (BagianAnomali b in Milik(ke)) b.Atur(efek);
            bagianUji = ke;
            kembaliBeku = tepat ? -1f : 4.2f;
        }

        public void Pulihkan(bool langsung)
        {
            pulih = true;
            foreach (BagianAnomali b in bagian) b?.Pulihkan(langsung);
            foreach (BagianAnomali b in pelengkap) b.Pulihkan(langsung);
            cincin.color = new Color(warna.r, warna.g, warna.b, 0.35f);
        }

        private void Update()
        {
            if (Camera.main != null && Vector2.Distance(Camera.main.transform.position, Pusat) > 26f) return;
            float dt = Time.deltaTime;
            foreach (BagianAnomali b in bagian) b?.Perbarui(dt);
            foreach (BagianAnomali b in pelengkap) b.Perbarui(dt);
            if (kembaliBeku > 0f)
            {
                kembaliBeku -= dt;
                if (kembaliBeku <= 0f)
                {
                    foreach (BagianAnomali b in Milik(bagianUji)) b.Atur(EfekWaktu.Beku);
                }
            }

            if (pulih) return;
            // Gangguan waktu: kotak kecil muncul acak di sekitar objek.
            cincin.color = new Color(0.6f, 0.8f, 1f, Mathf.FloorToInt(Time.time * 3f) % 2 == 0 ? 0.6f : 0.35f);
            hitungGlitch -= dt;
            if (hitungGlitch <= 0f)
            {
                hitungGlitch = 0.12f;
                Vector2 p = Pusat + new Vector2(Random.Range(-5.5f, 5.5f), Random.Range(-1.5f, 4.5f));
                PartikelPiksel.Pancar(p, new Vector2(0f, 0.5f), 0f, 0.5f, Random.value < 0.5f ? new Color(0.5f, 0.95f, 1f, 0.9f) : new Color(1f, 0.5f, 0.9f, 0.9f), "Kotak" + Random.Range(1, 4));
            }
        }
    }
}
