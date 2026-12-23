using System.Collections.Generic;
using TenseQuest.Model;
using TenseQuest.Presenter;
using UnityEngine;

namespace TenseQuest.View
{
    // Satu misi di dunia: NPC, dua petunjuk, tiga kristal kata, noda waktu, dan objek anomalinya.
    internal class MisiDuniaView : IMisiMantraView
    {
        private readonly DuniaView dunia;
        private readonly SitusMisi situs;
        private readonly AnomaliView anomali;
        private readonly KabutWaktu kabut;
        private readonly GameObject[] kristal = new GameObject[MisiMantraModel.JumlahKristal];
        private readonly SpriteRenderer[] tandaPetunjuk = new SpriteRenderer[MisiMantraModel.JumlahPetunjuk];
        private readonly SpriteRenderer tandaNpc;
        private readonly SpriteRenderer gambarNpc;
        private readonly string spriteNpc;

        public MisiData Data { get; }
        public MisiMantraPresenter Presenter { get; }
        public Vector2 Pusat { get; }
        public SitusMisi Situs => situs;
        public bool Aktif { get; }
        public bool KartuSudah { get; set; }

        public MisiDuniaView(DuniaView dunia, Transform induk, MisiData data, SitusMisi situs, bool aktif, bool sudahSelesai)
        {
            this.dunia = dunia;
            this.situs = situs;
            Data = data;
            Aktif = aktif;
            Pusat = AlatDunia.V(situs.Pusat);
            Presenter = new MisiMantraPresenter(this, new MisiMantraModel(data, SesiGame.Konten.MantraUntukMisi(data.IdMisi)));
            anomali = AnomaliView.Buat(induk, data, Pusat);

            Vector2 npc = AlatDunia.V(situs.Npc);
            spriteNpc = AlatDunia.SpriteNpc(data.Npc);
            AlatDunia.Bayangan(induk, npc);
            gambarNpc = AlatDunia.Gambar(induk, data.Npc, spriteNpc, npc, AlatDunia.Urut(npc.y));
            tandaNpc = AlatDunia.Gambar(induk, "Tanda", "UI/Ikon_Tanda", npc + new Vector2(0f, gambarNpc.sprite.rect.height / 32f + 0.4f), AlatDunia.UrutAtas - 5, true);
            tandaNpc.gameObject.AddComponent<NaikTurun>().Target = tandaNpc.transform;

            if (sudahSelesai)
            {
                Presenter.PulihkanDariSave();
                anomali.Pulihkan(true);
                tandaNpc.enabled = false;
            }
            else
            {
                kabut = KabutWaktu.Buat(induk, Pusat, UiKode.WarnaDunia(data.IdDunia));
            }

            dunia.TambahTitik(npc, 1.8f, 2.3f, () => data.Npc, () =>
            {
                dunia.Pemain.Hadap(npc);
                gambarNpc.flipX = dunia.Pemain.Posisi.x < npc.x;
                if (Aktif) Presenter.Bicara();
                else dunia.Hud.Toast("Zona ini dimainkan di Full Campaign Mode.");
            });
            dunia.TambahTitik(Pusat + new Vector2(0f, 0.6f), 3.1f, 3.4f, () => Presenter.Model.Selesai ? null : "Anomali waktu", () =>
            {
                if (Aktif) Presenter.PeriksaAnomali();
                else dunia.Hud.Toast("Zona ini dimainkan di Full Campaign Mode.");
            });

            for (int i = 0; i < MisiMantraModel.JumlahPetunjuk; i++)
            {
                int n = i;
                Vector2 p = AlatDunia.V(situs.Petunjuk[i]);
                AlatDunia.Bayangan(induk, p);
                AlatDunia.Gambar(induk, "Petunjuk", "Prop/Present_ClueStand", p, AlatDunia.Urut(p.y));
                tandaPetunjuk[i] = AlatDunia.Gambar(induk, "Tanda", "UI/Ikon_Tanya", p + new Vector2(0f, 1.7f), AlatDunia.UrutAtas - 5, true);
                tandaPetunjuk[i].gameObject.AddComponent<NaikTurun>().Target = tandaPetunjuk[i].transform;
                tandaPetunjuk[i].enabled = Aktif && !sudahSelesai;
                dunia.TambahTitik(p, 1.5f, 2.1f, () => Aktif ? "Petunjuk" : null, () => Presenter.PeriksaPetunjuk(n));
            }

            if (!Aktif)
            {
                tandaNpc.enabled = false;
                return;
            }

            if (sudahSelesai) return;
            for (int i = 0; i < MisiMantraModel.JumlahKristal; i++)
            {
                int n = i;
                Vector2 p = AlatDunia.V(situs.Kristal[i]);
                kristal[i] = dunia.BendaMelayang("Objek/KristalKata", p, UiKode.WarnaDunia(data.IdDunia));
                dunia.TambahTitik(p, 0.9f, 1f, () => Presenter.Model.KristalSudah(n) ? null : "Kristal", () => Presenter.AmbilKristal(n), true);
            }
        }

        public string TeksTujuan()
        {
            MisiMantraModel m = Presenter.Model;
            return $"{Data.Zona}: " + (m.SiapMerapal ? $"rapalkan mantra di anomali ({m.IndeksMantra}/{m.Mantra.Count})" : Presenter.AlasanBelumSiap());
        }

        public Vector2 TargetBerikut(Vector2 pemain)
        {
            MisiMantraModel m = Presenter.Model;
            if (!m.SudahBicara) return AlatDunia.V(situs.Npc);
            var calon = new List<Vector2>();
            for (int i = 0; i < MisiMantraModel.JumlahPetunjuk; i++) if (!m.PetunjukSudah(i)) calon.Add(AlatDunia.V(situs.Petunjuk[i]));
            if (calon.Count == 0) for (int i = 0; i < MisiMantraModel.JumlahKristal; i++) if (!m.KristalSudah(i)) calon.Add(AlatDunia.V(situs.Kristal[i]));
            Vector2 hasil = Pusat;
            float terbaik = float.MaxValue;
            foreach (Vector2 c in calon)
            {
                float d = Vector2.Distance(c, pemain);
                if (d < terbaik)
                {
                    terbaik = d;
                    hasil = c;
                }
            }

            return hasil;
        }

        public void Pulihkan(bool langsung)
        {
            anomali.Pulihkan(langsung);
            if (kabut != null) kabut.Pulihkan();
            tandaNpc.enabled = false;
        }

        // ---------- IMisiMantraView ----------
        public void TampilkanDialog(MisiData m, bool sudahPulih)
        {
            tandaNpc.enabled = false;
            if (sudahPulih)
            {
                dunia.Dialog.Tampilkan(m.Npc, spriteNpc, "Everything is moving in its own time again. Thank you, traveler!", "Semuanya bergerak pada waktunya lagi. Terima kasih, penjelajah!");
                return;
            }

            dunia.Dialog.Tampilkan(m.Npc, spriteNpc, m.DialogEn, m.DialogId);
        }

        public void TampilkanPetunjuk(int nomor, string teks)
        {
            tandaPetunjuk[nomor - 1].enabled = false;
            dunia.Dialog.Tampilkan($"Petunjuk {nomor}", "Prop/Present_ClueStand", teks, null);
        }

        public void TampilkanKristal(string kata, int terkumpul, int total)
        {
            for (int i = 0; i < kristal.Length; i++)
            {
                if (kristal[i] == null || !Presenter.Model.KristalSudah(i)) continue;
                PartikelPiksel.Pusaran(kristal[i].transform.position, 14, UiKode.WarnaDunia(Data.IdDunia));
                Object.Destroy(kristal[i]);
                kristal[i] = null;
            }

            Suara.Sfx(JenisSfx.PecahanWaktu);
            dunia.Hud.Toast($"Kristal kata: \"{kata}\"  ({terkumpul}/{total})");
        }

        public void TampilkanPesan(string teks) => dunia.Hud.Toast(teks);
        public void BukaPapan(MisiData m, MantraData mantra, int nomor, int total) => dunia.BukaPapan(this, mantra, nomor, total);
        public void TampilkanBantuan(string teks) => dunia.Mantra.TampilkanPesan(teks, UiKode.Emas);

        public void TampilkanHasil(HasilMantra h, int percobaan)
        {
            if (h.Jenis == JenisHasil.BelumUtuh)
            {
                Suara.Sfx(JenisSfx.JawabanSalah);
                return;
            }

            dunia.LemparSihir(Pusat + new Vector2(0f, 1.6f));
            anomali.Terapkan(Presenter.Model.IndeksMantra, h.Efek, h.Jenis == JenisHasil.Tepat);
            Suara.Sfx(h.Jenis == JenisHasil.Tepat ? JenisSfx.JawabanBenar : JenisSfx.GlitchAcak);
        }

        public void MisiPulih(MisiData m)
        {
        }

        public void SegarkanTujuan() => dunia.SegarkanHud();
    }
}
