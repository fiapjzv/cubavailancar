using System.Collections;
using UnityEngine;
using UnityEngine.UIElements;

public partial class HUD
{
    private VisualElement _fidelHeadEl = null!;
    private VisualElement _fidelChinEl = null!;
    private VisualElement _fidelTorsoEl = null!;

    private IVisualElementScheduledItem _fidelTorsoAnim = null!;
    private IVisualElementScheduledItem _fidelHeadAnim = null!;
    private IVisualElementScheduledItem _fidelChinAnim = null!;

    private float _fidelScheduleStop;
    private bool _fidelIsTalking;

    private Coroutine? _fidelCheckStop;
    private readonly WaitForSeconds _fidelScheduleStopWait = new(0.3f);

    private void SetupFidel(VisualElement root)
    {
        _fidelHeadEl = Guard.ElementIsPresent<VisualElement>(root, FIDEL_HEAD_EL, Logger);
        _fidelChinEl = Guard.ElementIsPresent<VisualElement>(root, FIDEL_CHIN_EL, Logger);
        _fidelTorsoEl = Guard.ElementIsPresent<VisualElement>(root, FIDEL_TORSO_EL, Logger);

        _fidelTorsoAnim = _fidelTorsoEl.schedule.Execute(FidelTorsoJitter).Every(FIDEL_TORSO_ANIM_FRAME_MS);
        _fidelHeadAnim = _fidelHeadEl.schedule.Execute(FidelHeadJitter).Every(FIDEL_HEAD_ANIM_FRAME_MS);
        _fidelChinAnim = _fidelChinEl.schedule.Execute(FidelChinFlap).Every(FIDEL_CHIN_ANIM_FRAME_MS);

        PauseFidelPartsAnimation();
    }

    private void StartFidelAnimationOnBark(PlayGameplayAudioBarkEvt evt)
    {
        var dialog = evt.Dialog;
        if (dialog.Character != DialogCharacter.FIDEL)
        {
            return;
        }

        var time = Time.time;
        var speechDuration = evt.Duration;
        _fidelScheduleStop = time + speechDuration + FIDEL_HIDE_ERROR_IN_SECS;

        if (_fidelIsTalking)
        {
            return;
        }

        _fidelCheckStop ??= StartCoroutine(CheckIfFidelShouldStop(time));
    }

    private IEnumerator CheckIfFidelShouldStop(float speechStart)
    {
        StartFidelPartsAnimation(speechStart, _fidelScheduleStop);
        while (_fidelIsTalking)
        {
            yield return _fidelScheduleStopWait;

            var time = Time.time;
            if (!(time > _fidelScheduleStop))
            {
                continue;
            }

            PauseFidelPartsAnimation();
        }
    }

    private void StartFidelPartsAnimation(float now, float scheduleStopTime)
    {
        Logger.Debug?.Log($"Fidel animation: starting from {now} until {scheduleStopTime}");
        _fidelIsTalking = true;

        _fidelTorsoEl.AddToClassList(TALKING_USS_CLASS);
        _fidelChinEl.AddToClassList(TALKING_USS_CLASS);
        _fidelHeadEl.AddToClassList(TALKING_USS_CLASS);

        _fidelTorsoAnim.Resume();
        _fidelChinAnim.Resume();
        _fidelHeadAnim.Resume();
    }

    private void PauseFidelPartsAnimation()
    {
        Logger.Debug?.Log("Fidel animation: pausing");

        _fidelIsTalking = false;
        _fidelCheckStop = null;

        _fidelTorsoEl.RemoveFromClassList(TALKING_USS_CLASS);
        _fidelChinEl.RemoveFromClassList(TALKING_USS_CLASS);
        _fidelHeadEl.RemoveFromClassList(TALKING_USS_CLASS);

        _fidelTorsoEl.style.rotate = new Rotate(new Angle(0f));

        _fidelHeadEl.style.rotate = new Rotate(new Angle(0f));
        _fidelHeadEl.style.translate = new Translate(
            new Length(0f, LengthUnit.Pixel),
            new Length(0f, LengthUnit.Pixel)
        );

        _fidelChinEl.style.rotate = new Rotate(new Angle(0f));
        _fidelChinEl.style.translate = new Translate(
            new Length(0f, LengthUnit.Pixel),
            new Length(0f, LengthUnit.Pixel)
        );

        _fidelTorsoAnim.Pause();
        _fidelHeadAnim.Pause();
        _fidelChinAnim.Pause();
    }

    private void FidelTorsoJitter()
    {
        if (!_fidelIsTalking)
        {
            return;
        }

        var randomRotate = Random.Range(-FIDEL_TORSO_ROTATE_DEG, FIDEL_TORSO_ROTATE_DEG);
        _fidelTorsoEl.style.rotate = new Rotate(randomRotate);
    }

    private void FidelHeadJitter()
    {
        if (!_fidelIsTalking)
        {
            return;
        }

        var randomRotate = Random.Range(-FIDEL_HEAD_ROTATE_DEG, FIDEL_HEAD_ROTATE_DEG);
        var randomX = Random.Range(-FIDEL_HEAD_X_JITTER_PX, FIDEL_HEAD_X_JITTER_PX);
        var randomY = FIDEL_HEAD_Y_BASE_PX + Random.Range(-FIDEL_HEAD_Y_JITTER_PX, FIDEL_HEAD_Y_JITTER_PX);

        _fidelHeadEl.style.rotate = new Rotate(new Angle(randomRotate));
        _fidelHeadEl.style.translate = new Translate(
            new Length(randomX, LengthUnit.Pixel),
            new Length(randomY, LengthUnit.Pixel)
        );
    }

    private void FidelChinFlap()
    {
        if (!_fidelIsTalking)
        {
            return;
        }

        var randomY = Random.Range(0f, FIDEL_CHIN_OPEN_PX);
        var randomX = Random.Range(-FIDEL_CHIN_MOVE_X_PX, FIDEL_CHIN_MOVE_X_PX);
        var randomRotate = Random.Range(-FIDEL_CHIN_ROTATE_DEG, FIDEL_CHIN_ROTATE_DEG);

        _fidelChinEl.style.translate = new Translate(
            new Length(randomX, LengthUnit.Pixel),
            new Length(randomY, LengthUnit.Pixel)
        );

        _fidelChinEl.style.rotate = new Rotate(new Angle(randomRotate));
    }

    private const long FIDEL_TORSO_ANIM_FRAME_MS = 233;
    private const float FIDEL_TORSO_ROTATE_DEG = 2f;

    private const long FIDEL_HEAD_ANIM_FRAME_MS = 180;
    private const float FIDEL_HEAD_ROTATE_DEG = 3.5f;
    private const float FIDEL_HEAD_X_JITTER_PX = 2f;
    private const float FIDEL_HEAD_Y_BASE_PX = 30f;
    private const float FIDEL_HEAD_Y_JITTER_PX = 40f;

    private const long FIDEL_CHIN_ANIM_FRAME_MS = 90;
    private const float FIDEL_CHIN_OPEN_PX = 10f;
    private const float FIDEL_CHIN_MOVE_X_PX = 1f;
    private const float FIDEL_CHIN_ROTATE_DEG = 1.5f;

    private const float FIDEL_HIDE_ERROR_IN_SECS = -0.3f;
    private const string TALKING_USS_CLASS = "talking";
}
