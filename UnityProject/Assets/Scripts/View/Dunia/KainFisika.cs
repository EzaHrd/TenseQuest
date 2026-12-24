using System.Collections.Generic;
using UnityEngine;

namespace TenseQuest.View
{
    // Fisika kain, rambut, dan benda gantung. Setiap ujung tulang adalah titik massa (integrasi Verlet):
    // a = k (posisi istirahat - x) + g + angin, panjang tulang tetap, dan titik tidak boleh masuk ke badan.
    [DefaultExecutionOrder(200)]
    internal class KainFisika : MonoBehaviour
    {
        private static readonly int IdAngin = Shader.PropertyToID("_TQ_Angin");

        private class Ruas
        {
            public Transform T;
            public Quaternion Diam;
            public Vector3 Sumbu;      // arah ke ujung pada ruang lokal
            public float Panjang;
            public Vector3 Kini, Lalu;
            public float Kaku, Redam, Berat, Angin, Jari;
        }

        private struct Kapsul
        {
            public Transform A, B;
            public float Jari;
            public Vector3 Geser;
            public bool Kepala;
        }

        private readonly List<Ruas[]> rantai = new List<Ruas[]>();
        private readonly List<bool> dariKepala = new List<bool>();
        private readonly List<Kapsul> kapsul = new List<Kapsul>();
        private readonly Vector3[] pa = new Vector3[16];
        private readonly Vector3[] pb = new Vector3[16];
        private Renderer wujud;
        private Vector3 tempat;
        private float fase;

        public Vector3 Tiupan { get; set; } // dorongan tambahan, misalnya gelombang sihir

        public static KainFisika Pasang(Tokoh3D t)
        {
            var akar = new List<Transform>();
            foreach (Transform c in t.GetComponentsInChildren<Transform>()) if (c.name.StartsWith("Kain_") && c.name.EndsWith("_0")) akar.Add(c);
            if (akar.Count == 0) return null;
            var k = t.gameObject.AddComponent<KainFisika>();
            k.wujud = t.GetComponentInChildren<Renderer>();
            k.fase = Random.value * 10f;
            float s = t.transform.lossyScale.y;
            foreach (Transform a in akar) k.TambahRantai(a, s);
            k.TambahBadan(t, s);
            k.Ulang();
            return k;
        }

        private void TambahRantai(Transform a, float s)
        {
            string n = a.name.Substring(5);
            bool rambut = n.StartsWith("Rambut") || n.StartsWith("Poni") || n.StartsWith("Samping") || n.StartsWith("Janggut");
            bool gantung = n.StartsWith("Jam") || n.StartsWith("Rumbai");
            var r = new List<Ruas>();
            for (Transform t = a; t.childCount > 0; t = t.GetChild(0))
            {
                Transform u = t.GetChild(0);
                if (!u.name.StartsWith("Kain_")) break;
                int i = r.Count;
                r.Add(new Ruas
                {
                    T = t, Diam = t.localRotation, Sumbu = u.localPosition.normalized, Panjang = Vector3.Distance(t.position, u.position),
                    Kaku = n.StartsWith("Poni") ? 520f : rambut ? 300f / (1f + i * 0.55f) : gantung ? 14f : 74f / (1f + i * 0.35f),
                    Redam = gantung ? 0.985f : rambut ? 0.88f : 0.90f,
                    Berat = gantung ? 9.8f : rambut ? 1.2f : 2.6f,
                    Angin = n.StartsWith("Poni") ? 0.5f : rambut ? 0.9f : gantung ? 0.3f : 1f,
                    Jari = (rambut ? 0.010f : 0.014f) * s,
                });
            }

            if (r.Count == 0) return;
            rantai.Add(r.ToArray());
            dariKepala.Add(rambut);
        }

        private void TambahBadan(Tokoh3D t, float s)
        {
            void K(HumanBodyBones a, HumanBodyBones b, float jari, Vector3 geser = default, bool kepala = false)
            {
                Transform x = t.Tulang(a), y = t.Tulang(b);
                if (x != null && y != null) kapsul.Add(new Kapsul { A = x, B = y, Jari = jari * s, Geser = geser * s, Kepala = kepala });
            }

            if (t.Anim == null || t.Anim.avatar == null || !t.Anim.avatar.isHuman) return;
            K(HumanBodyBones.LeftUpperLeg, HumanBodyBones.LeftLowerLeg, 0.076f);
            K(HumanBodyBones.RightUpperLeg, HumanBodyBones.RightLowerLeg, 0.076f);
            K(HumanBodyBones.LeftLowerLeg, HumanBodyBones.LeftFoot, 0.064f);
            K(HumanBodyBones.RightLowerLeg, HumanBodyBones.RightFoot, 0.064f);
            K(HumanBodyBones.Hips, HumanBodyBones.Chest, 0.088f);
            K(HumanBodyBones.Chest, HumanBodyBones.UpperChest, 0.092f, default, true);
            K(HumanBodyBones.LeftShoulder, HumanBodyBones.LeftUpperArm, 0.050f, default, true);
            K(HumanBodyBones.RightShoulder, HumanBodyBones.RightUpperArm, 0.050f, default, true);
            K(HumanBodyBones.Neck, HumanBodyBones.Head, 0.045f, default, true);
        }

        public void Ulang()
        {
            foreach (Ruas[] c in rantai)
                foreach (Ruas r in c)
                {
                    r.T.localRotation = r.Diam;
                    r.Kini = r.Lalu = r.T.position + r.T.rotation * r.Sumbu * r.Panjang;
                }

            tempat = transform.position;
        }

        private void LateUpdate()
        {
            float dt = Mathf.Min(Time.deltaTime, 0.034f);
            if (dt <= 0.0001f) return;
            if (wujud != null && !wujud.isVisible)
            {
                tempat = Vector3.positiveInfinity;
                return;
            }

            if (!((transform.position - tempat).sqrMagnitude < 2.2f)) Ulang(); // baru dipindahkan atau baru terlihat lagi
            tempat = transform.position;
            Vector4 a = Shader.GetGlobalVector(IdAngin);
            float w = Time.time;
            Vector3 angin = new Vector3(a.x, 0f, a.y) * (a.z * (2.2f + 1.8f * Mathf.Sin(w * 1.7f + fase) + 1.1f * Mathf.Sin(w * 4.1f + fase * 2f)) * (1f + 1.4f * CahayaDunia.Hembusan(tempat))) + Tiupan;
            Tiupan = Vector3.Lerp(Tiupan, Vector3.zero, 1f - Mathf.Exp(-5f * dt));
            int n = Mathf.Min(kapsul.Count, pa.Length);
            for (int i = 0; i < n; i++)
            {
                pa[i] = kapsul[i].A.position;
                pb[i] = kapsul[i].B.position;
            }

            float lipat = dt * 60f;
            for (int c = 0; c < rantai.Count; c++)
            {
                Ruas[] rr = rantai[c];
                bool kepala = dariKepala[c];
                for (int i = 0; i < rr.Length; i++)
                {
                    Ruas r = rr[i];
                    r.T.localRotation = r.Diam;
                    Vector3 p = r.T.position;
                    Quaternion q = r.T.rotation;
                    Vector3 arah = q * r.Sumbu, diam = p + arah * r.Panjang;
                    float riak = 1f + 0.35f * Mathf.Sin(w * 3.3f + c * 0.9f + i);
                    Vector3 gaya = (diam - r.Kini) * r.Kaku + new Vector3(0f, -r.Berat, 0f) + angin * (r.Angin * riak);
                    Vector3 baru = r.Kini + (r.Kini - r.Lalu) * Mathf.Pow(r.Redam, lipat) + gaya * (dt * dt);
                    for (int k = 0; k < n; k++)
                    {
                        if (kepala != kapsul[k].Kepala) continue;
                        Vector3 ab = pb[k] - pa[k];
                        float t = Mathf.Clamp01(Vector3.Dot(baru - pa[k], ab) / Mathf.Max(1e-6f, ab.sqrMagnitude));
                        Vector3 d = baru - (pa[k] + ab * t);
                        float jari = kapsul[k].Jari + r.Jari, m = d.sqrMagnitude;
                        if (m < jari * jari && m > 1e-8f) baru += d * (jari / Mathf.Sqrt(m) - 1f);
                    }

                    baru = p + (baru - p).normalized * r.Panjang;
                    r.Lalu = r.Kini;
                    r.Kini = baru;
                    r.T.rotation = Quaternion.FromToRotation(arah, baru - p) * q;
                }
            }
        }
    }
}
