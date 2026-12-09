using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems;
using TMPro;

public class LibraryManager : MonoBehaviour
{
    public const int PlantCount = 5;
    private const string Prefix = "PlantCollected_";
    [SerializeField] private Image[] plantImages = new Image[PlantCount];
    [SerializeField] private TMP_Text progress;
    [SerializeField] private GameObject[] lockedCards = new GameObject[PlantCount];
    [SerializeField] private RectTransform progressFill;
    public static bool IsCollected(int id) => id >= 0 && id < PlantCount && PlayerPrefs.GetInt(Prefix + id, 0) == 1;
    public static bool CollectPlant(int id)
    {
        if (id < 0 || id >= PlantCount || IsCollected(id)) return false;
        PlayerPrefs.SetInt(Prefix + id, 1);
        PlayerPrefs.Save();
        return true;
    }
    // Public integration contract: S2/S3 use plant IDs 1 through 5.
    public static bool CollectScannedPlant(int plantId)
    {
        if (plantId < 1 || plantId > PlantCount) return false;
        bool added = CollectPlant(plantId - 1);
        if (added)
            foreach (var manager in Object.FindObjectsByType<LibraryManager>(FindObjectsSortMode.None))
                manager.Refresh();
        return added;
    }

    public static bool IsPlantIdCollected(int plantId)
        => plantId >= 1 && plantId <= PlantCount && IsCollected(plantId - 1);

    public static int CollectedCount
    {
        get
        {
            int count = 0;
            for (int i = 0; i < PlantCount; i++)
                if (IsCollected(i)) count++;
            return count;
        }
    }

    private void OnEnable() => Refresh();
    private void Start()
    {
        if (EventSystem.current == null)
        {
            var es = new GameObject("LibraryEventSystem", typeof(EventSystem));
            var inputType = System.Type.GetType("UnityEngine.InputSystem.UI.InputSystemUIInputModule, Unity.InputSystem");
            if (inputType != null) es.AddComponent(inputType);
            else es.AddComponent<StandaloneInputModule>();
        }
        Refresh();
    }
    public void Refresh()
    {
        int count = 0;
        for (int i = 0; i < PlantCount; i++)
        {
            bool collected = IsCollected(i);
            if (collected) count++;
            if (i < plantImages.Length && plantImages[i] != null)
                plantImages[i].gameObject.SetActive(collected);
            if (i < lockedCards.Length && lockedCards[i] != null)
                lockedCards[i].SetActive(!collected);
        }
        if (progress != null) progress.text = $"({count}/{PlantCount})";
        if (progressFill != null)
            progressFill.anchorMax = new Vector2((27f + 332f * count / PlantCount) / 398f, progressFill.anchorMax.y);
    }
    public void GoHome() => SceneManager.LoadScene("S1");
    public void GoLibrary() => Refresh();
    public void ExitApp() => Application.Quit();
}
