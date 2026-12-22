#if UNITY_EDITOR
using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// Uses existing user-provided artwork under Assets/**/img.
/// Applies images to S1 Home_btn and Lib_btn_up without changing their Button OnClick events.
/// </summary>
[InitializeOnLoad]
public static class S1IconImageInstaller
{
    private const string ScenePath = "Assets/Scenes/S1.unity";
    private const string HomeButton = "Home_btn";
    private const string LibraryButton = "Lib_btn_up";

    static S1IconImageInstaller()
    {
        EditorSceneManager.sceneOpened += (_, __) => EditorApplication.delayCall += AutoApplyWhenReady;
        EditorApplication.delayCall += AutoApplyWhenReady;
    }

    [MenuItem("Tools/S1/Apply Home & Library Images")]
    public static void ApplyFromMenu()
    {
        ApplyIcons(true);
    }

    private static void AutoApplyWhenReady()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode || EditorApplication.isCompiling)
            return;

        ApplyIcons(false);
    }

    private static void ApplyIcons(bool verbose)
    {
        // PJH/S4 is now the canonical top navigation. Never override its icon.
        if (GameObject.Find("PJH_S4_Header_Overlay") != null)
            return;

        Scene active = SceneManager.GetActiveScene();
        if (!active.IsValid() || active.path != ScenePath)
        {
            if (verbose)
                Debug.LogWarning("Open Assets/Scenes/S1.unity before applying the icons.");
            return;
        }

        string homePath = FindImageAsset("home_icon_fixed", "house", "home");
        string libraryPath = FindImageAsset("lib", "library");

        if (string.IsNullOrEmpty(homePath) || string.IsNullOrEmpty(libraryPath))
        {
            if (verbose)
                Debug.LogWarning("S1: Expected two images in Assets/img (house/home and lib/library). "
                    + "If PSD cannot be imported as Sprite, export the two images to transparent PNG.");
            return;
        }

        Sprite home = LoadSprite(homePath);
        Sprite lib = LoadSprite(libraryPath);
        if (home == null || lib == null)
        {
            if (verbose)
                Debug.LogWarning("S1: Could not load both images as Sprites. "
                    + "Set Texture Type to Sprite (2D and UI), or export PSD files to PNG.");
            return;
        }

        bool changed = false;
        changed |= SetButtonIcon(HomeButton, "S1_HomeArtwork", home);
        changed |= SetButtonIcon(LibraryButton, "S1_LibraryArtwork", lib);

        if (changed)
        {
            EditorSceneManager.MarkSceneDirty(active);
            Debug.Log("S1: Home and Library images applied. Press Ctrl+S to save the scene.");
        }
        else if (verbose)
        {
            Debug.Log("S1: Home and Library images are already in place.");
        }
    }

    private static string FindImageAsset(params string[] names)
    {
        foreach (string path in AssetDatabase.GetAllAssetPaths())
        {
            if (!path.StartsWith("Assets/", StringComparison.OrdinalIgnoreCase))
                continue;

            string normalized = path.Replace('\\', '/');
            if (normalized.IndexOf("/img/", StringComparison.OrdinalIgnoreCase) < 0)
                continue;

            string extension = Path.GetExtension(normalized).ToLowerInvariant();
            if (extension != ".png" && extension != ".psd" && extension != ".jpg"
                && extension != ".jpeg" && extension != ".tga")
                continue;

            string fileName = Path.GetFileNameWithoutExtension(normalized);
            if (names.Any(n => string.Equals(fileName, n, StringComparison.OrdinalIgnoreCase)))
                return path;
        }
        return null;
    }

    private static Sprite LoadSprite(string path)
    {
        Sprite result = AssetDatabase.LoadAssetAtPath<Sprite>(path);
        if (result != null) return result;

        // Imported Photoshop assets may contain their Sprite as a sub-asset.
        result = AssetDatabase.LoadAllAssetsAtPath(path).OfType<Sprite>().FirstOrDefault();
        if (result != null) return result;

        // PNG/JPG/TGA commonly use TextureImporter.
        TextureImporter texture = AssetImporter.GetAtPath(path) as TextureImporter;
        if (texture != null && texture.textureType != TextureImporterType.Sprite)
        {
            texture.textureType = TextureImporterType.Sprite;
            texture.spriteImportMode = SpriteImportMode.Single;
            texture.SaveAndReimport();
            return AssetDatabase.LoadAssetAtPath<Sprite>(path);
        }
        return null;
    }

    private static bool SetButtonIcon(string buttonName, string iconName, Sprite sprite)
    {
        GameObject buttonObject = GameObject.Find(buttonName);
        if (buttonObject == null)
        {
            Debug.LogWarning("S1: Missing button " + buttonName);
            return false;
        }

        // S4-style text navigation is intentional. Do not hide Home/Lib labels
        // or reapply the old image icons when S1 is opened in Unity.
        if (buttonObject.transform.Find("Header_Home_TMP") != null
            || buttonObject.transform.Find("Header_Lib_TMP") != null)
            return false;

        Button button = buttonObject.GetComponent<Button>();
        if (button == null)
        {
            Debug.LogWarning("S1: " + buttonName + " does not have a Button component.");
            return false;
        }

        Transform root = buttonObject.transform;
        Transform existingIcon = root.Find(iconName);
        Image picture;
        bool changed = false;

        if (existingIcon == null)
        {
            GameObject imageObject = new GameObject(iconName,
                typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            Undo.RegisterCreatedObjectUndo(imageObject, "Add S1 icon image");
            imageObject.transform.SetParent(root, false);
            existingIcon = imageObject.transform;
            changed = true;
        }

        picture = existingIcon.GetComponent<Image>();
        if (picture == null)
            picture = Undo.AddComponent<Image>(existingIcon.gameObject);

        RectTransform rt = picture.rectTransform;
        if (picture.sprite != sprite || rt.sizeDelta != new Vector2(36, 36))
            changed = true;

        Undo.RecordObject(picture, "Apply S1 artwork");
        Undo.RecordObject(rt, "Position S1 artwork");
        picture.sprite = sprite;
        picture.color = Color.white;
        picture.preserveAspect = true;
        picture.raycastTarget = false;
        rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = Vector2.zero;
        rt.sizeDelta = new Vector2(36, 36);
        rt.localScale = Vector3.one;
        rt.localRotation = Quaternion.identity;

        // Hide legacy placeholder labels and previously generated geometric icons.
        foreach (Transform child in root)
        {
            if (child == existingIcon) continue;

            bool isPlaceholderLabel = child.GetComponent<TMP_Text>() != null;
            bool isOldGeometricShape = child.name == "RoofLeft"
                || child.name == "RoofRight"
                || child.name == "HouseBody"
                || child.name == "HouseDoor"
                || child.name == "BookLeft"
                || child.name == "BookRight"
                || child.name == "PageLeft"
                || child.name == "PageRight"
                || child.name == "BookSpine"
                || child.name == "HomeIcon"
                || child.name == "LibraryIcon";

            if ((isPlaceholderLabel || isOldGeometricShape) && child.gameObject.activeSelf)
            {
                Undo.RecordObject(child.gameObject, "Hide legacy S1 icon");
                child.gameObject.SetActive(false);
                changed = true;
            }
        }

        // Existing image remains in front, above the old placeholder children.
        existingIcon.SetAsLastSibling();
        EditorUtility.SetDirty(picture);
        return changed;
    }
}

/// <summary>Refresh icons after images are first copied into Assets/img.</summary>
public class S1IconImagePostprocessor : AssetPostprocessor
{
    private static void OnPostprocessAllAssets(string[] importedAssets,
        string[] deletedAssets, string[] movedAssets, string[] movedFromAssetPaths)
    {
        if (importedAssets.Any(p => p.IndexOf("/img/", StringComparison.OrdinalIgnoreCase) >= 0)
            || movedAssets.Any(p => p.IndexOf("/img/", StringComparison.OrdinalIgnoreCase) >= 0))
        {
            EditorApplication.delayCall += () =>
            {
                if (SceneManager.GetActiveScene().path == "Assets/Scenes/S1.unity")
                    S1IconImageInstaller.ApplyFromMenu();
            };
        }
    }
}
#endif
