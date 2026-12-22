#if UNITY_EDITOR
using TMPro;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// Builds the S2 scanning overlay in the actual Unity Editor (rather than writing invalid scene YAML).
/// Safe to reopen: does nothing if S2_Scan_UI already exists.
/// </summary>
[InitializeOnLoad]
public static class S2ScanSceneBuilder
{
    private const string ScenePath = "Assets/Scenes/S2.unity";
    private const string RootName = "S2_Scan_UI";
    private static readonly Color Olive = FromHex("#506736");
    private static readonly Color Moss = FromHex("#91A263");
    private static readonly Color Platinum = FromHex("#E1E7E6");
    private static readonly Color Coconut = FromHex("#9B5E37");

    static S2ScanSceneBuilder()
    {
        EditorSceneManager.sceneOpened += (_, __) => EditorApplication.delayCall += BuildIfNeeded;
        EditorApplication.delayCall += BuildIfNeeded;
    }

    [MenuItem("Tools/S2/Build Scan UI")]
    public static void BuildFromMenu() => BuildIfNeeded();

    private static void BuildIfNeeded()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode || EditorApplication.isCompiling)
            return;
        Scene scene = SceneManager.GetActiveScene();
        if (!scene.IsValid() || scene.path != ScenePath) return;
        foreach (GameObject go in scene.GetRootGameObjects())
            if (go.name == RootName) return;

        GameObject ui = new GameObject(RootName, typeof(RectTransform),
            typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster), typeof(S2ScanUI));
        ui.layer = 5;
        Canvas canvas = ui.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 20;
        CanvasScaler scaler = ui.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(440, 957);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        scaler.matchWidthOrHeight = 0.5f;
        RectTransform root = ui.GetComponent<RectTransform>();

        // AR camera feed remains visible. No opaque full-screen panel.
        Image header = AddImage(root, "S2_Header", Olive,
            new Vector2(0, 1), new Vector2(1, 1), new Vector2(0, 0),
            new Vector2(0, 82), new Vector2(0.5f, 1));

        TMP_Text title = AddText(header.rectTransform, "S2_Header_Title", "SCAN", 25,
            Color.white, new Vector2(0.5f, 0.5f), new Vector2(0, 0), new Vector2(160, 50));

        Image home = AddImage(header.rectTransform, "S2_Home_Button", Color.white,
            new Vector2(0, 0.5f), new Vector2(0, 0.5f), new Vector2(48, 0),
            new Vector2(58, 48));
        Sprite homeSprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/img/home_icon_fixed.png");
        Image homePicture = AddImage(home.rectTransform, "Home_Artwork", Color.white,
            Mid, Mid, Vector2.zero, new Vector2(29, 29));
        homePicture.sprite = homeSprite;
        homePicture.preserveAspect = true;
        homePicture.raycastTarget = false;
        if (homeSprite == null)
        {
            TMP_Text fallback = AddText(home.rectTransform, "Home_Fallback", "HOME", 13, Olive,
                Mid, Vector2.zero, new Vector2(50, 30));
        }

        Image library = AddImage(header.rectTransform, "S2_Library_Button", Color.white,
            new Vector2(1, 0.5f), new Vector2(1, 0.5f), new Vector2(-48, 0),
            new Vector2(58, 48));
        for (int i = 0; i < 3; i++)
            AddImage(library.rectTransform, "Menu_Line_" + i, new Color(0.07f, 0.07f, 0.07f),
                Mid, Mid, new Vector2(0, 7 - i * 7), new Vector2(21, 2)).raycastTarget = false;

        Button homeButton = home.gameObject.AddComponent<Button>();
        homeButton.targetGraphic = home;
        Button libraryButton = library.gameObject.AddComponent<Button>();
        libraryButton.targetGraphic = library;

        S2ScanUI control = ui.GetComponent<S2ScanUI>();
        UnityEventTools.AddPersistentListener(homeButton.onClick, new UnityAction(control.GoHome));
        UnityEventTools.AddPersistentListener(libraryButton.onClick, new UnityAction(control.GoLibrary));

        // Focus guide: four L-shaped brackets, transparent center, no interference with camera view.
        RectTransform frame = AddRect(root, "S2_Scan_Frame", Mid, Mid,
            new Vector2(0, 32), new Vector2(340, 382));
        AddCorner(frame, "TopLeft", -1, 1);
        AddCorner(frame, "TopRight", 1, 1);
        AddCorner(frame, "BottomLeft", -1, -1);
        AddCorner(frame, "BottomRight", 1, -1);

        AddText(root, "S2_Instruction", "ALIGN THE PLANT CARD INSIDE THE FRAME", 19,
            Platinum, new Vector2(0.5f, 0.5f), new Vector2(0, -187),
            new Vector2(370, 60));

        Image statusBg = AddImage(root, "S2_Status_BG", new Color(0.13f, 0.19f, 0.11f, 0.8f),
            new Vector2(0, 0), new Vector2(1, 0),
            new Vector2(0, 65), new Vector2(0, 86), new Vector2(0.5f, 0));
        TMP_Text status = AddText(statusBg.rectTransform, "S2_Status",
            "POINT CAMERA AT A PLANT CARD", 18, Platinum, Mid, Vector2.zero,
            new Vector2(390, 58));
        control.SetStatusLabel(status);

        // Built-in Input System UI only. No legacy StandaloneInputModule.
        if (Object.FindFirstObjectByType<EventSystem>() == null)
            new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        Debug.Log("S2 Scan UI created. Next install Vuforia + set up ARCamera and five Image Targets.");
    }

    private static Vector2 Mid => new Vector2(0.5f, 0.5f);

    private static RectTransform AddRect(Transform parent, string name,
        Vector2 min, Vector2 max, Vector2 position, Vector2 size,
        Vector2? pivot = null)
    {
        GameObject item = new GameObject(name, typeof(RectTransform));
        item.layer = 5;
        item.transform.SetParent(parent, false);
        RectTransform rt = item.GetComponent<RectTransform>();
        rt.anchorMin = min;
        rt.anchorMax = max;
        rt.pivot = pivot ?? Mid;
        rt.anchoredPosition = position;
        rt.sizeDelta = size;
        return rt;
    }

    private static Image AddImage(Transform parent, string name, Color color,
        Vector2 min, Vector2 max, Vector2 position, Vector2 size,
        Vector2? pivot = null)
    {
        RectTransform rt = AddRect(parent, name, min, max, position, size, pivot);
        rt.gameObject.AddComponent<CanvasRenderer>();
        Image img = rt.gameObject.AddComponent<Image>();
        img.color = color;
        Sprite rounded = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/UISprite.psd");
        if (rounded != null) img.sprite = rounded;
        return img;
    }

    private static TMP_Text AddText(Transform parent, string name, string value, int fontSize,
        Color color, Vector2 anchor, Vector2 position, Vector2 size)
    {
        RectTransform rt = AddRect(parent, name, anchor, anchor, position, size);
        TextMeshProUGUI label = rt.gameObject.AddComponent<TextMeshProUGUI>();
        label.text = value;
        label.fontSize = fontSize;
        label.fontStyle = FontStyles.Bold;
        label.alignment = TextAlignmentOptions.Center;
        label.color = color;
        label.enableWordWrapping = true;
        label.raycastTarget = false;
        return label;
    }

    private static void AddCorner(Transform frame, string name, int horizontal, int vertical)
    {
        Color line = Moss;
        float x = horizontal * 146f;
        float y = vertical * 167f;
        AddImage(frame, name + "_H", line, Mid, Mid,
            new Vector2(x + horizontal * -13, y), new Vector2(33, 5)).raycastTarget = false;
        AddImage(frame, name + "_V", line, Mid, Mid,
            new Vector2(x, y + vertical * -13), new Vector2(5, 33)).raycastTarget = false;
    }

    private static Color FromHex(string hex)
    {
        ColorUtility.TryParseHtmlString(hex, out Color c);
        return c;
    }
}
#endif
