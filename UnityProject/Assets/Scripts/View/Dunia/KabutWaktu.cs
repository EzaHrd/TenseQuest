using System.Collections.Generic;
using TenseQuest.Model;
using UnityEngine;
using UnityEngine.Tilemaps;

namespace TenseQuest.View
{
    // Noda waktu di lantai zona yang rusak: petak 32 px berwarna ungu. Saat pulih, noda lenyap melingkar dari pusat.
    internal class KabutWaktu : MonoBehaviour
    {
        private Tilemap peta;
        private readonly List<Vector3Int> petak = new List<Vector3Int>();
        private Vector2 pusat;
        private float radius = -1f;
        private Color warna;

        public static KabutWaktu Buat(Transform induk, Vector2 pusat, Color warnaDunia)
        {
            var go = new GameObject("KabutWaktu", typeof(Grid));
            go.transform.SetParent(induk, false);
            var k = go.AddComponent<KabutWaktu>();
            var lapis = new GameObject("Lapis", typeof(Tilemap), typeof(TilemapRenderer));
            lapis.transform.SetParent(go.transform, false);
            var r = lapis.GetComponent<TilemapRenderer>();
            r.sortingOrder = AlatDunia.UrutLantai + 5;
            r.sharedMaterial = Aset32.Unlit;
            k.peta = lapis.GetComponent<Tilemap>();
            k.pusat = pusat;
            k.warna = warnaDunia;

            var ubin = new Tile[3];
            // Lantai yang gelap butuh noda lebih tipis supaya objek di atasnya tetap terbaca.
            float pekat = SesiGame.Alur.Model.DuniaAktif == "PRESENT" ? 1f : 0.55f;
            float[] alfa = { 0.56f * pekat, 0.44f * pekat, 0.3f * pekat };
            for (int i = 0; i < 3; i++)
            {
                ubin[i] = ScriptableObject.CreateInstance<Tile>();
                Texture2D t = Aset32.Putih.texture;
                ubin[i].sprite = Sprite.Create(t, new Rect(0, 0, t.width, t.height), new Vector2(0.5f, 0.5f), t.width, 0, SpriteMeshType.FullRect);
                ubin[i].color = new Color(0.2f, 0.08f, 0.42f, alfa[i]);
            }

            const float jari = 9f;
            for (int x = Mathf.FloorToInt(pusat.x - jari); x <= pusat.x + jari; x++)
            {
                for (int y = Mathf.FloorToInt(pusat.y - jari); y <= pusat.y + jari; y++)
                {
                    float d = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), pusat);
                    uint acak = (uint)(x * 374761393 ^ y * 668265263) >> 5;
                    if (d > jari || d > jari * 0.65f && acak % 3 == 0) continue;
                    var p = new Vector3Int(x, y, 0);
                    k.peta.SetTile(p, ubin[Mathf.Min(2, (int)(d / 3.2f))]);
                    k.petak.Add(p);
                }
            }

            return k;
        }

        public void Pulihkan() => radius = 0f;

        private void Update()
        {
            if (radius < 0f) return;
            radius += Time.deltaTime * 7f;
            for (int i = petak.Count - 1; i >= 0; i--)
            {
                Vector2 c = new Vector2(petak[i].x + 0.5f, petak[i].y + 0.5f);
                if (Vector2.Distance(c, pusat) > radius) continue;
                peta.SetTile(petak[i], null);
                petak.RemoveAt(i);
                if (Random.value < 0.45f)
                {
                    PartikelPiksel.Pancar(c, new Vector2(Random.Range(-0.4f, 0.4f), Random.Range(1.2f, 2.4f)), 1.2f, 1.1f, Color.Lerp(warna, Color.white, Random.value), "Kotak" + Random.Range(1, 4));
                }
            }

            if (petak.Count == 0) Destroy(gameObject);
        }
    }
}
