using UnityEditor;
using UnityEngine;

namespace StrandBerry
{
    /// <summary>Import options for the pictures of the game.</summary>
    sealed class ImportRules : AssetPostprocessor
    {
        /// <summary>A higher number makes Unity import the pictures again after a change here.</summary>
        public override uint GetVersion() { return 1; }

        void OnPreprocessTexture()
        {
            bool icon = assetPath.StartsWith("Assets/StrandBerry/Icons/");
            if (!icon && !assetPath.StartsWith("Assets/StrandBerry/Resources/")) return;
            var t = (TextureImporter)assetImporter;
            t.npotScale = TextureImporterNPOTScale.None;
            // Fruits are drawn in many sizes, from 50 to 208 units, so they need smaller copies to stay smooth.
            t.mipmapEnabled = !icon && !assetPath.Contains("/island_");
            t.alphaIsTransparency = true;
            t.wrapMode = TextureWrapMode.Clamp;
            t.filterMode = FilterMode.Trilinear;
            t.textureCompression = icon ? TextureImporterCompression.Uncompressed : TextureImporterCompression.CompressedHQ;
        }
    }
}
