using TenseQuest.Model;
using UnityEngine;

namespace TenseQuest.View
{
    // Warga dan hewan: berjalan-jalan di sekitar rumahnya, berhenti, dan menghindari petak padat. Hewan lari bila didekati.
    internal class PenghuniView : MonoBehaviour
    {
        private const float JarakAktif = 46f;
        private static readonly string[] Santai = { "Idle_Loop", "Idle_Loop", "Idle_FoldArms_Loop", "Idle_Talking_Loop" };

        private PetaDunia peta;
        private Transform pemain;
        private Tokoh3D tokoh;
        private Satwa satwa;
        private Satwa bangun;       // wujud berjalan bagi hewan yang sedang tidur
        private Vector2 rumah;
        private Vector2 tujuan;
        private Vector2 posisi;
        private float tunggu;
        private float laju;
        private float lajuKini;
        private float hadap;
        private float tinggi;
        private float terjaga;
        private string gayaDiam = "Idle_Loop";
        private bool bisaTerbang;

        public Vector2 Posisi => posisi;
        public bool Berhenti { get; set; }
        public Tokoh3D Tokoh => tokoh;

        public static PenghuniView BuatWarga(Transform induk, PetaDunia peta, Transform pemain, Vector2 posisi, string path, float laju)
        {
            PenghuniView v = Siapkan("Warga", induk, peta, pemain, posisi, laju);
            v.tokoh = Tokoh3D.Buat(v.transform, path, Vector3.zero);
            return v;
        }

        public static PenghuniView BuatHewan(Transform induk, PetaDunia peta, Transform pemain, Vector2 posisi, string jenis, float laju)
        {
            PenghuniView v = Siapkan("Hewan", induk, peta, pemain, posisi, laju);
            v.satwa = Satwa.Buat(v.transform, jenis, Vector3.zero);
            v.bisaTerbang = jenis == "Merpati" || jenis == "Gagak";
            if (jenis == "KucingTidur")
            {
                v.bangun = Satwa.Buat(v.transform, "Kucing", Vector3.zero);
                v.bangun.gameObject.SetActive(false);
            }

            return v;
        }

        private static PenghuniView Siapkan(string nama, Transform induk, PetaDunia peta, Transform pemain, Vector2 posisi, float laju)
        {
            var go = new GameObject(nama);
            go.transform.SetParent(induk, false);
            go.transform.position = AlatDunia.D(posisi);
            var v = go.AddComponent<PenghuniView>();
            v.peta = peta;
            v.pemain = pemain;
            v.rumah = v.tujuan = v.posisi = posisi;
            v.laju = laju;
            v.tunggu = Random.Range(0.5f, 4f);
            v.hadap = Random.Range(0f, 360f);
            go.transform.rotation = Quaternion.Euler(0f, v.hadap, 0f);
            return v;
        }

        private void Update()
        {
            Vector2 p = AlatDunia.Datar(pemain.position);
            float jarak = Vector2.Distance(p, posisi), dt = Time.deltaTime;
            if (jarak > JarakAktif) return;

            bool kabur = satwa != null && jarak < 1.9f;
            if (kabur)
            {
                if (terjaga < 6f) Suara.Di(satwa.Jenis == "RoboAnjing" ? JenisSfx.RoboAnjing : satwa.Jenis.StartsWith("Kucing") ? JenisSfx.Kucing : satwa.Jenis == "Gagak" ? JenisSfx.Gagak : JenisSfx.LangkahRumput, transform.position, 0.8f, 18f);
                tujuan = posisi + (posisi - p).normalized * 3.5f;
                tunggu = 0f;
                terjaga = 7f;
            }

            terjaga -= dt;
            Vector2 d = tujuan - posisi;
            bool tidur = bangun != null && terjaga <= 0f;
            bool jalan = !Berhenti && !tidur && tunggu <= 0f && d.sqrMagnitude > 0.02f;
            float target = jalan ? laju * (kabur ? 3.4f : 1f) : 0f;
            lajuKini = Mathf.MoveTowards(lajuKini, target, dt * (kabur ? 14f : 3.5f));
            if (jalan)
            {
                Vector2 baru = posisi + d.normalized * (lajuKini * dt);
                if (peta.PadatDi(Mathf.FloorToInt(baru.x), Mathf.FloorToInt(baru.y))) tujuan = posisi;
                else posisi = baru;
                Hadap(d, dt, kabur ? 14f : 5f);
            }
            else if (!Berhenti)
            {
                tunggu -= dt;
                if (tunggu <= 0f && d.sqrMagnitude <= 0.02f)
                {
                    tujuan = rumah + new Vector2(Random.Range(-4f, 4f), Random.Range(-2.5f, 2.5f));
                    tunggu = Random.Range(2.5f, 8f);
                    gayaDiam = Santai[Random.Range(0, Santai.Length)];
                }
            }

            if (Berhenti) Hadap(p - posisi, dt, 7f);
            tinggi = Mathf.MoveTowards(tinggi, kabur && bisaTerbang ? 1.7f : 0f, dt * (kabur ? 3.4f : 1.5f));
            transform.position = AlatDunia.D(posisi, tinggi);
            if (tokoh != null) GerakTokoh(jarak);
            else GerakSatwa(tidur, jalan);
        }

        private void Hadap(Vector2 arah, float dt, float cepat)
        {
            if (arah.sqrMagnitude < 0.0004f) return;
            hadap = Mathf.LerpAngle(hadap, Mathf.Atan2(arah.x, arah.y) * Mathf.Rad2Deg, 1f - Mathf.Exp(-cepat * dt));
            transform.rotation = Quaternion.Euler(0f, hadap, 0f);
        }

        private void GerakTokoh(float jarak)
        {
            if (lajuKini > 0.15f) tokoh.Gerak("Walk_Loop", Mathf.Max(0.5f, lajuKini / Tokoh3D.LajuWalk), 0.25f);
            else tokoh.Gerak(Berhenti ? tokoh.Bicara ? "Idle_Talking_Loop" : "Idle_Loop" : gayaDiam, 1f, 0.35f);
            tokoh.Tatap = jarak < 4.5f ? pemain.position + Vector3.up * 1.35f : (Vector3?)null;
        }

        private void GerakSatwa(bool tidur, bool jalan)
        {
            if (bangun != null && satwa.gameObject.activeSelf != tidur)
            {
                satwa.gameObject.SetActive(tidur);
                bangun.gameObject.SetActive(!tidur);
            }

            Satwa s = bangun != null && !tidur ? bangun : satwa;
            s.Laju = tinggi > 0.05f ? 0f : lajuKini;
            s.Terbang = tinggi > 0.05f;
            s.Duduk = !jalan && s.Jenis != "Rubah" && tunggu > 1f;
        }
    }
}
