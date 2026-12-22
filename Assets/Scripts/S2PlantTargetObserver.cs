using UnityEngine;

#if VUFORIA_ENABLED
using Vuforia;
#endif

/// <summary>
/// Attach to each Vuforia Image Target after importing the five-card target database.
/// Select the corresponding plant in the Inspector.
/// </summary>
public class S2PlantTargetObserver : MonoBehaviour
{
    [SerializeField] private S2PlantId plantId;
    [SerializeField] private S2ScanUI scanUI;

#if VUFORIA_ENABLED
    private ObserverBehaviour observer;

    private void OnEnable()
    {
        observer = GetComponent<ObserverBehaviour>();
        if (observer == null)
        {
            Debug.LogWarning("S2: Add this component to a Vuforia Image Target.", this);
            return;
        }
        observer.OnTargetStatusChanged += OnTargetStatusChanged;
    }

    private void OnDisable()
    {
        if (observer != null)
            observer.OnTargetStatusChanged -= OnTargetStatusChanged;
    }

    private void OnTargetStatusChanged(ObserverBehaviour target, TargetStatus status)
    {
        // Only real recognition, not extended inertial tracking.
        if (status.Status != Status.TRACKED)
            return;

        if (scanUI == null)
            scanUI = FindFirstObjectByType<S2ScanUI>();

        if (scanUI != null)
            scanUI.OnRecognized(plantId);
    }
#else
    private void Start()
    {
        Debug.LogWarning("S2: Vuforia package not installed. Install the provided 11.4.4 package, then add ARCamera + five Image Targets.", this);
    }
#endif
}
