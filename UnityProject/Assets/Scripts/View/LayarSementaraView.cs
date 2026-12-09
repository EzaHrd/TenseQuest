using TenseQuest.Model;
using UnityEngine;

namespace TenseQuest.View
{
    // Layar sementara untuk scene yang isinya dikerjakan issue lain (Menu, Intro, Peta Waktu, Dunia, Ending).
    // Menampilkan nama scene dan tombol navigasi sesuai aturan alur, sehingga alur bisa diuji dari awal sampai akhir.
    public class LayarSementaraView : MonoBehaviour
    {
        [SerializeField] private TujuanScene scene;

        private void Start()
        {
            if (!SesiGame.Pastikan(scene))
            {
                return;
            }

            SesiGame.Alur.Model.SceneSaatIni = scene;
            if (FindAnyObjectByType<ResetCepatView>() == null)
            {
                gameObject.AddComponent<ResetCepatView>();
            }
        }

        private void OnGUI()
        {
            if (!SesiGame.Siap)
            {
                return;
            }

            var alur = SesiGame.Alur;
            GUILayout.BeginArea(new Rect(40, 40, 520, 600));
            GUILayout.Label($"[{scene}]  Mode: {alur.Model.Mode}  Dunia: {alur.Model.DuniaAktif ?? "-"}");
            switch (scene)
            {
                case TujuanScene.MenuUtama:
                    if (GUILayout.Button("Expo Showcase Mode")) alur.PilihMode(ModePermainan.Expo);
                    if (GUILayout.Button("Full Campaign Mode")) alur.PilihMode(ModePermainan.Kampanye);
                    break;
                case TujuanScene.Intro:
                    if (GUILayout.Button("Lewati intro")) alur.IntroSelesai();
                    break;
                case TujuanScene.PetaWaktu:
                    foreach (DuniaData d in SesiGame.Konten.Dunia)
                    {
                        if (GUILayout.Button(d.NamaDunia + (d.BisaDimainkan ? string.Empty : " (terkunci)"))) alur.PilihDunia(d.IdDunia);
                    }

                    break;
                case TujuanScene.DuniaPresent:
                case TujuanScene.DuniaPast:
                    if (GUILayout.Button("Selesaikan dunia (uji)")) alur.DuniaSelesai();
                    if (GUILayout.Button("Kembali ke Peta Waktu")) alur.KembaliKePeta();
                    break;
                case TujuanScene.Ending:
                    if (GUILayout.Button("Ke menu utama")) alur.KeMenuDariEnding();
                    break;
            }

            GUILayout.Label("F5: reset cepat ke menu");
            GUILayout.EndArea();
        }
    }
}
