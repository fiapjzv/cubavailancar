using UnityEngine;

public partial class Dialogs
{
    private bool _isGameOver;
    private DialogLine[] _gameOverBarks = null!;

    private void PlayGameOverBark(GameOverEvt _)
    {
        if (_isGameOver)
        {
            return;
        }

        _isGameOver = true;
        var bark = _gameOverBarks[Random.Range(0, _gameOverBarks.Length)];
        Events.Publish(new PlayGameplayAudioBarkEvt(bark, bark.Clip.length));
    }

    private void SetGameStarted(RocketInPositionToStartEvt _)
    {
        _isGameOver = false;
    }
}
