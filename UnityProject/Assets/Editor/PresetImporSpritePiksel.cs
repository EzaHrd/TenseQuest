using UnityEditor;
using UnityEngine;

namespace TenseQuest.EditorTools
{
    // Semua tekstur di folder seni proyek otomatis diimpor sebagai sprite piksel:
    // PPU 16, filter Point, tanpa kompresi, tanpa mipmap. Berlaku untuk aset baru maupun reimport.
    public class PresetImporSpritePiksel : AssetPostprocessor
    {
        public const int PixelsPerUnit = 16;

        // Folder yang diatur. Resources/Art berisi aset buatan generator prototype.
        private static readonly string[] FolderSeni =
        {
            "Assets/Art/",
            "Assets/Resources/Art/"
        };

        private static bool DiFolderSeni(string path)
        {
            // Tekstur tanah dunia 2,5D halus, bukan piksel: diatur PresetImporHD.
            if (path.StartsWith("Assets/Art/Tanah/", System.StringComparison.OrdinalIgnoreCase)) return false;
            if (path.StartsWith("Assets/Art/Bahan/", System.StringComparison.OrdinalIgnoreCase)) return false;
            if (path.StartsWith("Assets/Art/Kota/", System.StringComparison.OrdinalIgnoreCase)) return false;
            foreach (string f in FolderSeni)
            {
                if (path.StartsWith(f, System.StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }

            return false;
        }

        private void OnPreprocessTexture()
        {
            if (!DiFolderSeni(assetPath))
            {
                return;
            }

            var imp = (TextureImporter)assetImporter;
            imp.textureType = TextureImporterType.Sprite;
            if (imp.spriteImportMode == SpriteImportMode.None)
            {
                imp.spriteImportMode = SpriteImportMode.Single;
            }

            imp.spritePixelsPerUnit = PixelsPerUnit;
            imp.filterMode = FilterMode.Point;
            imp.mipmapEnabled = false;
            imp.textureCompression = TextureImporterCompression.Uncompressed;
            imp.npotScale = TextureImporterNPOTScale.None;
            imp.alphaIsTransparency = true;
            // isReadable sengaja tidak diubah: aset yang perlu dibaca skrip tetap bisa diatur manual.
        }
    }
}
