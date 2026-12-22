using System;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public enum S2PlantId
{
    MeiRenShu,     // 美人樹
    HeZiCao,   // 合子草
    TuDingGui, // 土丁桂
    ShuiDingXiang, // 水丁香
    TaiWanShuiLong // 台灣水龍
}

/// <summary>AR scan UI / local collection state. No network required.</summary>
public class S2ScanUI : MonoBehaviour
{
    [SerializeField] private TMP_Text statusText;
    [SerializeField] private float transitionDelay = 1.2f;
    private bool found;
    private float navigateAt;
    private int selectedPlantId;

    public void SetStatusLabel(TMP_Text label) => statusText = label;

    private void Start()
    {
        SetStatus("POINT CAMERA AT A PLANT CARD");
    }

    private void Update()
    {
        if (found && Time.time >= navigateAt)
        {
            found = false;
            // LUH S3 reads PlantInfoController.SelectedPlantId rather than PlayerPrefs.
            PlantInfoController.OpenPlant(selectedPlantId);
        }
    }

    public void OnRecognized(S2PlantId plantId)
    {
        if (found) return;
        selectedPlantId = (int)plantId + 1;
        string key = "FZS_Unlocked_" + plantId;
        bool alreadyCollected = PlayerPrefs.GetInt(key, 0) == 1 || LibraryManager.IsPlantIdCollected(selectedPlantId);
        PlayerPrefs.SetInt(key, 1);
        // PJH S4 stores collection state separately, so update both save formats.
        LibraryManager.CollectScannedPlant(selectedPlantId);

        PlayerPrefs.SetString("FZS_SelectedPlant", plantId.ToString());
        PlayerPrefs.Save();
        SetStatus(alreadyCollected ? "ALREADY COLLECTED" : "NEW PLANT DISCOVERED");
        found = true;
        navigateAt = Time.time + Mathf.Max(0.3f, transitionDelay);
    }

    public void GoHome() => SceneManager.LoadScene("S1");
    public void GoLibrary() => SceneManager.LoadScene("S4");

    private void SetStatus(string message)
    {
        if (statusText != null) statusText.text = message;
    }
}
