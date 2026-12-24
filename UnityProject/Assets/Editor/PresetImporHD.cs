using System.IO;
using UnityEditor;
using UnityEngine;

namespace TenseQuest.EditorTools
{
    // Aturan impor tunggal untuk gambar ilustrasi HD, supaya semua aset memakai gaya halus yang sama.
    public class PresetImporHD : AssetPostprocessor
    {
        public const string Folder = "Assets/Resources/HD/";
        public const int Ppu = 256; // tokoh setinggi sekitar 450 piksel menjadi 1,75 meter

        private void OnPreprocessTexture()
        {
            var imp = (TextureImporter)assetImporter;
            if (assetPath.StartsWith("Assets/Art/Bahan/"))
            {
                bool normal = assetPath.Contains("_Normal"), daun = assetPath.Contains("Daun") || assetPath.Contains("Pinus");
                imp.textureType = normal ? TextureImporterType.NormalMap : TextureImporterType.Default;
                imp.sRGBTexture = false; // kelabu tengah berarti warna titik tidak berubah
                imp.wrapMode = daun ? TextureWrapMode.Clamp : TextureWrapMode.Repeat;
                imp.filterMode = FilterMode.Trilinear;
                imp.mipmapEnabled = true;
                imp.anisoLevel = 4;
                imp.alphaIsTransparency = daun;
                imp.mipMapsPreserveCoverage = daun;
                imp.alphaTestReferenceValue = 0.4f;
                imp.textureCompression = TextureImporterCompression.CompressedHQ;
                return;
            }

            if (assetPath.StartsWith("Assets/Art/Tanah/"))
            {
                imp.textureType = assetPath.Contains("_Normal") ? TextureImporterType.NormalMap : TextureImporterType.Default;
                imp.wrapMode = TextureWrapMode.Repeat;
                imp.filterMode = FilterMode.Trilinear;
                imp.textureCompression = TextureImporterCompression.CompressedHQ;
                imp.mipmapEnabled = true;
                imp.anisoLevel = 6;
                return;
            }

            if (!assetPath.StartsWith(Folder) || assetPath.StartsWith(PresetImporTokoh.Folder)) return;
            string kelompok = assetPath.Substring(Folder.Length).Split('/')[0];
            string nama = Path.GetFileNameWithoutExtension(assetPath);
            if (nama == "Derau")
            {
                imp.textureType = TextureImporterType.Default;
                imp.sRGBTexture = false;
                imp.wrapMode = TextureWrapMode.Repeat;
                imp.textureCompression = TextureImporterCompression.Uncompressed;
                return;
            }

            imp.textureType = TextureImporterType.Sprite;
            imp.spriteImportMode = SpriteImportMode.Single;
            imp.spritePixelsPerUnit = Ppu;
            imp.filterMode = kelompok == "UI" || kelompok == "Latar" ? FilterMode.Bilinear : FilterMode.Trilinear;
            imp.wrapMode = TextureWrapMode.Clamp;
            imp.mipmapEnabled = kelompok != "UI" && kelompok != "Latar";
            imp.mipMapBias = -0.4f;
            imp.mipMapsPreserveCoverage = imp.mipmapEnabled && kelompok != "Efek";
            imp.alphaTestReferenceValue = 0.35f;
            imp.anisoLevel = 4;
            imp.textureCompression = kelompok == "UI" ? TextureImporterCompression.Uncompressed : TextureImporterCompression.CompressedHQ;
            imp.npotScale = TextureImporterNPOTScale.None;
            imp.alphaIsTransparency = true;
            imp.maxTextureSize = 2048;

            var atur = new TextureImporterSettings();
            imp.ReadTextureSettings(atur);
            atur.spriteAlignment = (int)SpriteAlignment.Center;
            atur.spriteMeshType = SpriteMeshType.FullRect;
            atur.spriteGenerateFallbackPhysicsShape = false;
            atur.spriteBorder = kelompok == "UI" ? Batas(nama) : Vector4.zero;
            imp.SetTextureSettings(atur);
        }

        private static Vector4 Batas(string nama)
        {
            switch (nama)
            {
                case "PanelTipis": return Vector4.one * 30;
                case "BilahBingkai": return new Vector4(23, 20, 23, 20);
                case "BilahIsi": return new Vector4(15, 0, 15, 0);
                case "TombolKunci": return new Vector4(16, 18, 16, 16);
                case "Slot":
                case "Rune":
                case "RunePakai": return Vector4.one * 40;
                case "Pita": return Vector4.zero;
            }

            return nama.StartsWith("Panel") ? Vector4.one * 66 : nama.StartsWith("Tombol") ? new Vector4(64, 62, 64, 62) : Vector4.zero;
        }
    }
}
