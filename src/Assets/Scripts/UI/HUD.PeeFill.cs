using UnityEngine;
using UnityEngine.UIElements;

public partial class HUD
{
    private VisualElement _peeFillEl = null!;

    private void SetupPeeFill(VisualElement root)
    {
        _peeFillEl = Guard.ElementIsPresent<VisualElement>(root, PEE_FILL_EL, Logger);
    }

    private void IncreasePeeBar(BlatterFilledEvt evt)
    {
        var percentToEnd = evt.FillPercent;

        if (percentToEnd >= 1f)
        {
            Logger.Warn?.Log("Pee bar to already overflowed!");
        }

        percentToEnd = Mathf.Clamp01(percentToEnd);
        var peeBarHeight = MIN_PEE_PX + percentToEnd * VARIABLE_PEE_PX;
        Logger.Debug?.Log($"Increasing pee bar to {peeBarHeight}px ({percentToEnd})");
        _peeFillEl.style.height = Length.Pixels(peeBarHeight);
    }

    private const float MIN_PEE_PX = 50f;
    private const float MAX_PEE_PX = 510f;
    private const float VARIABLE_PEE_PX = MAX_PEE_PX - MIN_PEE_PX;
}
