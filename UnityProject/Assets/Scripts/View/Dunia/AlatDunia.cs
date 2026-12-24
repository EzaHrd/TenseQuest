using System.Collections.Generic;
using TenseQuest.Model;
using UnityEngine;
using UnityEngine.Rendering;

namespace TenseQuest.View
{
    // Pembantu untuk membuat objek dunia 2,5D lewat kode. 1 unit = 1 meter.
    // Peta memakai (x, y) datar; di dunia 3D titik itu menjadi (x, tinggi, y).
    internal static class AlatDunia
    {
        private static readonly int IdDasar = Shader.PropertyToID("_BaseColor");
        private static readonly int IdMain = Shader.PropertyToID("_MainTex");
        private static readonly int IdWarna = Shader.PropertyToID("_Warna");

        public static PetaDunia Peta { get; set; }

        public static Vector2 V(Titik t) => new Vector2(t.X, t.Y);

        public static float Tanah(Vector2 p) => Peta != null ? Peta.TinggiDi(p.x, p.y) : 0f;

        // Titik peta menjadi titik dunia, di atas permukaan tanah.
        public static Vector3 D(Vector2 p, float tinggi = 0f) => new Vector3(p.x, Tanah(p) + tinggi, p.y);

        public static Vector2 Datar(Vector3 p) => new Vector2(p.x, p.z);

        public static char Huruf(string idDunia) => idDunia == "PAST" ? 'A' : string.IsNullOrEmpty(idDunia) ? 'P' : idDunia[0];

        // Ukuran nyata tiap ilustrasi; gambar asalnya dibuat sama besar supaya tajam.
        private static float Skala(string path)
        {
            switch (path)
            {
                case "Objek/MukaJam":
                case "Objek/JarumJam":
                case "Objek/JarumMenit":
                case "Objek/Roda": return 1.65f;
                case "Objek/Lonceng": return 0.95f;
                case "Objek/Lentera": return 0.62f;
                case "Objek/Pecahan": return 0.62f;
                case "Objek/KristalKata": return 0.78f;
                case "Objek/Teleport": return 1.7f;
                case "Objek/Meteor": return 1.3f;
                case "Objek/Adonan":
                case "Objek/Roti": return 0.75f;
                case "Objek/Penunjuk": return 1.15f;
            }

            if (path.StartsWith("Boss/")) return 1.4f;
            if (path.StartsWith("Hewan/Merpati")) return 0.4f;
            if (path.StartsWith("Hewan/Gagak")) return 0.5f;
            if (path.StartsWith("Hewan/Kucing")) return 0.52f;
            if (path.StartsWith("Hewan/")) return 0.68f;
            return 1f;
        }

        // Ilustrasi 2D yang berdiri tegak di dunia 3D dan ikut menjatuhkan bayangan.
        public static SpriteRenderer Gambar(Transform induk, string nama, string path, Vector3 posisi, bool terang = false, float skala = 1f)
        {
            var go = new GameObject(nama);
            go.transform.SetParent(induk, false);
            go.transform.localPosition = posisi;
            go.transform.localScale = Vector3.one * (skala * Skala(path));
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = AsetHD.Gambar(path);
            sr.sharedMaterial = AsetHD.Bahan(terang ? "SpriteTerang" : "Sprite");
            sr.shadowCastingMode = terang ? ShadowCastingMode.Off : ShadowCastingMode.On;
            sr.receiveShadows = !terang;
            go.AddComponent<HadapKamera>();
            return sr;
        }

        // Gambar cahaya yang ditambahkan ke latar (pendar, cincin, lingkaran sihir).
        public static SpriteRenderer Pendar(Transform induk, string path, Vector3 posisi, Color warna, float skala, bool rebah = false)
        {
            SpriteRenderer sr = Gambar(induk, "Pendar", path, posisi, true, skala / AsetHD.Gambar(path).bounds.size.x);
            sr.sharedMaterial = AsetHD.Bahan("EfekTambah");
            sr.color = warna;
            if (rebah) Rebahkan(sr);
            else sr.GetComponent<HadapKamera>().Tegak = false;
            return sr;
        }

        // Bayangan lembut di kaki, supaya tokoh tetap menapak saat matahari tertutup.
        public static SpriteRenderer Bayangan(Transform induk, Vector3 posisi, float lebar = 0.9f)
        {
            SpriteRenderer sr = Gambar(induk, "Bayangan", "Efek/Bayangan", posisi + new Vector3(0f, 0.03f, 0f), true, lebar / AsetHD.Gambar("Efek/Bayangan").bounds.size.x);
            sr.sharedMaterial = AsetHD.Bahan("EfekBiasa");
            sr.color = new Color(0f, 0f, 0.05f, 0.5f);
            Rebahkan(sr);
            return sr;
        }

        // Gambar yang rebah di tanah tidak ikut menghadap kamera.
        public static void Rebahkan(SpriteRenderer sr)
        {
            Object.DestroyImmediate(sr.GetComponent<HadapKamera>());
            sr.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
        }

        public static GameObject Model(Transform induk, string kunci, Vector3 posisi, float putar = 0f, float skala = 1f)
        {
            GameObject asal = AsetHD.Model(kunci);
            GameObject go = asal != null ? Object.Instantiate(asal, induk, false) : new GameObject(kunci);
            go.name = kunci;
            go.transform.SetParent(induk, false);
            go.transform.localPosition = posisi;
            go.transform.localRotation = Quaternion.Euler(0f, putar, 0f);
            go.transform.localScale = Vector3.one * skala;
            return go;
        }

        // Benda kecil bisa berupa model 3D atau ilustrasi; pemanggil tidak perlu tahu bedanya.
        public static GameObject Benda(Transform induk, string path, Vector3 posisi, float skala = 1f)
        {
            if (path.StartsWith("Bangunan/") || path.StartsWith("Prop/")) return Model(induk, path, posisi, 0f, skala);
            return Gambar(induk, path, path, posisi, false, skala).gameObject;
        }

        public static Light Lampu(Transform induk, Vector3 posisi, Color warna, float radius, float kuat)
        {
            var go = new GameObject("Cahaya");
            go.transform.SetParent(induk, false);
            go.transform.localPosition = posisi;
            var l = go.AddComponent<Light>();
            l.type = LightType.Point;
            l.color = warna;
            l.intensity = kuat;
            l.range = radius;
            l.shadows = LightShadows.None;
            return l;
        }

        // Kotak, bola, silinder, dan bentuk dasar lain memakai material dunia yang sama.
        public static GameObject Bentuk(Transform induk, PrimitiveType jenis, Vector3 posisi, Vector3 ukuran, string bahan, bool tabrakan = false)
        {
            GameObject go = GameObject.CreatePrimitive(jenis);
            go.transform.SetParent(induk, false);
            go.transform.localPosition = posisi;
            go.transform.localScale = ukuran;
            go.GetComponent<Renderer>().sharedMaterial = AsetHD.Bahan(bahan);
            if (!tabrakan) Object.Destroy(go.GetComponent<Collider>());
            return go;
        }

        // Mewarnai satu benda 3D tanpa membuat material baru.
        public static void Cat(Renderer r, Color warna)
        {
            var b = new MaterialPropertyBlock();
            b.SetColor(IdDasar, warna);
            r.SetPropertyBlock(b);
        }

        public static void Tekstur(Renderer r, Texture t, Color warna)
        {
            var b = new MaterialPropertyBlock();
            r.GetPropertyBlock(b);
            if (t != null) b.SetTexture(IdMain, t);
            b.SetColor(IdWarna, warna);
            r.SetPropertyBlock(b);
        }

        public static string SpriteNpc(string nama)
        {
            switch (nama)
            {
                case "Master Hendra": return "Tokoh/Present_MasterHendra";
                case "Madam Selin": return "Tokoh/Selin";
                case "Baker Rina": return "Tokoh/Present_BakerRina";
                case "Conductor Bima": return "Tokoh/Present_ConductorBima";
                case "Captain Doran": return "Tokoh/Doran";
                case "Keeper Isolde": return "Tokoh/Isolde";
                case "Scribe Corvin": return "Tokoh/Corvin";
                case "Mason Thessaly": return "Tokoh/Thessaly";
                case "Robot Nova": return "Tokoh/Robo";
                case "Conductor Mira": return "Tokoh/Kondektur";
                case "Engineer Arka": return "Tokoh/Insinyur";
                case "Keeper Surya": return "Tokoh/PenjagaSurya";
                case "Sir Alden": return "Tokoh/Kesatria";
                case "Hermit Orlo": return "Tokoh/Pertapa";
                case "Dreamer Ilo": return "Tokoh/Pemimpi";
                case "Maestra Selene": return "Tokoh/Dirigen";
                default: return "Tokoh/Oliver";
            }
        }

        public static string[] SpriteWarga(string idDunia)
        {
            switch (idDunia)
            {
                case "PAST": return new[] { "Tokoh/Petani", "Tokoh/Kesatria", "Tokoh/Anak", "Tokoh/Corvin" };
                case "FUTURE": return new[] { "Tokoh/Robo", "Tokoh/Insinyur", "Tokoh/Anak", "Tokoh/Kondektur" };
                case "LOST": return new[] { "Tokoh/Pemimpi", "Tokoh/Pertapa", "Tokoh/Dirigen", "Tokoh/Anak" };
                default: return new[] { "Tokoh/Petani", "Tokoh/Present_Clara", "Tokoh/Anak", "Tokoh/Present_ArchivistBram", "Tokoh/Present_GardenerMaya" };
            }
        }

        public static string SpriteBoss(string idDunia) =>
            "Boss/" + (idDunia == "PAST" ? "Malakor" : idDunia == "FUTURE" ? "Vega" : idDunia == "LOST" ? "Paradox" : "Lyra");

        // Jenis hewan per dunia: {diam, langkah A, langkah B}.
        public static List<string[]> Hewan(string idDunia)
        {
            var kucing = new[] { "Hewan/Kucing_Duduk", "Hewan/Kucing_A", "Hewan/Kucing_B" };
            var tidur = new[] { "Hewan/Kucing_Tidur", "Hewan/Kucing_A", "Hewan/Kucing_B" };
            var merpati = new[] { "Hewan/Merpati_Diam", "Hewan/Merpati_A", "Hewan/Merpati_B" };
            var robo = new[] { "Hewan/Robo_A", "Hewan/Robo_A", "Hewan/Robo_B" };
            var rubah = new[] { "Hewan/Rubah_A", "Hewan/Rubah_A", "Hewan/Rubah_B" };
            var gagak = new[] { "Hewan/Gagak", "Hewan/Gagak", "Hewan/Gagak" };
            switch (idDunia)
            {
                case "PAST": return new List<string[]> { gagak, kucing, rubah };
                case "FUTURE": return new List<string[]> { robo, robo, tidur };
                case "LOST": return new List<string[]> { rubah, gagak, tidur };
                default: return new List<string[]> { kucing, merpati, merpati, tidur };
            }
        }
    }
}
