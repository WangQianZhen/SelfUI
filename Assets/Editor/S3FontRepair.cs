using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using TMPro;

[InitializeOnLoad]
public static class S3FontRepair
{
    const string ScenePath = "Assets/Scenes/S3.unity";
    const string FontPath = "Assets/Resources/Fonts/jf-openhuninn-2.1.ttf";
    const string AssetPath = "Assets/Resources/Fonts/S3DynamicFont.asset";
    static S3FontRepair()
    {
        EditorApplication.delayCall += Apply;
        EditorSceneManager.sceneOpened += (scene, mode) => {
            if (scene.path == ScenePath) EditorApplication.delayCall += Apply;
        };
    }

    [MenuItem("Tools/AR Plant/Repair S3 Chinese Font")]
    static void Apply()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode) return;
        var scene = UnityEngine.SceneManagement.SceneManager.GetSceneByPath(ScenePath);
        if (!scene.IsValid() || !scene.isLoaded) return;
        var source = AssetDatabase.LoadAssetAtPath<Font>(FontPath);
        if (!source) { Debug.LogWarning("S3: missing jf-openhuninn font."); return; }
        var font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(AssetPath);
        if (!font)
        {
            font = TMP_FontAsset.CreateFontAsset(source, 90, 9,
                UnityEngine.TextCore.LowLevel.GlyphRenderMode.SDFAA, 1024, 1024,
                AtlasPopulationMode.Dynamic, true);
            if (!font) return;
            font.name = "S3DynamicFont";
            AssetDatabase.CreateAsset(font, AssetPath);
            if (font.material && !AssetDatabase.Contains(font.material))
                AssetDatabase.AddObjectToAsset(font.material, font);
            foreach (var atlas in font.atlasTextures)
                if (atlas && !AssetDatabase.Contains(atlas)) AssetDatabase.AddObjectToAsset(atlas, font);
        }
        bool changed = false;
        foreach (var root in scene.GetRootGameObjects())
        foreach (var label in root.GetComponentsInChildren<TMP_Text>(true))
        {
            if (label.font == font && label.fontSharedMaterial == font.material) continue;
            Undo.RecordObject(label, "Apply S3 Chinese font");
            label.font = font;
            label.fontSharedMaterial = font.material;
            EditorUtility.SetDirty(label);
            changed = true;
        }
        EditorUtility.SetDirty(font);
        AssetDatabase.SaveAssets();
        if (changed) EditorSceneManager.MarkSceneDirty(scene);
    }
}
