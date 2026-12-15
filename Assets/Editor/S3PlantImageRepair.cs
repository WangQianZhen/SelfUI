using UnityEditor;
using UnityEngine;
using UnityEngine.UI;
using UnityEditor.SceneManagement;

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
        EditorSceneManager.sceneOpened += (scene, mode) => { if (scene.path == "Assets/Scenes/S3.unity") EditorApplication.delayCall += Repair; };
    }

    public override uint GetVersion() => 2;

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
            if (sprite)
            {
                BindOpenScene(path, sprite);
                Debug.Log("S3 sprite ready: " + path);
            }
            else Debug.LogError("S3 sprite import failed: " + path + ". Check the original PNG and Git LFS.");
        }
    }
    static void BindOpenScene(string path, Sprite sprite)
    {
        var scene = UnityEngine.SceneManagement.SceneManager.GetSceneByPath("Assets/Scenes/S3.unity");
        if (!scene.IsValid() || !scene.isLoaded) return;
        int index = path == Paths[0] ? 2 : 3;
        foreach (var root in scene.GetRootGameObjects())
        {
            foreach (var controller in root.GetComponentsInChildren<PlantInfoController>(true))
            {
                if (controller.pages == null || controller.pages.Length <= index || !controller.pages[index]) continue;
                var child = controller.pages[index].transform.Find("Image");
                if (!child || !child.TryGetComponent<Image>(out var image)) continue;
                var rect = image.rectTransform;
                bool changed = image.sprite != sprite || !image.enabled || !image.preserveAspect ||
                    rect.anchorMin != new Vector2(.5f,.64f) || rect.anchorMax != new Vector2(.5f,.64f) ||
                    rect.sizeDelta != new Vector2(368,368) || rect.anchoredPosition != Vector2.zero;
                if (changed)
                {
                    Undo.RecordObjects(new UnityEngine.Object[] {image, rect}, "Repair S3 plant image");
                    image.sprite = sprite;
                    image.enabled = true;
                    image.preserveAspect = true;
                    rect.anchorMin = rect.anchorMax = new Vector2(.5f,.64f);
                    rect.anchoredPosition = Vector2.zero;
                    rect.sizeDelta = new Vector2(368,368);
                    EditorUtility.SetDirty(image);
                    EditorUtility.SetDirty(rect);
                    EditorSceneManager.MarkSceneDirty(scene);
                }
                if (controller.pictures != null && controller.pictures.Length > index && controller.pictures[index] != sprite)
                {
                    Undo.RecordObject(controller, "Repair S3 sprite reference");
                    controller.pictures[index] = sprite;
                    EditorUtility.SetDirty(controller);
                    EditorSceneManager.MarkSceneDirty(scene);
                }
            }
        }
    }
}
