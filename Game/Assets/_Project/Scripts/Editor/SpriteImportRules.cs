using UnityEditor;
using UnityEngine;

// Only applies to first import, so manual tweaks in the Inspector survive reimports.
public class SpriteImportRules : AssetPostprocessor
{
    const string ArtRoot = "Assets/_Project/Art/";
    const string CharacterRoot = "Assets/_Project/Art/Characters/Sprites/";

    // Every character frame is a 256 px canvas with feet 16 px above the bottom (asset_final/README.md).
    static readonly Vector2 FeetPivot = new Vector2(0.5f, 0.0625f);

    void OnPreprocessTexture()
    {
        if (!assetPath.StartsWith(ArtRoot) || !assetImporter.importSettingsMissing)
            return;

        var importer = (TextureImporter)assetImporter;
        importer.textureType = TextureImporterType.Sprite;
        importer.spriteImportMode = SpriteImportMode.Single;
        importer.mipmapEnabled = false;
        importer.alphaIsTransparency = true;

        if (assetPath.StartsWith(CharacterRoot))
        {
            var settings = new TextureImporterSettings();
            importer.ReadTextureSettings(settings);
            settings.spriteAlignment = (int)SpriteAlignment.Custom;
            settings.spritePivot = FeetPivot;
            importer.SetTextureSettings(settings);
        }
    }
}
