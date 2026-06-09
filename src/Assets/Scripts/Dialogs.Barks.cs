using System.Collections;
using UnityEngine;

public partial class Dialogs
{
    private bool _emitRandomBarks;

    private readonly WaitForSeconds _emitRandomBarksFrameWait = new(EMIT_RANDOM_BARKS_PERIOD_SECS);
    private Coroutine? _emitRandomBarksCoroutine;

    private void StartRandomBarks(RocketInPositionToStartEvt evt)
    {
        if (_emitRandomBarksCoroutine is not null)
        {
            StopCoroutine(_emitRandomBarksCoroutine);
            Logger.Error?.Log("Should not start a random bark when another coroutine is already running");
        }

        _emitRandomBarks = true;
        _emitRandomBarksCoroutine = StartCoroutine(TriggerRandomBark());
    }

    private void StopRandomBarks(GameOverEvt evt)
    {
        if (_emitRandomBarksCoroutine is null)
        {
            return;
        }

        Logger.Info?.Log("Stopping barks");
        StopCoroutine(_emitRandomBarksCoroutine);

        _emitRandomBarks = false;
    }

    private IEnumerator TriggerRandomBark()
    {
        Logger.Debug?.Log("Starting to emit random audio barks.");

        while (_emitRandomBarks)
        {
            var bark = _gameplayBarks[Random.Range(0, _gameplayBarks.Length)];
            Events.Publish(new PlayGameplayAudioBarkEvt(bark, bark.Clip.length));
            yield return _emitRandomBarksFrameWait;
        }
    }

    private void PlayGameplayAudioBark(PlayGameplayAudioBarkEvt evt)
    {
        var dialog = evt.Dialog;
        if (!ShouldPlayDialog(dialog))
        {
            Logger.Debug?.Log($"Skipping gameplay bark {dialog.Id}: audio source is already playing.");
            return;
        }

        Logger.Debug?.Log($"Playing gameplay bark {dialog.Id}");
        _audioSource.volume = 0.8f;
        _audioSource.PlayOneShot(dialog.Clip);
    }

    private bool ShouldPlayDialog(DialogLine dialog)
    {
        if (!_audioSource.isPlaying)
        {
            return true;
        }
        switch (dialog.InterruptPolicy)
        {
            case DialogInterruptPolicy.NEVER:
                return false;
            case DialogInterruptPolicy.ALWAYS:
                _audioSource.Stop();
                return true;
            default:
                throw Guard.Panic($"Unknown dialog interrupt policy {dialog.InterruptPolicy}");
        }
    }

    private const float EMIT_RANDOM_BARKS_PERIOD_SECS = 3;
}
