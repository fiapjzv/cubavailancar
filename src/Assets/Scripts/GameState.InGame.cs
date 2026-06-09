using System.Collections;
using UnityEngine;

public partial class GameState
{
    private Coroutine? _gameStartCoroutine;

    private void StartGame(RocketInPositionToStartEvt obj)
    {
        CurrScene = Scene.IN_GAME;
        Events.Publish(new SceneChangedEvt(CurrScene));
        StartGameStartCoroutine();
    }

    private void StartGameStartCoroutine()
    {
        if (_gameStartCoroutine != null)
        {
            Logger.Error?.Log("Starting game start routine while another is already running");
            StopCoroutine(_gameStartCoroutine);
        }

        Logger.Debug?.Log("Starting game start routine");
        _gameStartCoroutine = StartCoroutine(GameStart());
    }
    
    private IEnumerator GameStart()
    {
        yield return FadeIn(DISPLAY_HUD_FADE_DURATION, _uiHud);
        _gameStartCoroutine = null;
    }
}
