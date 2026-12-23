using System;

namespace TenseQuest.Model
{
    // Clockwork Town 112 x 84 meter. Data petaknya diukur otomatis dari model kota (menu TenseQuest/Ukur Kota Present)
    // dengan simulasi jalan kaki, sehingga aturan "semua titik bisa dicapai" tetap diuji tanpa membuka Unity.
    public static partial class PetaKota
    {
        public const int SetengahLebar = 56;
        public const int SetengahTinggi = 42;

        // Satu huruf per petak: '.' = tidak bisa dilewati, '0' + n = bisa dilewati pada ketinggian n x 0,1 meter.
        private static float Tinggi(int x, int y)
        {
            char c = Baris[y + SetengahTinggi][x + SetengahLebar];
            return c == '.' ? float.NaN : (c - '0') * 0.1f;
        }

        public static bool Jalan(int x, int y) => Dalam(x, y) && BarisJalan[y + SetengahTinggi][x + SetengahLebar] == '#';

        private static bool Dalam(int x, int y) => x >= -SetengahLebar && y >= -SetengahTinggi && x < SetengahLebar && y < SetengahTinggi;

        public static void Terapkan(PetaDunia peta)
        {
            for (int x = -SetengahLebar; x < SetengahLebar; x++)
            {
                for (int y = -SetengahTinggi; y < SetengahTinggi; y++)
                {
                    int ix = x - PetaDunia.X0, iy = y - PetaDunia.Y0;
                    peta.Padat[ix, iy] |= float.IsNaN(Tinggi(x, y));
                }
            }
        }

        public static void TerapkanTinggi(PetaDunia peta)
        {
            for (int i = -SetengahLebar; i <= SetengahLebar; i++)
            {
                for (int j = -SetengahTinggi; j <= SetengahTinggi; j++)
                {
                    float jumlah = 0f;
                    int n = 0;
                    // Cari petak terukur terdekat supaya titik di dalam bangunan ikut tinggi teras di sekitarnya.
                    for (int r = 0; r < 9 && n == 0; r++)
                    {
                        for (int x = i - 1 - r; x <= i + r; x++)
                        {
                            for (int y = j - 1 - r; y <= j + r; y++)
                            {
                                if (!Dalam(x, y)) continue;
                                float t = Tinggi(x, y);
                                if (float.IsNaN(t)) continue;
                                jumlah += t;
                                n++;
                            }
                        }
                    }

                    peta.Ketinggian[i - PetaDunia.X0, j - PetaDunia.Y0] = n == 0 ? 0f : jumlah / n;
                }
            }

            // Di luar batas kota, tanah melandai dari ketinggian tepi kota ke dataran selama 12 meter.
            for (int i = 0; i <= PetaDunia.Lebar; i++)
            {
                for (int j = 0; j <= PetaDunia.Tinggi; j++)
                {
                    int x = i + PetaDunia.X0, y = j + PetaDunia.Y0;
                    if (Math.Abs(x) <= SetengahLebar && Math.Abs(y) <= SetengahTinggi) continue;
                    int bx = Math.Max(-SetengahLebar, Math.Min(SetengahLebar, x)), by = Math.Max(-SetengahTinggi, Math.Min(SetengahTinggi, y));
                    float d = Math.Max(Math.Abs(x - bx), Math.Abs(y - by)) / 12f;
                    if (d >= 1f) continue;
                    float k = 1f - d * d * (3 - 2 * d);
                    peta.Ketinggian[i, j] += peta.Ketinggian[bx - PetaDunia.X0, by - PetaDunia.Y0] * k;
                }
            }
        }
    }
}
