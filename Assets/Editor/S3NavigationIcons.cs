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
        Sprite sprite = name == "lib" ? LibraryIcon() : HomeIcon();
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
        var rounded = RoundedBackground();
        if (!rounded) return;
        bool changed = image.sprite != rounded || image.preserveAspect || image.type != Image.Type.Sliced || image.color != Color.white;
        if (changed)
        {
            Undo.RecordObject(image, "Set S3 navigation icon");
            image.sprite = rounded;
            image.type = Image.Type.Sliced;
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
    static Sprite RoundedBackground()
    {
        const string path = "Assets/S3RoundedButton.png";
        var sprite = AssetDatabase.LoadAssetAtPath<Sprite>(path);
        if (sprite) return sprite;
        const int size = 64;
        const float radius = 12f;
        var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        for (int y = 0; y < size; y++)
        for (int x = 0; x < size; x++)
        {
            float dx = Mathf.Max(Mathf.Abs(x + .5f - size / 2f) - (size / 2f - radius), 0);
            float dy = Mathf.Max(Mathf.Abs(y + .5f - size / 2f) - (size / 2f - radius), 0);
            float alpha = Mathf.Clamp01(radius + .5f - Mathf.Sqrt(dx * dx + dy * dy));
            tex.SetPixel(x, y, new Color(1, 1, 1, alpha));
        }
        tex.Apply();
        File.WriteAllBytes(path, tex.EncodeToPNG());
        Object.DestroyImmediate(tex);
        AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceSynchronousImport);
        var importer = AssetImporter.GetAtPath(path) as TextureImporter;
        if (!importer) return null;
        importer.textureType = TextureImporterType.Sprite;
        importer.spriteImportMode = SpriteImportMode.Single;
        importer.spritePixelsPerUnit = 150;
        importer.spriteBorder = new Vector4(13,13,13,13);
        importer.mipmapEnabled = false;
        importer.alphaIsTransparency = true;
        importer.textureCompression = TextureImporterCompression.Uncompressed;
        var settings = new TextureImporterSettings();
        importer.ReadTextureSettings(settings);
        settings.spriteMeshType = SpriteMeshType.FullRect;
        importer.SetTextureSettings(settings);
        importer.SaveAndReimport();
        return AssetDatabase.LoadAssetAtPath<Sprite>(path);
    }
    static Sprite LibraryIcon()
    {
        const string path = "Assets/S3LibraryLines.png";
        var existing = AssetDatabase.LoadAssetAtPath<Sprite>(path);
        if (existing) return existing;
        var tex = new Texture2D(64,64,TextureFormat.RGBA32,false);
        for (int y=0;y<64;y++)
        for (int x=0;x<64;x++)
        {
            bool line = x>=15 && ((x<49 && y>=37 && y<41) || (x<37 && y>=22 && y<26));
            tex.SetPixel(x,y,new Color(0,0,0,line?1:0));
        }
        tex.Apply();
        File.WriteAllBytes(path,tex.EncodeToPNG());
        Object.DestroyImmediate(tex);
        AssetDatabase.ImportAsset(path,ImportAssetOptions.ForceSynchronousImport);
        var importer = AssetImporter.GetAtPath(path) as TextureImporter;
        if (!importer) return null;
        importer.textureType = TextureImporterType.Sprite;
        importer.spriteImportMode = SpriteImportMode.Single;
        importer.mipmapEnabled = false;
        importer.alphaIsTransparency = true;
        importer.textureCompression = TextureImporterCompression.Uncompressed;
        importer.SaveAndReimport();
        return AssetDatabase.LoadAssetAtPath<Sprite>(path);
    }
    static Sprite HomeIcon()
    {
        const string path = "Assets/S3HomeOutline.png";
        var existing = AssetDatabase.LoadAssetAtPath<Sprite>(path);
        if (existing) return existing;
        var tex = new Texture2D(64,64,TextureFormat.RGBA32,false);
        Vector2[] points = {new Vector2(11,34),new Vector2(32,51),new Vector2(53,34),
            new Vector2(47,34),new Vector2(47,14),new Vector2(37,14),new Vector2(37,28),
            new Vector2(27,28),new Vector2(27,14),new Vector2(17,14),new Vector2(17,34)};
        for(int y=0;y<64;y++)
        for(int x=0;x<64;x++)
        {
            var p = new Vector2(x+.5f,y+.5f);
            float d = 100;
            for(int i=0;i<points.Length-1;i++)
            {
                var a=points[i]; var v=points[i+1]-a;
                d=Mathf.Min(d,Vector2.Distance(p,a+v*Mathf.Clamp01(Vector2.Dot(p-a,v)/v.sqrMagnitude)));
            }
            tex.SetPixel(x,y,new Color(0,0,0,Mathf.Clamp01(2.5f-d)));
        }
        tex.Apply();
        File.WriteAllBytes(path,tex.EncodeToPNG());
        Object.DestroyImmediate(tex);
        AssetDatabase.ImportAsset(path,ImportAssetOptions.ForceSynchronousImport);
        var importer=AssetImporter.GetAtPath(path) as TextureImporter;
        if(!importer) return null;
        importer.textureType=TextureImporterType.Sprite;
        importer.spriteImportMode=SpriteImportMode.Single;
        importer.mipmapEnabled=false;
        importer.alphaIsTransparency=true;
        importer.textureCompression=TextureImporterCompression.Uncompressed;
        importer.SaveAndReimport();
        return AssetDatabase.LoadAssetAtPath<Sprite>(path);
    }
}
