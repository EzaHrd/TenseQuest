using System;
using System.Collections.Generic;

namespace TenseQuest.Model
{
    public enum StatusDunia
    {
        Terbuka,        // bisa dimasuki
        Selesai,        // kristal sudah didapat (masih bisa dikunjungi lagi)
        MenungguDunia,  // dunia aktif tetapi dunia sebelumnya belum selesai
        Terkunci        // Future World / Lost Timeline: hanya teaser, tidak pernah bisa dibuka di Expo Edition
    }

    // Satu simpul dunia di Peta Waktu yang siap ditampilkan.
    public class DuniaPetaInfo
    {
        public string IdDunia;
        public string NamaDunia;
        public string NamaKristal;
        public StatusDunia Status;
        public bool PunyaKristal;
        public string Pesan; // teaser (terkunci) atau petunjuk (menunggu dunia)
    }

    // Aturan tampilan Peta Waktu: status tiap dunia dan jumlah slot kristal Chronos Core. Core murni.
    public static class PetaWaktuModel
    {
        public const int JumlahSlot = 4;
        public const string PesanTerkunciBawaan = "Lini waktu ini belum stabil.";
        public const string PesanMenunggu = "Selesaikan dunia sebelumnya dulu.";

        // Dunia ini tidak pernah bisa dibuka sebelum Expo selesai, apa pun isi dunia.csv.
        private static readonly HashSet<string> TerkunciPermanen = new HashSet<string> { "FUTURE", "LOST" };

        public static bool TerkunciPermanenKah(string idDunia) => idDunia != null && TerkunciPermanen.Contains(idDunia);

        public static List<DuniaPetaInfo> Bangun(IReadOnlyList<DuniaData> dunia, IReadOnlyCollection<string> kristal)
        {
            if (dunia == null) throw new ArgumentNullException(nameof(dunia));
            var punya = new HashSet<string>(kristal ?? (IReadOnlyCollection<string>)Array.Empty<string>());

            var urut = new List<DuniaData>(dunia);
            urut.Sort((a, b) => a.Urutan.CompareTo(b.Urutan));

            var hasil = new List<DuniaPetaInfo>();
            bool sebelumnyaSelesai = true;
            foreach (DuniaData d in urut)
            {
                var info = new DuniaPetaInfo
                {
                    IdDunia = d.IdDunia,
                    NamaDunia = d.NamaDunia,
                    NamaKristal = d.NamaKristal,
                    PunyaKristal = punya.Contains(d.IdDunia)
                };

                if (!d.BisaDimainkan || TerkunciPermanenKah(d.IdDunia))
                {
                    info.Status = StatusDunia.Terkunci;
                    info.Pesan = string.IsNullOrEmpty(d.PesanTerkunci) ? PesanTerkunciBawaan : d.PesanTerkunci;
                    info.PunyaKristal = false;
                }
                else if (!sebelumnyaSelesai)
                {
                    info.Status = StatusDunia.MenungguDunia;
                    info.PunyaKristal = false;
                    info.Pesan = PesanMenunggu;
                }
                else
                {
                    info.Status = info.PunyaKristal ? StatusDunia.Selesai : StatusDunia.Terbuka;
                    sebelumnyaSelesai = info.PunyaKristal;
                }

                if (info.Status == StatusDunia.Terkunci || info.Status == StatusDunia.MenungguDunia)
                {
                    sebelumnyaSelesai = false;
                }

                hasil.Add(info);
            }

            return hasil;
        }

        // Kristal yang tampil di slot Chronos Core: hanya dunia yang benar-benar bisa dimainkan.
        public static int HitungKristal(IReadOnlyList<DuniaPetaInfo> peta)
        {
            int n = 0;
            foreach (DuniaPetaInfo d in peta)
            {
                if (d.PunyaKristal && d.Status != StatusDunia.Terkunci) n++;
            }

            return Math.Min(n, JumlahSlot);
        }
    }
}
