using TenseQuest.Model;
using UnityEngine;

namespace TenseQuest.View
{
    // Warga dan hewan: berjalan-jalan di sekitar rumahnya, berhenti, dan menghindari petak padat. Hewan lari bila didekati.
    internal class PenghuniView : MonoBehaviour
    {
        private PetaDunia peta;
        private Transform pemain;
        private SpriteRenderer gambar;
        private Sprite diam;
        private Sprite langkahA;
        private Sprite langkahB;
        private Vector2 rumah;
        private Vector2 tujuan;
        private Vector2 posisi;
        private float tunggu;
        private float fase;
        private float laju;
        private bool penakut;
        private bool bisaTerbang;
        private float tinggiTerbang;
        private Vector3 dasar;

        public Vector2 Posisi => posisi;
        public bool Berhenti { get; set; }

        public static PenghuniView Buat(Transform induk, PetaDunia peta, Transform pemain, Vector2 posisi, string[] sprite, float laju, bool penakut)
        {
            var go = new GameObject(penakut ? "Hewan" : "Warga");
            go.transform.SetParent(induk, false);
            go.transform.position = AlatDunia.D(posisi);
            AlatDunia.Bayangan(go.transform, Vector3.zero, penakut ? 0.55f : 0.9f);
            var v = go.AddComponent<PenghuniView>();
            v.gambar = AlatDunia.Gambar(go.transform, "Gambar", sprite[0], Vector3.zero);
            v.dasar = v.gambar.transform.localScale;
            v.diam = v.gambar.sprite;
            v.langkahA = AsetHD.Gambar(sprite[sprite.Length > 1 ? 1 : 0]);
            v.langkahB = AsetHD.Gambar(sprite[sprite.Length > 2 ? 2 : 0]);
            v.peta = peta;
            v.pemain = pemain;
            v.rumah = v.tujuan = v.posisi = posisi;
            v.laju = laju;
            v.penakut = penakut;
            v.bisaTerbang = sprite[0].Contains("Merpati") || sprite[0].Contains("Gagak");
            v.tunggu = Random.Range(0.5f, 4f);
            return v;
        }

        private void Update()
        {
            Vector2 p = AlatDunia.Datar(pemain.position);
            float jarak = Vector2.Distance(p, posisi);
            if (jarak > 46f) return; // di luar layar: tidak perlu dihitung

            bool kabur = penakut && jarak < 1.8f;
            if (kabur)
            {
                Vector2 menjauh = (posisi - p).normalized;
                tujuan = posisi + menjauh * 3f;
                tunggu = 0f;
            }

            Vector2 d = tujuan - posisi;
            bool jalan = !Berhenti && tunggu <= 0f && d.sqrMagnitude > 0.02f;
            if (jalan)
            {
                Vector2 langkah = d.normalized * (laju * (kabur ? 3.2f : 1f) * Time.deltaTime);
                Vector2 baru = posisi + langkah;
                if (peta.PadatDi(Mathf.FloorToInt(baru.x), Mathf.FloorToInt(baru.y)))
                {
                    tujuan = posisi;
                }
                else
                {
                    posisi = baru;
                    if (Mathf.Abs(langkah.x) > 0.001f) gambar.flipX = langkah.x < 0f;
                }

                fase += Time.deltaTime * (kabur ? 12f : 6f);
            }
            else if (!Berhenti)
            {
                tunggu -= Time.deltaTime;
                if (tunggu <= 0f && d.sqrMagnitude <= 0.02f)
                {
                    tujuan = rumah + new Vector2(Random.Range(-4f, 4f), Random.Range(-2.5f, 2.5f));
                    tunggu = Random.Range(1.5f, 5f);
                }
            }

            if (Berhenti && p.x != posisi.x) gambar.flipX = p.x < posisi.x;
            bool genap = Mathf.FloorToInt(fase) % 2 == 0;
            gambar.sprite = !jalan ? diam : genap ? langkahA : langkahB;
            tinggiTerbang = Mathf.MoveTowards(tinggiTerbang, kabur && bisaTerbang ? 0.9f : 0f, Time.deltaTime * 3f);
            // Tanpa gambar kaki melangkah, warga berjalan dengan ayunan badan kecil.
            float langkahKaki = jalan && !penakut ? Mathf.Abs(Mathf.Sin(fase * 1.6f)) * 0.07f : 0f, napas = jalan ? 0f : Mathf.Sin(Time.time * 2.1f + rumah.x) * 0.012f;
            transform.position = AlatDunia.D(posisi);
            gambar.transform.localPosition = new Vector3(0f, langkahKaki + tinggiTerbang, 0f);
            gambar.transform.localRotation = Quaternion.Euler(0f, 0f, jalan && !penakut ? Mathf.Sin(fase * 1.6f) * 3f : 0f);
            gambar.transform.localScale = new Vector3(dasar.x * (1f - napas), dasar.y * (1f + napas), 1f);
        }
    }
}
