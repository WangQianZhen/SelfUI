using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class SceneController : MonoBehaviour
{
    private void Awake()
    {
        if (SceneManager.GetActiveScene().name != "S1") return;
        CreateHomeIcon();
        CreateLibraryIcon();
    }

    // The two header icons are created from ordinary Unity UI Images.
    // No icon font or external sprite is required.
    private void CreateHomeIcon()
    {
        GameObject button = GameObject.Find("Home_btn");
        if (button == null || button.transform.Find("HomeIcon") != null) return;

        HideText(button);
        GameObject root = CreateIconRoot(button.transform, "HomeIcon");
        Color green = FromHex("#506736");
        Color moss = FromHex("#91A263");
        CreateSquare(root.transform, "RoofLeft", new Vector2(-9, 8), new Vector2(27, 5), green, 42);
        CreateSquare(root.transform, "RoofRight", new Vector2(9, 8), new Vector2(27, 5), green, -42);
        CreateSquare(root.transform, "House", new Vector2(0, -6), new Vector2(27, 22), green);
        CreateSquare(root.transform, "Door", new Vector2(0, -10), new Vector2(9, 14), moss);
    }

    private void CreateLibraryIcon()
    {
        GameObject button = GameObject.Find("Lib_btn_up");
        if (button == null || button.transform.Find("LibraryIcon") != null) return;

        HideText(button);
        GameObject root = CreateIconRoot(button.transform, "LibraryIcon");
        Color green = FromHex("#506736");
        Color moss = FromHex("#91A263");
        CreateSquare(root.transform, "LeftCover", new Vector2(-11, 0), new Vector2(20, 29), green);
        CreateSquare(root.transform, "RightCover", new Vector2(11, 0), new Vector2(20, 29), green);
        CreateSquare(root.transform, "LeftPage", new Vector2(-11, 0), new Vector2(15, 23), moss);
        CreateSquare(root.transform, "RightPage", new Vector2(11, 0), new Vector2(15, 23), moss);
        CreateSquare(root.transform, "BookSpine", Vector2.zero, new Vector2(3, 29), green);
    }

    private static void HideText(GameObject button)
    {
        foreach (TMP_Text label in button.GetComponentsInChildren<TMP_Text>())
            label.gameObject.SetActive(false);
    }

    private static GameObject CreateIconRoot(Transform parent, string name)
    {
        GameObject root = new GameObject(name, typeof(RectTransform));
        root.transform.SetParent(parent, false);
        RectTransform rect = root.GetComponent<RectTransform>();
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
        return root;
    }

    private static void CreateSquare(Transform parent, string name, Vector2 position,
        Vector2 size, Color color, float rotation = 0)
    {
        GameObject square = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        square.transform.SetParent(parent, false);
        RectTransform rect = square.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = position;
        rect.sizeDelta = size;
        rect.localRotation = Quaternion.Euler(0, 0, rotation);
        Image image = square.GetComponent<Image>();
        image.color = color;
        image.raycastTarget = false;
    }

    private static Color FromHex(string hex)
    {
        ColorUtility.TryParseHtmlString(hex, out Color color);
        return color;
    }

    public void GoToHome() { LoadScene("S1"); }
    public void GoToScan() { LoadScene("S2"); }
    public void GoToLibrary() { LoadScene("S4"); }
    public void QuitApp() { Application.Quit(); }

    private static void LoadScene(string sceneName)
    {
        if (!Application.CanStreamedLevelBeLoaded(sceneName))
        {
            Debug.LogWarning($"Scene '{sceneName}' is not enabled in the Build Profiles Scene List.");
            return;
        }
        SceneManager.LoadScene(sceneName);
    }
}
