using UnityEngine;
using Vuforia;

/// <summary>Forwards real image-target recognition to the single S2 scan controller.</summary>
[RequireComponent(typeof(ImageTargetBehaviour))]
public class S2PlantTargetObserver : MonoBehaviour
{
    [SerializeField] private S2PlantId plantId;
    [SerializeField] private S2ScanUI scanUI;
    private ObserverBehaviour observer;

    private void OnEnable()
    {
        observer = GetComponent<ObserverBehaviour>();
        if (observer == null)
        {
            Debug.LogError("S2: The plant target is missing a Vuforia ObserverBehaviour.", this);
            return;
        }
        observer.OnTargetStatusChanged += OnTargetStatusChanged;
        // Recognition can already be active when this script is enabled.
        OnTargetStatusChanged(observer, observer.TargetStatus);
    }

    private void OnDisable()
    {
        if (observer != null)
            observer.OnTargetStatusChanged -= OnTargetStatusChanged;
    }

    private void OnTargetStatusChanged(ObserverBehaviour target, TargetStatus status)
    {
        if (status.Status != Status.TRACKED) return;
        if (scanUI == null) scanUI = FindFirstObjectByType<S2ScanUI>();
        if (scanUI != null) scanUI.OnRecognized(plantId);
        else Debug.LogError("S2: No S2ScanUI controller found.", this);
    }
}
