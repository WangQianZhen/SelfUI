using UnityEditor;
using UnityEngine;

[InitializeOnLoad]
public sealed class S3PlantImageRepair : AssetPostprocessor
{
    static readonly string[] Paths = {
        "Assets/Plant/plant_03.png",
        "Assets/Plant/plant_04.png"
    };

    static S3PlantImageRepair()
    {
        EditorApplication.delayCall += Repair;
    }

    public override uint GetVersion() => 1;

    void OnPreprocessTexture()
    {
        if (System.Array.IndexOf(Paths, assetPath) < 0) return;
        if (assetImporter is TextureImporter importer) Configure(importer);
    }

    static void Configure(TextureImporter importer)
    {
        importer.textureType = TextureImporterType.Sprite;
        importer.spriteImportMode = SpriteImportMode.Single;
        importer.mipmapEnabled = false;
        importer.npotScale = TextureImporterNPOTScale.None;
        var settings = new TextureImporterSettings();
        importer.ReadTextureSettings(settings);
        settings.spriteMeshType = SpriteMeshType.FullRect;
        importer.SetTextureSettings(settings);
    }

    [MenuItem("Tools/AR Plant/Repair S3 Plant 03 and 04")]
    static void Repair()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode) return;
        foreach (var path in Paths)
        {
            var importer = AssetImporter.GetAtPath(path) as TextureImporter;
            if (!importer)
            {
                Debug.LogError("S3 image file missing: " + path);
                continue;
            }
            if (importer.textureType != TextureImporterType.Sprite ||
                importer.spriteImportMode != SpriteImportMode.Single ||
                !AssetDatabase.LoadAssetAtPath<Sprite>(path))
            {
                Configure(importer);
                importer.SaveAndReimport();
            }
            var sprite = AssetDatabase.LoadAssetAtPath<Sprite>(path);
            if (sprite) Debug.Log("S3 sprite ready: " + path);
            else Debug.LogError("S3 sprite import failed: " + path + ". Check the original PNG and Git LFS.");
        }
    }
}
