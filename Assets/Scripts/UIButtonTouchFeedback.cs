using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// Touch / mouse feedback for Unity UI Buttons. No DOTween dependency.
/// Animates only while interacted with; never runs a breathing loop.
/// </summary>
[DisallowMultipleComponent]
[RequireComponent(typeof(Button))]
public sealed class UIButtonTouchFeedback : MonoBehaviour,
    IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler
{
    [Header("Size (multipliers of the authored button size)")]
    [SerializeField, Range(1f, 1.2f)] private float hoverScale = 1.045f;
    [SerializeField, Range(0.8f, 1f)] private float pressedScale = 0.94f;
    [SerializeField, Min(0.01f)] private float duration = 0.12f;

    [Header("Color tint (uses the existing button graphic)")]
    [SerializeField] private Color hoverTint = new Color(0.86f, 0.97f, 0.78f, 1f);
    [SerializeField] private Color pressedTint = new Color(0.62f, 0.76f, 0.51f, 1f);

    private Button button;
    private Vector3 restingScale;
    private Vector3 startScale;
    private Vector3 targetScale;
    private float progress = 1f;
    private bool hovered;
    private bool pressed;
    private bool ownsColorTint;
    private ColorBlock originalColors;
    private Selectable.Transition originalTransition;

    private void Awake()
    {
        button = GetComponent<Button>();
        restingScale = transform.localScale;
        startScale = restingScale;
        targetScale = restingScale;
        originalColors = button.colors;
        originalTransition = button.transition;
    }

    private void OnEnable()
    {
        // Respect a pre-existing SpriteSwap/Animation setup; still animate scale.
        ownsColorTint = button != null && button.targetGraphic != null &&
            (originalTransition == Selectable.Transition.ColorTint ||
             originalTransition == Selectable.Transition.None);
        if (ownsColorTint)
        {
            var colors = originalColors;
            colors.highlightedColor = Color.Lerp(colors.normalColor, hoverTint, 0.48f);
            colors.pressedColor = Color.Lerp(colors.normalColor, pressedTint, 0.65f);
            colors.selectedColor = colors.normalColor;
            colors.fadeDuration = duration;
            button.colors = colors;
            button.transition = Selectable.Transition.ColorTint;
        }
    }

    private void Update()
    {
        if (progress >= 1f) return;
        progress = Mathf.Min(1f, progress + Time.unscaledDeltaTime / duration);
        float eased = progress * progress * (3f - 2f * progress);
        transform.localScale = Vector3.LerpUnclamped(startScale, targetScale, eased);
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        hovered = true;
        AnimateToDesiredState();
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        hovered = false;
        pressed = false;
        AnimateToDesiredState();
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (button == null || !button.IsActive() || !button.IsInteractable()) return;
        pressed = true;
        AnimateToDesiredState();
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        pressed = false;
        // A touch release should return to rest; don't leave touch buttons hovered.
        if (eventData.pointerId >= 0) hovered = false;
        AnimateToDesiredState();
    }

    private void AnimateToDesiredState()
    {
        if (button == null) return;
        float factor = pressed && button.IsInteractable() ? pressedScale :
            hovered && button.IsInteractable() ? hoverScale : 1f;
        startScale = transform.localScale;
        targetScale = restingScale * factor;
        progress = 0f;
    }

    private void OnDisable()
    {
        hovered = false;
        pressed = false;
        progress = 1f;
        transform.localScale = restingScale;
        if (ownsColorTint && button != null)
        {
            button.colors = originalColors;
            button.transition = originalTransition;
        }
    }
}

/// <summary>
/// Install on every existing S1/S2/S3/S4 button automatically at play time.
/// Scene prefabs and their original click callbacks remain unchanged.
/// </summary>
public static class UIButtonTouchFeedbackInstaller
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Install()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
        SceneManager.sceneLoaded += OnSceneLoaded;
        AttachToScene(SceneManager.GetActiveScene());
    }

    private static void OnSceneLoaded(Scene scene, LoadSceneMode mode) => AttachToScene(scene);

    private static void AttachToScene(Scene scene)
    {
        if (!scene.IsValid() || !scene.isLoaded) return;
        if (scene.name != "S1" && scene.name != "S2" &&
            scene.name != "S3" && scene.name != "S4") return;

        foreach (var root in scene.GetRootGameObjects())
        {
            foreach (var button in root.GetComponentsInChildren<Button>(true))
            {
                if (button.GetComponent<UIButtonTouchFeedback>() == null)
                    button.gameObject.AddComponent<UIButtonTouchFeedback>();
            }
        }
    }
}
