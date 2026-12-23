using System;
using System.Collections.Generic;

namespace TenseQuest.Model
{
    public enum JenisTile : byte
    {
        Dasar,
        Jalan,
        Lantai
    }

    public struct Titik
    {
        public float X;
        public float Y;

        public Titik(float x, float y)
        {
            X = x;
            Y = y;
        }

        public float JarakKe(Titik b) => (float)Math.Sqrt((X - b.X) * (X - b.X) + (Y - b.Y) * (Y - b.Y));
    }

    // Satu benda hias. (X, Y) = titik kaki benda. Lebar/tinggi tabrakan 0 berarti bisa dilewati.
    public class Penempatan
    {
        public string Kunci;
        public float X;
        public float Y;
        public float LebarTabrak;
        public float TinggiTabrak;
        public bool Terang;
    }

    public class SitusMisi
    {
        public Titik Pusat;
        public Titik Npc;
        public Titik[] Petunjuk;
        public Titik[] Kristal;
    }

    public class TitikTeleport
    {
        public string Id;
        public string Nama;
        public Titik Posisi;
    }

    // Hasil pembangkitan satu dunia 256 x 192 tile. Titik (0, 0) = altar di tengah peta.
    public class PetaDunia
    {
        public const int Lebar = 256;
        public const int Tinggi = 192;
        public const int X0 = -Lebar / 2;
        public const int Y0 = -Tinggi / 2;

        public string IdDunia;
        public readonly JenisTile[,] Tile = new JenisTile[Lebar, Tinggi];
        public readonly bool[,] Air = new bool[Lebar, Tinggi];
        public readonly bool[,] Padat = new bool[Lebar, Tinggi];
        public readonly List<Penempatan> Dekor = new List<Penempatan>();
        public SitusMisi[] Misi;
        public Titik Altar;
        public Titik Mulai;
        public readonly List<TitikTeleport> Teleport = new List<TitikTeleport>();
        public readonly List<Titik> Pecahan = new List<Titik>();
        public readonly List<Titik> Warga = new List<Titik>();
        public readonly List<Titik> Hewan = new List<Titik>();
        public readonly List<Titik> Tantangan = new List<Titik>();

        public static bool Dalam(int x, int y) => x >= X0 && y >= Y0 && x < X0 + Lebar && y < Y0 + Tinggi;

        public JenisTile TileDi(int x, int y) => Dalam(x, y) ? Tile[x - X0, y - Y0] : JenisTile.Dasar;
        public bool AirDi(int x, int y) => !Dalam(x, y) || Air[x - X0, y - Y0];
        public bool PadatDi(int x, int y) => !Dalam(x, y) || Padat[x - X0, y - Y0];
        public bool PadatDi(Titik t) => PadatDi((int)Math.Floor(t.X), (int)Math.Floor(t.Y));

        // Air yang benar-benar menghalangi: di bawah jalan atau lantai air menjadi jembatan.
        public bool AirMenghalangi(int x, int y) => AirDi(x, y) && TileDi(x, y) == JenisTile.Dasar;

        // Semua petak yang bisa dicapai dengan berjalan kaki dari satu titik.
        public bool[,] Terjangkau(Titik dari)
        {
            var hasil = new bool[Lebar, Tinggi];
            var antre = new Queue<int>();
            int x = (int)Math.Floor(dari.X) - X0, y = (int)Math.Floor(dari.Y) - Y0;
            if (x < 0 || y < 0 || x >= Lebar || y >= Tinggi || Padat[x, y]) return hasil;
            hasil[x, y] = true;
            antre.Enqueue(y * Lebar + x);
            while (antre.Count > 0)
            {
                int k = antre.Dequeue();
                x = k % Lebar;
                y = k / Lebar;
                for (int a = 0; a < 4; a++)
                {
                    int nx = x + (a == 0 ? 1 : a == 1 ? -1 : 0), ny = y + (a == 2 ? 1 : a == 3 ? -1 : 0);
                    if (nx < 0 || ny < 0 || nx >= Lebar || ny >= Tinggi || Padat[nx, ny] || hasil[nx, ny]) continue;
                    hasil[nx, ny] = true;
                    antre.Enqueue(ny * Lebar + nx);
                }
            }

            return hasil;
        }
    }
}
