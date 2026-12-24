using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Playables;
using UnityEngine.Rendering;
using Random = UnityEngine.Random;

namespace TenseQuest.View
{
    internal enum Ekspresi { Biasa, Separuh, Tutup, Senang, Kaget, Marah }

    // Satu tokoh 3D: model dari Blender, gerakan Humanoid bersama, ekspresi wajah, kedipan, dan fisika kain.
    [DefaultExecutionOrder(50)]
    internal class Tokoh3D : MonoBehaviour
    {
        private const string Folder = "HD/Tokoh3D/", FolderSatwa = "HD/Satwa/";
        private const int JumlahSlot = 3;

        private static readonly int IdWajah = Shader.PropertyToID("_Wajah");
        private static readonly int IdMata = Shader.PropertyToID("_SelMata");
        private static readonly int IdMulut = Shader.PropertyToID("_SelMulut");
        private static readonly int IdKilat = Shader.PropertyToID("_Kilat");
        private static readonly int IdLarut = Shader.PropertyToID("_Larut");
        private static readonly int IdKostum = Shader.PropertyToID("_Kostum");
        private static readonly int IdTembus = Shader.PropertyToID("_Tembus");
        private static readonly int IdRona = Shader.PropertyToID("_Rona");
        private static readonly int IdPijar = Shader.PropertyToID("_Pijar");
        private static readonly int IdTepiLarut = Shader.PropertyToID("_TepiLarut");
        private static Dictionary<string, AnimationClip> klip;
        private static AvatarMask topengAtas, topengKanan, topengKiri;

        private struct Slot
        {
            public AnimationClipPlayable Main;
            public string Nama;
            public float Bobot;
        }

        // Benda di tangan. Tongkat selalu tegak; lentera dan jam berayun sebagai bandul teredam.
        private class Pegangan
        {
            public Transform T;
            public Quaternion Diam;
            public bool Gantung;
            public Vector3 Lalu, Laju, Miring, LajuMiring;
        }

        private readonly Slot[] slot = new Slot[JumlahSlot];
        private Animator animator;
        private PlayableGraph graf;
        private AnimationMixerPlayable campur;
        private AnimationLayerMixerPlayable lapis;
        private AnimationClipPlayable atas;
        private Material bahan;
        private Renderer[] rupa;
        private int kini = -1;
        private float pudar = 0.18f, sisaAtas, bobotAtas, tujuanAtas, sisaSekali = -1f;
        private Action selesaiSekali;
        private string sesudahSekali;
        private float kedip, sisaEkspresi, faseBicara;
        private Ekspresi ekspresi, ekspresiDasar;
        private int mulutDasar;
        private bool humanoid;

        // Laju asli gerakan (m/detik) pada badan setinggi 1,56 m, diukur dari telapak yang menapak.
        public static float LajuWalk = 0.95f, LajuJog = 5.2f, LajuSprint = 8.1f;

        private Transform tulangKepala, tulangLeher, kakiKiri, kakiKanan;
        private readonly Transform[] punggung = new Transform[3];
        private readonly List<Pegangan> pegangan = new List<Pegangan>();
        private readonly List<Transform> orbit = new List<Transform>();
        private readonly List<Vector3> letakOrbit = new List<Vector3>();
        private Transform dadaOrbit, pahaKiri, pahaKanan, pinggul;
        private float rapat;
        private readonly bool[] genggam = new bool[2];
        private float bobotGenggam = 1f;
        private float putarKini, tatapYaw, tatapPitch, tinggiKiri, tinggiKanan;
        private bool pijakKiri, pijakKanan;

        public string Nama { get; private set; }
        public Vector3? Tatap { get; set; }       // titik yang dilihat kepala
        public float PutarBadan { get; set; }     // derajat putaran dada terhadap pinggul
        public Action<Vector3> Langkah;           // telapak menyentuh tanah
        public Animator Anim => animator;
        public Material Bahan => bahan;
        public KainFisika Kain { get; private set; }
        public float Tinggi { get; private set; } = 1.6f;
        public bool Bicara { get; set; }
        public bool BebasTangan { get; set; }     // menurunkan lengan yang biasanya mengangkat tongkat
        public string KlipKini => kini < 0 ? null : slot[kini].Nama;

        public static string Kunci(string path)
        {
            int i = path.LastIndexOf('/');
            string n = i < 0 ? path : path.Substring(i + 1);
            return n.StartsWith("Present_") ? n.Substring(8) : n;
        }

        public static bool Ada(string path) => Resources.Load<GameObject>(Folder + Kunci(path)) != null;

        public static Tokoh3D Buat(Transform induk, string path, Vector3 posisi, float skala = 1f, bool fisika = true)
        {
            string nama = Kunci(path);
            var asal = Resources.Load<GameObject>((path.StartsWith("Satwa/") ? FolderSatwa : Folder) + nama);
            if (asal == null) Debug.LogError("Tokoh 3D tidak ada: " + nama);
            var go = new GameObject("Tokoh3D_" + nama);
            go.transform.SetParent(induk, false);
            if (asal != null)
            {
                // Gerakan Humanoid menghadap -Z; di permainan depan berarti +Z.
                GameObject isi = Instantiate(asal, go.transform, false);
                isi.name = nama;
                if (!path.StartsWith("Satwa/")) isi.transform.localRotation = Quaternion.Euler(0f, 180f, 0f) * isi.transform.localRotation;
            }

            go.transform.localPosition = posisi;
            go.transform.localRotation = Quaternion.identity;
            go.transform.localScale = Vector3.one * skala;
            var t = go.AddComponent<Tokoh3D>();
            t.Pasang(nama, fisika);
            return t;
        }

        private void Pasang(string nama, bool fisika)
        {
            Nama = nama;
            bahan = new Material(AsetHD.Bahan("Tokoh3D"));
            var wajah = Resources.Load<Texture2D>(Folder + "Wajah_" + nama);
            if (wajah != null) bahan.SetTexture(IdWajah, wajah);
            rupa = GetComponentsInChildren<Renderer>();
            foreach (Renderer r in rupa)
            {
                r.sharedMaterial = bahan;
                r.shadowCastingMode = ShadowCastingMode.On;
                r.receiveShadows = true;
                if (r is SkinnedMeshRenderer s)
                {
                    Tinggi = r.bounds.size.y / Mathf.Max(0.01f, transform.lossyScale.y);
                    s.updateWhenOffscreen = false;
                    s.skinnedMotionVectors = false;
                    Bounds b = s.localBounds;
                    b.Expand(b.size.magnitude * 0.6f);
                    s.localBounds = b;
                }
            }

            kedip = Random.Range(1f, 4f);
            animator = GetComponentInChildren<Animator>();
            humanoid = animator != null && animator.avatar != null && animator.avatar.isHuman;
            if (humanoid)
            {
                animator.applyRootMotion = false;
                animator.cullingMode = AnimatorCullingMode.CullCompletely;
                graf = PlayableGraph.Create("Gerak " + nama);
                graf.SetTimeUpdateMode(DirectorUpdateMode.GameTime);
                lapis = AnimationLayerMixerPlayable.Create(graf, 4);
                campur = AnimationMixerPlayable.Create(graf, JumlahSlot);
                graf.Connect(campur, 0, lapis, 0);
                lapis.SetInputWeight(0, 1f);
                CariPegangan();
                Genggam(1, genggam[0], "Idle_Lantern_Loop", Topeng(ref topengKanan, AvatarMaskBodyPart.RightArm, AvatarMaskBodyPart.RightFingers));
                Genggam(2, genggam[1], "Idle_Torch_Loop", Topeng(ref topengKiri, AvatarMaskBodyPart.LeftArm, AvatarMaskBodyPart.LeftFingers));
                lapis.SetLayerMaskFromAvatarMask((uint)LapisAtas, Topeng(ref topengAtas, AvatarMaskBodyPart.Body, AvatarMaskBodyPart.Head, AvatarMaskBodyPart.LeftArm,
                    AvatarMaskBodyPart.RightArm, AvatarMaskBodyPart.LeftFingers, AvatarMaskBodyPart.RightFingers));
                AnimationPlayableOutput.Create(graf, "Keluaran", animator).SetSourcePlayable(lapis);
                graf.Play();
                Gerak("Idle_Loop", 1f, 0f);
                tulangKepala = animator.GetBoneTransform(HumanBodyBones.Head);
                tulangLeher = animator.GetBoneTransform(HumanBodyBones.Neck);
                kakiKiri = animator.GetBoneTransform(HumanBodyBones.LeftFoot);
                kakiKanan = animator.GetBoneTransform(HumanBodyBones.RightFoot);
                pahaKiri = animator.GetBoneTransform(HumanBodyBones.LeftUpperLeg);
                pahaKanan = animator.GetBoneTransform(HumanBodyBones.RightUpperLeg);
                pinggul = animator.GetBoneTransform(HumanBodyBones.Hips);
                punggung[0] = animator.GetBoneTransform(HumanBodyBones.Spine);
                punggung[1] = animator.GetBoneTransform(HumanBodyBones.Chest);
                punggung[2] = animator.GetBoneTransform(HumanBodyBones.UpperChest);
            }

            if (fisika) Kain = KainFisika.Pasang(this);
        }

        private const int LapisAtas = 3;

        // Dibandingkan dengan == null: Unity bisa menghapus objeknya saat pindah scene walau rujukan C#-nya masih ada.
        private static AvatarMask Topeng(ref AvatarMask m, params AvatarMaskBodyPart[] bagian)
        {
            if (m != null) return m;
            m = new AvatarMask { hideFlags = HideFlags.DontSave };
            for (var b = AvatarMaskBodyPart.Root; b < AvatarMaskBodyPart.LastBodyPart; b++) m.SetHumanoidBodyPartActive(b, Array.IndexOf(bagian, b) >= 0);
            return m;
        }

        private void CariPegangan()
        {
            foreach (Transform t in GetComponentsInChildren<Transform>())
            {
                bool tegak = t.name.StartsWith("Tegak_"), gantung = t.name.StartsWith("Gantung_");
                if (tegak || gantung)
                {
                    pegangan.Add(new Pegangan { T = t, Diam = Quaternion.Inverse(transform.rotation) * t.rotation, Gantung = gantung, Lalu = t.position });
                    if (tegak) genggam[t.name.EndsWith("R") ? 0 : 1] = true;
                }
                else if (t.name.StartsWith("Orbit_"))
                {
                    orbit.Add(t);
                    dadaOrbit = t.parent;
                    letakOrbit.Add(transform.InverseTransformVector(t.position - t.parent.position));
                }
            }
        }

        private void Genggam(int ke, bool pakai, string nama, AvatarMask topeng)
        {
            if (!pakai) return;
            AnimationClipPlayable p = AnimationClipPlayable.Create(graf, Klip(nama));
            graf.Connect(p, 0, lapis, ke);
            lapis.SetLayerMaskFromAvatarMask((uint)ke, topeng);
            lapis.SetInputWeight(ke, 1f);
        }

        private void PerbaruiPegangan(float dt)
        {
            foreach (Pegangan g in pegangan)
            {
                Quaternion q = transform.rotation * g.Diam;
                if (g.Gantung && dt > 0.0001f)
                {
                    // Bandul: percepatan tangan membuat benda tertinggal, gravitasi menariknya kembali.
                    Vector3 v = (g.T.position - g.Lalu) / dt, a = Vector3.ClampMagnitude((v - g.Laju) / dt, 60f);
                    g.Lalu = g.T.position;
                    g.Laju = Vector3.Lerp(g.Laju, v, 0.35f);
                    g.LajuMiring += (-new Vector3(a.x, 0f, a.z) * 1.1f - g.Miring * 58f - g.LajuMiring * 2.4f) * dt;
                    g.Miring = Vector3.ClampMagnitude(g.Miring + g.LajuMiring * dt, 0.8f);
                    q = Quaternion.FromToRotation(Vector3.down, new Vector3(g.Miring.x, -1f, g.Miring.z)) * q;
                }

                g.T.rotation = q;
            }

            for (int i = 0; i < orbit.Count; i++)
            {
                Vector3 p = Quaternion.AngleAxis(Time.time * (i % 2 == 0 ? 46f : 34f), Vector3.up) * letakOrbit[i];
                p.y += Mathf.Sin(Time.time * 1.9f + i * 1.3f) * 0.05f;
                orbit[i].position = dadaOrbit.position + transform.TransformVector(p);
                orbit[i].rotation = Quaternion.AngleAxis(Time.time * 60f + i * 45f, transform.up) * transform.rotation;
            }
        }

        private static AnimationClip Klip(string nama)
        {
            if (klip == null || klip.Count == 0)
            {
                klip = new Dictionary<string, AnimationClip>();
                foreach (AnimationClip k in Resources.LoadAll<AnimationClip>(Folder + "Gerak")) klip[k.name] = k;
            }

            if (klip.TryGetValue(nama, out AnimationClip c) && c != null) return c;
            Debug.LogError("Gerakan tidak ada: " + nama);
            return null;
        }

        public Transform Tulang(HumanBodyBones b) => humanoid ? animator.GetBoneTransform(b) : transform;

        // Gerakan utama. Memanggil gerakan yang sama hanya mengubah lajunya.
        public void Gerak(string nama, float laju = 1f, float lamaPudar = 0.18f, bool ulang = false)
        {
            if (!humanoid) return;
            if (sisaSekali > 0f && !ulang)
            {
                sesudahSekali = nama;
                return;
            }

            if (kini >= 0 && slot[kini].Nama == nama && !ulang)
            {
                slot[kini].Main.SetSpeed(laju);
                return;
            }

            AnimationClip k = Klip(nama);
            if (k == null) return;
            int s = 0;
            for (int i = 1; i < JumlahSlot; i++) if (i != kini && (s == kini || slot[i].Bobot < slot[s].Bobot)) s = i;
            if (slot[s].Main.IsValid())
            {
                graf.Disconnect(campur, s);
                slot[s].Main.Destroy();
            }

            slot[s].Main = AnimationClipPlayable.Create(graf, k);
            slot[s].Main.SetApplyFootIK(true);
            slot[s].Main.SetSpeed(laju);
            if (k.isLooping && lamaPudar <= 0f) slot[s].Main.SetTime(Random.value * k.length);
            slot[s].Nama = nama;
            slot[s].Bobot = lamaPudar <= 0f ? 1f : 0f;
            graf.Connect(slot[s].Main, 0, campur, s);
            kini = s;
            pudar = lamaPudar;
            Bobotkan(0f);
        }

        // Satu gerakan penuh badan, lalu kembali ke gerakan yang diminta terakhir.
        public void Sekali(string nama, float laju = 1f, float lamaPudar = 0.1f, float potong = 1f, Action selesai = null, float mulai = 0f)
        {
            if (!humanoid)
            {
                selesai?.Invoke();
                return;
            }

            string tadi = sisaSekali > 0f ? sesudahSekali : KlipKini;
            Gerak(nama, laju, lamaPudar, true);
            if (mulai > 0f) slot[kini].Main.SetTime(mulai);
            sisaSekali = (Klip(nama).length * potong - mulai) / Mathf.Max(0.05f, laju);
            sesudahSekali = tadi;
            selesaiSekali = selesai;
        }

        public void HentikanSekali()
        {
            if (sisaSekali > 0f) sisaSekali = 0.0001f;
        }

        // Gerakan badan atas saja, misalnya merapal sambil berlari.
        public void Atas(string nama, float laju, float lama, float mulai = 0f)
        {
            if (!humanoid) return;
            AnimationClip k = Klip(nama);
            if (k == null) return;
            if (atas.IsValid())
            {
                graf.Disconnect(lapis, LapisAtas);
                atas.Destroy();
            }

            atas = AnimationClipPlayable.Create(graf, k);
            atas.SetSpeed(laju);
            atas.SetTime(mulai);
            graf.Connect(atas, 0, lapis, LapisAtas);
            lapis.SetInputWeight(LapisAtas, bobotAtas);
            sisaAtas = lama;
            tujuanAtas = 1f;
        }

        public void AturEkspresi(Ekspresi e, float lama = -1f, int mulut = -1)
        {
            if (lama < 0f) ekspresiDasar = e;
            ekspresi = e;
            sisaEkspresi = lama < 0f ? 0f : lama;
            if (mulut >= 0) mulutDasar = mulut;
            else if (lama < 0f) mulutDasar = e == Ekspresi.Marah ? 6 : e == Ekspresi.Senang ? 4 : 0;
        }

        public float Kilat { set => bahan.SetFloat(IdKilat, value); }
        public float Larut { set => bahan.SetFloat(IdLarut, value); }
        public Vector4 Kostum { set => bahan.SetVector(IdKostum, value); }
        public Color Pijar { set => bahan.SetColor(IdPijar, value); }
        public Color TepiLarut { set => bahan.SetColor(IdTepiLarut, value); }

        public Color Rona
        {
            set
            {
                bahan.SetColor(IdRona, new Color(value.r, value.g, value.b, 1f));
                bahan.SetFloat(IdTembus, value.a);
                bool tampak = value.a > 0.03f;
                foreach (Renderer r in rupa) if (r.enabled != tampak) r.enabled = tampak;
            }
        }

        private void Bobotkan(float dt)
        {
            if (kini < 0) return;
            slot[kini].Bobot = pudar <= 0f ? 1f : Mathf.MoveTowards(slot[kini].Bobot, 1f, dt / pudar);
            float lain = 0f, w = slot[kini].Bobot, halus = w * w * (3f - 2f * w);
            for (int i = 0; i < JumlahSlot; i++) if (i != kini) lain += slot[i].Bobot;
            for (int i = 0; i < JumlahSlot; i++)
            {
                if (!slot[i].Main.IsValid()) continue;
                campur.SetInputWeight(i, i == kini ? (lain <= 0.0001f ? 1f : halus) : slot[i].Bobot / Mathf.Max(0.0001f, lain) * (1f - halus));
                if (i != kini && w >= 1f) slot[i].Bobot = 0f;
            }
        }

        private void Update()
        {
            float dt = Time.deltaTime;
            if (humanoid)
            {
                if (sisaSekali > 0f)
                {
                    sisaSekali -= dt;
                    if (sisaSekali <= 0f)
                    {
                        sisaSekali = -1f;
                        Gerak(string.IsNullOrEmpty(sesudahSekali) ? "Idle_Loop" : sesudahSekali, 1f, 0.2f);
                        Action a = selesaiSekali;
                        selesaiSekali = null;
                        a?.Invoke();
                    }
                }

                Bobotkan(dt);
                sisaAtas -= dt;
                if (sisaAtas <= 0f) tujuanAtas = 0f;
                bobotAtas = Mathf.MoveTowards(bobotAtas, tujuanAtas, dt / (tujuanAtas > 0f ? 0.07f : 0.22f));
                if (atas.IsValid()) lapis.SetInputWeight(LapisAtas, bobotAtas);
                // Lengan yang memegang tongkat ikut bebas selama gerakan penuh badan.
                bobotGenggam = Mathf.MoveTowards(bobotGenggam, sisaSekali > 0f || BebasTangan ? 0f : 1f, dt * 6f);
                for (int i = 0; i < 2; i++) if (genggam[i]) lapis.SetInputWeight(i + 1, bobotGenggam);
            }

            Wajah(dt);
        }

        // Setelah gerakan dipasang: dada berputar ke sasaran, kepala menoleh, dan langkah dicatat.
        private void LateUpdate()
        {
            if (!humanoid) return;
            float dt = Time.deltaTime, a = 1f - Mathf.Exp(-14f * dt);
            putarKini = Mathf.Lerp(putarKini, PutarBadan, a);
            if (Mathf.Abs(putarKini) > 0.3f)
            {
                Quaternion q = Quaternion.AngleAxis(putarKini / 3f, transform.up);
                foreach (Transform p in punggung) if (p != null) p.rotation = q * p.rotation;
            }

            Rapatkan(dt);
            float ty = 0f, tp = 0f;
            if (Tatap.HasValue && sisaSekali <= 0f)
            {
                Vector3 d = transform.InverseTransformDirection(Tatap.Value - tulangKepala.position);
                float y = Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg;
                if (Mathf.Abs(y) < 115f)
                {
                    ty = Mathf.Clamp(y, -62f, 62f);
                    tp = Mathf.Clamp(-Mathf.Atan2(d.y, new Vector2(d.x, d.z).magnitude) * Mathf.Rad2Deg, -28f, 28f);
                }
            }

            float b = 1f - Mathf.Exp(-6f * dt);
            tatapYaw = Mathf.Lerp(tatapYaw, ty, b);
            tatapPitch = Mathf.Lerp(tatapPitch, tp, b);
            if (Mathf.Abs(tatapYaw) + Mathf.Abs(tatapPitch) > 0.3f)
            {
                Quaternion q = Quaternion.AngleAxis(tatapYaw * 0.4f, transform.up) * Quaternion.AngleAxis(tatapPitch * 0.4f, transform.right);
                tulangLeher.rotation = q * tulangLeher.rotation;
                q = Quaternion.AngleAxis(tatapYaw * 0.6f, transform.up) * Quaternion.AngleAxis(tatapPitch * 0.6f, transform.right);
                tulangKepala.rotation = q * tulangKepala.rotation;
            }

            PerbaruiPegangan(Mathf.Min(dt, 0.034f));
            if (Langkah == null) return;
            Pijak(kakiKiri, ref tinggiKiri, ref pijakKiri);
            Pijak(kakiKanan, ref tinggiKanan, ref pijakKanan);
        }

        // Gerakan diam bawaan berdiri mengangkang seperti siap berkelahi. Kedua kaki dirapatkan dengan memutar paha,
        // lalu pinggul diturunkan sebesar selisih tinggi telapak supaya kaki tetap menapak.
        private void Rapatkan(float dt)
        {
            bool diam = sisaSekali <= 0f && kini >= 0 && slot[kini].Nama.StartsWith("Idle");
            rapat = Mathf.MoveTowards(rapat, diam ? 0.6f : 0f, dt * 3.5f);
            if (rapat < 0.01f) return;
            float sebelum = Mathf.Min(kakiKiri.position.y, kakiKanan.position.y);
            RapatkanKaki(pahaKiri, kakiKiri);
            RapatkanKaki(pahaKanan, kakiKanan);
            pinggul.position += Vector3.up * (sebelum - Mathf.Min(kakiKiri.position.y, kakiKanan.position.y));
        }

        private void RapatkanKaki(Transform paha, Transform kaki)
        {
            Vector3 d = transform.InverseTransformVector(kaki.position - paha.position);
            float sudut = Mathf.Atan2(d.x, -d.y) * Mathf.Rad2Deg * rapat;
            Quaternion telapak = kaki.rotation;
            paha.rotation = Quaternion.AngleAxis(-sudut, transform.forward) * paha.rotation;
            kaki.rotation = telapak;
        }

        private void Pijak(Transform kaki, ref float tadi, ref bool pijak)
        {
            float y = transform.InverseTransformPoint(kaki.position).y;
            if (pijak && y > 0.17f) pijak = false;
            else if (!pijak && y < 0.13f && y <= tadi)
            {
                pijak = true;
                Langkah(new Vector3(kaki.position.x, transform.position.y, kaki.position.z));
            }

            tadi = y;
        }

        private void Wajah(float dt)
        {
            kedip -= dt;
            if (kedip < -0.13f) kedip = Random.value < 0.18f ? 0.12f : Random.Range(1.8f, 5.2f);
            if (sisaEkspresi > 0f)
            {
                sisaEkspresi -= dt;
                if (sisaEkspresi <= 0f) ekspresi = ekspresiDasar;
            }

            Ekspresi m = ekspresi;
            if (kedip < 0f && m != Ekspresi.Tutup && m != Ekspresi.Senang) m = kedip < -0.04f && kedip > -0.10f ? Ekspresi.Tutup : Ekspresi.Separuh;
            int mulut = sisaEkspresi > 0f ? (ekspresi == Ekspresi.Marah ? 6 : ekspresi == Ekspresi.Senang ? 4 : ekspresi == Ekspresi.Kaget ? 3 : mulutDasar) : mulutDasar;
            if (Bicara && Suara.AdaUcapan)
            {
                // Mulut mengikuti keras suara rekaman, dan menutup saat ucapannya habis.
                float k = Suara.Mulut;
                mulut = k < 0.05f ? mulutDasar : k < 0.32f ? 1 : k < 0.6f ? 2 : 3;
            }
            else if (Bicara)
            {
                faseBicara += dt * 9.5f;
                int f = Mathf.FloorToInt(faseBicara) * 7 % 11;
                mulut = f < 3 ? 1 : f < 6 ? 2 : f < 8 ? 3 : f < 9 ? 7 : 1;
            }

            bahan.SetFloat(IdMata, (int)m);
            bahan.SetFloat(IdMulut, mulut);
        }

        private void OnDestroy()
        {
            if (graf.IsValid()) graf.Destroy();
            if (bahan != null) Destroy(bahan);
        }
    }
}
