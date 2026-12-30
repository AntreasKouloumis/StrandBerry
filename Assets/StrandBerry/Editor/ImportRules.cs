using UnityEditor;
using UnityEngine;

namespace StrandBerry
{
    /// <summary>Import options for the pictures of the game.</summary>
    sealed class ImportRules : AssetPostprocessor
    {
        /// <summary>A higher number makes Unity import the pictures again after a change here.</summary>
        public override uint GetVersion() { return 5; }

        void OnPreprocessAudio()
        {
            if (!assetPath.StartsWith("Assets/StrandBerry/Resources/")) return;
            var a = (AudioImporter)assetImporter;
            a.forceToMono = true;
            var s = a.defaultSampleSettings;
            // The music stays packed in memory, so ten loops need little space in the APK and on the phone.
            s.loadType = AudioClipLoadType.CompressedInMemory; s.compressionFormat = AudioCompressionFormat.Vorbis; s.quality = .3f;
            a.defaultSampleSettings = s;
        }

        void OnPreprocessTexture()
        {
            bool icon = assetPath.StartsWith("Assets/StrandBerry/Icons/");
            if (!icon && !assetPath.StartsWith("Assets/StrandBerry/Resources/")) return;
            var t = (TextureImporter)assetImporter;
            // Unity compresses a picture with smaller copies only when its sides are powers of two, so fruits become 512 x 512.
            // Game.uss stretches them back to their own shape.
            bool fruit = assetPath.Contains("/fruit_"), small = fruit || assetPath.Contains("/icon_") || assetPath.EndsWith("/plank.png") || assetPath.EndsWith("/crown.png") || assetPath.EndsWith("/spot.png") || assetPath.EndsWith("/shade.png");
            t.npotScale = fruit ? TextureImporterNPOTScale.ToNearest : TextureImporterNPOTScale.None;
            // Fruits and icons are drawn in many sizes, from 30 to 208 units, so they need smaller copies to stay smooth.
            // Dishes, the raft and the island are always drawn near their full size.
            t.mipmapEnabled = !icon && small;
            t.alphaIsTransparency = true;
            t.wrapMode = TextureWrapMode.Clamp;
            t.filterMode = FilterMode.Trilinear;
            t.textureCompression = icon ? TextureImporterCompression.Uncompressed : TextureImporterCompression.CompressedHQ;
            // The flat island pictures stay as they are: they are small in the APK and compression would mark their edges.
            if (icon || assetPath.Contains("/island_") || assetPath.Contains("/icon_")) return;
            var android = t.GetPlatformTextureSettings("Android");
            android.overridden = true;
            android.format = TextureImporterFormat.ASTC_6x6;
            android.compressionQuality = 100;
            t.SetPlatformTextureSettings(android);
        }
    }
}
