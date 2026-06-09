using System.Collections;
using UnityEngine;
using UnityEngine.UIElements;

public partial class HUD
{
    private I18nSection _i18N = null!;
    private VisualElement _dialogBox = null!;
    private Label _dialogBoxLabel = null!;

    private float _hideScheduleStop;
    private bool _displayingDialogBox;

    private Coroutine? _dialogBoxHideCheck;
    private readonly WaitForSeconds _dialogBoxHideWait = new(0.3f);

    private void SetupDialogBox(VisualElement root)
    {
        _dialogBox = Guard.ElementIsPresent<VisualElement>(root, DIALOG_BOX_EL, Logger);
        _dialogBoxLabel = Guard.ElementIsPresent<Label>(root, DIALOG_BOX_LABEL_EL, Logger);

        var result = Service.Get<I18N>().ForSection(DIALOG_BARKS_I18N_SECTION);
        if (!result.IsOk(out var section, out var error))
        {
            throw Guard.Panic($"Could not find i18n section {result}: {error}");
        }
        _i18N = section;
    }

    private void DisplayDialogBoxLabel(PlayGameplayAudioBarkEvt evt)
    {
        var speechStart = Time.time;
        var speechDuration = evt.Duration;
        _hideScheduleStop = speechStart + speechDuration + DIALOG_HIDE_ERROR_IN_SECS;

        if (_displayingDialogBox && evt.Dialog.InterruptPolicy != DialogInterruptPolicy.ALWAYS)
        {
            return;
        }

        var i18NLabel = _i18N.Label(evt.Dialog.Id);
        if (!i18NLabel.IsOk(out var label, out var error))
        {
            Logger.Error?.Log($"Could not display i18n label for bark {i18NLabel}: {error}");
            return;
        }

        ShowDialogBox(label, speechStart, _hideScheduleStop);
        _dialogBoxHideCheck ??= StartCoroutine(CheckIfDialogShouldHide(label, speechStart));
    }

    private IEnumerator CheckIfDialogShouldHide(string i18NText, float speechStart)
    {
        while (_displayingDialogBox)
        {
            yield return _dialogBoxHideWait;

            var time = Time.time;
            if (!(time > _hideScheduleStop))
            {
                continue;
            }

            HideDialogBox();
        }
    }

    private void ShowDialogBox(string i18NText, float now, float scheduleStopTime)
    {
        Logger.Debug?.Log($"Dialog box: starting from {now} until {scheduleStopTime}");
        _displayingDialogBox = true;
        _dialogBoxLabel.text = i18NText;
        _dialogBox.style.display = DisplayStyle.Flex;
    }

    private void HideDialogBox()
    {
        Logger.Debug?.Log("Dialog box: hiding");
        _displayingDialogBox = false;
        _dialogBox.style.display = DisplayStyle.None;
        _dialogBoxHideCheck = null;
    }

    private const float DIALOG_HIDE_ERROR_IN_SECS = 0f;
    private const string DIALOG_BARKS_I18N_SECTION = "barks";
}
