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
        var rect = button.GetComponent<RectTransform>();
        bool left = name == "house";
        var anchor = new Vector2(left ? 0 : 1, 1);
        var position = new Vector2(left ? 20 : -20, -20);
        bool layoutChanged = rect.anchorMin != anchor || rect.anchorMax != anchor || rect.pivot != anchor || rect.anchoredPosition != position || rect.sizeDelta != new Vector2(64,44);
        if (layoutChanged)
        {
            Undo.RecordObject(rect, "Resize S3 navigation button");
            rect.anchorMin = rect.anchorMax = rect.pivot = anchor;
            rect.anchoredPosition = position;
            rect.sizeDelta = new Vector2(64,44);
            EditorUtility.SetDirty(rect);
        }
        bool changed = image.sprite != null || image.preserveAspect || image.type != Image.Type.Simple || image.color != Color.white;
        if (changed)
        {
            Undo.RecordObject(image, "Set S3 navigation icon");
            image.sprite = null;
            image.type = Image.Type.Simple;
            image.preserveAspect = false;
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
        var child = button.transform.Find("S3 Icon");
        Image foreground;
        if (!child)
        {
            var go = new GameObject("S3 Icon", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            Undo.RegisterCreatedObjectUndo(go, "Create S3 icon");
            go.transform.SetParent(button.transform, false);
            foreground = go.GetComponent<Image>();
            changed = true;
        }
        else foreground = child.GetComponent<Image>();
        if (foreground)
        {
            var fr = foreground.rectTransform;
            if (foreground.sprite != sprite || !foreground.preserveAspect || foreground.raycastTarget || fr.anchorMin != Vector2.zero || fr.anchorMax != Vector2.one || fr.offsetMin != new Vector2(5,5) || fr.offsetMax != new Vector2(-5,-5))
            {
                Undo.RecordObjects(new UnityEngine.Object[] {foreground, fr}, "Set S3 foreground icon");
                foreground.sprite = sprite;
                foreground.preserveAspect = true;
                foreground.raycastTarget = false;
                fr.anchorMin = Vector2.zero;
                fr.anchorMax = Vector2.one;
                fr.offsetMin = new Vector2(5,5);
                fr.offsetMax = new Vector2(-5,-5);
                EditorUtility.SetDirty(foreground);
                EditorUtility.SetDirty(fr);
                changed = true;
            }
        }
        if (changed || layoutChanged) EditorSceneManager.MarkSceneDirty(button.gameObject.scene);
    }
}
