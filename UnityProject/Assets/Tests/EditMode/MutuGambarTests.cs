using NUnit.Framework;
using UnityEngine;
using UnityEngine.Rendering;

namespace TenseQuest.Tests
{
    // Mode "Mutu gambar: Ringan" bergantung pada dua tingkat di Project Settings > Quality.
    public class MutuGambarTests
    {
        [TestCase("Tinggi")]
        [TestCase("Ringan")]
        public void TingkatAdaDanPunyaPengaturanUrp(string nama)
        {
            int i = System.Array.IndexOf(QualitySettings.names, nama);
            Assert.GreaterOrEqual(i, 0, $"Tingkat mutu '{nama}' hilang.");
            Assert.IsNotNull(QualitySettings.GetRenderPipelineAssetAt(i), $"Tingkat '{nama}' belum punya aset URP.");
        }

        [Test]
        public void RinganMemakaiAsetYangBerbeda()
        {
            RenderPipelineAsset a = QualitySettings.GetRenderPipelineAssetAt(System.Array.IndexOf(QualitySettings.names, "Tinggi"));
            RenderPipelineAsset b = QualitySettings.GetRenderPipelineAssetAt(System.Array.IndexOf(QualitySettings.names, "Ringan"));
            Assert.AreNotSame(a, b);
        }
    }
}
