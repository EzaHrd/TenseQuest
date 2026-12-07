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

        private void Start()
        {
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
            interaksi.Dipilih += objek =>
            {
                if (objek.Jenis == JenisInteraksi.Petunjuk)
                {
                    presenter.PeriksaPetunjuk(objek.IndeksPetunjuk);
                }
                else
                {
                    presenter.BicaraDenganNpc();
                }
            };

            presenter.Mulai();
            Debug.Log("Misi dimuat: " + misi.IdMisi);
        }
    }
}
