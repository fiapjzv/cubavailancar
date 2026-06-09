using UnityEngine;

public class GameOverSFX : SFXClip
{
    private bool _played;

    public GameOverSFX(string path, GameState gameState)
        : base(path, gameState) { }

    public void Play(AudioSource source)
    {
        if (_played)
        {
            return;
        }
        _played = true;

        source.volume = 1;
        source.pitch = Random.Range(_pitchRange.x, _pitchRange.y);
        source.panStereo = Random.Range(_panRange.x, _panRange.y);
        source.loop = false;
        source.PlayOneShot(Clip, source.volume);
    }

    public void RestartGame(RocketInPositionToStartEvt obj)
    {
        _played = false;
    }

    private static readonly Vector2 _pitchRange = new(0.85f, 1.2f);
    private static readonly Vector2 _panRange = new(-0.8f, 0.8f);
}
