#if UNITY_EDITOR || DEVELOPMENT_BUILD
using System.Collections;
using System.Collections.Generic;
using System.IO;
using TenseQuest.Model;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.InputSystem.LowLevel;

namespace TenseQuest.View
{
    // Hanya di Editor dan Development Build: memainkan satu dunia sampai kristalnya didapat, lewat tombol dan titik interaksi yang sama dengan pemain.
    // Sengaja merapal satu varian tense lain dan salah dua kali di awal duel, supaya jalur salah ikut teruji.
    public partial class DuniaView
    {
        public static string CatatanOtomatis { get; private set; } = string.Empty;
        private string folderGambar;
        private int nomorGambar;

        public void MainOtomatis(string folder)
        {
            folderGambar = folder;
            Directory.CreateDirectory(folder);
            CatatanOtomatis = "mulai";
            Time.timeScale = 2f;
            Application.logMessageReceived += CatatGalat;
            StartCoroutine(Otomatis());
        }

        private static void CatatGalat(string pesan, string jejak, LogType jenis)
        {
            if (jenis != LogType.Log && jenis != LogType.Warning) CatatanOtomatis += "\nGALAT " + pesan;
        }

        // Isi sampingan: jeda, kostum, pengaturan, Codex, peta, teleport, pecahan waktu, dan semua papan tantangan.
        public void MainSampingan(string folder)
        {
            folderGambar = folder;
            nomorGambar = 80;
            Directory.CreateDirectory(folder);
            CatatanOtomatis = "mulai sampingan";
            Application.logMessageReceived += CatatGalat;
            StartCoroutine(Sampingan());
        }

        private static bool KlikTombol(string label)
        {
            foreach (UnityEngine.UI.Button b in FindObjectsByType<UnityEngine.UI.Button>(FindObjectsInactive.Exclude))
            {
                TMPro.TMP_Text t = b.GetComponentInChildren<TMPro.TMP_Text>();
                if (t == null || t.text != label) continue;
                b.onClick.Invoke();
                return true;
            }

            CatatanOtomatis += "\nGAGAL tombol " + label;
            return false;
        }

        private IEnumerator Sampingan()
        {
            yield return new WaitForSecondsRealtime(1.5f);
            yield return TutupDialog();
            foreach (MisiData m in SesiGame.Konten.Misi) SesiGame.MisiSelesai.Add(m.IdMisi);
            codex.Segarkan(SesiGame.MisiSelesai);
            yield return Tombol(Key.Escape);
            yield return Foto("jeda");
            KlikTombol("Kostum dan Jejak");
            yield return Foto("kostum_awal");
            foreach (string id in InfoTense.UrutanDunia) SesiGame.Kampanye.DapatKristal(id);
            KlikTombol("Kembali");
            KlikTombol("Kostum dan Jejak");
            foreach (ItemKosmetik i in Kosmetik.Semua)
            {
                if (!Kosmetik.Terbuka(i, SesiGame.Kampanye)) continue;
                KlikTombol(i.Nama);
                if ((i.Jejak ? SesiGame.Kampanye.Jejak : SesiGame.Kampanye.Kostum) != i.Id) CatatanOtomatis += "\nGAGAL memakai " + i.Id;
            }

            yield return Foto("kostum");
            yield return Tombol(Key.Escape);
            KlikTombol("Pengaturan");
            yield return Foto("pengaturan");
            yield return Tombol(Key.Escape);
            yield return Tombol(Key.Escape);
            yield return Foto("kostum_dunia");
            yield return Tombol(Key.Tab);
            yield return Foto("codex");
            yield return Tombol(Key.Escape);
            if (PanelDunia.AdaTerbuka) CatatanOtomatis += "\nGAGAL panel masih terbuka setelah Codex";

            int awal = HitungPecahan();
            foreach (Titik p in peta.Pecahan)
            {
                pemain.Pindah(AlatDunia.V(p));
                yield return new WaitForSecondsRealtime(0.3f);
                yield return TutupDialog();
            }

            yield return Foto("pecahan");
            CatatanOtomatis += $"\npecahan {awal} -> {HitungPecahan()} dari {peta.Pecahan.Count}";
            foreach (TitikTeleport t in peta.Teleport)
            {
                pemain.Pindah(Lega(AlatDunia.V(t.Posisi) + new Vector2(0f, -1.4f)));
                yield return new WaitForSecondsRealtime(0.3f);
            }

            yield return Tombol(Key.M);
            yield return Foto("peta");
            yield return Tombol(Key.Escape);
            for (int i = 0; i < misi.Count; i++)
            {
                pemain.Pindah(AlatDunia.V(peta.Tantangan[i]) + new Vector2(0f, -1f));
                yield return new WaitForSecondsRealtime(0.4f);
                if (i == 0) yield return Foto("papan_tantangan");
                yield return Tombol(Key.E);
                if (!tantangan.Terbuka) { CatatanOtomatis += "\nGAGAL membuka tantangan " + i; continue; }
                List<SoalData> soal = SesiGame.Konten.SoalUntukMisi(misi[i].Data.IdMisi);
                for (int n = 0; n < soal.Count; n++)
                {
                    if (i == 0) yield return Foto("tantangan" + n);
                    if (!tantangan.JawabOtomatis()) CatatanOtomatis += $"\nGAGAL menjawab {soal[n].IdSoal}";
                    if (i == 0 && n == 0) yield return Foto("tantangan_benar");
                    yield return Tombol(Key.Enter);
                }

                yield return null;
                if (tantangan.Terbuka || !SesiGame.Kampanye.Tantangan.Contains(misi[i].Data.IdMisi)) CatatanOtomatis += "\nGAGAL menutup tantangan " + i;
            }

            CatatanOtomatis += $"\ntantangan {SesiGame.Kampanye.Tantangan.Count}, xp {SesiGame.Kampanye.Xp}\nTAMAT sampingan";
            Application.logMessageReceived -= CatatGalat;
        }

        // Memotret dunia dari atas untuk peta kecil dan peta besar (matikan RenderSettings.fog satu bingkai sebelumnya). Jalankan ulang bila susunan dunia berubah.
        public string PotretPeta(string berkas)
        {
            const int l = 1280, t = 960;
            var sembunyi = new List<Renderer>();
            foreach (Renderer r in FindObjectsByType<Renderer>(FindObjectsInactive.Exclude))
            {
                bool gambar2d = r is SpriteRenderer || r is ParticleSystemRenderer || r is TMPro.TextMeshPro || r.GetComponent<TMPro.TMP_Text>() != null;
                if (r.enabled && (gambar2d || r.GetComponentInParent<AnomaliView>() != null)) sembunyi.Add(r);
            }

            foreach (Renderer r in sembunyi) r.enabled = false;
            var rt = new RenderTexture(l, t, 24, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB);
            var go = new GameObject("KameraPeta");
            go.transform.SetPositionAndRotation(new Vector3(0f, 90f, 0f), Quaternion.Euler(90f, 0f, 0f));
            var k = go.AddComponent<Camera>();
            k.orthographic = true;
            k.orthographicSize = PetaDunia.Tinggi / 2f;
            k.aspect = (float)l / t;
            k.farClipPlane = 140f;
            k.GetUniversalAdditionalCameraData().SetRenderer(1);
            Shader.SetGlobalVector("_TQ_Pemain", Vector4.zero); // tanpa lubang pandang
            var minta = new UniversalRenderPipeline.SingleCameraRequest { destination = rt };
            RenderPipeline.SubmitRenderRequest(k, minta);
            RenderTexture.active = rt;
            var g = new Texture2D(l, t, TextureFormat.RGB24, false);
            g.ReadPixels(new Rect(0, 0, l, t), 0, 0);
            RenderTexture.active = null;
            Texture2D denah = HudDunia.BuatGambarPeta(peta);
            Color[] w = g.GetPixels();
            for (int y = 0; y < t; y++)
            {
                for (int x = 0; x < l; x++)
                {
                    float px = (x + 0.5f) / l, py = (y + 0.5f) / t;
                    JenisTile j = peta.Tile[Mathf.Min(PetaDunia.Lebar - 1, (int)(px * PetaDunia.Lebar)), Mathf.Min(PetaDunia.Tinggi - 1, (int)(py * PetaDunia.Tinggi))];
                    float kuat = j == JenisTile.Jalan || j == JenisTile.Lantai ? 0.4f : 0.12f; // jalan dipertegas supaya terbaca saat kecil
                    w[y * l + x] = Color.Lerp(w[y * l + x], denah.GetPixelBilinear(px, py), kuat);
                }
            }

            g.SetPixels(w);
            File.WriteAllBytes(berkas, g.EncodeToJPG(90));
            foreach (Renderer r in sembunyi) if (r != null) r.enabled = true;
            Destroy(go);
            rt.Release();
            return berkas;
        }

        internal static IEnumerator TekanOtomatis(Key k) => Tombol(k);

        // Kedua belas zona dunia ini dimainkan berurutan; tiap zona harus menang dalam 45 detik.
        public void MainZona(string folder)
        {
            folderGambar = folder;
            nomorGambar = 60;
            Directory.CreateDirectory(folder);
            CatatanOtomatis = "mulai zona " + idDunia;
            Application.logMessageReceived += CatatGalat;
            StartCoroutine(SemuaZona());
        }

        private IEnumerator SemuaZona()
        {
            yield return new WaitForSecondsRealtime(1f);
            yield return TutupDialog();
            foreach (ZonaView z in zona)
            {
                bool sudah = ZonaSelesai(z.Zona);
                int xp = SesiGame.Kampanye.Xp;
                pemain.Pindah(AlatDunia.V(z.Zona.Pusat) + new Vector2(0f, -4f));
                yield return null;
                z.Mulai();
                yield return new WaitForSeconds(0.4f);
                float awal = Time.time;
                StartCoroutine(z.Otomatis());
                yield return new WaitForSeconds(0.5f);
                yield return Foto(z.Zona.Jenis.ToString());
                while (z.Berjalan && Time.time < awal + 45f) yield return null;
                if (z.Berjalan || !ZonaSelesai(z.Zona)) CatatanOtomatis += $"\nGAGAL {z.Zona.Id} {z.Zona.Jenis} tidak menang";
                else CatatanOtomatis += $"\n{z.Zona.Jenis} menang {Time.time - awal:0.0} dtk, xp +{SesiGame.Kampanye.Xp - xp}{(sudah ? " (ulang)" : string.Empty)}";
                z.Berhenti();
                yield return TutupDialog();
                if (PanelDunia.AdaTerbuka) CatatanOtomatis += "\nGAGAL panel tertinggal setelah " + z.Zona.Id;
                yield return new WaitForSeconds(0.3f);
            }

            CatatanOtomatis += $"\nTAMAT zona {SesiGame.Kampanye.JumlahZona}, galat selesai";
            Application.logMessageReceived -= CatatGalat;
        }

        private IEnumerator Foto(string nama)
        {
            yield return new WaitForEndOfFrame();
            ScreenCapture.CaptureScreenshot(Path.Combine(folderGambar, $"{idDunia}_{nomorGambar++:00}_{nama}.png"));
            yield return null;
        }

        private static IEnumerator Tombol(Key k)
        {
            InputSystem.QueueStateEvent(Keyboard.current, new KeyboardState(k));
            yield return null;
            yield return null;
            InputSystem.QueueStateEvent(Keyboard.current, new KeyboardState());
            yield return null;
            yield return null;
        }

        private IEnumerator TutupDialog()
        {
            for (int i = 0; i < 12 && dialog.Terbuka; i++) yield return Tombol(Key.E);
        }

        private IEnumerator Datangi(Vector2 p, string label)
        {
            pemain.Pindah(p);
            yield return null;
            yield return new WaitForSeconds(0.15f);
            string l = Terdekat()?.Label();
            if (label != null && l != label) Gagal($"label '{l}' bukan '{label}' di {p}");
        }

        private static void Gagal(string s)
        {
            CatatanOtomatis += "\nGAGAL " + s;
            Debug.LogError("Otomatis: " + s);
        }

        private static IEnumerator Susun(PapanKata papan, string[] keping, string[] jawaban)
        {
            var dipakai = new HashSet<int>();
            foreach (string kata in jawaban)
            {
                int i = -1;
                for (int n = 0; n < keping.Length; n++) if (keping[n] == kata && !dipakai.Contains(n)) { i = n; break; }
                if (i < 0) { Gagal("keping tidak ada: " + kata); yield break; }
                dipakai.Add(i);
                papan.Pilih(i);
                yield return null;
            }
        }

        private IEnumerator Otomatis()
        {
            yield return new WaitForSeconds(1.2f);
            if (dialog.Terbuka) { yield return new WaitForSeconds(1.5f); yield return Foto("sambutan"); }
            yield return TutupDialog();
            foreach (MisiDuniaView m in misi)
            {
                if (!m.Aktif || m.Presenter.Model.Selesai) continue;
                SitusMisi s = m.Situs;
                yield return Datangi(AlatDunia.V(s.Npc) + new Vector2(0f, -1.2f), m.Data.Npc);
                yield return Tombol(Key.E);
                if (!dialog.Terbuka) Gagal("dialog NPC tidak terbuka");
                yield return TutupDialog();
                for (int i = 0; i < 2; i++)
                {
                    yield return Datangi(AlatDunia.V(s.Petunjuk[i]) + new Vector2(0f, -0.9f), "Petunjuk");
                    yield return Tombol(Key.E);
                    yield return TutupDialog();
                }

                for (int i = 0; i < 3; i++) yield return Datangi(AlatDunia.V(s.Kristal[i]), null);
                if (!m.Presenter.Model.SiapMerapal) Gagal(m.Presenter.AlasanBelumSiap());
                yield return Datangi(m.Pusat + new Vector2(0f, -1.6f), "Anomali waktu");
                yield return new WaitForSeconds(0.8f);
                yield return Foto(m.Data.IdMisi + "_beku");
                yield return Tombol(Key.E);
                if (tuner.Terbuka) { yield return Foto("tuner"); yield return Tombol(Key.Enter); } else Gagal("tuner tidak terbuka");
                for (int n = 0; n < 3; n++)
                {
                    yield return new WaitForSeconds(0.3f);
                    MantraData d = m.Presenter.Model.MantraAktif;
                    if (d == null || !mantra.Terbuka) { Gagal("papan mantra tidak terbuka"); break; }
                    string[] keping = PapanKata.Acak(d.Keping, d.IdMantra);
                    if (d.Varian.Count > 0)
                    {
                        yield return Susun(mantra.Papan, keping, d.Varian[0].Token);
                        yield return Foto("papan");
                        yield return Tombol(Key.Enter);
                        yield return new WaitForSecondsRealtime(1.15f);
                        yield return Foto("varian_" + d.Varian[0].Efek);
                        yield return Tombol(Key.E);
                        mantra.Papan.Bersihkan();
                    }

                    yield return Susun(mantra.Papan, keping, d.Jawaban);
                    yield return Tombol(Key.Enter);
                    yield return new WaitForSecondsRealtime(1.35f);
                    yield return Foto("tepat_" + d.Efek);
                    yield return Tombol(Key.E);
                }

                for (float t = 0f; t < 12f && !m.Presenter.Model.Selesai; t += Time.deltaTime) yield return null;
                yield return new WaitForSeconds(3f);
                yield return Foto(m.Data.IdMisi + "_pulih");
                for (float t = 0f; t < 6f && sibuk; t += Time.deltaTime) yield return null;
                CatatanOtomatis += "\n" + m.Data.IdMisi + " selesai, stability " + progres.Stability;
            }

            yield return new WaitForSeconds(0.5f);
            yield return TutupDialog();
            yield return new WaitForSeconds(1f);
            yield return Datangi(AlatDunia.V(peta.Altar) + new Vector2(0f, -1.6f), "Crystal Altar");
            yield return new WaitForSeconds(0.6f);
            yield return Foto("altar");
            yield return Tombol(Key.E);
            yield return Foto("tantangan_boss");
            yield return TutupDialog();
            for (float t = 0f; t < 8f && (duel == null || !duel.Terbuka); t += Time.unscaledDeltaTime) yield return null;
            if (duel == null || !duel.Terbuka) { Gagal("duel tidak terbuka"); yield break; }
            List<MoveAndChangeStep> langkah = SesiGame.Konten.LangkahBossUntukDunia(idDunia);
            for (int i = 0; i < langkah.Count; i++)
            {
                MoveAndChangeStep l = langkah[i];
                for (float t = 0f; t < 10f && !(duel.Siap && duel.Aktif == l); t += Time.unscaledDeltaTime) yield return null;
                if (duel.Aktif != l) { Gagal("langkah duel macet di " + l.IdLangkah); yield break; }
                string[] rune = PapanKata.Acak(l.KumpulanRune, l.IdLangkah);
                if (i == 0)
                {
                    duel.Papan.Pilih(0);
                    yield return Foto("duel");
                    yield return Tombol(Key.Enter);
                    yield return new WaitForSeconds(0.55f);
                    yield return Foto("duel_serang");
                    for (float t = 0f; t < 6f && !duel.Siap; t += Time.unscaledDeltaTime) yield return null;
                    yield return Tombol(Key.Enter);
                    for (float t = 0f; t < 8f && !duel.MenungguLanjut; t += Time.unscaledDeltaTime) yield return null;
                    yield return new WaitForSecondsRealtime(0.3f);
                    yield return Foto("duel_oliver");
                    yield return Tombol(Key.E);
                    continue;
                }

                duel.Papan.Bersihkan();
                yield return Susun(duel.Papan, rune, l.JawabanToken);
                if (i == 3) yield return Foto("duel_susun");
                yield return Tombol(Key.Enter);
                if (i == 3) { yield return new WaitForSeconds(0.65f); yield return Foto("duel_kena"); }
            }

            // Boss mengucapkan salam penutup dulu, baru tombol "Ambil kristal" muncul.
            for (float s = 0f; s < 30f && !duel.SiapSelesai; s += Time.unscaledDeltaTime) yield return null;
            if (!duel.SiapSelesai) CatatanOtomatis += "\nGAGAL panel kristal tidak muncul";
            yield return new WaitForSecondsRealtime(0.5f);
            yield return Foto("menang");
            CatatanOtomatis += $"\nduel selesai; kampanye benar={SesiGame.Kampanye.JawabanBenar} pertama={SesiGame.Kampanye.BenarPercobaanPertama} xp={SesiGame.Kampanye.Xp}";
            Time.timeScale = 1f;
            CatatanOtomatis += "\nTAMAT " + idDunia;
            yield return Tombol(Key.Enter);
            yield return new WaitForSeconds(0.3f);
            Application.logMessageReceived -= CatatGalat;
            CatatanOtomatis += "\nPINDAH " + idDunia + " -> " + SesiGame.Alur.Model.SceneSaatIni;
        }
    }
}
#endif
