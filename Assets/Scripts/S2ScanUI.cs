using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public enum S2PlantId
{
    MeiRenShu = 0,       // 美人樹 / plant_01
    HeZiCao = 1,         // 合子草 / plant_02
    TuDingGui = 2,       // 土丁桂 / plant_03
    ShuiDingXiang = 3,   // 水丁香 / plant_04
    TaiWanShuiLong = 4   // 臺灣水龍 / plant_05
}

/// <summary>Handles five AR card recognitions, persistent S4 collection and S3 navigation.</summary>
public class S2ScanUI : MonoBehaviour
{
    [SerializeField] private TMP_Text statusText;
    [SerializeField, Min(0f)] private float transitionDelay = 1.2f;

    private bool recognized;
    private float navigateAt;
    private int selectedPlantId;

    public void SetStatusLabel(TMP_Text label) => statusText = label;

    private void Start() => SetStatus("POINT CAMERA AT A PLANT CARD");

    private void Update()
    {
        if (!recognized || Time.time < navigateAt) return;
        recognized = false;
        PlantInfoController.OpenPlant(selectedPlantId);
    }

    public void OnRecognized(S2PlantId plantId)
    {
        // Accept only the five registered cards and the first recognized target.
        int plantIdOneBased = (int)plantId + 1;
        if (recognized || plantIdOneBased < 1 || plantIdOneBased > LibraryManager.PlantCount)
            return;

        recognized = true;
        selectedPlantId = plantIdOneBased;

        // S4 owns the only persistent collection key set: PlantCollected_0 .. 4.
        bool newlyCollected = LibraryManager.CollectScannedPlant(selectedPlantId);
        SetStatus(newlyCollected ? "NEW PLANT DISCOVERED" : "ALREADY COLLECTED");
        navigateAt = Time.time + transitionDelay;
    }

    public void GoHome() => SceneManager.LoadScene("S1");
    public void GoLibrary() => SceneManager.LoadScene("S4");

    private void SetStatus(string message)
    {
        if (statusText != null) statusText.text = message;
    }
}
