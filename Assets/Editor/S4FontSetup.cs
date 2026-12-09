using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using TMPro;
using System.IO;
using System.Linq;

public static class S4FontSetup
{
    [MenuItem("Tools/S4/Apply Huninn Font")]
    public static void Apply()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode) { EditorUtility.DisplayDialog("S4", "請先停止 Play。", "OK"); return; }
        var fontPath = AssetDatabase.FindAssets("t:Font").Select(AssetDatabase.GUIDToAssetPath)
            .FirstOrDefault(p => Path.GetFileName(p).ToLowerInvariant().Contains("openhuninn"));
        if (fontPath == null)
        {
            var source = EditorUtility.OpenFilePanel("選擇粉圓體 TTF", "", "ttf");
            if (string.IsNullOrEmpty(source)) return;
            fontPath = "Assets/S4Fonts/jf-openhuninn.ttf";
            Directory.CreateDirectory("Assets/S4Fonts");
            File.Copy(source, fontPath, true);
            AssetDatabase.Refresh();
        }
        var font = AssetDatabase.LoadAssetAtPath<Font>(fontPath);
        if (!font) { Debug.LogError("S4: font import failed"); return; }
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        const string assetPath = "Assets/S4Fonts/Huninn SDF.asset";
        Directory.CreateDirectory("Assets/S4Fonts");
        AssetDatabase.Refresh();
        var tmp = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(assetPath);
        if (!tmp)
        {
            tmp = TMP_FontAsset.CreateFontAsset(font);
            if (!tmp) { Debug.LogError("S4: TMP font creation failed"); return; }
            tmp.name = "Huninn SDF";
            AssetDatabase.CreateAsset(tmp, assetPath);
            foreach (var texture in tmp.atlasTextures)
                if (texture && !AssetDatabase.Contains(texture)) AssetDatabase.AddObjectToAsset(texture, tmp);
            if (tmp.material && !AssetDatabase.Contains(tmp.material)) AssetDatabase.AddObjectToAsset(tmp.material, tmp);
        }
        tmp.atlasPopulationMode = AtlasPopulationMode.Dynamic;
        if (!tmp.TryAddCharacters("未收藏", out string missing)) { Debug.LogError("S4 missing: " + missing); return; }
        EditorUtility.SetDirty(tmp);
        foreach (var texture in tmp.atlasTextures) if (texture) EditorUtility.SetDirty(texture);
        AssetDatabase.SaveAssets();
        var scene = EditorSceneManager.OpenScene("Assets/Scenes/S4.unity");
        int count = 0;
        foreach (var root in scene.GetRootGameObjects())
        foreach (var tr in root.GetComponentsInChildren<Transform>(true))
        {
            if (tr.name != "Uncollected") continue;
            var old = tr.GetComponent<S4ChineseFont>();
            if (old) Undo.DestroyObjectImmediate(old);
            var label = tr.GetComponent<TextMeshProUGUI>();
            if (!label) label = Undo.AddComponent<TextMeshProUGUI>(tr.gameObject);
            Undo.RecordObject(label, "Apply S4 font");
            label.font = tmp;
            label.text = "未收藏";
            label.fontSize = 16;
            label.enableAutoSizing = false;
            label.alignment = TextAlignmentOptions.Center;
            label.color = Color.white;
            label.raycastTarget = false;
            EditorUtility.SetDirty(label);
            count++;
        }
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        AssetDatabase.SaveAssets();
        Debug.Log("S4: updated " + count + " labels.");
    }
}
