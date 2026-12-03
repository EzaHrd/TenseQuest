using System.Collections.Generic;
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

            List<SoalData> daftarSoal = hasil.Konten.SoalUntukMisi(idMisi);
            var progresDunia = new WorldProgressModel();
            var presenter = new MissionPresenter(tampilan, new MissionModel(misi, daftarSoal), progres: progresDunia);

            tampilan.TombolTutupDitekan += presenter.Tutup;
            tampilan.TombolBahasaDitekan += presenter.GantiBahasa;
            tampilan.TombolLanjutDitekan += presenter.LanjutDariDialog;
            tampilan.TombolMulaiDitekan += presenter.MulaiStabilisasi;
            tampilan.TombolBantuanDitekan += presenter.MintaBantuan;
            tampilan.OpsiSoalDipilih += presenter.PilihOpsi;
            tampilan.KepinganKataDiklik += presenter.KlikKepinganKata;
            tampilan.SlotKataDiklik += presenter.LepasSlotKata;
            tampilan.TombolResetSusunDitekan += presenter.ResetSusunKata;
            tampilan.TombolKirimSusunDitekan += presenter.KirimSusunKata;
            tampilan.TombolCodexDitekan += presenter.ToggleCodex;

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

            presenter.SinkronkanAwal();
            Debug.Log("Misi dimuat: " + misi.IdMisi);
        }
    }
}
