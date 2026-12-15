using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

[InitializeOnLoad]
public static class S3NavigationIcons
{
    const string ScenePath = "Assets/Scenes/S3.unity";
    static S3NavigationIcons()
    {
        EditorApplication.delayCall += Apply;
        EditorSceneManager.sceneOpened += (scene, mode) => {
            if (scene.path == ScenePath) EditorApplication.delayCall += Apply;
        };
    }

    [MenuItem("Tools/AR Plant/Apply S3 Navigation Icons")]
    static void Apply()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode) return;
        var scene = UnityEngine.SceneManagement.SceneManager.GetSceneByPath(ScenePath);
        if (!scene.IsValid() || !scene.isLoaded) return;
        var buttons = scene.GetRootGameObjects().SelectMany(r => r.GetComponentsInChildren<Button>(true)).ToArray();
        Bind(buttons.FirstOrDefault(b => b.name == "Home_btn"), "house");
        Bind(buttons.FirstOrDefault(b => b.name == "Lib_btn"), "lib");
    }

    static void Bind(Button button, string name)
    {
        if (!button) return;
        var paths = AssetDatabase.GetAllAssetPaths().Where(p => p.StartsWith("Assets/") &&
            p.EndsWith(".png", System.StringComparison.OrdinalIgnoreCase) &&
            new[] {name, name + "(1)", name + " (1)", name + "_icon"}.Contains(Path.GetFileNameWithoutExtension(p).ToLowerInvariant())).ToArray();
        if (paths.Length != 1)
        {
            Debug.LogWarning("S3 navigation: expected one PNG for " + name + ", found " + paths.Length);
            return;
        }
        var importer = AssetImporter.GetAtPath(paths[0]) as TextureImporter;
        if (!importer) return;
        if (importer.textureType != TextureImporterType.Sprite || importer.spriteImportMode != SpriteImportMode.Single)
        {
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.SaveAndReimport();
        }
        var sprite = AssetDatabase.LoadAssetAtPath<Sprite>(paths[0]);
        var image = button.GetComponent<Image>();
        if (!sprite || !image) return;
        bool changed = image.sprite != sprite || !image.preserveAspect || image.type != Image.Type.Simple || image.color != Color.white;
        if (changed)
        {
            Undo.RecordObject(image, "Set S3 navigation icon");
            image.sprite = sprite;
            image.type = Image.Type.Simple;
            image.preserveAspect = true;
            image.color = Color.white;
            EditorUtility.SetDirty(image);
        }
        foreach (var label in button.GetComponentsInChildren<TMP_Text>(true))
        {
            if (!label.enabled) continue;
            Undo.RecordObject(label, "Hide S3 navigation text");
            label.enabled = false;
            EditorUtility.SetDirty(label);
            changed = true;
        }
        if (changed) EditorSceneManager.MarkSceneDirty(button.gameObject.scene);
    }
}
