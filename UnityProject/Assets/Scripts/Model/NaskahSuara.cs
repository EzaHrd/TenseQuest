using System.Collections.Generic;
using System.Text;

namespace TenseQuest.Model
{
    // Semua kalimat Inggris yang diucapkan di game beserta siapa yang mengucapkannya.
    // Rekaman dibuat dari daftar ini (menu TenseQuest/Suara/Tulis naskah, lalu Suara/bicara.py); nama berkasnya = Kunci(pembicara, teks).
    public static class NaskahSuara
    {
        public const string Pemain = "Pemain", Oliver = "Oliver", Narator = "Narator";

        public struct Ucapan
        {
            public string Pembicara, Teks;
        }

        // "Tokoh/Present_Clara" dan "Boss/Lyra" menjadi "Clara" dan "Lyra".
        public static string NamaPembicara(string sprite) => sprite.Substring(sprite.LastIndexOf('/') + 1).Replace("Present_", string.Empty);

        // FNV-1a 32 bit: pendek dan selalu sama di semua mesin.
        public static string Kunci(string pembicara, string teks)
        {
            uint h = 2166136261;
            foreach (byte b in Encoding.UTF8.GetBytes(pembicara + "|" + teks)) h = unchecked((h ^ b) * 16777619);
            return h.ToString("x8");
        }

        public static string TigaBentuk(KataKerja k) => $"{k.V1}, {k.V2}, {k.V3}.";

        public static List<Ucapan> Semua(KontenGame konten)
        {
            var hasil = new List<Ucapan>();
            var sudah = new HashSet<string>();
            void Tambah(string siapa, string teks)
            {
                if (!string.IsNullOrWhiteSpace(teks) && sudah.Add(siapa + "|" + teks)) hasil.Add(new Ucapan { Pembicara = siapa, Teks = teks });
            }

            foreach (string d in new[] { "PRESENT", "PAST", "FUTURE", "LOST" })
            {
                Tambah(Oliver, NaskahCerita.Sambutan(d).En);
                string boss = NamaPembicara(RupaTokoh.Boss(d));
                Tambah(boss, NaskahCerita.BossBuka(d).En);
                Tambah(boss, NaskahCerita.BossKalah(d).En);
                foreach (MoveAndChangeStep l in konten.LangkahBossUntukDunia(d))
                {
                    Tambah(boss, l.KalimatAwal);
                    Tambah(Pemain, l.GabungkanKalimatBenar());
                    Tambah(Oliver, l.GabungkanKalimatBenar());
                }

                var warga = new List<WargaData>();
                foreach (WargaData w in konten.Warga) if (w.IdDunia == d) warga.Add(w);
                string[] rupa = RupaTokoh.Warga(d);
                int n = PembangkitPeta.Bangun(d).Warga.Count;
                for (int i = 0; i < n && warga.Count > 0; i++) Tambah(NamaPembicara(rupa[i % rupa.Length]), warga[i % warga.Count].KalimatEn);
                foreach (MisiData m in konten.MisiUntukDunia(d))
                {
                    string siapa = NamaPembicara(RupaTokoh.Npc(m.Npc));
                    Tambah(siapa, m.DialogEn);
                    Tambah(siapa, NaskahCerita.TerimaKasih.En);
                    Tambah(Pemain, m.Petunjuk1);
                    Tambah(Pemain, m.Petunjuk2);
                    foreach (MantraData s in konten.MantraUntukMisi(m.IdMisi))
                    {
                        Tambah(Pemain, Kalimat.Gabung(s.Jawaban));
                        foreach (VarianMantra v in s.Varian) Tambah(Pemain, Kalimat.Gabung(v.Token));
                    }
                }

                Tambah(Narator, DataZona.Cerita(d, "ZONA7").En);
                Tambah(Narator, DataZona.Cerita(d, "ZONA8").En);
            }

            Tambah(Oliver, NaskahCerita.AltarBangun.En);
            foreach (KataKerja k in KalimatKilat.Kerja) Tambah(Narator, TigaBentuk(k));
            return hasil;
        }
    }
}
