using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using TenseQuest.Model;

namespace TenseQuest.Data
{
    public class HasilMuat
    {
        public KontenGame Konten { get; set; } // null bila ada galat
        public List<string> Galat { get; } = new List<string>();
        public bool Berhasil => Galat.Count == 0;
    }

    // Memuat semua CSV dan menolak isi yang tidak sesuai docs/format-konten.md.
    // Setiap pesan galat menyebut nama file dan nomor baris.
    public static class KontenLoader
    {
        private static readonly HashSet<string> TenseResmi = new HashSet<string>
        {
            "simple_present", "present_continuous", "present_perfect", "present_perfect_continuous",
            "simple_past", "past_continuous", "past_perfect", "past_perfect_continuous",
            "simple_future", "future_continuous", "future_perfect", "future_perfect_continuous",
            "simple_past_future", "past_future_continuous", "past_future_perfect", "past_future_perfect_continuous"
        };

        private static readonly HashSet<string> KodeDunia = new HashSet<string> { "PRESENT", "PAST", "FUTURE", "LOST" };

        private const string HeaderDunia = "id_dunia,urutan,nama_dunia,status_expo,nama_kristal,pesan_terkunci";
        private const string HeaderMisi = "id_misi,id_dunia,urutan,tense,zona,npc,dialog_en,dialog_id,petunjuk_1,petunjuk_2,judul_kartu,garis_waktu,penjelasan_id,rumus_positif,rumus_negatif,rumus_tanya";
        private const string HeaderSoal = "id_soal,id_misi,urutan,tipe_soal,tense,kalimat_soal,opsi_atau_token,jawaban_benar,bantuan_id,penjelasan_id";
        private const string HeaderBoss = "id_langkah,id_dunia,urutan,nama_boss,kalimat_awal,label_awal,jenis_perintah,instruksi_target,kumpulan_rune,jawaban_token,tips_oliver_id";
        private const string HeaderMantra = "id_mantra,id_misi,urutan,tahap,pola,situasi_id,keping,jawaban_token,efek,akibat_id,bantuan_id";
        private const string HeaderVarian = "id_mantra,jawaban_token,tense,efek,akibat_id";
        private const string HeaderWarga = "id_warga,id_dunia,tense,kalimat_en,arti_id";
        private const string HeaderPecahan = "id_pecahan,id_dunia,urutan,judul_en,judul_id,isi_id";

        private const int SoalPerMisi = 3;

        public const string LabelDummy = "[DUMMY]";

        // tolakDummy=true dipakai build rilis: konten sementara berlabel [DUMMY] ditolak agar tidak ikut terbit.
        public static HasilMuat Muat(string folder, bool tolakDummy = false)
        {
            var hasil = new HasilMuat();
            var konten = new KontenGame();

            Tabel dunia = Baca(folder, "dunia.csv", HeaderDunia, hasil, tolakDummy, "pesan_terkunci");
            Tabel misi = Baca(folder, "misi.csv", HeaderMisi, hasil, tolakDummy);
            Tabel soal = Baca(folder, "soal.csv", HeaderSoal, hasil, tolakDummy);
            Tabel boss = Baca(folder, "wizard_boss.csv", HeaderBoss, hasil, tolakDummy);
            Tabel mantra = Baca(folder, "mantra.csv", HeaderMantra, hasil, tolakDummy);
            Tabel varian = Baca(folder, "mantra_varian.csv", HeaderVarian, hasil, tolakDummy);
            Tabel warga = Baca(folder, "warga.csv", HeaderWarga, hasil, tolakDummy);
            Tabel pecahan = Baca(folder, "pecahan.csv", HeaderPecahan, hasil, tolakDummy);

            MuatDunia(dunia, konten);
            MuatMisi(misi, konten, dunia.Terbaca);
            MuatSoal(soal, konten, misi.Terbaca);
            MuatBoss(boss, konten, dunia.Terbaca);
            MuatMantra(mantra, varian, konten, misi.Terbaca);
            MuatWargaDanPecahan(warga, pecahan, konten);
            CekJumlahMantra(misi, konten, mantra.Terbaca);
            CekJumlahSoal(misi, konten, soal.Terbaca);

            if (hasil.Berhasil)
            {
                hasil.Konten = konten;
            }

            return hasil;
        }

        private static void MuatDunia(Tabel t, KontenGame konten)
        {
            var ids = new HashSet<string>();
            foreach (Baris b in t.Baris)
            {
                b.Unik("id_dunia", ids);
                if (b["id_dunia"].Length > 0 && !KodeDunia.Contains(b["id_dunia"]))
                {
                    b.Galat("id_dunia harus PRESENT, PAST, FUTURE, atau LOST");
                }

                string status = b["status_expo"];
                if (status != "playable" && status != "locked")
                {
                    b.Galat("status_expo harus 'playable' atau 'locked'");
                }

                if (status == "locked" && b["pesan_terkunci"].Length == 0)
                {
                    b.Galat("dunia terkunci wajib mengisi pesan_terkunci");
                }

                konten.Dunia.Add(new DuniaData
                {
                    IdDunia = b["id_dunia"],
                    Urutan = b.Angka("urutan"),
                    NamaDunia = b["nama_dunia"],
                    BisaDimainkan = status == "playable",
                    NamaKristal = b["nama_kristal"],
                    PesanTerkunci = b["pesan_terkunci"]
                });
            }
        }

        private static void MuatMisi(Tabel t, KontenGame konten, bool duniaTerbaca)
        {
            var ids = new HashSet<string>();
            foreach (Baris b in t.Baris)
            {
                b.Unik("id_misi", ids);
                b.CekTense();
                if (duniaTerbaca && !konten.Dunia.Exists(d => d.IdDunia == b["id_dunia"]))
                {
                    b.Galat($"id_dunia '{b["id_dunia"]}' tidak ada di dunia.csv");
                }

                konten.Misi.Add(new MisiData
                {
                    IdMisi = b["id_misi"],
                    IdDunia = b["id_dunia"],
                    Urutan = b.Angka("urutan"),
                    Tense = b["tense"],
                    Zona = b["zona"],
                    Npc = b["npc"],
                    DialogEn = b["dialog_en"],
                    DialogId = b["dialog_id"],
                    Petunjuk1 = b["petunjuk_1"],
                    Petunjuk2 = b["petunjuk_2"],
                    JudulKartu = b["judul_kartu"],
                    GarisWaktu = b["garis_waktu"],
                    PenjelasanId = b["penjelasan_id"],
                    RumusPositif = b["rumus_positif"],
                    RumusNegatif = b["rumus_negatif"],
                    RumusTanya = b["rumus_tanya"]
                });
            }
        }

        private static void MuatSoal(Tabel t, KontenGame konten, bool misiTerbaca)
        {
            var ids = new HashSet<string>();
            foreach (Baris b in t.Baris)
            {
                b.Unik("id_soal", ids);
                b.CekTense();

                MisiData misi = konten.CariMisi(b["id_misi"]);
                if (misiTerbaca && misi == null)
                {
                    b.Galat($"id_misi '{b["id_misi"]}' tidak ada di misi.csv");
                }
                else if (misi != null && misi.Tense != b["tense"])
                {
                    b.Galat($"tense '{b["tense"]}' berbeda dengan tense misinya ('{misi.Tense}')");
                }

                string[] opsi = Pecah(b["opsi_atau_token"]);
                string jawaban = b["jawaban_benar"];
                string tipe = b["tipe_soal"];
                if (Array.Exists(opsi, o => o.Length == 0))
                {
                    b.Galat("opsi_atau_token berisi pilihan kosong");
                }

                if (tipe == "pilihan_ganda")
                {
                    if (opsi.Length < 3 || opsi.Length > 4)
                    {
                        b.Galat($"pilihan_ganda harus punya 3-4 pilihan, ditemukan {opsi.Length}");
                    }

                    if (new HashSet<string>(opsi).Count != opsi.Length)
                    {
                        b.Galat("ada pilihan yang sama dua kali");
                    }

                    if (Array.IndexOf(opsi, jawaban) < 0)
                    {
                        b.Galat($"jawaban_benar '{jawaban}' tidak ada di daftar pilihan");
                    }
                }
                else if (tipe == "susun_kata")
                {
                    if (!BisaDisusun(jawaban, opsi, new bool[opsi.Length]))
                    {
                        b.Galat($"jawaban_benar '{jawaban}' tidak bisa disusun dari kepingan yang tersedia");
                    }
                }
                else
                {
                    b.Galat("tipe_soal harus 'pilihan_ganda' atau 'susun_kata'");
                }

                konten.Soal.Add(new SoalData
                {
                    IdSoal = b["id_soal"],
                    IdMisi = b["id_misi"],
                    Urutan = b.Angka("urutan"),
                    Tipe = tipe == "susun_kata" ? TipeSoal.SusunKata : TipeSoal.PilihanGanda,
                    Tense = b["tense"],
                    KalimatSoal = b["kalimat_soal"],
                    OpsiAtauToken = opsi,
                    JawabanBenar = jawaban,
                    BantuanId = b["bantuan_id"],
                    PenjelasanId = b["penjelasan_id"]
                });
            }
        }

        private static void MuatBoss(Tabel t, KontenGame konten, bool duniaTerbaca)
        {
            var ids = new HashSet<string>();
            foreach (Baris b in t.Baris)
            {
                b.Unik("id_langkah", ids);
                if (duniaTerbaca && !konten.Dunia.Exists(d => d.IdDunia == b["id_dunia"]))
                {
                    b.Galat($"id_dunia '{b["id_dunia"]}' tidak ada di dunia.csv");
                }

                WizardCommandType jenis = WizardCommandType.Move;
                switch (b["jenis_perintah"])
                {
                    case "MOVE": jenis = WizardCommandType.Move; break;
                    case "CHANGE": jenis = WizardCommandType.Change; break;
                    case "MOVE_CHANGE": jenis = WizardCommandType.MoveAndChange; break;
                    default: b.Galat("jenis_perintah harus MOVE, CHANGE, atau MOVE_CHANGE"); break;
                }

                string[] rune = Pecah(b["kumpulan_rune"]);
                string[] jawaban = Pecah(b["jawaban_token"]);
                if (rune.Length < 7 || rune.Length > 9)
                {
                    b.Galat($"kumpulan_rune harus 7-9 kepingan, ditemukan {rune.Length}");
                }

                var sisa = new List<string>(rune);
                foreach (string token in jawaban)
                {
                    if (!sisa.Remove(token))
                    {
                        b.Galat($"jawaban_token '{token}' tidak ada di kumpulan_rune");
                    }
                }

                konten.LangkahBoss.Add(new MoveAndChangeStep(
                    b["id_langkah"], b["id_dunia"], b.Angka("urutan"), b["nama_boss"], b["kalimat_awal"],
                    b["label_awal"], jenis, b["instruksi_target"], rune, jawaban, b["tips_oliver_id"]));
            }
        }

        private static void MuatMantra(Tabel t, Tabel varian, KontenGame konten, bool misiTerbaca)
        {
            var ids = new HashSet<string>();
            foreach (Baris b in t.Baris)
            {
                b.Unik("id_mantra", ids);
                if (misiTerbaca && konten.CariMisi(b["id_misi"]) == null)
                {
                    b.Galat($"id_misi '{b["id_misi"]}' tidak ada di misi.csv");
                }

                if (b["pola"] != "+" && b["pola"] != "-" && b["pola"] != "?")
                {
                    b.Galat("pola harus +, -, atau ?");
                }

                string[] keping = Pecah(b["keping"]);
                if (keping.Length < 7 || keping.Length > 9)
                {
                    b.Galat($"keping harus 7-9 buah, ditemukan {keping.Length}");
                }

                string[] jawaban = Pecah(b["jawaban_token"]);
                CekDariKeping(b, jawaban, keping);
                konten.Mantra.Add(new MantraData
                {
                    IdMantra = b["id_mantra"],
                    IdMisi = b["id_misi"],
                    Urutan = b.Angka("urutan"),
                    Tahap = b.Pilihan<TahapMantra>("tahap"),
                    Pola = b["pola"],
                    SituasiId = b["situasi_id"],
                    Keping = keping,
                    Jawaban = jawaban,
                    Efek = b.Pilihan<EfekWaktu>("efek"),
                    AkibatId = b["akibat_id"],
                    BantuanId = b["bantuan_id"]
                });
            }

            foreach (Baris b in varian.Baris)
            {
                MantraData m = konten.Mantra.Find(x => x.IdMantra == b["id_mantra"]);
                b.CekTense();
                if (m == null)
                {
                    if (t.Terbaca) b.Galat($"id_mantra '{b["id_mantra"]}' tidak ada di mantra.csv");
                    continue;
                }

                string[] token = Pecah(b["jawaban_token"]);
                CekDariKeping(b, token, m.Keping);
                if (string.Join("|", token) == string.Join("|", m.Jawaban))
                {
                    b.Galat("varian sama dengan jawaban yang tepat");
                }

                m.Varian.Add(new VarianMantra
                {
                    IdMantra = m.IdMantra, Token = token, Tense = b["tense"], Efek = b.Pilihan<EfekWaktu>("efek"), AkibatId = b["akibat_id"]
                });
            }
        }

        private static void CekDariKeping(Baris b, string[] token, string[] keping)
        {
            var sisa = new List<string>(keping);
            foreach (string x in token)
            {
                if (!sisa.Remove(x)) b.Galat($"kepingan '{x}' tidak ada di kolom keping");
            }
        }

        private static void MuatWargaDanPecahan(Tabel warga, Tabel pecahan, KontenGame konten)
        {
            var ids = new HashSet<string>();
            foreach (Baris b in warga.Baris)
            {
                b.Unik("id_warga", ids);
                b.CekTense();
                konten.Warga.Add(new WargaData
                {
                    IdWarga = b["id_warga"], IdDunia = b["id_dunia"], Tense = b["tense"], KalimatEn = b["kalimat_en"], ArtiId = b["arti_id"]
                });
            }

            foreach (Baris b in pecahan.Baris)
            {
                b.Unik("id_pecahan", ids);
                konten.Pecahan.Add(new PecahanData
                {
                    IdPecahan = b["id_pecahan"], IdDunia = b["id_dunia"], Urutan = b.Angka("urutan"),
                    JudulEn = b["judul_en"], JudulId = b["judul_id"], IsiId = b["isi_id"]
                });
            }
        }

        // Setiap misi wajib punya tepat 3 mantra berurutan 1, 2, 3.
        private static void CekJumlahMantra(Tabel tabelMisi, KontenGame konten, bool mantraTerbaca)
        {
            if (!mantraTerbaca) return;
            foreach (Baris b in tabelMisi.Baris)
            {
                List<MantraData> m = konten.MantraUntukMisi(b["id_misi"]);
                if (m.Count != MisiMantraModel.JumlahMantra || m[0].Urutan != 1 || m[1].Urutan != 2 || m[2].Urutan != 3)
                {
                    b.Galat($"misi '{b["id_misi"]}' harus punya 3 mantra berurutan 1, 2, 3 di mantra.csv, ditemukan {m.Count}");
                }
            }
        }

        // Setiap misi di misi.csv wajib punya tepat 3 soal dengan urutan 1, 2, 3.
        private static void CekJumlahSoal(Tabel tabelMisi, KontenGame konten, bool soalTerbaca)
        {
            if (!soalTerbaca)
            {
                return;
            }

            foreach (Baris b in tabelMisi.Baris)
            {
                List<SoalData> soal = konten.SoalUntukMisi(b["id_misi"]);
                if (soal.Count != SoalPerMisi)
                {
                    b.Galat($"misi '{b["id_misi"]}' harus punya tepat {SoalPerMisi} soal di soal.csv, ditemukan {soal.Count}");
                    continue;
                }

                for (int i = 0; i < soal.Count; i++)
                {
                    if (soal[i].Urutan != i + 1)
                    {
                        b.Galat($"urutan soal misi '{b["id_misi"]}' harus 1, 2, 3");
                        break;
                    }
                }
            }
        }

        private static string[] Pecah(string nilai)
        {
            string[] bagian = nilai.Split('|');
            for (int i = 0; i < bagian.Length; i++)
            {
                bagian[i] = bagian[i].Trim();
            }

            return bagian;
        }

        // Mencocokkan per kepingan (satu kepingan bisa berisi beberapa kata, mis. "the town bell").
        private static bool BisaDisusun(string sisa, string[] kepingan, bool[] terpakai)
        {
            if (sisa.Length == 0)
            {
                return true;
            }

            for (int i = 0; i < kepingan.Length; i++)
            {
                string k = kepingan[i];
                if (terpakai[i] || k.Length == 0 || !(sisa == k || sisa.StartsWith(k + " ", StringComparison.Ordinal)))
                {
                    continue;
                }

                terpakai[i] = true;
                bool cocok = BisaDisusun(sisa.Substring(k.Length).TrimStart(), kepingan, terpakai);
                terpakai[i] = false;
                if (cocok)
                {
                    return true;
                }
            }

            return false;
        }

        private static Tabel Baca(string folder, string nama, string header, HasilMuat hasil, bool tolakDummy, params string[] bolehKosong)
        {
            var tabel = new Tabel();
            string path = Path.Combine(folder, nama);
            List<BarisCsv> baris;
            try
            {
                if (!File.Exists(path))
                {
                    hasil.Galat.Add($"{nama}: file tidak ditemukan");
                    return tabel;
                }

                // FileShare.ReadWrite: tetap terbaca walau file sedang dibuka program lain.
                using (var aliran = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
                // false: jangan menebak encoding dari BOM, supaya UTF-16 ditolak.
                using (var pembaca = new StreamReader(aliran, new UTF8Encoding(false, true), false))
                {
                    baris = PembacaCsv.Urai(pembaca.ReadToEnd());
                }
            }
            catch (FormatException e)
            {
                hasil.Galat.Add($"{nama} {e.Message}");
                return tabel;
            }
            catch (DecoderFallbackException)
            {
                hasil.Galat.Add($"{nama}: bukan UTF-8; simpan ulang sebagai CSV UTF-8");
                return tabel;
            }
            catch (Exception e) when (e is IOException || e is UnauthorizedAccessException)
            {
                hasil.Galat.Add($"{nama}: tidak bisa dibaca ({e.Message})");
                return tabel;
            }

            if (baris.Count == 0)
            {
                hasil.Galat.Add($"{nama}: file kosong");
                return tabel;
            }

            string[] kolom = header.Split(',');
            if (string.Join(",", baris[0].Sel) != header)
            {
                hasil.Galat.Add($"{nama} baris {baris[0].NomorBaris}: nama kolom tidak sesuai (pemisah harus koma). Seharusnya: {header}");
                return tabel;
            }

            if (baris.Count == 1)
            {
                hasil.Galat.Add($"{nama}: tidak ada baris data");
                return tabel;
            }

            tabel.Terbaca = true;
            for (int i = 1; i < baris.Count; i++)
            {
                if (baris[i].Sel.Length != kolom.Length)
                {
                    hasil.Galat.Add($"{nama} baris {baris[i].NomorBaris}: jumlah kolom {baris[i].Sel.Length}, seharusnya {kolom.Length}");
                    tabel.Terbaca = false;
                    continue;
                }

                var b = new Baris(nama, baris[i], kolom, hasil);
                foreach (string k in kolom)
                {
                    if (b[k].Length == 0 && Array.IndexOf(bolehKosong, k) < 0)
                    {
                        b.Galat($"kolom '{k}' wajib diisi");
                    }
                }

                if (tolakDummy && Array.Exists(baris[i].Sel, sel => sel.IndexOf(LabelDummy, StringComparison.OrdinalIgnoreCase) >= 0))
                {
                    b.Galat("masih berlabel [DUMMY]; ganti dengan konten final sebelum rilis");
                }

                tabel.Baris.Add(b);
            }

            return tabel;
        }

        private class Tabel
        {
            public readonly List<Baris> Baris = new List<Baris>();
            public bool Terbaca; // false: jangan memunculkan galat rujukan berantai
        }

        private class Baris
        {
            private readonly string file;
            private readonly BarisCsv data;
            private readonly string[] kolom;
            private readonly HasilMuat hasil;

            public Baris(string file, BarisCsv data, string[] kolom, HasilMuat hasil)
            {
                this.file = file;
                this.data = data;
                this.kolom = kolom;
                this.hasil = hasil;
            }

            public string this[string nama] => data.Sel[Array.IndexOf(kolom, nama)];

            public void Galat(string pesan)
            {
                hasil.Galat.Add($"{file} baris {data.NomorBaris}: {pesan}");
            }

            public void Unik(string nama, HashSet<string> sudahAda)
            {
                string nilai = this[nama];
                if (nilai.Length > 0 && !sudahAda.Add(nilai))
                {
                    Galat($"{nama} '{nilai}' dipakai lebih dari sekali");
                }
            }

            public void CekTense()
            {
                if (this["tense"].Length > 0 && !TenseResmi.Contains(this["tense"]))
                {
                    Galat($"tense '{this["tense"]}' tidak ada di daftar kode resmi");
                }
            }

            // Nilai enum ditulis huruf besar di CSV.
            public T Pilihan<T>(string nama) where T : struct
            {
                if (Enum.TryParse(this[nama], true, out T nilai) && !int.TryParse(this[nama], out _)) return nilai;
                if (this[nama].Length > 0) Galat($"{nama} '{this[nama]}' tidak dikenal");
                return default;
            }

            public int Angka(string nama)
            {
                if (int.TryParse(this[nama], out int n))
                {
                    return n;
                }

                if (this[nama].Length > 0)
                {
                    Galat($"kolom '{nama}' harus berupa angka");
                }

                return 0;
            }
        }
    }
}
