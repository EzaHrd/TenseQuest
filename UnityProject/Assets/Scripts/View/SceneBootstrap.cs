using System.Collections.Generic;
using TenseQuest.Data;
using TenseQuest.Model;
using TenseQuest.Presenter;
using UnityEngine;

namespace TenseQuest.View
{
    // Satu-satunya tempat yang membuat Model dan Presenter lalu menyambungkannya ke View.
    // Satu scene dunia berisi beberapa zona: tiap misi punya MissionPresenter sendiri, semuanya memakai
    // satu ProgresDuniaModel (Stability gabungan) dan satu panel UI. Event panel diteruskan ke zona yang aktif.
    public class SceneBootstrap : MonoBehaviour
    {
        // Salah satu misi di dunia ini; dunia ditentukan dari data misi tersebut.
        [SerializeField] private string idMisi = "PRESENT_M1";
        [SerializeField] private AnomalyZoneView tampilan;
        [SerializeField] private PemainInteraksiView interaksi;

        // Altar aktif saat Timeline Stability mencapai ambang (100% = 4 misi x 25%).
        // Scene prototype Misi (1 misi) menurunkannya ke 25 lewat inspector.
        [SerializeField] private int ambangAltar = 100;
        [SerializeField] private Vector2 posisiAltar = new Vector2(-5.5f, 3f);

        private readonly Dictionary<string, MissionPresenter> presenter = new Dictionary<string, MissionPresenter>();
        private readonly Dictionary<string, ZonaAnomaliView> zona = new Dictionary<string, ZonaAnomaliView>();
        private MissionPresenter aktif;

        private void Start()
        {
            // Objek yang lebih bawah (y kecil) digambar di depan, supaya pemain bisa lewat di belakang pohon/monumen.
            if (Camera.main != null)
            {
                Camera.main.transparencySortMode = TransparencySortMode.CustomAxis;
                Camera.main.transparencySortAxis = Vector3.up;
            }

            HasilMuat hasil = KontenLoader.Muat(Application.streamingAssetsPath, SesiGame.TolakDummy);
            MisiData misiAwal = hasil.Berhasil ? hasil.Konten.CariMisi(idMisi) : null;
            if (misiAwal == null)
            {
                string pesan = hasil.Berhasil
                    ? $"Misi '{idMisi}' tidak ada di misi.csv"
                    : string.Join("\n", hasil.Galat.GetRange(0, Mathf.Min(5, hasil.Galat.Count)));
                Debug.LogError("Konten gagal dimuat:\n" + pesan);
                interaksi.enabled = false;
                tampilan.TampilkanGalat(pesan);
                return;
            }

            KontenGame konten = hasil.Konten;
            string idDunia = misiAwal.IdDunia;
            SesiGame.Pastikan(TujuanScene.DuniaPresent);
            var progres = new ProgresDuniaModel();

            foreach (ZonaAnomaliView z in FindObjectsByType<ZonaAnomaliView>(FindObjectsInactive.Include))
            {
                zona[z.IdMisi] = z;
            }

            foreach (MisiData misi in konten.Misi)
            {
                if (misi.IdDunia == idDunia)
                {
                    BuatPresenter(konten, misi, progres);
                }
            }

            SambungkanPanel();
            AltarPresenter altar = SiapkanAltar(konten, idDunia, progres);
            altar.LangkahDuelBenar += SesiGame.Kampanye.CatatLangkahDuel;
            altar.KristalDiterima += () =>
            {
                SesiGame.Kampanye.DapatKristal(idDunia);
                Suara.Sfx(JenisSfx.KristalDidapat);
                SesiGame.Simpan(progres);
            };

            altar.DuniaTuntas += () => SesiGame.Alur?.DuniaSelesai();

            interaksi.Dipilih += objek =>
            {
                if (objek.Jenis == JenisInteraksi.Altar)
                {
                    altar.Interaksi();
                    return;
                }

                if (!AktifkanZona(objek.IdMisi))
                {
                    return;
                }

                if (objek.Jenis == JenisInteraksi.Petunjuk)
                {
                    aktif.PeriksaPetunjuk(objek.IndeksPetunjuk);
                }
                else
                {
                    aktif.BicaraDenganNpc();
                }
            };

            PulihkanDariSave(progres, konten, idDunia);
            SiapkanCodex(konten, altar);
            // Mulai() hanya menyegarkan HUD Stability dari progres dunia yang dipakai bersama,
            // jadi cukup memanggil satu presenter mana pun.
            foreach (MissionPresenter p in presenter.Values)
            {
                p.Mulai();
                break;
            }

            Debug.Log($"Dunia dimuat: {idDunia} ({presenter.Count} misi)");
        }

        private void BuatPresenter(KontenGame konten, MisiData misi, ProgresDuniaModel progres)
        {
            var model = new MissionModel(misi, konten.SoalUntukMisi(misi.IdMisi));
            var p = new MissionPresenter(tampilan, model, null, progres);
            p.BahasaBawaanIndonesia = () => SesiGame.Pengaturan.DialogBahasaIndonesia;
            p.SoalBenar += SesiGame.Kampanye.CatatSoalMisi;
            p.SoalBenar += _ => Suara.Sfx(JenisSfx.JawabanBenar);
            p.MisiSelesai += () =>
            {
                SesiGame.MisiSelesai.Add(misi.IdMisi);
                SesiGame.Simpan(progres);
            };
            presenter[misi.IdMisi] = p;
        }

        // Event panel dari View diteruskan ke presenter zona yang sedang aktif.
        private void SambungkanPanel()
        {
            tampilan.OpsiDipilih += i => aktif?.PilihOpsi(i);
            tampilan.KepingDitaruh += i => aktif?.TaruhKeping(i);
            tampilan.SlotDiambil += i => aktif?.AmbilKeping(i);
            tampilan.KirimDitekan += () => aktif?.KirimJawaban();
            tampilan.BantuanDitekan += () => aktif?.BukaBantuan();
            tampilan.TutupBantuanDitekan += () => aktif?.TutupBantuan();
            tampilan.TombolTutupDitekan += () => aktif?.Tutup();
            tampilan.TombolBahasaDitekan += () => aktif?.GantiBahasa();
            tampilan.TombolLanjutDitekan += () => aktif?.LanjutDariDialog();
            tampilan.TombolMulaiDitekan += () => aktif?.MulaiStabilisasi();
        }

        // false bila misi tidak dikenal (objek zona yang belum punya data).
        private bool AktifkanZona(string id)
        {
            if (string.IsNullOrEmpty(id) || !presenter.TryGetValue(id, out MissionPresenter p))
            {
                return false;
            }

            aktif = p;
            if (zona.TryGetValue(id, out ZonaAnomaliView z))
            {
                tampilan.ZonaAktif = z;
            }

            return true;
        }

        // Memulihkan misi yang sudah selesai dan kristal dari save sebelum pemain bergerak.
        private void PulihkanDariSave(ProgresDuniaModel progres, KontenGame konten, string idDunia)
        {
            foreach (string id in SesiGame.MisiSelesai)
            {
                MisiData selesai = konten.CariMisi(id);
                if (selesai == null || selesai.IdDunia != idDunia)
                {
                    continue;
                }

                progres.CatatMisiSelesai(selesai);
                if (zona.TryGetValue(id, out ZonaAnomaliView z))
                {
                    tampilan.TandaiZonaPulih(z);
                }
            }

            if (SesiGame.Kampanye.PunyaKristal(idDunia))
            {
                progres.DapatkanKristal();
            }
        }

        // Codex: kartu terbuka dari misi yang selesai (lintas dunia, dari sesi); Tab membuka kapan saja termasuk saat duel.
        private void SiapkanCodex(KontenGame konten, AltarPresenter altar)
        {
            Transform canvas = tampilan.PanelDialog.GetComponentInParent<Canvas>(true).transform;
            var pemain = interaksi.GetComponent<TopDownPlayerView>();
            PenyadapSuaraUi.Pasang(pemain);
            var view = CodexView.Buat(canvas, pemain);
            var codex = new CodexPresenter(
                view,
                new CodexModel(),
                konten.Misi,
                konten.Soal,
                () => KeluarDuniaView.JedaAktif || altar.PanelTerbuka || (aktif != null && aktif.PanelTerbuka));
            view.AlihkanDitekan += codex.Alihkan;
            view.BerikutDitekan += codex.Berikut;
            view.SebelumDitekan += codex.Sebelum;
            view.KartuDipilih += codex.Pilih;
            foreach (MissionPresenter p in presenter.Values)
            {
                p.MisiSelesai += () => codex.Segarkan(SesiGame.MisiSelesai);
            }

            codex.Segarkan(SesiGame.MisiSelesai);
        }

        // Altar dan panel duel dibuat lewat kode (belum ada di scene). Duel boss dunia ini terbuka di Altar.
        private AltarPresenter SiapkanAltar(KontenGame konten, string idDunia, ProgresDuniaModel progres)
        {
            Transform canvas = tampilan.PanelDialog.GetComponentInParent<Canvas>(true).transform;
            WizardDuelView panelDuel = WizardDuelView.Buat(canvas, interaksi.GetComponent<TopDownPlayerView>());
            panelDuel.IdDunia = idDunia;
            DuniaData dunia = konten.CariDunia(idDunia);

            var altar = new AltarPresenter(
                panelDuel,
                panelDuel,
                progres,
                konten.LangkahBossUntukDunia(idDunia),
                dunia != null ? dunia.NamaKristal : "kristal dunia",
                ambangAltar);
            panelDuel.CastDitekan += altar.KirimMantra;
            panelDuel.TutupDitekan += altar.Tutup;

            interaksi.Daftarkan(AltarWorldView.Buat(posisiAltar));
            return altar;
        }
    }
}
