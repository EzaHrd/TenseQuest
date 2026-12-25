using System;
using TenseQuest.Model;
using UnityEngine;

namespace TenseQuest.View
{
    internal enum JenisSenjata { Pedang, Tongkat }

    // Bagian bertarung pemain: pedang jarak dekat, tongkat jam jarak jauh, tiga pukulan beruntun, dan Ledakan Waktu saat klik ditahan.
    internal partial class PemainDuniaView
    {
        private const float LamaIsi = 1f;         // detik menahan klik sampai Ledakan Waktu
        private const float JedaLedakan = 6f;
        private const float JariLedakan = 5.4f;
        private const float LamaSiaga = 3.2f;     // detik senjata tetap di tangan setelah serangan terakhir

        // Satu ayunan: gerakan, laju, saat mengenai, lama, jangkauan, setengah sudut, kekuatan.
        private readonly struct Ayunan
        {
            public readonly string Klip;
            public readonly float Mulai, Laju, Kena, Lama, Jauh, Sudut, Maju;
            public readonly int Kuat;

            public Ayunan(string klip, float mulai, float laju, float kena, float lama, float jauh, float sudut, float maju, int kuat)
            {
                Klip = klip;
                Mulai = mulai;
                Laju = laju;
                Kena = kena;
                Lama = lama;
                Jauh = jauh;
                Sudut = sudut;
                Maju = maju;
                Kuat = kuat;
            }
        }

        private static readonly Ayunan[] TebasPedang =
        {
            new Ayunan("Sword_Regular_A", 0f, 1.25f, 0.13f, 0.34f, 2.5f, 80f, 6.5f, 2),
            new Ayunan("Sword_Regular_B", 0f, 1.4f, 0.15f, 0.36f, 2.5f, 80f, 6.5f, 2),
            new Ayunan("Punch_Cross", 0.1f, 1.35f, 0.20f, 0.52f, 3.6f, 38f, 12f, 3)
        };

        private static readonly Ayunan[] AyunTongkat =
        {
            new Ayunan("Sword_Regular_A", 0f, 1.35f, 0.16f, 0.32f, 0f, 0f, 1.2f, 1),
            new Ayunan("Sword_Regular_B", 0f, 1.5f, 0.17f, 0.34f, 0f, 0f, 1.2f, 1),
            new Ayunan("Spell_Simple_Shoot", 0f, 1.35f, 0.18f, 0.50f, 0f, 0f, -2.2f, 3)
        };

        private PegangSenjata pedang, tongkat;
        private JejakSenjata jejakPedang, jejakTongkat;
        private LingkaranJam lingkaranIsi;
        private int kombo;
        private float sisaAyun, sisaKombo, tundaKena = -1f, sisaSiaga, isi, jedaLedakan, sisaPaksa, lamaTahan;
        private bool antreSerang, sudahLedak;
        private Ayunan ayun;
        private JenisSenjata senjataAyun;

        public JenisSenjata Senjata { get; private set; } = JenisSenjata.Pedang;
        public int SisaLedakan => Mathf.CeilToInt(Mathf.Max(0f, jedaLedakan)); // detik sampai Ledakan Waktu siap lagi
        public bool TanganPenuh { get; set; }                                 // duel: senjata selalu di tangan
        public PegangSenjata Pegangan => Senjata == JenisSenjata.Pedang ? pedang : tongkat;
        public JejakSenjata Jejaknya => Senjata == JenisSenjata.Pedang ? jejakPedang : jejakTongkat;

        private static Color WarnaPedang => new Color(0.32f, 0.85f, 1.25f);
        private static Color WarnaTongkat
        {
            get
            {
                Color c = JejakMantra.Warna(SesiGame.Kampanye.Jejak, 0);
                Color.RGBToHSV(c, out _, out float jenuh, out _);
                return jenuh < 0.25f ? new Color(1.25f, 0.82f, 0.3f) : c; // jejak putih memakai emas jam supaya bentuknya terbaca
            }
        }

        private void SiapkanSenjata()
        {
            pedang = PegangSenjata.Pasang(tokoh, "Objek/Pedang", 1.05f);
            tongkat = PegangSenjata.Pasang(tokoh, "Objek/TongkatJam", 1.12f);
            jejakPedang = JejakSenjata.Pasang(pedang, WarnaPedang);
            jejakTongkat = JejakSenjata.Pasang(tongkat, WarnaTongkat);
            pedang.DiTangan = tongkat.DiTangan = false;
            Pakai(Senjata, false);
        }

        public void Pakai(JenisSenjata s, bool tampil = true)
        {
            bool ganti = s != Senjata;
            Senjata = s;
            pedang.Tampak(s == JenisSenjata.Pedang);
            tongkat.Tampak(s == JenisSenjata.Tongkat);
            if (!tampil || !ganti) return;
            kombo = 0;
            sisaSiaga = LamaSiaga;
            Suara.Sfx(JenisSfx.GantiSenjata);
            Color c = s == JenisSenjata.Pedang ? WarnaPedang : WarnaTongkat;
            Vector3 p = tokoh.Tulang(HumanBodyBones.RightHand).position;
            Partikel.Pancar(p, Vector3.zero, 0f, 0.22f, c, "Kilat", 0.7f, 1.6f);
            for (int i = 0; i < 12; i++) Partikel.Pancar(p + UnityEngine.Random.insideUnitSphere * 0.3f, UnityEngine.Random.insideUnitSphere * 1.6f + Vector3.up, 0f, 0.5f, c, i % 2 == 0 ? "Bintang" : "Pendar", 0.24f);
        }

        // Menghentikan ayunan dan pengisian, misalnya saat terpental atau berguling.
        private void BatalSerang()
        {
            sisaAyun = 0f;
            tundaKena = -1f;
            antreSerang = false;
            PadamkanIsi();
        }

        private void PadamkanIsi()
        {
            isi = lamaTahan = 0f;
            if (lingkaranIsi != null) lingkaranIsi.Padam = true;
            lingkaranIsi = null;
        }

        private void Tempur(float dt, bool tekan, bool tahan, bool tukar, int pilih)
        {
            sisaAyun -= dt;
            sisaKombo -= dt;
            sisaPaksa -= dt;
            jedaLedakan -= dt;
            sisaSiaga -= dt;
            if (tundaKena >= 0f)
            {
                tundaKena -= dt;
                if (tundaKena < 0f) Kenakan();
            }

            if (pilih >= 0 && pilih != (int)Senjata || tukar) Pakai(pilih >= 0 ? (JenisSenjata)pilih : Senjata == JenisSenjata.Pedang ? JenisSenjata.Tongkat : JenisSenjata.Pedang);
            bool boleh = Tembak != null && sisaGuling <= 0f && sisaTerpental <= 0f && !dikunci;
            if (!boleh)
            {
                if (isi > 0f || antreSerang) BatalSerang();
            }
            else
            {
                if (tekan) antreSerang = true;
                lamaTahan = tahan ? lamaTahan + dt : 0f;
                if (!tahan) sudahLedak = false;
                // Selama Ledakan Waktu belum siap, menahan klik berarti menyerang terus.
                if (tahan && lamaTahan > 0.3f && !sudahLedak && jedaLedakan <= 0f) Isi(dt);
                else
                {
                    if (isi > 0f) PadamkanIsi();
                    if ((antreSerang || tahan && lamaTahan > 0.3f) && sisaAyun <= 0f) Ayun();
                }
            }

            bool tangan = TanganPenuh || sisaPaksa > 0f || sisaSiaga > 0f && !dikunci;
            pedang.DiTangan = tongkat.DiTangan = tangan;
        }

        // ---------- Tiga pukulan beruntun ----------
        private void Ayun()
        {
            antreSerang = false;
            kombo = sisaKombo > 0f ? (kombo + 1) % 3 : 0;
            Bidik = CariBidik();
            Hajar(Senjata, kombo, true);
        }

        // Dipakai juga oleh duel: memainkan satu ayunan lengkap dengan jejak dan bunyinya.
        private void Hajar(JenisSenjata s, int k, bool maju)
        {
            senjataAyun = s;
            ayun = (s == JenisSenjata.Pedang ? TebasPedang : AyunTongkat)[k];
            kombo = k;
            sisaAyun = ayun.Lama;
            sisaKombo = ayun.Lama + 0.45f;
            sisaSiaga = LamaSiaga;
            tundaKena = ayun.Kena;
            Vector2 d = AlatDunia.Datar(Bidik);
            tokoh.AturEkspresi(Ekspresi.Marah, 0.5f);
            if (s == JenisSenjata.Pedang)
            {
                Palingkan(d);
                hadap = Mathf.LerpAngle(hadap, hadapTuju, 0.7f);
                tokoh.Sekali(ayun.Klip, ayun.Laju, 0.05f, 1f, null, ayun.Mulai);
                if (maju) dorongan = AlatDuniaArah(d.normalized) * JarakMaju(ayun.Maju);
                Suara.Di(k == 2 ? JenisSfx.TebasKuat : JenisSfx.Tebas, Dada, 0.9f);
                jejakPedang.Nyala(ayun.Lama * 0.6f, ayun.Kena - 0.06f);
            }
            else
            {
                if (!Bergerak)
                {
                    Palingkan(d);
                    tokoh.Sekali(ayun.Klip, ayun.Laju, 0.05f, 1f, null, ayun.Mulai);
                }
                else tokoh.Atas(ayun.Klip, ayun.Laju, ayun.Lama, ayun.Mulai);

                sisaSihir = 0.55f;
                if (maju) dorongan += Bidik * ayun.Maju;
                jejakTongkat.Warnai(WarnaTongkat);
                if (k < 2) jejakTongkat.Nyala(ayun.Lama * 0.6f, ayun.Kena - 0.06f);
                if (k == 2) LingkaranJam.Buat(null, Kaki, 1.1f, WarnaTongkat).Sisa = 0.45f;
            }
        }

        // Lompatan kecil mendekat, tetapi berhenti tepat di depan sasaran.
        private float JarakMaju(float laju)
        {
            Sasaran s = Sasaran.Cari(Dada, Bidik, 6f, 50f);
            if (s == null) return laju * 0.7f;
            float sela = Vector2.Distance(AlatDunia.Datar(s.Pusat), Posisi) - s.Jari - 0.9f;
            return Mathf.Clamp(sela * 6.5f, 0f, laju * 1.6f); // dorongan meredam dengan tetapan 6,5 per detik, jadi jarak = laju / 6,5
        }

        private Vector3 Kaki => AtasTanah(Posisi);

        private void Kenakan()
        {
            Vector3 maju = AlatDuniaArah(AlatDunia.Datar(Bidik).normalized), p = Dada;
            if (senjataAyun == JenisSenjata.Tongkat)
            {
                Vector3 ujung = kombo == 2 ? tokoh.Tulang(HumanBodyBones.LeftHand).position + Bidik * 0.15f : tongkat.Ujung;
                if (Physics.Linecast(p, ujung, ~(1 << 2), QueryTriggerInteraction.Ignore)) ujung = p + Bidik * 0.5f;
                Partikel.Pancar(ujung, Vector3.zero, 0f, 0.14f, WarnaTongkat, "Semburan", 1.2f, 1.7f);
                TitikTembak = ujung;
                Tembak?.Invoke(ayun.Kuat);
                return;
            }

            if (kombo == 2) EfekTempur.Tusuk(p + maju * 0.5f, maju, ayun.Jauh, WarnaPedang);
            else EfekTempur.Sabit(p + Vector3.up * 0.05f, maju, kombo == 0 ? 34f : -30f, kombo == 0, 2.15f, WarnaPedang);
            Tebas(p, maju, ayun.Jauh, ayun.Sudut, ayun.Kuat);
        }

        public Vector3 TitikTembak { get; private set; }

        // Semua makhluk di depan bilah terkena, tetapi hanya satu sasaran teka-teki supaya kata lain tidak ikut tersentuh.
        private void Tebas(Vector3 p, Vector3 maju, float jauh, float sudut, int kuat)
        {
            int kena = 0;
            Sasaran satu = null;
            float dekat = float.MaxValue;
            foreach (Sasaran s in Sasaran.Semua.ToArray())
            {
                if (s == null || !s.Bisa) continue;
                Vector3 d = s.Pusat - p;
                float j = Mathf.Max(0f, d.magnitude - s.Jari);
                if (j > jauh || j > 0.6f && Vector3.Angle(new Vector3(d.x, 0f, d.z), maju) > sudut) continue;
                if (!(s is MakhlukView))
                {
                    if (j < dekat)
                    {
                        dekat = j;
                        satu = s;
                    }

                    continue;
                }

                Pukul(s, d, kuat);
                kena++;
            }

            if (satu != null)
            {
                Pukul(satu, satu.Pusat - p, kuat);
                kena++;
            }

            BendaLepas.Ledak(p + maju * (jauh * 0.5f) - Vector3.up * 0.6f, 1.7f, 2.6f + kuat);
            EfekDunia.Guncang(p + maju * 1.3f, maju, 0.9f);
            if (kena > 0)
            {
                Suara.Di(JenisSfx.PedangKena, p + maju, 1f);
                KameraDunia.Aktif?.Getar(0.08f + 0.04f * kuat);
                KameraDunia.Aktif?.Hentak(maju * (1.2f * kuat));
                Jeda.Henti(kuat >= 3 ? 0.085f : 0.05f);
                return;
            }

            // Bilah mengenai dinding atau batu: percikan kecil.
            if (!Physics.SphereCast(p - maju * 0.2f, 0.18f, maju, out RaycastHit h, 1.7f, ~(1 << 2 | 1 << PetaView.LapisBatas), QueryTriggerInteraction.Ignore)) return;
            if (h.rigidbody != null && !h.rigidbody.isKinematic) h.rigidbody.AddForceAtPosition(maju * Mathf.Min(170f, h.rigidbody.mass * 8f), h.point, ForceMode.Impulse);
            EfekTempur.Kena(h.point, h.normal, new Color(1f, 0.82f, 0.45f), 0.45f);
            Suara.Di(JenisSfx.BenturLogam, h.point, 0.45f);
        }

        private static void Pukul(Sasaran s, Vector3 arah, int kuat)
        {
            Vector3 d = arah.normalized, t = s.Pusat - d * (s.Jari * 0.5f);
            s.KenaKuat(d, t, kuat);
            EfekTempur.Kena(t, d, WarnaPedang, 0.7f + 0.2f * kuat);
        }

        // ---------- Ledakan Waktu ----------
        private void Isi(float dt)
        {
            Color c = Senjata == JenisSenjata.Pedang ? WarnaPedang : WarnaTongkat;
            if (isi <= 0f)
            {
                lingkaranIsi = LingkaranJam.Buat(null, Kaki, 1.7f, c);
                Suara.Di(JenisSfx.IsiDaya, Dada, 0.9f);
                sisaAyun = 0f;
                tundaKena = -1f;
            }

            isi += dt / (LamaIsi - 0.3f);
            sisaSiaga = LamaSiaga;
            lingkaranIsi.transform.position = Kaki + Vector3.up * 0.06f;
            lingkaranIsi.Isi = isi;
            lingkaranIsi.Laju = 0.5f + isi * 3f;
            lingkaranIsi.Jari = 1.7f + isi * 0.5f;
            if (Time.frameCount % 2 == 0)
            {
                float a = UnityEngine.Random.value * 6.28f;
                Vector3 o = Kaki + new Vector3(Mathf.Cos(a) * 2.1f, 0.15f, Mathf.Sin(a) * 2.1f);
                Partikel.Pancar(o, (Dada - o) * 2.4f + Vector3.up * 0.6f, 0f, 0.36f, c, "Goresan", 0.4f, 0.1f);
            }

            if (tokoh.Kain != null) tokoh.Kain.Tiupan = Vector3.up * (14f + 20f * isi);
            KameraDunia.Aktif?.Getar(0.02f + 0.03f * isi);
            if (isi < 1f) return;
            PadamkanIsi();
            sudahLedak = true;
            jedaLedakan = JedaLedakan;
            antreSerang = false;
            LedakkanWaktu(c);
        }

        private void LedakkanWaktu(Color c)
        {
            sisaAyun = 0.55f;
            sisaKombo = 0f;
            tokoh.Sekali("Sword_Regular_C", 2.3f, 0.05f, 0.62f);
            tokoh.AturEkspresi(Ekspresi.Marah, 0.8f);
            Jejaknya.Nyala(0.35f);
            Vector3 kaki = Kaki;
            EfekTempur.LedakanWaktu(kaki, JariLedakan, c);
            Suara.Sfx(JenisSfx.LedakDaya);
            KameraDunia.Aktif?.Getar(0.3f);
            KameraDunia.Aktif?.Sorot(9f, 0.35f);
            foreach (Sasaran s in Sasaran.Semua.ToArray())
            {
                if (!(s is MakhlukView) || !s.Bisa || Vector3.Distance(s.Pusat, Dada) - s.Jari > JariLedakan) continue;
                Vector3 d = (s.Pusat - Dada).normalized;
                s.KenaKuat(d, s.Pusat, 4);
                EfekTempur.Kena(s.Pusat, d, c, 1.2f);
            }

            BendaLepas.Ledak(kaki, JariLedakan, 6.5f);
            for (int i = 0; i < 8; i++)
            {
                var d = new Vector3(Mathf.Cos(i * 0.785f), 0f, Mathf.Sin(i * 0.785f));
                EfekDunia.Guncang(kaki + d * 2.2f, d, 1.4f);
                EfekDunia.Guncang(kaki + d * 4.2f, d, 1f);
            }

            Jeda.Henti(0.08f);
        }

        // ---------- Dipakai duel ----------
        // Satu ayunan untuk adegan duel, tanpa menyentuh sasaran dunia.
        public void PeragakanAyun(JenisSenjata s, int k, Vector3 ke)
        {
            if (Senjata != s) Pakai(s, false);
            Bidik = (ke - Dada).normalized;
            Hajar(s, k, false);
            tundaKena = -1f;
        }

        // Selama adegan, letak pemain diatur oleh duel dan fisika berjalan dimatikan.
        public bool Adegan
        {
            get => adegan;
            set
            {
                adegan = value;
                cc.enabled = !value;
                laju = dorongan = lajuTadi = Vector3.zero;
                diUdara = false;
            }
        }

        private bool adegan;
        private Vector3 lajuBadan => adegan ? Vector3.zero : cc.velocity;

        public void Letakkan(Vector3 p) => transform.position = p;

        public void HadapSegera(Vector3 titik)
        {
            Palingkan(AlatDunia.Datar(titik) - Posisi);
            hadap = hadapTuju;
        }

        public void Peragakan(string klip, float laju, float potong = 1f, float mulai = 0f) => tokoh.Sekali(klip, laju, 0.06f, potong, null, mulai);
    }
}
