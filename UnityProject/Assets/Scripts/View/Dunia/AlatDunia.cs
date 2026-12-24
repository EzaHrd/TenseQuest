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
        private static readonly int IdRona = Shader.PropertyToID("_Rona");

        public static PetaDunia Peta { get; set; }

        public static Vector2 V(Titik t) => new Vector2(t.X, t.Y);

        public static float Tanah(Vector2 p) => Peta != null ? Peta.TinggiDi(p.x, p.y) : 0f;

        // Titik peta menjadi titik dunia, di atas permukaan tanah.
        public static Vector3 D(Vector2 p, float tinggi = 0f) => new Vector3(p.x, Tanah(p) + tinggi, p.y);

        public static Vector2 Datar(Vector3 p) => new Vector2(p.x, p.z);

        public static char Huruf(string idDunia) => idDunia == "PAST" ? 'A' : string.IsNullOrEmpty(idDunia) ? 'P' : idDunia[0];

        // Gambar datar yang menghadap kamera: tanda, ikon, dan pendar.
        public static SpriteRenderer Gambar(Transform induk, string nama, string path, Vector3 posisi, bool terang = false, float skala = 1f)
        {
            var go = new GameObject(nama);
            go.transform.SetParent(induk, false);
            go.transform.localPosition = posisi;
            go.transform.localScale = Vector3.one * skala;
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

        // Semua isi dunia dibuat lewat sini: "Tokoh/" dan "Boss/" menjadi tokoh, "Satwa/" menjadi hewan,
        // "Bangunan/", "Prop/", dan "Objek/" menjadi model, sisanya gambar datar.
        public static GameObject Benda(Transform induk, string path, Vector3 posisi, float skala = 1f, bool terang = false)
        {
            if (path.StartsWith("Bangunan/") || path.StartsWith("Prop/") || path.StartsWith("Objek/")) return Model(induk, path, posisi, 0f, skala);
            if (path.StartsWith("Tokoh/") || path.StartsWith("Boss/")) return Tokoh3D.Buat(induk, path, posisi, skala).gameObject;
            if (path.StartsWith("Satwa/")) return Satwa.Buat(induk, path.Substring(6), posisi, skala).gameObject;
            return Gambar(induk, path, path, posisi, terang, skala).gameObject;
        }

        // Kristal kata: badannya berwarna, pita emasnya tetap.
        public static GameObject Kristal(Transform induk, Vector3 posisi, Color warna, float skala = 1f, string kunci = "Objek/KristalKata")
        {
            GameObject go = Model(induk, kunci, posisi, 0f, skala);
            WarnaiKristal(go, warna);
            go.AddComponent<Berputar>().Sumbu = Vector3.up;
            return go;
        }

        public static void WarnaiKristal(GameObject go, Color warna)
        {
            var b = new MaterialPropertyBlock();
            b.SetColor(IdRona, new Color(warna.r, warna.g, warna.b, 1f));
            foreach (Renderer r in go.GetComponentsInChildren<Renderer>())
            {
                Material[] m = r.sharedMaterials;
                for (int i = 0; i < m.Length; i++) if (m[i] != null && m[i].name.Contains("Kristal")) r.SetPropertyBlock(b, i);
            }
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

        // Hewan yang tinggal di tiap dunia.
        public static string[] Hewan(string idDunia)
        {
            switch (idDunia)
            {
                case "PAST": return new[] { "Gagak", "Kucing", "Rubah" };
                case "FUTURE": return new[] { "RoboAnjing", "RoboAnjing", "KucingTidur" };
                case "LOST": return new[] { "Rubah", "Gagak", "KucingTidur" };
                default: return new[] { "Kucing", "Merpati", "Merpati", "KucingTidur" };
            }
        }
    }
}
