using System.Collections.Generic;
using UnityEngine;

public class FlybySFX : SFXClip
{
    private readonly Queue<float> _spamQueue = new();

    public FlybySFX(string path, GameState gameState)
        : base(path, gameState) { }

    public void Play(Rocket rocket, Asteroid asteroid, AudioSource source)
    {
        if (GameState.CurrScene != GameState.Scene.IN_GAME || !TryRegisterPlay())
        {
            return;
        }

        source.volume = Mathf.Clamp01(VolumeBasedOnDistance(rocket, asteroid)) * 0.5f;
        source.pitch = Random.Range(_pitchRange.x, _pitchRange.y);
        source.panStereo = Random.Range(_panRange.x, _panRange.y);
        source.loop = false;
        source.PlayOneShot(Clip, source.volume);
    }

    private bool TryRegisterPlay()
    {
        var time = Time.time;
        while (_spamQueue.Count > 0 && time - _spamQueue.Peek() > SPAM_PERIOD_IN_SECS)
        {
            _spamQueue.Dequeue();
        }

        if (_spamQueue.Count >= MAX_FLYBY_PLAYS_IN_PERIOD)
        {
            return false;
        }

        _spamQueue.Enqueue(time);
        return true;
    }

    private static float VolumeBasedOnDistance(Rocket rocket, Asteroid asteroid)
    {
        var distanceSquared = Mathf.Clamp01(
            (rocket.transform.position - asteroid.transform.position).sqrMagnitude / SFX.MAX_AUDIBLE_DISTANCE_SQUARED
        );
        return Mathf.InverseLerp(SFX.MAX_AUDIBLE_DISTANCE_SQUARED, 0, distanceSquared);
    }

    private static readonly Vector2 _pitchRange = new(0.85f, 1.2f);
    private static readonly Vector2 _panRange = new(-0.8f, 0.8f);

    private const int MAX_FLYBY_PLAYS_IN_PERIOD = 3;
    private const float SPAM_PERIOD_IN_SECS = 2f;
}
