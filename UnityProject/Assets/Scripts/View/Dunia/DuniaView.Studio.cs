#if UNITY_EDITOR
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace TenseQuest.View
{
    // Studio foto, hanya di Editor: potret dialog, tokoh cerita, lambang, dan gambar judul dirender dari model 3D yang sama dengan permainan.
    // Tiap potret difoto dua kali (latar hitam dan putih) lalu selisihnya menjadi bagian tembus pandang.
    public partial class DuniaView
    {
        public static string CatatanStudio { get; private set; } = string.Empty;
        private static readonly Vector3 Panggung = new Vector3(0f, 240f, 0f);

        private static readonly string[] Penuh = { "Paradox", "Lyra", "Oliver", "Pemain" };
        private static readonly string[] Lambang = { "MukaJam", "JarumMenit", "Roda", "Pecahan", "Penunjuk", "Surat" };

        public void BuatPotret(string folder)
        {
            CatatanStudio = "mulai";
            Directory.CreateDirectory(folder);
            StartCoroutine(Studio(folder));
        }

        private IEnumerator Studio(string folder)
        {
            Camera k = KameraStudio();
            var nama = new List<string>();
            foreach (GameObject g in Resources.LoadAll<GameObject>("HD/Tokoh3D")) if (g.name != "Gerak") nama.Add(g.name);
            foreach (string n in nama)
            {
                Tokoh3D t = Tokoh3D.Buat(transform, "Tokoh/" + n, Panggung);
                t.transform.rotation = Quaternion.Euler(0f, 180f + 16f, 0f); // wajah ke kamera, sedikit menyerong
                t.Gerak("Idle_Loop");
                yield return new WaitForSeconds(0.9f);
                yield return new WaitForEndOfFrame();
                Vector3 kepala = t.Tulang(HumanBodyBones.Head).position + Vector3.up * 0.04f * t.Tinggi;
                kepala.x = Panggung.x;
                Bidik(k, kepala, t.Tinggi * 0.46f);
                Foto(k, Path.Combine(folder, n), 720, 804);
                if (Array.IndexOf(Penuh, n) >= 0)
                {
                    Bidik(k, Panggung + Vector3.up * t.Tinggi * 0.52f, t.Tinggi * 1.25f);
                    Foto(k, Path.Combine(folder, "Penuh_" + n), 1200, 1600);
                }

                Destroy(t.gameObject);
                yield return null;
            }

            foreach (string n in Lambang)
            {
                GameObject g = AlatDunia.Model(transform, "Objek/" + n, Panggung);
                if (n == "Pecahan") AlatDunia.WarnaiKristal(g, UiKode.Emas);
                yield return null;
                Bounds b = Batas(g);
                Bidik(k, b.center, Mathf.Max(b.size.x, b.size.y) * 1.08f);
                Foto(k, Path.Combine(folder, n), 1000, 1000);
                CatatanStudio += $" {n}:pusat {b.center - Panggung} ukuran {b.size}";
                Destroy(g);
                yield return null;
            }

            Destroy(k.gameObject);
            CatatanStudio += " SELESAI " + nama.Count;
        }

        // Gambar judul: pemain di tebing, jam Chronos di langit, dan empat pulau dunia. Kolom menu di kiri sengaja dibiarkan langit.
        // penutup = true: tanpa jam dan tanpa pemain, pulau di keempat sudut, dipakai sebagai latar Ending.
        public void BuatJudul(string berkas, float jam, bool penutup = false)
        {
            CatatanStudio = "mulai";
            StartCoroutine(Judul(berkas, jam, penutup));
        }

        private IEnumerator Judul(string berkas, float jam, bool penutup)
        {
            Transform akar = new GameObject("AdeganJudul").transform;
            akar.SetParent(transform, false);
            akar.position = Panggung;
            Camera k = KameraStudio();
            k.clearFlags = CameraClearFlags.Skybox;
            k.fieldOfView = 42f;
            k.farClipPlane = 900f;
            k.transform.SetPositionAndRotation(Panggung + new Vector3(0f, 2.5f, -7.2f), Quaternion.Euler(-5f, 0f, 0f));

            Pulau(akar, "Pulau_kini", penutup ? new Vector3(-30f, 20f, 72f) : new Vector3(9f, 15.5f, 72f), -14f, "Kota/Akademi 0 2 0 .72", "Kota/KincirAngin -6 0 -20 .55", "Kota/Rumah1 5.4 -2.6 24 .55", "Prop/Present_Pohon -4.4 -4 0 .5", "Prop/Present_Pohon2 2.2 -5.4 0 .45", "Prop/Present_AirMancur -1 -4.4 0 .7");
            Pulau(akar, "Pulau_lama", penutup ? new Vector3(33f, 21f, 78f) : new Vector3(43.5f, 17f, 78f), 14f, "Bangunan/Past_Gerbang 0 -1 0 .8", "Bangunan/Past_Mercusuar 4.6 3.4 0 .8", "Bangunan/Past_Menara -5 2.6 12 .8", "Bangunan/Past_Rumah 5.4 -3.6 -30 .5", "Prop/Past_Pohon -5.2 -4 0 .5", "Prop/Past_Pohon 1.6 -6 0 .4");
            Pulau(akar, "Pulau_depan", penutup ? new Vector3(-31f, -5.5f, 60f) : new Vector3(7.5f, -3.2f, 60f), -10f, "Bangunan/Future_Gedung 1 2.6 0 .7", "Bangunan/Future_Gedung2 -4 2 14 .7", "Bangunan/Future_Gedung2 5 .6 -10 .55", "Bangunan/Future_MenaraSurya -1.2 -3.4 0 .5", "Bangunan/Future_Stasiun 3.8 -4.6 -16 .45", "Prop/Future_Pohon -5.6 -3.2 0 .5");
            Pulau(akar, "Pulau_hilang", penutup ? new Vector3(31f, -4f, 60f) : new Vector3(35f, -2f, 60f), 14f, "Bangunan/Lost_Kapel 0 1 0 .85", "Bangunan/Lost_MenaraJam 4.8 2 -10 .75", "Bangunan/Lost_Pondok -5 -.6 24 .6", "Prop/Lost_Pohon 4 -4.4 0 .5", "Prop/Lost_Pohon -2.6 -5.4 0 .4", "Prop/Lost_Kristal 1.4 -5.6 0 1");

            if (!penutup)
            {
                var pusatJam = new Vector3(12.6f, 7.4f, 30f);
                Transform muka = AlatDunia.Model(akar, "Objek/MukaJam", pusatJam, 0f, 4.6f).transform;
                AlatDunia.Model(muka, "Objek/JarumJam", new Vector3(0f, 0f, -0.06f)).transform.localRotation = Quaternion.Euler(0f, 0f, 58f);
                AlatDunia.Model(muka, "Objek/JarumMenit", new Vector3(0f, 0f, -0.09f)).transform.localRotation = Quaternion.Euler(0f, 0f, -62f);
                AlatDunia.Model(akar, "Objek/Roda", pusatJam + new Vector3(-4.6f, -3.6f, 1.6f), 0f, 1.7f);
                AlatDunia.Model(akar, "Objek/Roda", pusatJam + new Vector3(5f, 3.4f, 2f), 0f, 1.3f);
                for (int i = 0; i < 14; i++)
                {
                    float a = i * 2.4f, r = 6.4f + 2.6f * Mathf.Repeat(i * 0.37f, 1f);
                    GameObject g = AlatDunia.Model(akar, "Objek/Kristal", pusatJam + new Vector3(Mathf.Cos(a) * r, Mathf.Sin(a) * r * 0.8f, -2f + 3f * Mathf.Repeat(i * 0.61f, 1f)), i * 40f, 0.5f + 0.5f * Mathf.Repeat(i * 0.23f, 1f));
                    g.transform.localRotation = Quaternion.Euler(i * 17f, i * 40f, i * 31f);
                    AlatDunia.WarnaiKristal(g, UiKode.WarnaDunia(new[] { "PRESENT", "PAST", "FUTURE", "LOST" }[i % 4]));
                }

                Pulau(akar, "Tebing", new Vector3(4.6f, -0.05f, 3.4f), 0f);
                Tokoh3D t = Tokoh3D.Buat(akar, "Tokoh/Pemain", new Vector3(3.9f, -0.05f, 2.4f), 1.25f);
                t.transform.localRotation = Quaternion.Euler(0f, 22f, 0f);
                t.Gerak("Idle_Loop");
                t.Tatap = Panggung + pusatJam;
                AlatDunia.Lampu(akar, new Vector3(4.4f, 2.2f, 1.6f), UiKode.Emas, 7f, 2.4f);
            }

            CahayaDunia.Aktif.Jam = jam;
            CahayaDunia.Aktif.Pulih = 1f;
            yield return new WaitForSeconds(4.5f);
            CahayaDunia.Aktif.Jam = jam;
            yield return new WaitForEndOfFrame();
            float kabut = RenderSettings.fogEndDistance;
            RenderSettings.fogEndDistance = 520f;
            RenderSettings.skybox.SetColor("_Atas", UiKode.Warna("#1f55b4"));
            RenderSettings.skybox.SetColor("_Tengah", UiKode.Warna("#5aa7ee"));
            RenderSettings.skybox.SetColor("_Bawah", UiKode.Warna("#d9dcfb"));
            Shader.SetGlobalVector("_TQ_Pemain", Vector4.zero);
            k.aspect = 16f / 9f;
            k.GetUniversalAdditionalCameraData().renderPostProcessing = true;
            Simpan(k, berkas, 3840, 2160);
            RenderSettings.fogEndDistance = kabut;
            Destroy(akar.gameObject);
            Destroy(k.gameObject);
            CatatanStudio = "SELESAI";
        }

        // Isi pulau: "model x z putar skala".
        private static Transform Pulau(Transform akar, string rupa, Vector3 posisi, float putar, params string[] isi)
        {
            var asal = UnityEditor.AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Studio/" + rupa + ".benda");
            Transform p = Instantiate(asal, akar, false).transform;
            p.localPosition = posisi;
            p.localRotation = Quaternion.Euler(0f, putar, 0f);
            foreach (string baris in isi)
            {
                string[] s = baris.Split(' ');
                float N(int i) => float.Parse(s[i], System.Globalization.CultureInfo.InvariantCulture);
                AlatDunia.Model(p, s[0], new Vector3(N(1), 0f, N(2)), N(3), N(4));
            }

            return p;
        }

        private static Bounds Batas(GameObject g)
        {
            var b = new Bounds(g.transform.position, Vector3.zero);
            bool awal = true;
            foreach (Renderer r in g.GetComponentsInChildren<Renderer>())
            {
                if (awal) b = r.bounds; else b.Encapsulate(r.bounds);
                awal = false;
            }

            return b;
        }

        private static Camera KameraStudio()
        {
            var k = new GameObject("KameraStudio").AddComponent<Camera>();
            k.enabled = false;
            k.fieldOfView = 16f;
            k.nearClipPlane = 0.05f;
            k.farClipPlane = 60f;
            k.clearFlags = CameraClearFlags.SolidColor;
            k.GetUniversalAdditionalCameraData().SetRenderer(1);
            return k;
        }

        // Kamera di selatan benda, sejauh yang membuat bidang setinggi "tinggi" meter memenuhi gambar.
        private static void Bidik(Camera k, Vector3 pusat, float tinggi) =>
            k.transform.SetPositionAndRotation(pusat + Vector3.back * (tinggi * 0.5f / Mathf.Tan(k.fieldOfView * 0.5f * Mathf.Deg2Rad)), Quaternion.identity);

        private static void Foto(Camera k, string berkas, int l, int t)
        {
            Shader.SetGlobalVector("_TQ_Pemain", Vector4.zero);
            k.aspect = (float)l / t;
            foreach (bool putih in new[] { false, true })
            {
                k.backgroundColor = putih ? Color.white : Color.black;
                Simpan(k, berkas + (putih ? "_p.png" : "_h.png"), l, t);
            }
        }

        private static void Simpan(Camera k, string berkas, int l, int t)
        {
            var rt = new RenderTexture(l, t, 24, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB);
            RenderPipeline.SubmitRenderRequest(k, new UniversalRenderPipeline.SingleCameraRequest { destination = rt });
            RenderTexture.active = rt;
            var g = new Texture2D(l, t, TextureFormat.RGB24, false);
            g.ReadPixels(new Rect(0, 0, l, t), 0, 0);
            RenderTexture.active = null;
            File.WriteAllBytes(berkas, g.EncodeToPNG());
            Destroy(g);
            rt.Release();
        }
    }
}
#endif
