using UnityEngine;
using UnityEngine.UIElements;

public partial class HUD
{
    private VisualElement _peeBoyEl = null!;
    private bool _shouldRunPeeBoyAnimation;

    private void SetupBoy(VisualElement root)
    {
        _peeBoyEl = Guard.ElementIsPresent<VisualElement>(root, PEE_BOY_EL, Logger);
    }

    private void StartPeeBoyShake()
    {
        _shouldRunPeeBoyAnimation = true;
        _peeBoyEl.schedule.Execute(ExecutePeeBoyAgonyAnimation).Every(PEE_BOY_FRAME_MS);
    }

    private void StopPeeBoyShake(GameOverEvt obj)
    {
        Logger.Debug?.Log("Stopping pee boy animation");
        //TODO: _shouldRunPeeBoyAnimation = false;
    }

    private void ExecutePeeBoyAgonyAnimation()
    {
        if (!_shouldRunPeeBoyAnimation)
        {
            return;
        }

        var desperation = _bladder.FillPercent();

        if (desperation < 0.4 || desperation >= 1)
        {
            return;
        }

        var randomX = desperation * Random.Range(-PEE_BOY_RANGE_TRANSFORM_X, PEE_BOY_RANGE_TRANSFORM_X);
        var randomY = desperation * Random.Range(-PEE_BOY_RANGE_TRANSFORM_Y, PEE_BOY_RANGE_TRANSFORM_Y);
        var randomRotate = desperation * Random.Range(-PEE_BOY_RANGE_ROTATE_DEG, PEE_BOY_RANGE_ROTATE_DEG);
        var shouldFlip = Random.value > PEE_BOY_PROB_FLIP;

        _peeBoyEl.style.translate = new Translate(randomX, randomY);
        _peeBoyEl.style.rotate = new Rotate(randomRotate);
        _peeBoyEl.style.scale = new Scale(new Vector2(shouldFlip ? -1 : 1, 1));
    }

    private const long PEE_BOY_FRAME_MS = 150;
    private const float PEE_BOY_RANGE_TRANSFORM_X = 0.2f;
    private const float PEE_BOY_RANGE_TRANSFORM_Y = 0.2f;
    private const float PEE_BOY_RANGE_ROTATE_DEG = 1.5f;
    private const float PEE_BOY_PROB_FLIP = 0.8f;
}
