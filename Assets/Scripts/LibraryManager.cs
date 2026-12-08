using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class LibraryManager : MonoBehaviour
{
    public const int PlantCount = 5;
    private const string Prefix = "PlantCollected_";
    [SerializeField] private Image[] plantImages = new Image[PlantCount];
    [SerializeField] private TMP_Text progress;
    public static bool IsCollected(int id) => id >= 0 && id < PlantCount && PlayerPrefs.GetInt(Prefix + id, 0) == 1;
    public static bool CollectPlant(int id)
    {
        if (id < 0 || id >= PlantCount || IsCollected(id)) return false;
        PlayerPrefs.SetInt(Prefix + id, 1);
        PlayerPrefs.Save();
        return true;
    }
    private void OnEnable() => Refresh();
    public void Refresh()
    {
        int count = 0;
        for (int i = 0; i < PlantCount; i++)
        {
            bool collected = IsCollected(i);
            if (collected) count++;
            if (i < plantImages.Length && plantImages[i] != null)
                plantImages[i].color = collected ? Color.white : Color.black;
        }
        if (progress != null) progress.text = $"({count}/{PlantCount})";
    }
    public void GoHome() => SceneManager.LoadScene("S1");
    public void GoLibrary() => Refresh();
    public void ExitApp() => Application.Quit();
}
