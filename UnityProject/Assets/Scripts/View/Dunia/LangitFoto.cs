using System;
using UnityEngine;

namespace TenseQuest.View
{
    // Foto langit HDRI: gambar yang terlihat, bola pantulannya, dan arah terangnya. Dibuat oleh Tekstur/langit.py.
    internal static class LangitFoto
    {
        [Serializable]
        private class Data
        {
            public string nama;
            public float azimut;             // arah matahari di dalam foto
            public float[] x, z, ufuk;       // ragam cahaya sekitar ke timur dan utara; warna ufuk
        }

        [Serializable]
        private class Daftar { public Data[] isi; }

        private static readonly int IdFotoA = Shader.PropertyToID("_FotoA"), IdFotoB = Shader.PropertyToID("_FotoB"), IdCampur = Shader.PropertyToID("_Campur"), IdPutar = Shader.PropertyToID("_Putar"),
            IdPantulA = Shader.PropertyToID("_TQ_PantulA"), IdPantulB = Shader.PropertyToID("_TQ_PantulB"), IdSet = Shader.PropertyToID("_TQ_PantulSet"), IdPutarPantul = Shader.PropertyToID("_TQ_PantulPutar"),
            IdX = Shader.PropertyToID("_TQ_AmbienX"), IdZ = Shader.PropertyToID("_TQ_AmbienZ");

        private static Data[] isi;
        private static string terpasangA, terpasangB;

        private static Data Cari(string nama)
        {
            isi ??= JsonUtility.FromJson<Daftar>(Resources.Load<TextAsset>("HD/Langit/langit").text).isi;
            return Array.Find(isi, d => d.nama == nama) ?? isi[0];
        }

        public static Color Ufuk(string a, string b, float t) => Color.Lerp(Warna(Cari(a).ufuk), Warna(Cari(b).ufuk), t);
        private static Color Warna(float[] c) => new Color(c[0], c[1], c[2], 1f);

        public static void Lupakan() => terpasangA = terpasangB = null;

        // arahA dan arahB: arah kompas matahari game yang harus sama dengan arah matahari di foto.
        public static void Terapkan(Material langit, string a, float arahA, string b, float arahB, float campur, float kuatPantul, bool tinggi, float genang)
        {
            Data da = Cari(a), db = Cari(b);
            if (terpasangA != a)
            {
                langit.SetTexture(IdFotoA, Resources.Load<Texture2D>("HD/Langit/Langit_" + a));
                Shader.SetGlobalTexture(IdPantulA, Resources.Load<Cubemap>("HD/Langit/Pantul_" + a));
                terpasangA = a;
            }

            if (terpasangB != b)
            {
                langit.SetTexture(IdFotoB, Resources.Load<Texture2D>("HD/Langit/Langit_" + b));
                Shader.SetGlobalTexture(IdPantulB, Resources.Load<Cubemap>("HD/Langit/Pantul_" + b));
                terpasangB = b;
            }

            float pa = arahA - da.azimut, pb = arahB - db.azimut;
            langit.SetFloat(IdCampur, campur);
            langit.SetVector(IdPutar, new Vector4(pa / 360f, pb / 360f, 0f, 0f));
            float ra = pa * Mathf.Deg2Rad, rb = pb * Mathf.Deg2Rad;
            Shader.SetGlobalVector(IdPutarPantul, new Vector4(Mathf.Cos(ra), Mathf.Sin(ra), Mathf.Cos(rb), Mathf.Sin(rb)));
            Shader.SetGlobalVector(IdSet, new Vector4(kuatPantul, campur, tinggi ? 1f : 0f, genang));

            Ragam(da, pa, out Color xa, out Color za);
            Ragam(db, pb, out Color xb, out Color zb);
            Shader.SetGlobalVector(IdX, Color.Lerp(xa, xb, campur) * 0.7f);
            Shader.SetGlobalVector(IdZ, Color.Lerp(za, zb, campur) * 0.7f);
        }

        private static void Ragam(Data d, float putar, out Color x, out Color z)
        {
            float c = Mathf.Cos(putar * Mathf.Deg2Rad), s = Mathf.Sin(putar * Mathf.Deg2Rad);
            Color dx = Warna(d.x), dz = Warna(d.z);
            x = dx * c + dz * s;
            z = dz * c - dx * s;
        }
    }
}
