using System.IO;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEditor.Rendering;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace TenseQuest.EditorTools
{
    /// <summary>
    /// URP hanya menulis daftar shader untuk build saat berkas setelannya disimpan ulang. Bila berkas itu baru
    /// dipulihkan lewat git selagi Editor terbuka, Unity melewatinya: build tetap "Succeeded" tetapi dunianya tidak tergambar.
    /// </summary>
    internal sealed class PenjagaBuild : IPreprocessBuildWithReport
    {
        public int callbackOrder => 10000; // setelah URP menyiapkan data build-nya

        public void OnPreprocessBuild(BuildReport report)
        {
            var setelan = EditorGraphicsSettings.GetRenderPipelineGlobalSettingsAsset<UniversalRenderPipeline>();
            if (setelan == null) throw new BuildFailedException("Setelan global URP tidak ditemukan.");
            EditorUtility.SetDirty(setelan);
            AssetDatabase.SaveAssetIfDirty(setelan);

            string isi = File.ReadAllText(AssetDatabase.GetAssetPath(setelan));
            if (!Regex.IsMatch(isi, @"m_RuntimeSettings:\s+m_List:\s+- rid:"))
                throw new BuildFailedException("Daftar shader URP untuk build kosong, dunia tidak akan tergambar. Buka ulang Unity Editor lalu build lagi.");
        }
    }
}
