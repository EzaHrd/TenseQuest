using TenseQuest.Data;
using TenseQuest.Model;
using TenseQuest.Presenter;
using UnityEngine;

namespace TenseQuest.View
{
    // Satu-satunya tempat yang membuat Model dan Presenter lalu menyambungkannya ke View.
    public class SceneBootstrap : MonoBehaviour
    {
        [SerializeField] private string idMisi = "PRESENT_M1";
        [SerializeField] private AnomalyZoneView tampilan;
        [SerializeField] private PemainInteraksiView interaksi;

        // Aturan resmi: Altar aktif saat Timeline Stability 100% (4 misi). Prototype baru punya 1 misi
        // (+25%), jadi ambangnya diturunkan ke 25. Kembalikan ke 100 setelah 4 misi tersedia.
        [SerializeField] private int ambangAltar = 25;
        [SerializeField] private Vector2 posisiAltar = new Vector2(-5.5f, 3f);

        private void Start()
        {
            // Objek yang lebih bawah (y kecil) digambar di depan, supaya pemain bisa lewat di belakang pohon/monumen.
            if (Camera.main != null)
            {
                Camera.main.transparencySortMode = TransparencySortMode.CustomAxis;
                Camera.main.transparencySortAxis = Vector3.up;
            }

            HasilMuat hasil = KontenLoader.Muat(Application.streamingAssetsPath);
            MisiData misi = hasil.Berhasil ? hasil.Konten.CariMisi(idMisi) : null;
            if (misi == null)
            {
                string pesan = hasil.Berhasil
                    ? $"Misi '{idMisi}' tidak ada di misi.csv"
                    : string.Join("\n", hasil.Galat.GetRange(0, Mathf.Min(5, hasil.Galat.Count)));
                Debug.LogError("Konten gagal dimuat:\n" + pesan);
                interaksi.enabled = false;
                tampilan.TampilkanGalat(pesan);
                return;
            }

            var presenter = new MissionPresenter(tampilan, new MissionModel(misi, hasil.Konten.SoalUntukMisi(idMisi)));
            tampilan.OpsiDipilih += presenter.PilihOpsi;
            tampilan.KepingDitaruh += presenter.TaruhKeping;
            tampilan.SlotDiambil += presenter.AmbilKeping;
            tampilan.KirimDitekan += presenter.KirimJawaban;
            tampilan.BantuanDitekan += presenter.BukaBantuan;
            tampilan.TutupBantuanDitekan += presenter.TutupBantuan;
            tampilan.TombolTutupDitekan += presenter.Tutup;
            tampilan.TombolBahasaDitekan += presenter.GantiBahasa;
            tampilan.TombolLanjutDitekan += presenter.LanjutDariDialog;
            tampilan.TombolMulaiDitekan += presenter.MulaiStabilisasi;
            SesiGame.Pastikan(TujuanScene.DuniaPresent);
            presenter.SoalBenar += SesiGame.Kampanye.CatatSoalMisi;
            presenter.MisiSelesai += () =>
            {
                SesiGame.MisiSelesai.Add(misi.IdMisi);
                SesiGame.Simpan(presenter.Progres);
            };
            AltarPresenter altar = SiapkanAltar(hasil.Konten, misi, presenter.Progres);
            altar.LangkahDuelBenar += SesiGame.Kampanye.CatatLangkahDuel;
            altar.KristalDiterima += () =>
            {
                SesiGame.Kampanye.DapatKristal(misi.IdDunia);
                SesiGame.Simpan(presenter.Progres);
            };
            interaksi.Dipilih += objek =>
            {
                if (objek.Jenis == JenisInteraksi.Petunjuk)
                {
                    presenter.PeriksaPetunjuk(objek.IndeksPetunjuk);
                }
                else if (objek.Jenis == JenisInteraksi.Altar)
                {
                    altar.Interaksi();
                }
                else
                {
                    presenter.BicaraDenganNpc();
                }
            };

            PulihkanDariSave(presenter.Progres, hasil.Konten, misi);
            if (presenter.Progres.MisiSudahSelesai(misi.IdMisi))
            {
                tampilan.TandaiZonaPulih();
            }

            presenter.Mulai();
            Debug.Log("Misi dimuat: " + misi.IdMisi);
        }

        // Memulihkan misi yang sudah selesai dan kristal dari save sebelum presenter dimulai.
        private static void PulihkanDariSave(ProgresDuniaModel progres, KontenGame konten, MisiData misi)
        {
            foreach (string id in SesiGame.MisiSelesai)
            {
                MisiData selesai = konten.CariMisi(id);
                if (selesai != null && selesai.IdDunia == misi.IdDunia)
                {
                    progres.CatatMisiSelesai(selesai);
                }
            }

            if (SesiGame.Kampanye.PunyaKristal(misi.IdDunia))
            {
                progres.DapatkanKristal();
            }
        }

        // Altar dan panel duel dibuat lewat kode (belum ada di scene). Duel boss dunia ini terbuka di Altar.
        private AltarPresenter SiapkanAltar(KontenGame konten, MisiData misi, ProgresDuniaModel progres)
        {
            Transform canvas = tampilan.PanelDialog.GetComponentInParent<Canvas>(true).transform;
            WizardDuelView panelDuel = WizardDuelView.Buat(canvas, interaksi.GetComponent<TopDownPlayerView>());
            DuniaData dunia = konten.CariDunia(misi.IdDunia);

            var altar = new AltarPresenter(
                panelDuel,
                panelDuel,
                progres,
                konten.LangkahBossUntukDunia(misi.IdDunia),
                dunia != null ? dunia.NamaKristal : "kristal dunia",
                ambangAltar);
            panelDuel.CastDitekan += altar.KirimMantra;
            panelDuel.TutupDitekan += altar.Tutup;

            interaksi.Daftarkan(AltarWorldView.Buat(posisiAltar));
            return altar;
        }
    }
}
