using System;
using System.Collections.Generic;

namespace TenseQuest.Model
{
    // Satu soal cepat: kalimat berlubang, satu jawaban benar, dan pengecoh yang pasti salah untuk penanda waktunya.
    public class SoalKilat
    {
        public string Tense;
        public string Pola;
        public string Kalimat;   // mengandung "____"
        public string Jawaban;
        public string[] Opsi;    // sudah teracak, termasuk jawaban
        public string Alasan;    // penjelasan singkat bahasa Indonesia
        public string[] Keping;  // subjek, kata bantu, kata kerja, objek; hanya terisi 4 bila ada kata bantu
        public string Utuh => Kalimat.Replace("____", Jawaban);
    }

    public class KataKerja
    {
        public string V1, V1s, V2, V3, Ving, Objek, Arti;
        public bool Tahan;       // wajar dilakukan berjam-jam (untuk perfect continuous)
        public bool Beraturan => V2.EndsWith("ed");
    }

    // Mesin kalimat kecil untuk makhluk glitch dan mini-game. Bentuk kata dirakit dari tabel kata kerja,
    // jadi satu daftar pendek menghasilkan ribuan soal yang tetap benar tata bahasanya.
    public static class KalimatKilat
    {
        public static readonly IReadOnlyList<KataKerja> Kerja = Urai(
            "bake bakes baked baked baking|the bread|memanggang|1",
            "write writes wrote written writing|a letter|menulis|1",
            "build builds built built building|a bridge|membangun|1",
            "sing sings sang sung singing|an old song|menyanyikan|1",
            "draw draws drew drawn drawing|a map|menggambar|1",
            "paint paints painted painted painting|the wall|mengecat|1",
            "repair repairs repaired repaired repairing|the clock|memperbaiki|1",
            "read reads read read reading|a story|membaca|1",
            "drink drinks drank drunk drinking|warm tea|meminum|0",
            "eat eats ate eaten eating|an apple|memakan|0",
            "take takes took taken taking|a photo|mengambil|0",
            "teach teaches taught taught teaching|English|mengajar|1",
            "sell sells sold sold selling|fresh fruit|menjual|1",
            "drive drives drove driven driving|the train|mengemudikan|1",
            "fly flies flew flown flying|a kite|menerbangkan|1",
            "catch catches caught caught catching|a fish|menangkap|0",
            "carry carries carried carried carrying|the lantern|membawa|1",
            "clean cleans cleaned cleaned cleaning|the bell|membersihkan|1",
            "grow grows grew grown growing|flowers|menanam|1",
            "cook cooks cooked cooked cooking|the soup|memasak|1",
            "send sends sent sent sending|a message|mengirim|0",
            "choose chooses chose chosen choosing|a gift|memilih|0",
            "find finds found found finding|the key|menemukan|0",
            "break breaks broke broken breaking|the mirror|memecahkan|0",
            "wear wears wore worn wearing|a red hat|memakai|1",
            "make makes made made making|a toy boat|membuat|1");

        // Penanda waktu tiap tense: "{0}" diganti inti kalimat. Dipilih supaya hanya tense itu yang cocok.
        private static readonly Dictionary<string, string[]> Penanda = new Dictionary<string, string[]>
        {
            ["simple_present"] = new[] { "Every day, {0}.", "{0} every morning.", "{0} every weekend." },
            ["present_continuous"] = new[] { "Look! Right now {0}.", "Listen! At this moment, {0}." },
            ["present_perfect"] = new[] { "So far today, {0} twice.", "{0} three times since Monday." },
            ["present_perfect_continuous"] = new[] { "{0} for two hours, and it is still going on.", "{0} since this morning, without a break." },
            ["simple_past"] = new[] { "Yesterday, {0}.", "{0} two days ago.", "Last week, {0}." },
            ["past_continuous"] = new[] { "At eight o'clock last night, {0}.", "While the rain was falling, {0}." },
            ["past_perfect"] = new[] { "By the time the guests arrived, {0} already.", "The bell rang late. By then, {0} already." },
            ["past_perfect_continuous"] = new[] { "Before the storm came last night, {0} for three hours.", "By midnight yesterday, {0} for hours." },
            ["simple_future"] = new[] { "Tomorrow, {0}.", "Next week, {0}.", "I promise: {0} tomorrow." },
            ["future_continuous"] = new[] { "At this time tomorrow, {0}.", "At nine o'clock tomorrow night, {0}." },
            ["future_perfect"] = new[] { "By the end of next week, {0} already.", "By tomorrow night, {0} already." },
            ["future_perfect_continuous"] = new[] { "By noon tomorrow, {0} for five hours.", "By next June, {0} for a whole year." },
            ["simple_past_future"] = new[] { "Long ago, everyone hoped that one day {0}.", "Last year, Oliver was sure that {0} the next day." },
            ["past_future_continuous"] = new[] { "Yesterday, Selin said that {0} at this time the next day.", "Last night, the letter said that {0} at noon the next day." },
            ["past_future_perfect"] = new[] { "If time had not stopped, {0} by then.", "If the bell had rung, {0} on time." },
            ["past_future_perfect_continuous"] = new[] { "If the clock had not broken, {0} for ten hours by then.", "If nobody had stopped the show, {0} all night." }
        };

        private static readonly Dictionary<string, string[]> Pengecoh = new Dictionary<string, string[]>
        {
            ["simple_present"] = new[] { "past_continuous", "present_continuous", "future_perfect" },
            ["present_continuous"] = new[] { "simple_past", "past_perfect", "past_continuous" },
            ["present_perfect"] = new[] { "simple_present", "present_continuous", "simple_future" },
            ["present_perfect_continuous"] = new[] { "present_continuous", "simple_future", "simple_present" },
            ["simple_past"] = new[] { "simple_present", "simple_future", "present_perfect" },
            ["past_continuous"] = new[] { "present_continuous", "simple_future", "present_perfect" },
            ["past_perfect"] = new[] { "present_perfect", "simple_present", "simple_future" },
            ["past_perfect_continuous"] = new[] { "present_perfect_continuous", "present_continuous", "future_continuous" },
            ["simple_future"] = new[] { "simple_past", "present_perfect", "past_continuous" },
            ["future_continuous"] = new[] { "past_continuous", "present_perfect", "simple_past" },
            ["future_perfect"] = new[] { "present_perfect", "past_continuous", "simple_past" },
            ["future_perfect_continuous"] = new[] { "present_continuous", "past_continuous", "present_perfect_continuous" },
            ["simple_past_future"] = new[] { "present_perfect", "present_continuous", "simple_present" },
            ["past_future_continuous"] = new[] { "present_continuous", "present_perfect", "simple_present" },
            ["past_future_perfect"] = new[] { "simple_future", "present_perfect", "simple_present" },
            ["past_future_perfect_continuous"] = new[] { "future_continuous", "present_perfect_continuous", "present_continuous" }
        };

        private static readonly Dictionary<string, string> Sebab = new Dictionary<string, string>
        {
            ["simple_present"] = "kebiasaan yang berulang memakai V1 (he/she/it + s)",
            ["present_continuous"] = "sedang terjadi sekarang: am/is/are + V-ing",
            ["present_perfect"] = "sudah terjadi dan masih terkait dengan sekarang: has/have + V3",
            ["present_perfect_continuous"] = "dimulai tadi dan masih berjalan: has/have been + V-ing",
            ["simple_past"] = "selesai pada waktu lampau yang jelas: V2",
            ["past_continuous"] = "sedang berlangsung di satu titik masa lalu: was/were + V-ing",
            ["past_perfect"] = "sudah selesai sebelum kejadian lampau lain: had + V3",
            ["past_perfect_continuous"] = "sudah berlangsung lama sebelum kejadian lampau lain: had been + V-ing",
            ["simple_future"] = "janji atau rencana di masa depan: will + V1",
            ["future_continuous"] = "akan sedang berlangsung di satu titik masa depan: will be + V-ing",
            ["future_perfect"] = "sudah akan selesai sebelum batas waktu: will have + V3",
            ["future_perfect_continuous"] = "lamanya dihitung sampai titik masa depan: will have been + V-ing",
            ["simple_past_future"] = "masa depan dilihat dari masa lalu: would + V1",
            ["past_future_continuous"] = "akan sedang terjadi, dilihat dari masa lalu: would be + V-ing",
            ["past_future_perfect"] = "seharusnya terjadi tetapi tidak: would have + V3",
            ["past_future_perfect_continuous"] = "seharusnya terus berlangsung tetapi tidak: would have been + V-ing"
        };

        private static readonly string[] Tunggal = { "Maya", "the baker", "the teacher", "my sister", "the old man", "the queen" };
        private static readonly string[] Jamak = { "the children", "my friends", "the farmers", "Bram and Clara" };

        private static KataKerja[] Urai(params string[] baris) => Array.ConvertAll(baris, b =>
        {
            string[] a = b.Split('|'), v = a[0].Split(' ');
            return new KataKerja { V1 = v[0], V1s = v[1], V2 = v[2], V3 = v[3], Ving = v[4], Objek = a[1], Arti = a[2], Tahan = a[3] == "1" };
        });

        public static string Alasan(string tense) => Sebab[tense];

        // Kata bantu pertama, sisa frasa sesudah "not", dan apakah bentuk positifnya tanpa kata bantu.
        private static void Pecah(string tense, KataKerja k, bool jamak, out string bantu, out string sisa)
        {
            string be = jamak ? "are" : "is", pernah = jamak ? "have" : "has", lalu = jamak ? "were" : "was";
            switch (tense)
            {
                case "simple_present": bantu = jamak ? "do" : "does"; sisa = k.V1; break;
                case "present_continuous": bantu = be; sisa = k.Ving; break;
                case "present_perfect": bantu = pernah; sisa = k.V3; break;
                case "present_perfect_continuous": bantu = pernah; sisa = "been " + k.Ving; break;
                case "simple_past": bantu = "did"; sisa = k.V1; break;
                case "past_continuous": bantu = lalu; sisa = k.Ving; break;
                case "past_perfect": bantu = "had"; sisa = k.V3; break;
                case "past_perfect_continuous": bantu = "had"; sisa = "been " + k.Ving; break;
                case "simple_future": bantu = "will"; sisa = k.V1; break;
                case "future_continuous": bantu = "will"; sisa = "be " + k.Ving; break;
                case "future_perfect": bantu = "will"; sisa = "have " + k.V3; break;
                case "future_perfect_continuous": bantu = "will"; sisa = "have been " + k.Ving; break;
                case "simple_past_future": bantu = "would"; sisa = k.V1; break;
                case "past_future_continuous": bantu = "would"; sisa = "be " + k.Ving; break;
                case "past_future_perfect": bantu = "would"; sisa = "have " + k.V3; break;
                case "past_future_perfect_continuous": bantu = "would"; sisa = "have been " + k.Ving; break;
                default: throw new ArgumentException("Tense tidak dikenal: " + tense);
            }
        }

        // Frasa kerja lengkap, misalnya "did not bake" atau "will have baked".
        public static string Frasa(string tense, KataKerja k, bool jamak, string pola)
        {
            Pecah(tense, k, jamak, out string bantu, out string sisa);
            if (pola == "-") return bantu + " not " + sisa;
            if (tense == "simple_present") return jamak ? k.V1 : k.V1s;
            return tense == "simple_past" ? k.V2 : bantu + " " + sisa;
        }

        public static SoalKilat Buat(string tense, Random acak, int jumlahOpsi = 3)
        {
            bool perluTahan = tense.EndsWith("perfect_continuous");
            KataKerja k;
            do k = Kerja[acak.Next(Kerja.Count)];
            while (perluTahan && !k.Tahan || k.V1 == k.V2); // "read" terlihat sama di V1 dan V2, jadi tidak adil di soal tulis

            bool jamak = acak.Next(3) == 0;
            string subjek = jamak ? Jamak[acak.Next(Jamak.Length)] : Tunggal[acak.Next(Tunggal.Length)];
            string pola = acak.Next(3) == 0 && !tense.Contains("perfect") && !tense.StartsWith("past_future") && tense != "simple_past_future" ? "-" : "+"; // kalimat negatif lain terdengar janggal
            string[] penanda = Penanda[tense];
            string pola0 = penanda[acak.Next(penanda.Length)];
            string inti = $"{subjek} ____ {k.Objek}";
            string kalimat = string.Format(pola0, inti);
            kalimat = char.ToUpperInvariant(kalimat[0]) + kalimat.Substring(1);

            var opsi = new List<string> { Frasa(tense, k, jamak, pola) };
            string[] salah = (string[])Pengecoh[tense].Clone();
            Kocok(salah, acak);
            foreach (string s in salah)
            {
                string f = Frasa(s, k, jamak, pola);
                if (opsi.Count < jumlahOpsi && !opsi.Contains(f)) opsi.Add(f);
            }

            string jawaban = opsi[0];
            int potong = jawaban.LastIndexOf(' ');
            string[] teracak = opsi.ToArray();
            Kocok(teracak, acak);
            return new SoalKilat
            {
                Tense = tense, Pola = pola, Kalimat = kalimat, Jawaban = jawaban, Opsi = teracak,
                Keping = potong < 0 ? new[] { subjek, jawaban, k.Objek } : new[] { subjek, jawaban.Substring(0, potong), jawaban.Substring(potong + 1), k.Objek },
                Alasan = InfoTense.Nama(tense) + ": " + Sebab[tense] + "."
            };
        }

        // Kalimat yang pasti punya kata bantu, untuk teka-teki balok empat keping.
        public static SoalKilat BuatEmpatKeping(string tense, Random acak)
        {
            SoalKilat s;
            do s = Buat(tense, acak);
            while (s.Keping.Length != 4);
            return s;
        }

        // Kata untuk ejaan, balon, dan pasangan. Yang tidak beraturan diutamakan karena paling sering keliru.
        public static KataKerja KataTakBeraturan(Random acak)
        {
            KataKerja k;
            do k = Kerja[acak.Next(Kerja.Count)];
            while (k.Beraturan || k.V1 == k.V2);
            return k;
        }

        // Bentuk yang dilatih tiap dunia: V-ing, V2, V1 (sesudah will), V3.
        public static string BentukDunia(string idDunia) => idDunia == "PAST" ? "V2" : idDunia == "LOST" ? "V3" : idDunia == "FUTURE" ? "V1" : "V-ing";

        public static string Bentuk(KataKerja k, string bentuk)
        {
            switch (bentuk)
            {
                case "V1": return k.V1;
                case "V2": return k.V2;
                case "V3": return k.V3;
                case "V-ing": return k.Ving;
                default: return k.V1s;
            }
        }

        public static void Kocok<T>(IList<T> a, Random acak)
        {
            for (int i = a.Count - 1; i > 0; i--)
            {
                int j = acak.Next(i + 1);
                (a[i], a[j]) = (a[j], a[i]);
            }
        }
    }
}
