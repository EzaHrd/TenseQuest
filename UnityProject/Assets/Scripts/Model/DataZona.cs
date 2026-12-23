using System;
using System.Collections.Generic;

namespace TenseQuest.Model
{
    public class CeritaReruntuhan
    {
        public string Judul;
        public string En;
        public string Id;
    }

    // Isi zona tantangan yang bukan hasil mesin kalimat: cerita reruntuhan dan garis waktu.
    public static class DataZona
    {
        // Dari yang paling lampau ke yang paling depan.
        public static readonly string[] GarisWaktu =
        {
            "a century ago", "ten years ago", "last month", "yesterday", "this morning", "right now", "tonight", "tomorrow", "next week", "in ten years"
        };

        // Beberapa penanda waktu acak, sudah urut dari lampau ke depan.
        public static string[] AmbilUrut(Random acak, int jumlah)
        {
            var indeks = new List<int>();
            for (int i = 0; i < GarisWaktu.Length; i++) indeks.Add(i);
            KalimatKilat.Kocok(indeks, acak);
            indeks.RemoveRange(jumlah, indeks.Count - jumlah);
            indeks.Sort();
            return indeks.ConvertAll(i => GarisWaktu[i]).ToArray();
        }

        public static CeritaReruntuhan Cerita(string idDunia, string idZona) => cerita[idDunia][idZona == "ZONA7" ? 0 : 1];

        private static readonly Dictionary<string, CeritaReruntuhan[]> cerita = new Dictionary<string, CeritaReruntuhan[]>
        {
            ["PRESENT"] = new[]
            {
                new CeritaReruntuhan
                {
                    Judul = "The First Tick",
                    En = "Every city has a first sound. In Clockwork Town, it is a tick. The founders still wind the first clock every morning, and nobody knows who they are.",
                    Id = "Setiap kota punya suara pertama. Di Clockwork Town, suara itu detak jam. Para pendiri masih memutar jam pertama setiap pagi, dan tidak ada yang tahu siapa mereka."
                },
                new CeritaReruntuhan
                {
                    Judul = "A Note Under the Moss",
                    En = "I have hidden my tools here because the glitch is growing. It eats verbs first. When people stop saying what they do, they stop doing it.",
                    Id = "Aku menyembunyikan peralatanku di sini karena glitch terus tumbuh. Ia memakan kata kerja lebih dulu. Saat orang berhenti mengatakan apa yang mereka lakukan, mereka berhenti melakukannya."
                }
            },
            ["PAST"] = new[]
            {
                new CeritaReruntuhan
                {
                    Judul = "The King Who Waited",
                    En = "The king had waited for forty winters before the bridge was finished. When he finally crossed it, he forgot why he had wanted to.",
                    Id = "Sang raja telah menunggu empat puluh musim dingin sebelum jembatan itu selesai. Saat akhirnya menyeberang, ia lupa mengapa dulu menginginkannya."
                },
                new CeritaReruntuhan
                {
                    Judul = "Malakor's Apprentice",
                    En = "Malakor was a teacher once. He corrected every sentence until his students were afraid to speak. Then the hall became quiet, and he called it perfect.",
                    Id = "Malakor dulu seorang guru. Ia membetulkan setiap kalimat sampai murid-muridnya takut berbicara. Lalu aula menjadi sunyi, dan ia menyebutnya sempurna."
                }
            },
            ["FUTURE"] = new[]
            {
                new CeritaReruntuhan
                {
                    Judul = "Log 9041",
                    En = "By the time you read this, the city will have changed its name three times. I will be sleeping inside the archive. Please say good morning.",
                    Id = "Saat kamu membaca ini, kota ini akan sudah berganti nama tiga kali. Aku akan sedang tidur di dalam arsip. Tolong ucapkan selamat pagi."
                },
                new CeritaReruntuhan
                {
                    Judul = "The Robot's Promise",
                    En = "My maker will not come back. I know this. But I will water her garden tomorrow, because a promise does not need two people.",
                    Id = "Pembuatku tidak akan kembali. Aku tahu itu. Tetapi besok aku akan menyiram kebunnya, karena sebuah janji tidak butuh dua orang."
                }
            },
            ["LOST"] = new[]
            {
                new CeritaReruntuhan
                {
                    Judul = "The Unsaid Room",
                    En = "If she had opened the door, he would have told her everything. Here, the door is still closed, and the words are still waiting on the other side.",
                    Id = "Seandainya ia membuka pintu itu, lelaki itu akan menceritakan semuanya. Di sini pintunya masih tertutup, dan kata-katanya masih menunggu di baliknya."
                },
                new CeritaReruntuhan
                {
                    Judul = "A House Nobody Built",
                    En = "They said that they would build a house by the sea. They never did. The Lost Timeline kept it for them, with warm lights in every window.",
                    Id = "Mereka berkata akan membangun rumah di tepi laut. Mereka tidak pernah melakukannya. Lost Timeline menyimpannya untuk mereka, dengan lampu hangat di setiap jendela."
                }
            }
        };
    }
}
