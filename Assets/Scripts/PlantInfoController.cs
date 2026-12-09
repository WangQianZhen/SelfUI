using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class PlantInfoController : MonoBehaviour
{
    public TMP_Text plantName, introduction;
    public Image plantImage;
    public Sprite[] pictures = new Sprite[5];
    public Texture2D[] textures = new Texture2D[5];
    private Sprite generatedSprite;
    private TMP_FontAsset fallbackFont;
    private TMP_Text pageLabel;
    public int CurrentPlantId { get; private set; } = 1;
    [Range(1,5)] public int previewId = 1;
    public static int SelectedPlantId { get; private set; }
    static readonly string[] Names = {"美人樹","合子草","土丁桂","水丁香","臺灣水龍"};
    static readonly string[] Descriptions = {
        "外觀特徵：落葉喬木，具有掌狀複葉及醒目的粉紅色花朵，樹幹常有刺。\n生長環境：喜溫暖、日照充足的環境，常作為景觀樹。",
        "外觀特徵：攀緣草本，具有卷鬚、心形至掌狀葉片及淡色小花。\n生長環境：常見於草叢、林緣及其他可攀附的環境。",
        "外觀特徵：低矮草本，莖多匍匐生長，葉片小，花呈淡藍至紫色。\n生長環境：常見於日照充足的草地及路旁。",
        "外觀特徵：莖直立或分枝，葉片狹長，開黃色小花，果實細長。\n生長環境：常見於濕地、水田及水岸。",
        "外觀特徵：水生或濕生草本，莖可沿水面伸展，具有綠葉及黃色花朵。\n生長環境：常見於池塘、溝渠及淺水濕地。"
    };
    public static void OpenPlant(int id)
    {
        if (id < 1 || id > 5) { Debug.LogWarning("Invalid plant ID: " + id); return; }
        SelectedPlantId = id;
        SceneManager.LoadScene("S3");
    }
    void Start()
    {
        if (UnityEngine.EventSystems.EventSystem.current == null)
        {
            var events = new GameObject("S3 EventSystem");
            events.AddComponent<UnityEngine.EventSystems.EventSystem>();
#if ENABLE_INPUT_SYSTEM
            var module = events.AddComponent<UnityEngine.InputSystem.UI.InputSystemUIInputModule>();
            module.AssignDefaultActions();
#else
            events.AddComponent<UnityEngine.EventSystems.StandaloneInputModule>();
#endif
        }
        try
        {
            var font = Font.CreateDynamicFontFromOSFont(new[]{"Microsoft JhengHei","Noto Sans CJK TC","Noto Sans CJK SC","Noto Sans TC","PingFang TC"}, 32);
            if (font != null && font.HasCharacter('植'))
            {
                fallbackFont = TMP_FontAsset.CreateFontAsset(font);
                foreach (var label in GetComponentsInChildren<TMP_Text>(true))
                    label.font = fallbackFont;
            }
        }
        catch (System.Exception ex) { Debug.LogWarning("S3 font fallback: " + ex.Message); }
        CreateNavigation();
        ShowPlant(SelectedPlantId == 0 ? previewId : SelectedPlantId);
    }
    void OnDestroy() { if (generatedSprite) Destroy(generatedSprite); }
    public void ShowPlant(int id)
    {
        if (id < 1 || id > 5) return;
        CurrentPlantId = id;
        SelectedPlantId = id;
        if (pageLabel) pageLabel.text = id + " / " + Names.Length;
        int i = id - 1;
        if (plantName) plantName.text = Names[i];
        if (introduction) introduction.text = Descriptions[i];
        if (plantImage)
        {
            if (generatedSprite) Destroy(generatedSprite);
            generatedSprite = null;
            var sprite = pictures != null && i < pictures.Length ? pictures[i] : null;
            if (!sprite && textures != null && i < textures.Length && textures[i])
            {
                var tex = textures[i];
                generatedSprite = Sprite.Create(tex, new Rect(0,0,tex.width,tex.height), new Vector2(.5f,.5f));
                sprite = generatedSprite;
            }
            plantImage.sprite = sprite;
            plantImage.preserveAspect = true;
            plantImage.enabled = sprite != null;
            if (sprite) FitPlantImage(sprite);

        }
    }
    public void PreviousPlant() { ShowPlant((CurrentPlantId + Names.Length - 2) % Names.Length + 1); }
    public void NextPlant() { ShowPlant(CurrentPlantId % Names.Length + 1); }

    void CreateNavigation()
    {
        if (transform.Find("PlantNavigation")) return;
        var root = new GameObject("PlantNavigation", typeof(RectTransform));
        root.transform.SetParent(transform, false);
        var bar = (RectTransform)root.transform;
        bar.anchorMin = new Vector2(.06f,.078f);
        bar.anchorMax = new Vector2(.94f,.118f);
        bar.offsetMin = bar.offsetMax = Vector2.zero;
        TMP_Text Label(Transform parent, string value, Vector2 min, Vector2 max, Color color)
        {
            var go = new GameObject("Label", typeof(RectTransform), typeof(TextMeshProUGUI));
            go.transform.SetParent(parent, false);
            var label = go.GetComponent<TextMeshProUGUI>();
            var rt = label.rectTransform;
            rt.anchorMin = min; rt.anchorMax = max;
            rt.offsetMin = rt.offsetMax = Vector2.zero;
            if (plantName && plantName.font) label.font = plantName.font;
            label.text = value;
            label.color = color;
            label.alignment = TextAlignmentOptions.Center;
            label.enableAutoSizing = true;
            label.fontSizeMin = 10; label.fontSizeMax = 20;
            label.raycastTarget = false;
            return label;
        }
        void AddButton(string name, string value, float left, float right, UnityEngine.Events.UnityAction action)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button));
            go.transform.SetParent(bar, false);
            var rt = (RectTransform)go.transform;
            rt.anchorMin = new Vector2(left,0); rt.anchorMax = new Vector2(right,1);
            rt.offsetMin = rt.offsetMax = Vector2.zero;
            var bg = go.GetComponent<Image>();
            bg.color = new Color32(80,103,54,255);
            var button = go.GetComponent<Button>();
            button.targetGraphic = bg;
            button.onClick.AddListener(action);
            Label(go.transform,value,Vector2.zero,Vector2.one,Color.white);
        }
        AddButton("PreviousPlant_btn", "‹ Prev", 0,.34f,PreviousPlant);
        pageLabel = Label(bar,"1 / 5",new Vector2(.35f,0),new Vector2(.65f,1),new Color32(80,103,54,255));
        AddButton("NextPlant_btn", "Next ›", .66f,1,NextPlant);
    }

    void FitPlantImage(Sprite sprite)
    {
        var rect = plantImage.rectTransform;
        var parent = rect.parent as RectTransform;
        if (!parent || sprite.rect.height <= 0) return;
        float aspect = sprite.rect.width / sprite.rect.height;
        float width = Mathf.Min(parent.rect.width * .84f, parent.rect.height * .42f * aspect);
        if (width <= 0) return;
        rect.anchorMin = rect.anchorMax = new Vector2(.5f,.64f);
        rect.anchoredPosition = Vector2.zero;
        rect.sizeDelta = new Vector2(width, width / aspect);
    }
    void LateUpdate()
    {
        if (plantImage && plantImage.sprite) FitPlantImage(plantImage.sprite);
    }
    public void Home() { SelectedPlantId = 0; SceneManager.LoadScene("S1"); }
    public void Library() { SelectedPlantId = 0; SceneManager.LoadScene("S4"); }
    public void Exit() { Application.Quit(); }
}
