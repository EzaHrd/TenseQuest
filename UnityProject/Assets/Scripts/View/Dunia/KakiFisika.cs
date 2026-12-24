using System;
using UnityEngine;

namespace TenseQuest.View
{
    // Telapak kaki menapak di tangga dan lereng: pinggul turun mengikuti pijakan terendah,
    // lalu lutut dihitung dengan IK dua ruas (aturan kosinus) dan telapak dimiringkan searah permukaan.
    [DefaultExecutionOrder(120)]
    internal class KakiFisika : MonoBehaviour
    {
        private const float Jangkau = 0.42f;

        private class Kaki
        {
            public Transform Paha, Betis, Telapak;
            public float Geser;
            public Vector3 Normal = Vector3.up;
        }

        private Transform pinggul;
        private Kaki kiri, kanan;
        private Func<float> bobot;
        private float kuat, turun;

        public static KakiFisika Pasang(Tokoh3D t, Func<float> bobot)
        {
            if (t.Anim == null || t.Anim.avatar == null || !t.Anim.avatar.isHuman) return null;
            var k = t.gameObject.AddComponent<KakiFisika>();
            k.pinggul = t.Tulang(HumanBodyBones.Hips);
            k.kiri = new Kaki { Paha = t.Tulang(HumanBodyBones.LeftUpperLeg), Betis = t.Tulang(HumanBodyBones.LeftLowerLeg), Telapak = t.Tulang(HumanBodyBones.LeftFoot) };
            k.kanan = new Kaki { Paha = t.Tulang(HumanBodyBones.RightUpperLeg), Betis = t.Tulang(HumanBodyBones.RightLowerLeg), Telapak = t.Tulang(HumanBodyBones.RightFoot) };
            k.bobot = bobot;
            return k;
        }

        private void LateUpdate()
        {
            float dt = Time.deltaTime;
            kuat = Mathf.MoveTowards(kuat, bobot(), dt * 7f);
            if (kuat <= 0.001f || KameraDunia.Aktif != null && (KameraDunia.Aktif.transform.position - transform.position).sqrMagnitude > 400f) return;
            Ukur(kiri, dt);
            Ukur(kanan, dt);
            turun = Mathf.Lerp(turun, Mathf.Min(0f, Mathf.Min(kiri.Geser, kanan.Geser)), 1f - Mathf.Exp(-14f * dt));
            Vector3 a = kiri.Telapak.position, b = kanan.Telapak.position;
            Quaternion ra = kiri.Telapak.rotation, rb = kanan.Telapak.rotation;
            pinggul.position += Vector3.up * (turun * kuat);
            Tekuk(kiri, a + Vector3.up * (kiri.Geser * kuat), ra);
            Tekuk(kanan, b + Vector3.up * (kanan.Geser * kuat), rb);
        }

        private void Ukur(Kaki k, float dt)
        {
            Vector3 p = k.Telapak.position;
            float dasar = transform.position.y, tuju = 0f;
            Vector3 n = Vector3.up;
            if (Physics.Raycast(new Vector3(p.x, dasar + Jangkau + 0.1f, p.z), Vector3.down, out RaycastHit h, Jangkau * 2f + 0.15f, ~(1 << 2), QueryTriggerInteraction.Ignore) && h.normal.y > 0.6f)
            {
                tuju = Mathf.Clamp(h.point.y - dasar, -Jangkau, Jangkau);
                n = h.normal;
            }

            k.Geser = Mathf.Lerp(k.Geser, tuju, 1f - Mathf.Exp(-18f * dt));
            k.Normal = Vector3.Slerp(k.Normal, n, 1f - Mathf.Exp(-12f * dt));
        }

        private void Tekuk(Kaki k, Vector3 tuju, Quaternion rot)
        {
            Vector3 a = k.Paha.position, b = k.Betis.position, c = k.Telapak.position;
            float ab = Vector3.Distance(a, b), bc = Vector3.Distance(b, c), at = Mathf.Clamp(Vector3.Distance(a, tuju), 0.05f, (ab + bc) * 0.999f);
            float kini = Sudut(ab, bc, Vector3.Distance(a, c)), mau = Sudut(ab, bc, at);
            Vector3 poros = Vector3.Cross(c - a, b - a);
            poros = poros.sqrMagnitude < 1e-7f ? transform.right : poros.normalized;
            k.Betis.rotation = Quaternion.AngleAxis(kini - mau, poros) * k.Betis.rotation;
            k.Paha.rotation = Quaternion.FromToRotation(k.Telapak.position - a, tuju - a) * k.Paha.rotation;
            float dekat = 1f - Mathf.Clamp01((c.y - transform.position.y - 0.12f) / 0.15f);
            k.Telapak.rotation = Quaternion.Slerp(Quaternion.identity, Quaternion.FromToRotation(Vector3.up, k.Normal), dekat * kuat) * rot;
        }

        private static float Sudut(float a, float b, float c) => Mathf.Acos(Mathf.Clamp((a * a + b * b - c * c) / (2f * a * b), -1f, 1f)) * Mathf.Rad2Deg;
    }
}
