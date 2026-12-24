using System.Collections.Generic;
using TenseQuest.Model;
using UnityEngine;

namespace TenseQuest.View
{
    // Benda dunia yang benar-benar bebas: bisa didorong, ditendang sambil berguling, terlempar sihir, menggelinding, dan mengapung di air.
    internal class BendaLepas : MonoBehaviour
    {
        private struct Jenis
        {
            public string Kunci;
            public float Massa, Pantul, Gesek;
        }

        private static readonly Dictionary<string, Jenis[]> daftar = new Dictionary<string, Jenis[]>
        {
            ["PRESENT"] = new[] { J("Tong", 24f), J("Peti", 18f), J("Labu", 6f, 0.15f), J("Bola", 1.2f, 0.72f, 0.4f), J("Ember", 4f, 0.2f), J("Peti", 18f), J("Tong", 24f) },
            ["PAST"] = new[] { J("Guci", 7f, 0.12f), J("PetiTua", 18f), J("Tong", 24f), J("Labu", 6f, 0.15f), J("Guci", 7f, 0.12f), J("Ember", 4f, 0.2f) },
            ["FUTURE"] = new[] { J("KotakNeon", 14f, 0.25f), J("Kapsul", 9f, 0.3f), J("KotakNeon", 14f, 0.25f), J("Bola", 1.2f, 0.72f, 0.4f) },
            ["LOST"] = new[] { J("Bidak", 9f, 0.2f), J("Buku", 5f), J("Bidak", 9f, 0.2f), J("Bola", 1.2f, 0.72f, 0.4f), J("Buku", 5f) }
        };

        public const int Lapis = 23;
        private const float MukaAir = -0.42f;
        private static readonly List<BendaLepas> semua = new List<BendaLepas>();

        private Rigidbody badan;
        private Vector3 asal;
        private Quaternion asalPutar;
        private float jari;
        private float jedaSuara;
        private bool basah;
        private JenisSfx bunyi;

        private static Jenis J(string kunci, float massa, float pantul = 0.08f, float gesek = 0.6f) => new Jenis { Kunci = "Lepas/" + kunci, Massa = massa, Pantul = pantul, Gesek = gesek };

        // Ditaruh di sebelah tembok dan lapak, jauh dari tempat misi, zona, dan jam teleport. Letaknya sama setiap kali.
        public static void Buat(Transform induk, PetaDunia peta)
        {
            semua.Clear();
            Physics.IgnoreLayerCollision(Lapis, PetaView.LapisBatas, true); // dinding tak terlihat di tepi air hanya untuk pemain
            var akar = new GameObject("BendaLepas").transform;
            akar.SetParent(induk, false);
            var acak = new System.Random(peta.IdDunia.Length * 977 + peta.IdDunia[0]);
            Jenis[] pilihan = daftar[peta.IdDunia];
            float A(float a, float b) => a + (float)acak.NextDouble() * (b - a);
            int topeng = ~(1 << 2 | 1 << PetaView.LapisBatas), jadi = 0;
            for (int coba = 0; coba < 9000 && jadi < 64; coba++)
            {
                var p = new Vector2(A(-112f, 112f), A(-80f, 80f));
                if (coba % 3 == 0 && peta.IdDunia == "PRESENT") p = new Vector2(A(-38f, 38f), A(-28f, 28f));
                if (!Kosong(peta, p)) continue;
                Vector3 q = PemainDuniaView.AtasTanah(p);
                if (q.y < -0.2f || Physics.CheckSphere(q + Vector3.up * 0.75f, 0.55f, topeng, QueryTriggerInteraction.Ignore)) continue;
                bool dekatTembok = false;
                for (int k = 0; k < 4 && !dekatTembok; k++)
                {
                    dekatTembok = Physics.Raycast(q + Vector3.up * 0.7f, Quaternion.Euler(0f, k * 90f, 0f) * Vector3.forward, out RaycastHit h, 1.5f, topeng, QueryTriggerInteraction.Ignore) &&
                                  h.normal.y < 0.3f && Mathf.Max(h.collider.bounds.size.x, h.collider.bounds.size.z) > 2f && h.collider.gameObject.layer != Lapis;
                }

                if (!dekatTembok) continue;
                Jenis j = pilihan[acak.Next(pilihan.Length)];
                BendaLepas b = Satu(akar, j, q, A(0f, 360f));
                jadi++;
                // Peti kadang bertumpuk dua.
                if (!j.Kunci.Contains("Peti") && !j.Kunci.Contains("Kotak") || acak.NextDouble() > 0.45) continue;
                Satu(akar, j, q + Vector3.up * (b.jari * 2f + 0.02f), b.transform.eulerAngles.y + A(-14f, 14f));
                jadi++;
            }
        }

        private static bool Kosong(PetaDunia peta, Vector2 p)
        {
            for (int a = -1; a <= 1; a++) for (int b = -1; b <= 1; b++) if (peta.AirDi(Mathf.FloorToInt(p.x) + a, Mathf.FloorToInt(p.y) + b)) return false;
            bool Dekat(Titik t, float r) => (AlatDunia.V(t) - p).sqrMagnitude < r * r;
            if (Dekat(peta.Altar, 11f) || Dekat(peta.Mulai, 3f)) return false;
            foreach (SitusMisi m in peta.Misi)
            {
                if (Dekat(m.Pusat, 6.5f) || Dekat(m.Npc, 2.5f)) return false;
                foreach (Titik t in m.Petunjuk) if (Dekat(t, 2.2f)) return false;
                foreach (Titik t in m.Kristal) if (Dekat(t, 2.2f)) return false;
            }

            foreach (ZonaDunia z in peta.Zona)
            {
                if (Dekat(z.Pusat, 10f) || Dekat(z.Masuk, 3f)) return false;
                foreach (Titik t in z.Jalur) if (Dekat(t, 3f)) return false;
            }

            foreach (TitikTeleport t in peta.Teleport) if (Dekat(t.Posisi, 4f)) return false;
            foreach (Titik t in peta.Pecahan) if (Dekat(t, 1.8f)) return false;
            return true;
        }

        private static BendaLepas Satu(Transform induk, Jenis j, Vector3 p, float putar)
        {
            GameObject go = AlatDunia.Model(induk, j.Kunci, p, putar);
            foreach (Transform t in go.GetComponentsInChildren<Transform>()) t.gameObject.layer = Lapis;
            Transform kasar = go.transform.Find("Jauh");
            Mesh m = (kasar != null ? kasar : go.transform.GetChild(0)).GetComponent<MeshFilter>().sharedMesh;
            var bahan = new PhysicsMaterial(j.Kunci) { bounciness = j.Pantul, dynamicFriction = j.Gesek, staticFriction = j.Gesek, bounceCombine = PhysicsMaterialCombine.Maximum };
            Collider c;
            if (j.Kunci.EndsWith("Bola"))
            {
                var s = go.AddComponent<SphereCollider>();
                s.radius = 0.3f;
                s.center = Vector3.up * 0.3f;
                c = s;
            }
            else
            {
                var s = go.AddComponent<MeshCollider>();
                s.convex = true;
                s.sharedMesh = m;
                c = s;
            }

            c.sharedMaterial = bahan;
            var b = go.AddComponent<BendaLepas>();
            b.badan = go.AddComponent<Rigidbody>();
            b.badan.mass = j.Massa;
            b.badan.angularDamping = 0.5f;
            b.badan.linearDamping = 0.05f;
            b.badan.interpolation = RigidbodyInterpolation.Interpolate;
            b.badan.maxAngularVelocity = 22f;
            b.jari = (m.bounds.size.y - 0.3f) * 0.5f; // batas mesh dilebihkan 0,15 m di tiap sisi untuk goyangan
            b.asal = p;
            b.bunyi = Bunyi(j.Kunci);
            b.asalPutar = go.transform.rotation;
            b.badan.Sleep();
            semua.Add(b);
            return b;
        }

        private static JenisSfx Bunyi(string kunci)
        {
            switch (kunci.Substring(6))
            {
                case "Tong":
                case "Peti":
                case "PetiTua":
                case "Ember": return JenisSfx.BenturKayu;
                case "KotakNeon":
                case "Kapsul": return JenisSfx.BenturLogam;
                case "Guci":
                case "Bidak": return JenisSfx.BenturBatu;
                default: return JenisSfx.BenturLembut;
            }
        }

        // Ledakan kecil sihir mendorong semua benda di sekitarnya.
        public static void Ledak(Vector3 titik, float radius, float laju)
        {
            foreach (BendaLepas b in semua)
            {
                if (b == null || (b.badan.worldCenterOfMass - titik).sqrMagnitude > radius * radius) continue;
                b.badan.AddExplosionForce(laju * Mathf.Min(1f, 14f / b.badan.mass), titik, radius, 0.35f, ForceMode.VelocityChange);
            }
        }

        // Dorongan badan pemain: benda ringan terpental, benda berat bergeser pelan.
        public void Dorong(Vector3 arah, float laju, Vector3 titik)
        {
            Vector3 d = new Vector3(arah.x, 0f, arah.z).normalized;
            float ingin = laju * Mathf.Clamp(9f / badan.mass, 0.25f, 1.25f), punya = Vector3.Dot(badan.linearVelocity, d);
            if (punya >= ingin) return;
            badan.AddForceAtPosition(d * (ingin - punya) + Vector3.up * (badan.mass < 8f ? laju * 0.12f : 0f), Vector3.Lerp(badan.worldCenterOfMass, titik, 0.35f), ForceMode.VelocityChange);
        }

        private void FixedUpdate()
        {
            if (badan.IsSleeping()) return;
            Vector3 p = badan.worldCenterOfMass;
            bool diAir = p.y < MukaAir + jari && AlatDunia.Peta != null && AlatDunia.Peta.AirMenghalangi(Mathf.FloorToInt(p.x), Mathf.FloorToInt(p.z));
            if (diAir)
            {
                // Gaya Archimedes: makin tenggelam makin kuat dorongannya, ditambah hambatan air dan arus pelan.
                float tenggelam = Mathf.Clamp01((MukaAir + jari * 0.6f - p.y) / Mathf.Max(0.1f, jari * 1.6f));
                badan.AddForce(Vector3.up * (9.81f * 1.75f * tenggelam) + new Vector3(0.25f, 0f, 0.06f) * tenggelam, ForceMode.Acceleration);
                badan.linearVelocity *= 1f - 1.6f * tenggelam * Time.fixedDeltaTime;
                badan.angularVelocity *= 1f - 1.4f * tenggelam * Time.fixedDeltaTime;
                if (!basah) Cebur(p);
            }

            basah = diAir;
            if (p.y < -12f) Pulang();
        }

        private void Cebur(Vector3 p)
        {
            var q = new Vector3(p.x, MukaAir + 0.05f, p.z);
            var w = new Color(0.82f, 0.95f, 1f, 0.8f);
            Partikel.Ledak(q, 18, w, 3.4f, 9f, 0.8f, "Tetes", 0.22f);
            Partikel.Gelombang(q, w, 1.6f, 0.9f);
            Suara.Di(JenisSfx.Air, q, 0.7f);
        }

        private void Update()
        {
            jedaSuara -= Time.deltaTime;
            if ((transform.position - asal).sqrMagnitude < 36f || Time.frameCount % 60 != 0) return;
            Camera k = Camera.main;
            // Yang hanyut atau terlempar jauh kembali ke tempatnya saat tidak ada yang melihat.
            if (k != null && (k.transform.position - transform.position).sqrMagnitude > 50f * 50f && (k.transform.position - asal).sqrMagnitude > 50f * 50f) Pulang();
        }

        private void Pulang()
        {
            badan.linearVelocity = badan.angularVelocity = Vector3.zero;
            badan.position = asal;
            badan.rotation = asalPutar;
            transform.SetPositionAndRotation(asal, asalPutar);
            badan.Sleep();
        }

        private void OnCollisionEnter(Collision c)
        {
            float v = c.relativeVelocity.magnitude;
            if (v < 1.6f || jedaSuara > 0f || c.contactCount == 0) return;
            jedaSuara = 0.12f;
            Suara.Di(bunyi, c.GetContact(0).point, Mathf.Clamp01(v / 7f), 22f);
            Partikel.Debu(c.GetContact(0).point, Mathf.Clamp((int)v, 1, 5), new Color(1f, 0.97f, 0.9f, 0.3f), 0.7f);
        }

        private void OnDestroy() => semua.Remove(this);
    }
}
