using System;

namespace TenseQuest.Model
{
    // Rumus fisika yang menggerakkan objek misi. Satuan: tile dan detik. Core murni supaya bisa diuji.
    public static class FisikaWaktu
    {
        public const double G = 9.8;

        // Bandul sederhana: T = 2 pi akar(L / g).
        public static double PeriodeBandul(double panjang, double g = G) => 2.0 * Math.PI * Math.Sqrt(panjang / g);

        public static double SudutBandul(double sudutMaks, double panjang, double t, double g = G) =>
            sudutMaks * Math.Cos(Math.Sqrt(g / panjang) * t);

        // Ketinggian gerak parabola atau jatuh bebas: h = h0 + v0 t - g t^2 / 2.
        public static double Ketinggian(double h0, double v0, double t, double g = G) => h0 + v0 * t - 0.5 * g * t * t;

        // Kecepatan awal vertikal agar mencapai tinggi puncak h.
        public static double KecepatanUntukTinggi(double h, double g = G) => Math.Sqrt(2.0 * g * h);

        public static double WaktuJatuh(double h, double g = G) => Math.Sqrt(2.0 * h / g);

        // Roda gigi bertaut: kecepatan sudut berbanding terbalik dengan jumlah gigi dan arahnya berlawanan.
        public static double SudutRodaPasangan(double sudut, int gigiPenggerak, int gigiPasangan) => -sudut * gigiPenggerak / gigiPasangan;

        // GLBB: s = v0 t + a t^2 / 2, dibatasi kecepatan maksimum.
        public static double Jarak(double percepatan, double kecepatanMaks, double t)
        {
            double tMaks = kecepatanMaks / percepatan;
            return t <= tMaks ? 0.5 * percepatan * t * t : 0.5 * percepatan * tMaks * tMaks + kecepatanMaks * (t - tMaks);
        }

        // Batang tegak yang tumbang: percepatan sudut = (3g / 2L) sin(sudut). Mengembalikan sudut baru (radian).
        public static double LangkahTumbang(double sudut, ref double kecepatanSudut, double panjang, double dt, double g = G)
        {
            kecepatanSudut += 1.5 * g / panjang * Math.Sin(sudut) * dt;
            return Math.Min(Math.PI / 2.0, sudut + kecepatanSudut * dt);
        }

        // Pendinginan Newton: T = Tr + (T0 - Tr) e^(-kt).
        public static double Suhu(double awal, double ruang, double k, double t) => ruang + (awal - ruang) * Math.Exp(-k * t);

        // Pengisian baterai pada daya tetap, 0..1.
        public static double Isi(double dayaPerDetik, double t) => Math.Max(0.0, Math.Min(1.0, dayaPerDetik * t));

        // Simpangan gelombang berjalan: y = A sin(2 pi (x / panjang - t / periode)).
        public static double Gelombang(double amplitudo, double panjang, double periode, double x, double t) =>
            amplitudo * Math.Sin(2.0 * Math.PI * (x / panjang - t / periode));
    }
}
