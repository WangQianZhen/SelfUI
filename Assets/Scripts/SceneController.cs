using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneController : MonoBehaviour
{
    // 按下 LIB 按鈕，切換至 S4
    public void GoToLibrary()
    {
        SceneManager.LoadScene("S4");
    }
}