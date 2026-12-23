using System.Collections.Generic;

namespace TenseQuest.Model
{
    public class ItemKosmetik
    {
        public string Id;
        public string Nama;
        public bool Jejak;       // true: jejak mantra, false: kostum
        public int SyaratXp;
        public int SyaratPecahan;
        public int SyaratZona;
        public string SyaratKristal; // id dunia, atau null

        public string TeksSyarat()
        {
            if (SyaratKristal != null) return $"Dapatkan kristal {InfoTense.Nama(SyaratKristal.ToLowerInvariant())}";
            if (SyaratPecahan > 0) return $"Temukan {SyaratPecahan} pecahan waktu";
            if (SyaratZona > 0) return $"Selesaikan {SyaratZona} zona tantangan";
            return SyaratXp > 0 ? $"Kumpulkan {SyaratXp} XP" : string.Empty;
        }
    }

    // Kostum dan jejak mantra. Hanya hiasan: tidak mengubah kesulitan.
    public static class Kosmetik
    {
        public static readonly IReadOnlyList<ItemKosmetik> Semua = new[]
        {
            new ItemKosmetik { Id = "biru", Nama = "Penjelajah Biru" },
            new ItemKosmetik { Id = "merah", Nama = "Jubah Bara", SyaratXp = 150 },
            new ItemKosmetik { Id = "hijau", Nama = "Jubah Rimba", SyaratPecahan = 4 },
            new ItemKosmetik { Id = "ungu", Nama = "Jubah Bintang", SyaratPecahan = 12 },
            new ItemKosmetik { Id = "fajar", Nama = "Jubah Fajar", SyaratZona = 4 },
            new ItemKosmetik { Id = "perak", Nama = "Jubah Perak", SyaratZona = 16 },
            new ItemKosmetik { Id = "emas", Nama = "Jubah Chronos", SyaratKristal = "LOST" },
            new ItemKosmetik { Id = "cahaya", Nama = "Jejak Cahaya", Jejak = true },
            new ItemKosmetik { Id = "bara", Nama = "Jejak Bara", Jejak = true, SyaratKristal = "PRESENT" },
            new ItemKosmetik { Id = "daun", Nama = "Jejak Daun", Jejak = true, SyaratPecahan = 8 },
            new ItemKosmetik { Id = "neon", Nama = "Jejak Neon", Jejak = true, SyaratKristal = "FUTURE" },
            new ItemKosmetik { Id = "pelangi", Nama = "Jejak Pelangi", Jejak = true, SyaratPecahan = 24 }
        };

        public static ItemKosmetik Cari(string id)
        {
            foreach (ItemKosmetik i in Semua) if (i.Id == id) return i;
            return null;
        }

        public static bool Terbuka(ItemKosmetik item, ProgresKampanyeModel progres) =>
            item != null && progres.Xp >= item.SyaratXp && progres.Pecahan.Count >= item.SyaratPecahan && progres.JumlahZona >= item.SyaratZona &&
            (item.SyaratKristal == null || progres.PunyaKristal(item.SyaratKristal));
    }
}
