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

        // Bangunan tinggi butuh pandangan yang lebih naik (meter).
        public static float Tinggi(string idMisi) => idMisi == "PAST_M8" || idMisi == "FUTURE_M12" ? 4f : idMisi == "LOST_M14" || idMisi == "LOST_M16" ? 1.6f : 0f;

        public static AnomaliView Buat(Transform induk, MisiData misi, Vector2 pusat)
        {
            var go = new GameObject("Anomali_" + misi.IdMisi);
            go.transform.SetParent(induk, false);
            go.transform.position = AlatDunia.D(pusat) + new Vector3(0f, 0f, 1.2f);
            var v = go.AddComponent<AnomaliView>();
            v.Pusat = pusat;
            v.warna = UiKode.WarnaDunia(misi.IdDunia);
            v.cincin = AlatDunia.Pendar(go.transform, "Efek/LingkaranSihir", new Vector3(0f, 0.06f, -0.4f), Color.white, 7.5f, true);
            v.Susun(misi.IdMisi);
            return v;
        }

        private void Tambah(int ke, BagianAnomali b, float x, float y, float z = 0f)
        {
            b.Siapkan(transform, new Vector3(x, y, z));
            if (ke >= 0 && bagian[ke] == null) bagian[ke] = b;
            else
            {
                pelengkap.Add(b);
                ikut.Add(ke);
            }
        }

        private readonly List<int> ikut = new List<int>();

        private void Latar(string path, float x, float z = 0f, float skala = 1f) => AlatDunia.Model(transform, path, new Vector3(x, 0f, z), 0f, skala);

        private static Vector3 P(float x, float y, float z = 0f) => new Vector3(x, y, z);

        // Angka = (x, tinggi, kedalaman) dalam meter dari pusat pelataran. Kedalaman negatif lebih dekat ke kamera.
        private void Susun(string id)
        {
            Color api = UiKode.Warna("#ffb347"), listrik = UiKode.Warna("#7ff0ff"), sihir = UiKode.Warna("#d9b0ff");
            var air = new Color(0.75f, 0.92f, 1f, 0.9f);
            switch (id)
            {
                case "PRESENT_M1": // lonceng, roda gigi, jam
                    Latar("Objek/Gantungan", -3.4f);
                    Tambah(0, new Bandul("Objek/Lonceng", 1.3f, true), -3.4f, 2.85f);
                    Tambah(1, new RodaGigi(2), 2.5f, 1.1f);
                    Tambah(2, new JamBesar(), -0.2f, 2.6f, 0.4f);
                    break;
                case "PRESENT_M2": // air mancur, merpati, penari
                    Latar("Prop/Present_AirMancur", 0f, 0f, 1.15f);
                    Tambah(0, new Pancuran(44, 1.6f, 1.7f, "Tetes", air), 0f, 2.9f);
                    Tambah(1, new Rombongan(new[] { "Satwa/Merpati", "Satwa/Merpati", "Satwa/Merpati", "Satwa/Merpati", "Satwa/Merpati" }, 0.7f, null, true), -4f, 0f, -1f);
                    Tambah(2, new Rombongan(new[] { "Tokoh/Petani", "Tokoh/Present_Clara", "Tokoh/Anak" }, 1.2f), 4.4f, 0f, -0.8f);
                    break;
                case "PRESENT_M3": // adonan jadi roti, oven, pembeli
                    Latar("Prop/Oven", -2.6f, 0.4f, 1.1f);
                    Latar("Prop/Present_Bangku", 0.9f, -0.1f, 1.2f);
                    Tambah(0, new Jadi("Objek/Adonan", "Objek/Roti", 3, 0.75f), 0.9f, 0.9f, -0.15f);
                    Tambah(1, new Cuaca(P(1.2f, 2.4f), P(0f, 1.4f), new Color(0.2f, 0.18f, 0.22f, 0.8f), "Asap", true), -2.6f, 3.2f, 0.6f);
                    Tambah(1, new Nyala(api, 5f, true, P(0f, 0f)), -2.6f, 1.05f, -0.9f);
                    Tambah(2, new Rombongan(new[] { "Tokoh/Anak", "Tokoh/Petani" }, 1.2f, "Idle_Talking_Loop"), 4.2f, 0f, -0.4f);
                    break;
                case "PRESENT_M4": // jam stasiun, roda, kereta uap
                    Tambah(0, new JamBesar(), -4.6f, 2.8f, -0.6f);
                    Tambah(1, new RodaGigi(2), 4.2f, 1.1f, -1.4f);
                    Tambah(2, new Lintasan("Prop/Present_Kereta", 5f, 0.8f, 3f, 0f, true), 0f, 0f, 0.9f);
                    break;
                case "PAST_M5": // panji tumbang, pencuri, lapak berdiri lagi
                    Tambah(0, new Tumbang("Prop/Past_Panji"), -4.4f, 0f);
                    Tambah(1, new Lintasan("Tokoh/Pertapa", 3.4f, 0f, 3.4f), 4f, 0f, -1.4f);
                    Tambah(2, new Jadi("Prop/Past_Peti", "Bangunan/Past_Lapak"), 0.6f, 0f, 0.3f);
                    break;
                case "PAST_M6": // lentera berayun lalu meteor lewat, tamu, semua lentera
                    Latar("Objek/Gantungan", 0f);
                    Tambah(0, new Bandul("Objek/Lentera", 1.2f, false), 0f, 2.85f);
                    Tambah(0, new Lintasan("Objek/Meteor", 9f, 0f, 5f, 1.8f), 0f, 5.2f, 3f);
                    Tambah(1, new Rombongan(new[] { "Tokoh/Isolde", "Tokoh/Doran", "Tokoh/Anak", "Tokoh/Corvin" }, 1.1f), 4f, 0f, -0.8f);
                    Tambah(2, new Nyala(api, 6f, true, P(-4.6f, 2.2f, 0.2f), P(-2.4f, 2.2f, 1f), P(2.4f, 2.2f, 1.2f), P(6.4f, 2.2f, 0.4f)) { Rupa = "Prop/Past_Obor" }, 0f, 0f);
                    break;
                case "PAST_M7": // murid pergi sebelum rak roboh, pintu, rak
                    Tambah(0, new Lintasan("Tokoh/Anak", 3.4f, 0f, 3.6f), -3.4f, 0f, -1.6f);
                    Tambah(0, new Tumbang("Prop/Past_Rak"), 0f, 0f);
                    Tambah(1, new Jadi("Prop/Past_Peti", "Prop/Past_Lengkung"), -3.8f, 0f, 0.6f);
                    Tambah(2, new Jadi("Prop/Past_Tong", "Prop/Past_Rak", 2, 1.8f), 4.2f, 0f, 0.4f);
                    break;
                case "PAST_M8": // mercusuar, catatan jaga, hujan reda
                    Latar("Bangunan/Past_Mercusuar", 0f, 2.6f);
                    Tambah(0, new Nyala(api, 16f, true, P(0f, 11.9f, 1.4f)), 0f, 0f);
                    Tambah(1, new Jadi("Prop/Past_Tong", "Tokoh/Isolde"), -3f, 0f);
                    Tambah(2, new Cuaca(P(13f, 9f), P(-1f, -10f), new Color(0.7f, 0.85f, 1f, 0.8f), "Tetes", true), 0f, 0.2f);
                    break;
                case "FUTURE_M9": // jembatan rancangan, lampu malam, robot
                    Tambah(0, new Jadi(null, "Prop/Future_Pagar", 3, 3.9f), 0f, 0f, 1.4f);
                    Tambah(0, new Jadi(null, "Prop/Future_Panel", 2, 8.4f), 0f, 0f, 0.6f);
                    Tambah(1, new Nyala(listrik, 6f, false, P(-3.8f, 3.4f), P(-1.3f, 3.4f), P(1.3f, 3.4f), P(3.8f, 3.4f)) { Rupa = "Prop/Future_Lampu" }, 0f, 0f, 0.8f);
                    Tambah(2, new Rombongan(new[] { "Tokoh/Robo", "Satwa/RoboAnjing", "Tokoh/Robo", "Satwa/RoboAnjing" }, 1.4f, "TreeChopping_Loop"), 0f, 0f, -0.4f);
                    break;
                case "FUTURE_M10": // trem, jam papan, bel trem
                    Tambah(0, new Lintasan("Prop/Future_Trem", 6.5f, 0f, 4.4f), 0f, 0.15f, 1f);
                    Tambah(1, new JamBesar(), -4f, 2.8f, -0.8f);
                    Latar("Objek/Gantungan", 4.2f, -0.9f);
                    Tambah(2, new Bandul("Objek/Lonceng", 1.3f, true), 4.2f, 2.85f, -0.9f);
                    break;
                case "FUTURE_M11": // baterai, daya kota, lampu
                    Tambah(0, new Pengisi("Prop/Future_Baterai", 3), 0f, 0f);
                    Tambah(1, new Gelombang("Efek/Pendar", 14, 8f), 0f, 4.1f);
                    Tambah(2, new Nyala(listrik, 7f, true, P(-5f, 3.5f, -0.6f), P(-3.6f, 3.5f, 1.2f), P(3.6f, 3.5f, 1.2f), P(5f, 3.5f, -0.6f)) { Rupa = "Prop/Future_Lampu" }, 0f, 0f);
                    break;
                case "FUTURE_M12": // menara surya berputar
                    Latar("Bangunan/Future_MenaraSurya", 0f, 2.4f);
                    Tambah(0, new Gelombang("Objek/Pecahan", 5, 6f, true), 0f, 5.4f, 2.4f);
                    Tambah(1, new JamBesar(), -4.4f, 2.8f, -0.4f);
                    Tambah(2, new Nyala(api, 13f, true, P(0f, 11.4f, 0.4f), P(-2.2f, 1.2f), P(2.2f, 1.2f)), 0f, 0f);
                    break;
                case "LOST_M13": // surat, segel, singgasana
                    Latar("Prop/Lost_Pilar", -3.6f, 0.6f);
                    Latar("Prop/Lost_Pilar", 3.6f, 0.6f);
                    Tambah(0, new Melayang("Prop/Lost_Surat", 1.3f), 0f, 0.1f);
                    Tambah(1, new Nyala(sihir, 6f, true, P(-3.6f, 4.3f), P(3.6f, 4.3f)), 0f, 0f, 0.6f);
                    Tambah(2, new Gelombang("UI/Ikon_Bintang", 6, 5f, true), 0f, 3.7f);
                    break;
                case "LOST_M14": // pulau melayang, batu, bintang
                    Tambah(0, new Melayang("Bangunan/Lost_Pulau", 4.4f), 0f, 0f, 2.6f);
                    Tambah(1, new Melayang("Prop/Lost_Kristal", 1.1f, 2, 7.8f), 0f, 0f);
                    Tambah(2, new Gelombang("UI/Ikon_Bintang", 9, 9f, true), 0f, 7.6f, 2.6f);
                    break;
                case "LOST_M15": // jembatan yang tidak pernah ada
                    Tambah(0, new Jadi(null, "Prop/Lost_Jembatan", 5, 1.98f, 0.32f), 0f, 0.4f, 1f);
                    Tambah(1, new Tumbang("Prop/Lost_Pilar"), -5f, 0f, -0.8f);
                    Tambah(2, new Rombongan(new[] { "Tokoh/Dirigen", "Tokoh/Kesatria", "Tokoh/Pertapa" }, 1.4f, "TreeChopping_Loop"), 3f, 0f, -1.2f);
                    break;
                default: // LOST_M16: paduan suara
                    Latar("Bangunan/Lost_Panggung", 0f, 1.6f);
                    Tambah(0, new Gelombang("Efek/Nada", 16, 10f), 0f, 5.4f, -0.4f);
                    Tambah(1, new Rombongan(new[] { "Tokoh/Penyanyi_0", "Tokoh/Penyanyi_1", "Tokoh/Penyanyi_2" }, 1.8f, "Idle_Talking_Loop") { Bernyanyi = true }, 0f, 0.55f, 1.2f);
                    Tambah(2, new Nyala(sihir, 6f, true, P(-4f, 1f), P(-2f, 0.8f), P(2f, 0.8f), P(4f, 1f)), 0f, 0f, -0.8f);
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
            if (KameraDunia.Aktif != null && Vector2.Distance(AlatDunia.Datar(KameraDunia.Aktif.Titik), Pusat) > 48f) return;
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
                Vector3 p = AlatDunia.D(Pusat, Random.Range(0.3f, 4.5f)) + new Vector3(Random.Range(-6f, 6f), 0f, Random.Range(-3f, 4f));
                Partikel.Pancar(p, new Vector3(0f, 0.5f, 0f), 0f, 0.6f, Random.value < 0.5f ? new Color(0.5f, 0.95f, 1f, 0.9f) : new Color(1f, 0.5f, 0.9f, 0.9f), "Serpih", 0.3f);
            }
        }
    }
}
