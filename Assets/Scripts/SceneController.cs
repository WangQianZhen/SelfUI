using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneController : MonoBehaviour
{
    // S1: 首頁。提供首頁按鈕與其他頁面共用的導航方法。
    public void GoToHome()
    {
        LoadScene("S1");
    }

    // S1: 進入 AR 掃描頁。
    public void GoToScan()
    {
        LoadScene("S2");
    }

    // S1: 進入植物收藏圖鑑。
    public void GoToLibrary()
    {
        LoadScene("S4");
    }

    // 僅在已建置的 Android / PC App 中關閉程式。
    public void QuitApp()
    {
        Application.Quit();
    }

    private void LoadScene(string sceneName)
    {
        if (!Application.CanStreamedLevelBeLoaded(sceneName))
        {
            Debug.LogWarning($"Scene '{sceneName}' is not enabled in the Build Profiles Scene List.");
            return;
        }

        SceneManager.LoadScene(sceneName);
    }
}
