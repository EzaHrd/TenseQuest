#if UNITY_EDITOR || DEVELOPMENT_BUILD
using System.Collections;
using System.Collections.Generic;
using TenseQuest.Model;
using UnityEngine;
using UnityEngine.InputSystem;

namespace TenseQuest.View
{
    // Hanya untuk uji: setiap zona dimainkan sampai menang lewat aturan yang sama dengan pemain.
    internal abstract partial class ZonaView
    {
        internal abstract IEnumerator Otomatis();
        protected static WaitForSeconds Tunggu(float d) => new WaitForSeconds(d);
    }

    internal partial class ZonaSarang
    {
        internal override IEnumerator Otomatis()
        {
            while (Berjalan)
            {
                yield return Tunggu(0.3f);
                foreach (MakhlukView m in hidup.ToArray())
                {
                    for (int i = 0; i < 5 && m != null && m.Bisa; i++) m.Kena(Vector3.forward * 0.1f, m.Pusat);
                    Pemain.Pindah(m.Posisi + new Vector2(0f, -1.2f));
                    yield return DuniaView.TekanOtomatis(Key.E);
                    if (!Dunia.Kilat.Terbuka) continue;
                    Dunia.Kilat.Jawab(System.Array.IndexOf(Dunia.Kilat.Soal.Opsi, Dunia.Kilat.Soal.Jawaban));
                    yield return DuniaView.TekanOtomatis(Key.E);
                    yield return Tunggu(0.8f);
                }
            }
        }
    }

    internal partial class ZonaBalapan
    {
        internal override IEnumerator Otomatis()
        {
            for (int i = 0; i < jalur.Count && Berjalan; i++)
            {
                Pemain.Pindah(jalur[i]);
                yield return Tunggu(0.15f);
            }
        }
    }

    internal partial class ZonaKejar
    {
        internal override IEnumerator Otomatis()
        {
            while (Berjalan && !tertangkap)
            {
                Pemain.Pindah(Letak(jarak + 0.3f));
                yield return null;
            }

            yield return null;
            Dunia.Kilat.Jawab(System.Array.IndexOf(soal.Opsi, soal.Jawaban));
            yield return DuniaView.TekanOtomatis(Key.E);
        }
    }

    internal partial class ZonaReruntuhan
    {
        internal override IEnumerator Otomatis()
        {
            obor.Find(o => o.Kata == urut[1]).T.GetComponent<SasaranUmum>().Kena(Vector3.forward, Vector3.zero); // salah dulu
            foreach (string k in urut)
            {
                yield return Tunggu(0.1f);
                obor.Find(o => o.Kata == k).T.GetComponent<SasaranUmum>().Kena(Vector3.forward, Vector3.zero);
            }

            Pemain.Pindah(Q(0f, 2.6f));
            yield return Tunggu(0.2f);
            yield return DuniaView.TekanOtomatis(Key.E);
            for (int i = 0; i < 6 && Dunia.Dialog.Terbuka; i++) yield return DuniaView.TekanOtomatis(Key.E);
        }
    }

    internal partial class ZonaEja
    {
        internal override IEnumerator Otomatis()
        {
            while (Berjalan)
            {
                Huruf h = huruf.Find(x => x.Isi == jawaban[ke] && x.Jeda <= 0f);
                if (h != null) Pemain.Pindah(h.Posisi);
                yield return Tunggu(0.12f);
            }
        }
    }

    internal partial class ZonaGerbang
    {
        internal override IEnumerator Otomatis()
        {
            while (Berjalan)
            {
                Pemain.Pindah(Q(0f, 0.4f));
                yield return Tunggu(0.1f);
                Pemain.Pindah(Q(soal.Opsi[0] == soal.Jawaban ? -5.4f : 5.4f, 0.4f));
                yield return Tunggu(0.1f);
            }
        }
    }

    internal partial class ZonaBalon
    {
        internal override IEnumerator Otomatis()
        {
            while (Berjalan)
            {
                Balon b = balon.Find(x => x.Tepat);
                if (b != null) b.T.GetComponent<SasaranUmum>().Kena(Vector3.forward, b.T.position);
                yield return Tunggu(0.2f);
            }
        }
    }

    internal partial class ZonaPasangan
    {
        internal override IEnumerator Otomatis()
        {
            var urutan = new List<Ubin>(ubin);
            urutan.Sort((a, b) => a.Pasangan.CompareTo(b.Pasangan));
            foreach (Ubin u in urutan)
            {
                Pemain.Pindah(AlatDunia.Datar(u.T.position));
                yield return Tunggu(0.12f);
                yield return DuniaView.TekanOtomatis(Key.E);
            }
        }
    }

    internal partial class ZonaBalok
    {
        // Balok benar-benar didorong lewat fisika: kecepatan diberikan seperti saat pemain mendorong.
        internal override IEnumerator Otomatis()
        {
            Pemain.Pindah(Q(0f, -5.5f));
            foreach (Balok b in balok)
            {
                for (int langkah = 0; langkah < 3; langkah++) // ke jalur tengah, geser menyamping, lalu ke pelat
                {
                    int sumbu = langkah == 1 ? 0 : 2;
                    for (float t = 0f; t < 6f && !b.Pas && Berjalan; t += Time.fixedDeltaTime)
                    {
                        Vector3 tuju = AlatDunia.D(Pelat(b.Tempat) + (langkah == 0 ? new Vector2(0f, -1.85f) : Vector2.zero));
                        float d = tuju[sumbu] - b.Badan.position[sumbu];
                        if (Mathf.Abs(d) < 0.15f) break;
                        Vector3 v = Vector3.zero;
                        v[sumbu] = Mathf.Sign(d) * 2.5f;
                        b.Badan.linearVelocity = v;
                        yield return new WaitForFixedUpdate();
                    }
                }
            }
        }
    }

    internal partial class ZonaTimbangan
    {
        internal override IEnumerator Otomatis()
        {
            bool salahDulu = true;
            while (Berjalan)
            {
                int i = System.Array.IndexOf(soal.Opsi, soal.Jawaban);
                if (salahDulu) i = (i + 1) % 3;
                salahDulu = false;
                Pemain.Pindah(tumpuan[i]);
                yield return Tunggu(0.15f);
                yield return DuniaView.TekanOtomatis(Key.E);
                Pemain.Pindah(Q(Lengan, 1f));
                yield return Tunggu(0.15f);
                yield return DuniaView.TekanOtomatis(Key.E);
                yield return Tunggu(2f);
            }
        }
    }

    internal partial class ZonaBandul
    {
        internal override IEnumerator Otomatis()
        {
            while (Berjalan)
            {
                Kristal k = kristal.Find(x => x.T != null && x.Baris == ke && x.Tepat);
                if (k != null) Pemain.Pindah(AlatDunia.Datar(k.T.position));
                yield return Tunggu(0.25f);
            }
        }
    }

    internal partial class ZonaKetapel
    {
        internal override IEnumerator Otomatis()
        {
            Pemain.Pindah(Q(0f, -5f));
            yield return Tunggu(0.2f);
            yield return DuniaView.TekanOtomatis(Key.E);
            while (Berjalan)
            {
                yield return Tunggu(0.9f);
                if (!Berjalan || terbang) continue;
                BidikOtomatis();
                yield return Tunggu(0.4f);
                if (Berjalan) Lempar();
                yield return Tunggu(1.2f);
            }
        }
    }
}
#endif
