using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class PlantInfoController : MonoBehaviour
{
    public TMP_Text plantName, introduction;
    public Image plantImage;
    public GameObject[] pages = new GameObject[5];
    public Sprite[] pictures = new Sprite[5];
    public Texture2D[] textures = new Texture2D[5];
    private Sprite generatedSprite;
    private TMP_FontAsset fallbackFont;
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
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetSelection() { SelectedPlantId = 0; }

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
            var font = Resources.Load<Font>("Fonts/jf-openhuninn-2.1");
            if (!font) Debug.LogWarning("S3: place jf-openhuninn-2.1.ttf in Assets/Resources/Fonts.");
            if (font != null && font.HasCharacter('植'))
            {
                fallbackFont = TMP_FontAsset.CreateFontAsset(font);
                fallbackFont.atlasPopulationMode = AtlasPopulationMode.Dynamic;
                fallbackFont.isMultiAtlasTexturesEnabled = true;
                foreach (var label in GetComponentsInChildren<TMP_Text>(true))
                    label.font = fallbackFont;
            }
        }
        catch (System.Exception ex) { Debug.LogWarning("S3 font fallback: " + ex.Message); }
        ApplyIntroductionColors();
        InitializePageImages();
        int id = SelectedPlantId;
        SelectedPlantId = 0;
#if UNITY_EDITOR
        // Direct scene Play is an editor-only preview, not a scan result.
        if (id == 0) id = previewId;
#endif
        if (id >= 1 && id <= Names.Length) ShowPlant(id);
        else
        {
            if (pages != null) foreach (var page in pages) if (page) page.SetActive(false);
            if (plantName) plantName.text = "尚未辨識植物";
            if (introduction) introduction.text = "請返回首頁，進入掃描頁面辨識植物。";
            if (plantImage) plantImage.enabled = false;
        }
    }
    void OnDestroy() { if (generatedSprite) Destroy(generatedSprite); if (fallbackFont) Destroy(fallbackFont); }
    private void ShowPlant(int id)
    {
        if (id < 1 || id > 5) return;
        int i = id - 1;
        if (pages != null && i < pages.Length && pages[i])
        {
            for (int j = 0; j < pages.Length; j++) if (pages[j]) pages[j].SetActive(j == i);
            var page = pages[i].transform;
            plantName = page.Find("PlanName(TMP)").GetComponent<TMP_Text>();
            introduction = page.Find("introduce_Panel").GetComponentInChildren<TMP_Text>(true);
            plantImage = page.Find("Image").GetComponent<Image>();
        }
        if (plantName) plantName.text = Names[i];
        if (introduction)
        {
            introduction.color = new Color32(38, 52, 27, 255);
            introduction.enableVertexGradient = false;
            introduction.richText = true;
            introduction.enableAutoSizing = true;
            introduction.fontSizeMin = 14;
            introduction.fontSizeMax = 22;
            introduction.alignment = TextAlignmentOptions.TopLeft;
            introduction.text = Descriptions[i]
                .Replace("外觀特徵：", "<b>外觀特徵</b>\n")
                .Replace("\n生長環境：", "\n\n<b>生長環境</b>\n");
        }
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
            if (!sprite) Debug.LogError("S3 missing plant image for ID " + id, this);
            if (sprite) FitPlantImage(sprite);

        }
    }
    void ApplyIntroductionColors()
    {
        if (pages == null) return;
        foreach (var page in pages)
        {
            if (!page) continue;
            var panel = page.transform.Find("introduce_Panel");
            if (!panel) continue;
            foreach (var label in panel.GetComponentsInChildren<TMP_Text>(true))
            {
                label.color = new Color32(38, 52, 27, 255);
                label.enableVertexGradient = false;
            }
        }
    }
    void InitializePageImages()
    {
        if (pages == null) return;
        for (int i = 0; i < pages.Length; i++)
        {
            if (!pages[i]) continue;
            var child = pages[i].transform.Find("Image");
            if (!child) continue;
            var image = child.GetComponent<Image>();
            if (!image) continue;
            if (!image.sprite && pictures != null && i < pictures.Length) image.sprite = pictures[i];
            image.preserveAspect = true;
            image.enabled = image.sprite != null;
            var rect = image.rectTransform;
            rect.anchorMin = rect.anchorMax = new Vector2(.5f,.64f);
            rect.anchoredPosition = Vector2.zero;
            rect.sizeDelta = new Vector2(368,368);
            if (image.sprite) FitImage(image, image.sprite);
        }
    }
    void FitPlantImage(Sprite sprite) { FitImage(plantImage, sprite); }
    static void FitImage(Image image, Sprite sprite)
    {
        var rect = image.rectTransform;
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
