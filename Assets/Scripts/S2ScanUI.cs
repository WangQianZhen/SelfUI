using System;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public enum S2PlantId
{
    CeibaSpeciosa,     // 美人樹
    GonostegiaHirta,   // 合子草 (verify actual card label)
    EvolvulusAlsinoides, // 土丁桂
    LudwigiaOctovalvis, // 水丁香
    LudwigiaAdscendens // 台灣水龍
}

/// <summary>AR scan UI / local collection state. No network required.</summary>
public class S2ScanUI : MonoBehaviour
{
    [SerializeField] private TMP_Text statusText;
    [SerializeField] private float transitionDelay = 1.2f;
    private bool found;
    private float navigateAt;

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
            SceneManager.LoadScene("S3");
        }
    }

    public void OnRecognized(S2PlantId plantId)
    {
        if (found) return;
        string key = "FZS_Unlocked_" + plantId;
        bool alreadyCollected = PlayerPrefs.GetInt(key, 0) == 1;
        if (!alreadyCollected)
        {
            PlayerPrefs.SetInt(key, 1);
        }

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
