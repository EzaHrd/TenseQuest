using System.Collections.Generic;
using System.IO;
using NUnit.Framework;
using TenseQuest.Model;
using TMPro;
using UnityEditor;
using UnityEngine;

namespace TenseQuest.Tests
{
    // Menjaga keputusan visual: semua gambar 32 px per tile dan tajam, tidak ada font bawaan, dan tidak ada gambar yang hilang.
    public class Aset32Tests
    {
        private const string Akar = "Assets/Resources/Art32";

        private static IEnumerable<string> Gambar() => Directory.GetFiles(Akar, "*.png", SearchOption.AllDirectories);

        [Test]
        public void SemuaGambarMemakai32PpuDanFilterPoint()
        {
            var salah = new List<string>();
            foreach (string f in Gambar())
            {
                var imp = (TextureImporter)AssetImporter.GetAtPath(f.Replace('\\', '/'));
                if (imp == null || !Mathf.Approximately(imp.spritePixelsPerUnit, 32f) || imp.filterMode != FilterMode.Point || imp.textureCompression != TextureImporterCompression.Uncompressed || imp.mipmapEnabled)
                {
                    salah.Add(f);
                }
            }

            Assert.IsEmpty(salah, string.Join("\n", salah));
        }

        [Test]
        public void GambarTidakDikecilkanSaatImpor()
        {
            var salah = new List<string>();
            foreach (string f in Gambar())
            {
                var imp = (TextureImporter)AssetImporter.GetAtPath(f.Replace('\\', '/'));
                imp.GetSourceTextureWidthAndHeight(out int w, out int h);
                if (Mathf.Max(w, h) > imp.maxTextureSize) salah.Add($"{f}: {w}x{h} dibatasi {imp.maxTextureSize}");
            }

            Assert.IsEmpty(salah, string.Join("\n", salah));
        }

        [Test]
        public void FontBawaanUnityBukanFontUtama()
        {
            Assert.IsNotNull(TMP_Settings.defaultFontAsset);
            StringAssert.StartsWith("TenseQuest", TMP_Settings.defaultFontAsset.name);
        }

        // Semua lampu dunia dibuat dari kode, jadi Unity tidak menemukannya di scene. Bila opsi ini menyala,
        // varian shader cahaya dibuang dari build dan layar .exe menjadi magenta (di Editor tetap terlihat normal).
        [Test]
        public void VarianShaderCahayaTidakDibuangDariBuild()
        {
            string isi = File.ReadAllText("Assets/Settings/UniversalRenderPipelineGlobalSettings.asset");
            StringAssert.DoesNotContain("m_Strip2DUnusedVariants: 1", isi);
        }

        [Test]
        public void SetiapKostumPunyaSemuaFrame()
        {
            foreach (ItemKosmetik k in Kosmetik.Semua)
            {
                if (k.Jejak || k.Id == "biru") continue;
                foreach (string arah in new[] { "Depan", "Belakang", "Samping" })
                {
                    for (int i = 0; i < 4; i++)
                    {
                        Assert.IsTrue(File.Exists($"{Akar}/Kostum/{k.Id}_{arah}_{i}.png"), $"{k.Id}_{arah}_{i}");
                    }
                }
            }
        }

        [Test]
        public void SemuaHurufKontenAdaDiFont()
        {
            var font = Resources.Load<TMP_FontAsset>("Font32/TenseQuestBaca");
            Assert.IsNotNull(font);
            var hilang = new HashSet<char>();
            foreach (string f in Directory.GetFiles("Assets/StreamingAssets", "*.csv"))
            {
                foreach (char c in File.ReadAllText(f))
                {
                    if (c >= ' ' && c != '\uFEFF' && !font.HasCharacter(c, true)) hilang.Add(c);
                }
            }

            Assert.IsEmpty(hilang, "Huruf tanpa gambar: " + string.Join(" ", hilang));
        }
    }
}
