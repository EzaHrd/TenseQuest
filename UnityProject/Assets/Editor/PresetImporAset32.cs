using System.IO;
using UnityEditor;
using UnityEngine;

namespace TenseQuest.EditorTools
{
    // Aturan impor tunggal untuk semua gambar game: 32 piksel per tile, filter Point, tanpa kompresi, tanpa mipmap.
    // Titik tumpu: benda berdiri di kaki (bawah tengah), lainnya di tengah. Panel UI diberi batas 9-slice.
    public class PresetImporAset32 : AssetPostprocessor
    {
        public const int PixelsPerUnit = 32;
        public const string Folder = "Assets/Resources/Art32/";

        private void OnPreprocessTexture()
        {
            if (!assetPath.StartsWith(Folder, System.StringComparison.OrdinalIgnoreCase))
            {
                return;
            }

            string[] bagian = assetPath.Substring(Folder.Length).Split('/');
            string kelompok = bagian[0];
            string nama = Path.GetFileNameWithoutExtension(assetPath);

            var imp = (TextureImporter)assetImporter;
            imp.textureType = TextureImporterType.Sprite;
            imp.spriteImportMode = SpriteImportMode.Single;
            imp.spritePixelsPerUnit = PixelsPerUnit;
            imp.filterMode = FilterMode.Point;
            imp.wrapMode = TextureWrapMode.Clamp;
            imp.mipmapEnabled = false;
            imp.textureCompression = TextureImporterCompression.Uncompressed;
            imp.npotScale = TextureImporterNPOTScale.None;
            imp.alphaIsTransparency = true;
            imp.maxTextureSize = 2048;

            var atur = new TextureImporterSettings();
            imp.ReadTextureSettings(atur);
            bool berdiri = kelompok == "Tokoh" || kelompok == "Boss" || kelompok == "Bangunan" || kelompok == "Prop" || kelompok == "Hewan" || kelompok == "Kostum";
            atur.spriteAlignment = (int)(berdiri ? SpriteAlignment.BottomCenter : SpriteAlignment.Center);
            if (nama.StartsWith("Jarum"))
            {
                atur.spriteAlignment = (int)SpriteAlignment.BottomCenter;
            }

            atur.spriteMeshType = SpriteMeshType.FullRect;
            atur.spriteGenerateFallbackPhysicsShape = false;
            atur.spriteBorder = kelompok == "UI" ? Batas(nama) : Vector4.zero;
            imp.SetTextureSettings(atur);
        }

        private static Vector4 Batas(string nama)
        {
            if (nama == "PanelTipis" || nama == "TombolKunci" || nama == "BilahBingkai")
            {
                return Vector4.one * 4;
            }

            if (nama.StartsWith("Panel"))
            {
                return Vector4.one * 13;
            }

            return nama.StartsWith("Tombol") || nama.StartsWith("Rune") || nama == "Slot" ? new Vector4(5, 6, 5, 5) : Vector4.zero;
        }
    }
}
