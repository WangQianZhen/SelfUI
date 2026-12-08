using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class PlantInfoController : MonoBehaviour
{
    public TMP_Text plantName, introduction;
    public Image plantImage;
    public Sprite[] pictures = new Sprite[5];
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
    void Start() { ShowPlant(SelectedPlantId == 0 ? previewId : SelectedPlantId); }
    public void ShowPlant(int id)
    {
        if (id < 1 || id > 5) return;
        int i = id - 1;
        if (plantName) plantName.text = Names[i];
        if (introduction) introduction.text = Descriptions[i];
        if (plantImage) { plantImage.sprite = pictures != null && i < pictures.Length ? pictures[i] : null; plantImage.preserveAspect = true; plantImage.enabled = plantImage.sprite != null; }
    }
    public void Home() { SelectedPlantId = 0; SceneManager.LoadScene("S1"); }
    public void Library() { SelectedPlantId = 0; SceneManager.LoadScene("S4"); }
    public void Exit() { Application.Quit(); }
}
