using System.Collections;
using UnityEngine;
using UnityEngine.UIElements;

public partial class GameState
{
    [SerializeField]
    private UIDocument _fadeDocument = null!;
    private VisualElement _fadeElement = null!;

    private void SetupFade()
    {
        _uiGameOver.style.opacity = 0;
        _uiHud.style.opacity = 0;

        _fadeElement = Guard.NotNull(_fadeDocument, Logger).rootVisualElement;
        _fadeElement.style.opacity = 0f;
        _fadeElement.pickingMode = PickingMode.Ignore;
    }

    private IEnumerator FadeIn(float duration, VisualElement? targetEl = null)
    {
        yield return Fade(duration, from: 0f, to: 1f, targetEl ?? _fadeElement);
    }

    private IEnumerator FadeOut(float duration, VisualElement? targetEl = null)
    {
        yield return Fade(duration, from: 1f, to: 0f, targetEl ?? _fadeElement);
    }

    private IEnumerator Fade(float duration, float from, float to, VisualElement targetEl)
    {
        Logger.Debug?.Log($"Starting fade from {from} to {to} in {duration} @ {targetEl}");
        var elapsed = 0f;
        while (elapsed < duration)
        {
            // NOTE: using Time.unscaledDeltaTime here because fades need to continue even if the game is paused
            elapsed += Time.unscaledDeltaTime;
            targetEl.style.opacity = Mathf.Lerp(from, to, elapsed / duration);
            yield return null;
        }
    }
}
