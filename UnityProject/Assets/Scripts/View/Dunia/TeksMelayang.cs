using TMPro;
using UnityEngine;

namespace TenseQuest.View
{
    // Tulisan kecil yang melompat dari titik di dunia, misalnya "+10 XP" atau "Pusing!".
    internal class TeksMelayang : MonoBehaviour
    {
        private TextMeshPro teks;
        private float umur;
        private float besar;
        private Vector3 laju;

        private static readonly System.Collections.Generic.Dictionary<TMP_FontAsset, Material> bahan = new System.Collections.Generic.Dictionary<TMP_FontAsset, Material>();

        // Satu material bergaris tepi gelap untuk semua tulisan dunia, supaya terbaca di atas rumput, batu, maupun langit.
        private static Material Bahan(TMP_FontAsset f)
        {
            if (bahan.TryGetValue(f, out Material m) && m != null) return m;
            m = new Material(f.material);
            m.EnableKeyword("OUTLINE_ON");
            m.SetFloat(ShaderUtilities.ID_FaceDilate, 0.2f);
            m.SetFloat(ShaderUtilities.ID_OutlineWidth, 0.26f);
            m.SetColor(ShaderUtilities.ID_OutlineColor, new Color(0.07f, 0.05f, 0.13f, 1f));
            bahan[f] = m;
            return m;
        }

        public static TextMeshPro Papan(Transform induk, Vector3 posisi, string isi, Color warna, float ukuran, bool judul = false)
        {
            var go = new GameObject("Teks");
            go.transform.SetParent(induk, false);
            go.transform.localPosition = posisi;
            var t = go.AddComponent<TextMeshPro>();
            t.font = judul ? AsetHD.FontJudul : AsetHD.FontBaca;
            t.text = isi;
            t.fontSize = ukuran;
            t.fontStyle = judul ? FontStyles.Normal : FontStyles.Bold;
            t.color = warna;
            t.alignment = TextAlignmentOptions.Center;
            t.textWrappingMode = TextWrappingModes.NoWrap;
            t.fontSharedMaterial = Bahan(t.font);
            t.rectTransform.sizeDelta = new Vector2(8f, 2f);
            return t;
        }

        public static void Tampil(Vector3 posisi, string isi, Color warna, float besar = 1f)
        {
            TextMeshPro t = Papan(null, posisi, isi, warna, 5.5f, true);
            var m = t.gameObject.AddComponent<TeksMelayang>();
            m.teks = t;
            m.besar = besar;
            m.laju = new Vector3(Random.Range(-0.5f, 0.5f), 3.4f, 0f);
        }

        private void Update()
        {
            float dt = Time.deltaTime;
            umur += dt;
            laju.y -= 6.5f * dt;
            if (laju.y < 0.25f) laju.y = 0.25f;
            transform.position += laju * dt;
            if (KameraDunia.Aktif != null) transform.rotation = KameraDunia.Aktif.Kamera.transform.rotation;
            float s = umur < 0.12f ? Mathf.Lerp(0.3f, 1.25f, umur / 0.12f) : Mathf.Lerp(1.25f, 1f, (umur - 0.12f) / 0.12f);
            transform.localScale = Vector3.one * (s * besar);
            teks.alpha = Mathf.Clamp01((1.25f - umur) / 0.35f);
            if (umur > 1.25f) Destroy(gameObject);
        }
    }
}
