using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneController : MonoBehaviour
{
    public void GoToHome() => LoadScene("S1");
    public void GoToScan() => LoadScene("S2");
    public void GoToLibrary() => LoadScene("S4");

    public void QuitApp()
    {
        Application.Quit();
    }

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
