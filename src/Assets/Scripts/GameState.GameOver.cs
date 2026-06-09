using System.Collections;
using UnityEngine;

public partial class GameState
{
    private Coroutine? _gameOverCoroutine;

    private void GameOver(GameOverEvt _)
    {
        if (CurrScene != Scene.IN_GAME)
        {
            Logger.Error?.Log($"Invalid transition to {Scene.GAME_OVER}. Current scene: {CurrScene}");
            return;
        }

        StartGameOverCoroutine();

        CurrScene = Scene.GAME_OVER;
        Events.Publish(new SceneChangedEvt(CurrScene));
    }

    private void StartGameOverCoroutine()
    {
        if (_gameOverCoroutine != null)
        {
            Logger.Error?.Log("Starting game over routine while another is already running");
            StopCoroutine(_gameOverCoroutine);
        }

        Logger.Debug?.Log("Starting game over routine");
        _gameOverCoroutine = StartCoroutine(GameOverRoutine());
    }

    private IEnumerator GameOverRoutine()
    {
        // NOTE: this is counterintuitive, but we are fading the black screen in (going from opacity 0 to 1)
        yield return FadeIn(GAME_OVER_FADE_SCENE_TO_BLACK_DURATION);
        yield return FadeOut(GAME_OVER_FADE_HUD_TO_BLACK_DURATION, _uiHud);
        yield return FadeIn(GAME_OVER_FADE_IN_SCREEN_IMAGE_DURATION, _uiGameOver);

        _gameOverCoroutine = null;
    }

    private const float GAME_OVER_FADE_SCENE_TO_BLACK_DURATION = 2f;
    private const float GAME_OVER_FADE_HUD_TO_BLACK_DURATION = 1.5f;
    private const float GAME_OVER_FADE_SCREEN_IMAGE_LAG = 0.5f;
    private const float GAME_OVER_FADE_IN_SCREEN_IMAGE_DURATION = 1.5f;
    private const float DISPLAY_HUD_FADE_DURATION = 2f;
}
