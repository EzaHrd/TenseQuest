using System.Collections.Generic;
using TenseQuest.Model;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.Tilemaps;

namespace TenseQuest.View
{
    // Menggambar satu PetaDunia: empat lapis ubin, benda hias, tabrakan, dan lampu di sekitar kamera.
    internal class PetaView : MonoBehaviour
    {
        // Ubin air dengan tiga bingkai.
        private class UbinAir : TileBase
        {
            public Sprite[] Bingkai;

            public override void GetTileData(Vector3Int p, ITilemap t, ref TileData d) => d.sprite = Bingkai[0];

            public override bool GetTileAnimationData(Vector3Int p, ITilemap t, ref TileAnimationData d)
            {
                d.animatedSprites = Bingkai;
                d.animationSpeed = 2.5f;
                d.animationStartTime = 0f;
                return true;
            }
        }

        private class Hias
        {
            public SpriteRenderer Gambar;
            public Rect Kotak;
            public float KakiY;
            public float Alfa = 1f;
        }

        private const int LampuMaks = 14;

        private PetaDunia peta;
        private Texture2D atlas;
        private readonly List<Hias> tinggi = new List<Hias>();
        private readonly List<Vector2> sumberCahaya = new List<Vector2>();
        private readonly List<Light2D> lampu = new List<Light2D>();
        private Color warnaLampu;
        private float hitungLampu;

        public Transform Pemain { get; set; }

        public static PetaView Buat(Transform induk, PetaDunia peta)
        {
            var go = new GameObject("Peta");
            go.transform.SetParent(induk, false);
            var v = go.AddComponent<PetaView>();
            v.peta = peta;
            v.atlas = Aset32.Gambar("Ubin/" + peta.IdDunia).texture;
            v.BuatUbin();
            v.BuatHias();
            v.BuatTabrakan();
            v.BuatCahaya();
            return v;
        }

        // ---------- Ubin ----------
        private Sprite Potong(int baris, int kolom) =>
            Sprite.Create(atlas, new Rect(kolom * 32, atlas.height - (baris + 1) * 32, 32, 32), new Vector2(0.5f, 0.5f), Aset32.Ppu, 0, SpriteMeshType.FullRect);

        private Tile[] Baris(int barisAwal, int jumlah)
        {
            var t = new Tile[jumlah];
            for (int i = 0; i < jumlah; i++)
            {
                t[i] = ScriptableObject.CreateInstance<Tile>();
                t[i].sprite = Potong(barisAwal + i / 8, i % 8);
                t[i].colliderType = Tile.ColliderType.None;
            }

            return t;
        }

        private Tilemap Lapis(Transform grid, string nama, int urut)
        {
            var go = new GameObject(nama, typeof(Tilemap), typeof(TilemapRenderer));
            go.transform.SetParent(grid, false);
            var r = go.GetComponent<TilemapRenderer>();
            r.sortingOrder = urut;
            r.sharedMaterial = Aset32.Lit;
            return go.GetComponent<Tilemap>();
        }

        private void BuatUbin()
        {
            var grid = new GameObject("Grid", typeof(Grid));
            grid.transform.SetParent(transform, false);
            Tile[] dasar = Baris(0, 8), jalan = Baris(1, 64), lantai = Baris(33, 64);
            var air = new UbinAir[64];
            for (int i = 0; i < 64; i++)
            {
                air[i] = ScriptableObject.CreateInstance<UbinAir>();
                air[i].Bingkai = new[] { Potong(9 + i / 8, i % 8), Potong(17 + i / 8, i % 8), Potong(25 + i / 8, i % 8) };
            }

            int n = PetaDunia.Lebar * PetaDunia.Tinggi;
            var a = new TileBase[n];
            var b = new TileBase[n];
            var c = new TileBase[n];
            var d = new TileBase[n];
            for (int iy = 0; iy < PetaDunia.Tinggi; iy++)
            {
                for (int ix = 0; ix < PetaDunia.Lebar; ix++)
                {
                    int x = ix + PetaDunia.X0, y = iy + PetaDunia.Y0, k = iy * PetaDunia.Lebar + ix;
                    int pola = (x & 1) + ((-y & 1) << 1);
                    uint acak = (uint)(x * 73856093 ^ y * 19349663);
                    a[k] = dasar[pola + ((acak >> 7) % 5 == 0 ? 4 : 0)];
                    if (peta.AirDi(x, y)) b[k] = air[Sambung(x, y, 0) * 4 + pola];
                    // Jalan di atas air digambar sebagai jembatan batu.
                    if (Batu(x, y)) d[k] = lantai[Sambung(x, y, 2) * 4 + pola];
                    if (peta.TileDi(x, y) == JenisTile.Jalan && !Batu(x, y) || Batu(x, y) && DekatJalan(x, y)) c[k] = jalan[Sambung(x, y, 1) * 4 + pola];
                }
            }

            var kotak = new BoundsInt(PetaDunia.X0, PetaDunia.Y0, 0, PetaDunia.Lebar, PetaDunia.Tinggi, 1);
            Lapis(grid.transform, "Dasar", -30000).SetTilesBlock(kotak, a);
            Lapis(grid.transform, "Air", -29000).SetTilesBlock(kotak, b);
            Lapis(grid.transform, "Jalan", -28000).SetTilesBlock(kotak, c);
            Lapis(grid.transform, "Lantai", -27000).SetTilesBlock(kotak, d);
        }

        private bool Batu(int x, int y) =>
            peta.TileDi(x, y) == JenisTile.Lantai || peta.TileDi(x, y) == JenisTile.Jalan && peta.AirDi(x, y) && PetaDunia.Dalam(x, y);

        // Jalan diteruskan sedikit di bawah tepi lantai, supaya rumput tidak mengintip di sambungannya.
        private bool DekatJalan(int x, int y)
        {
            if (peta.AirDi(x, y)) return false;
            for (int dx = -1; dx <= 1; dx++) for (int dy = -1; dy <= 1; dy++) if (peta.TileDi(x + dx, y + dy) == JenisTile.Jalan) return true;
            return false;
        }

        private int Sambung(int x, int y, int jenis) =>
            (Sama(x, y + 1, jenis) ? 1 : 0) | (Sama(x + 1, y, jenis) ? 2 : 0) | (Sama(x, y - 1, jenis) ? 4 : 0) | (Sama(x - 1, y, jenis) ? 8 : 0);

        private bool Sama(int x, int y, int jenis) =>
            jenis == 0 ? peta.AirDi(x, y) : jenis == 1 ? peta.TileDi(x, y) != JenisTile.Dasar : Batu(x, y);

        // ---------- Benda hias ----------
        private void BuatHias()
        {
            var induk = new GameObject("Hias").transform;
            induk.SetParent(transform, false);
            foreach (Penempatan p in peta.Dekor)
            {
                Vector2 kaki = new Vector2(p.X, p.Y);
                SpriteRenderer sr = AlatDunia.Gambar(induk, p.Kunci, p.Kunci, kaki, AlatDunia.Urut(p.Y));
                Vector2 u = sr.sprite.rect.size / 32f;
                if (p.Terang) sumberCahaya.Add(kaki + new Vector2(0f, u.y * 0.75f));
                if (u.y > 2.6f)
                {
                    tinggi.Add(new Hias { Gambar = sr, KakiY = p.Y, Kotak = new Rect(p.X - u.x / 2f + 0.3f, p.Y + 0.3f, u.x - 0.6f, u.y - 0.8f) });
                }
            }
        }

        // ---------- Tabrakan ----------
        private void BuatTabrakan()
        {
            var go = new GameObject("Tabrakan");
            go.transform.SetParent(transform, false);
            var badan = go.AddComponent<Rigidbody2D>();
            badan.bodyType = RigidbodyType2D.Static;
            foreach (Penempatan p in peta.Dekor)
            {
                if (p.LebarTabrak <= 0f) continue;
                Kotak(go, new Vector2(p.X, p.Y + p.TinggiTabrak / 2f), new Vector2(p.LebarTabrak, p.TinggiTabrak));
            }

            foreach (SitusMisi m in peta.Misi) Kotak(go, new Vector2(m.Pusat.X, m.Pusat.Y + 1.3f), new Vector2(3.4f, 1.6f));
            Kotak(go, new Vector2(peta.Altar.X, peta.Altar.Y + 0.8f), new Vector2(3.2f, 1.6f));

            // Petak air dan tepi peta digabung menjadi persegi besar supaya jumlah collider kecil.
            var sudah = new bool[PetaDunia.Lebar, PetaDunia.Tinggi];
            for (int y = 0; y < PetaDunia.Tinggi; y++)
            {
                for (int x = 0; x < PetaDunia.Lebar; x++)
                {
                    if (!Tertutup(x, y) || sudah[x, y]) continue;
                    int w = 1;
                    while (x + w < PetaDunia.Lebar && Tertutup(x + w, y) && !sudah[x + w, y]) w++;
                    int h = 1;
                    bool lanjut = true;
                    while (lanjut && y + h < PetaDunia.Tinggi)
                    {
                        for (int i = 0; i < w && lanjut; i++) lanjut = Tertutup(x + i, y + h) && !sudah[x + i, y + h];
                        if (lanjut) h++;
                    }

                    for (int i = 0; i < w; i++) for (int j = 0; j < h; j++) sudah[x + i, y + j] = true;
                    Kotak(go, new Vector2(x + PetaDunia.X0 + w / 2f, y + PetaDunia.Y0 + h / 2f), new Vector2(w, h));
                }
            }
        }

        private bool Tertutup(int x, int y) =>
            x < 2 || y < 2 || x >= PetaDunia.Lebar - 2 || y >= PetaDunia.Tinggi - 2 || peta.Air[x, y] && peta.Tile[x, y] == JenisTile.Dasar;

        private static void Kotak(GameObject go, Vector2 pusat, Vector2 ukuran)
        {
            var c = go.AddComponent<BoxCollider2D>();
            c.offset = pusat;
            c.size = ukuran;
        }

        // ---------- Cahaya ----------
        private void BuatCahaya()
        {
            var go = new GameObject("CahayaGlobal");
            go.transform.SetParent(transform, false);
            var g = go.AddComponent<Light2D>();
            g.lightType = Light2D.LightType.Global;
            switch (peta.IdDunia)
            {
                case "PAST": g.color = UiKode.Warna("#c9a0b8"); g.intensity = 0.8f; warnaLampu = UiKode.Warna("#ffb060"); break;
                case "FUTURE": g.color = UiKode.Warna("#9fb4e8"); g.intensity = 0.82f; warnaLampu = UiKode.Warna("#7ff0ff"); break;
                case "LOST": g.color = UiKode.Warna("#a596e0"); g.intensity = 0.82f; warnaLampu = UiKode.Warna("#d5a8ff"); break;
                default: g.color = UiKode.Warna("#fff3dd"); g.intensity = 0.96f; warnaLampu = UiKode.Warna("#ffd890"); break;
            }

            float kuat = peta.IdDunia == "PRESENT" ? 0.3f : 0.75f;
            for (int i = 0; i < LampuMaks; i++) lampu.Add(AlatDunia.Lampu(transform, new Vector2(9999, 9999), warnaLampu, 4.2f, kuat));
        }

        private void Update()
        {
            if (Pemain == null) return;
            Vector2 p = Pemain.position;
            foreach (Hias h in tinggi)
            {
                bool tertutup = p.y > h.KakiY && h.Kotak.Contains(p + new Vector2(0f, 0.5f));
                float tujuan = tertutup ? 0.42f : 1f;
                if (Mathf.Approximately(h.Alfa, tujuan)) continue;
                h.Alfa = Mathf.MoveTowards(h.Alfa, tujuan, Time.deltaTime * 4f);
                h.Gambar.color = new Color(1f, 1f, 1f, h.Alfa);
            }

            hitungLampu -= Time.deltaTime;
            if (hitungLampu > 0f) return;
            hitungLampu = 0.2f;
            int n = 0;
            foreach (Vector2 s in sumberCahaya)
            {
                if (n >= LampuMaks) break;
                if (Mathf.Abs(s.x - p.x) < 15f && Mathf.Abs(s.y - p.y) < 10f) lampu[n++].transform.position = s;
            }

            for (int i = n; i < LampuMaks; i++) lampu[i].transform.position = new Vector2(9999, 9999);
        }
    }
}
