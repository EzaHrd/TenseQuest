using System.IO;
using System.Text;
using TenseQuest.Data;
using TenseQuest.Model;
using UnityEditor;
using UnityEngine;

namespace TenseQuest.EditorTools
{
    // Menulis semua kalimat yang diucapkan di game ke Suara/naskah.tsv untuk direkam oleh Suara/bicara.py,
    // dan mengatur impor audio supaya memori tetap kecil.
    public class AlatSuara : AssetPostprocessor
    {
        [MenuItem("TenseQuest/Suara/Tulis naskah")]
        public static void TulisNaskah()
        {
            HasilMuat h = KontenLoader.Muat(Application.streamingAssetsPath, false);
            var sb = new StringBuilder();
            foreach (NaskahSuara.Ucapan u in NaskahSuara.Semua(h.Konten)) sb.Append(NaskahSuara.Kunci(u.Pembicara, u.Teks)).Append('\t').Append(u.Pembicara).Append('\t').Append(u.Teks).Append('\n');
            File.WriteAllText(Path.Combine(Application.dataPath, "../../Suara/naskah.tsv"), sb.ToString(), new UTF8Encoding(false));
        }

        private void OnPreprocessAudio()
        {
            if (!assetPath.StartsWith("Assets/Resources/Audio/")) return;
            var imp = (AudioImporter)assetImporter;
            bool musik = assetPath.Contains("/Musik/"), panjang = musik || assetPath.Contains("/Ambien/"), bicara = assetPath.Contains("/Bicara/");
            imp.forceToMono = !musik && !assetPath.EndsWith("/Angin.ogg") && !assetPath.EndsWith("/AnginSunyi.ogg");
            imp.loadInBackground = panjang; // lagu disiapkan tanpa menahan permainan
            AudioImporterSampleSettings s = imp.defaultSampleSettings;
            s.loadType = panjang || bicara ? AudioClipLoadType.CompressedInMemory : AudioClipLoadType.DecompressOnLoad;
            s.compressionFormat = AudioCompressionFormat.Vorbis;
            s.quality = musik ? 0.6f : bicara ? 0.55f : 0.7f;
            s.preloadAudioData = !panjang;
            imp.defaultSampleSettings = s;
        }
    }
}
