using System;
using System.Collections.Generic;

namespace TenseQuest.Model
{
    public enum RankAkhir
    {
        C,
        B,
        A,
        S
    }

    // Progres seluruh kampanye: XP, statistik percobaan pertama, rank, dan kristal. Core murni.
    // Rumus (disepakati tim, ubah di sini saja):
    //   soal misi benar percobaan pertama  +10 XP
    //   langkah duel benar percobaan pertama +15 XP, ditambah bonus combo 5 XP per tingkat di atas 1 (maks +20)
    //   jawaban benar setelah salah          +0 XP
    //   rank dari persentase benar-pertama: S >= 90, A >= 75, B >= 50, selain itu C
    public class ProgresKampanyeModel
    {
        public const int XpSoalPertama = 10;
        public const int XpLangkahPertama = 15;
        public const int BonusComboPerTingkat = 5;
        public const int BonusComboMaks = 20;
        public const int JumlahKristalMaks = 4;

        private readonly HashSet<string> kristal = new HashSet<string>();

        public int Xp { get; private set; }
        public int JawabanBenar { get; private set; }
        public int BenarPercobaanPertama { get; private set; }

        public IReadOnlyCollection<string> Kristal => kristal;

        // Setiap kalimat yang berhasil disusun, urut waktu; bahan rapor.
        public List<CatatanLatihan> Catatan { get; } = new List<CatatanLatihan>();

        public HashSet<string> Pecahan { get; } = new HashSet<string>();
        public HashSet<string> Tantangan { get; } = new HashSet<string>();
        public HashSet<string> Teleport { get; } = new HashSet<string>();
        public string Kostum { get; set; } = "biru";
        public string Jejak { get; set; } = "cahaya";
        public bool IntroSudah { get; set; }

        public const int XpPecahan = 5;

        // true hanya saat pecahan itu baru pertama ditemukan.
        public bool AmbilPecahan(string id)
        {
            if (string.IsNullOrEmpty(id) || !Pecahan.Add(id)) return false;
            Xp += XpPecahan;
            return true;
        }

        public const int XpZona = 25;

        // Zona tantangan boleh diulang sepuasnya, tetapi hadiahnya sekali. true = baru pertama selesai.
        public bool SelesaikanZona(string idDunia, string idZona)
        {
            if (!Tantangan.Add(idDunia + ":" + idZona)) return false;
            Xp += XpZona;
            return true;
        }

        public bool ZonaSelesai(string idDunia, string idZona) => Tantangan.Contains(idDunia + ":" + idZona);

        public int JumlahZona
        {
            get
            {
                int n = 0;
                foreach (string t in Tantangan) if (t.IndexOf(':') > 0) n++;
                return n;
            }
        }

        public void CatatLatihan(CatatanLatihan c)
        {
            Catatan.Add(c);
            CatatSoalMisi(c.Percobaan == 1);
        }

        public void CatatSoalMisi(bool percobaanPertama)
        {
            JawabanBenar++;
            if (percobaanPertama)
            {
                BenarPercobaanPertama++;
                Xp += XpSoalPertama;
            }
        }

        public void CatatLangkahDuel(bool percobaanPertama, int combo)
        {
            JawabanBenar++;
            if (!percobaanPertama)
            {
                return;
            }

            BenarPercobaanPertama++;
            int bonus = Math.Min(BonusComboMaks, Math.Max(0, combo - 1) * BonusComboPerTingkat);
            Xp += XpLangkahPertama + bonus;
        }

        public bool DapatKristal(string idDunia) => !string.IsNullOrEmpty(idDunia) && kristal.Add(idDunia);

        public bool PunyaKristal(string idDunia) => kristal.Contains(idDunia);

        // Persentase 0..100 dari jawaban benar yang berhasil pada percobaan pertama.
        public float PersenBenarPertama => JawabanBenar == 0 ? 0f : 100f * BenarPercobaanPertama / JawabanBenar;

        public RankAkhir Rank
        {
            get
            {
                float p = PersenBenarPertama;
                if (p >= 90f) return RankAkhir.S;
                if (p >= 75f) return RankAkhir.A;
                if (p >= 50f) return RankAkhir.B;
                return RankAkhir.C;
            }
        }

        // Dipakai pemuat save.
        public void Pulihkan(int xp, int jawabanBenar, int benarPertama, IEnumerable<string> kristalDimiliki)
        {
            Xp = Math.Max(0, xp);
            JawabanBenar = Math.Max(0, jawabanBenar);
            BenarPercobaanPertama = Math.Max(0, Math.Min(benarPertama, JawabanBenar));
            kristal.Clear();
            if (kristalDimiliki != null)
            {
                foreach (string k in kristalDimiliki)
                {
                    if (!string.IsNullOrEmpty(k))
                    {
                        kristal.Add(k);
                    }
                }
            }
        }
    }
}
