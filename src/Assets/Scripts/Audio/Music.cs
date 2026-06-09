using System;
using System.Collections.Generic;
using UnityEngine;

public partial class Music : GameBehavior
{
    // NOTE: we need two audio sources to ensure there are no gaps between the music parts
    [SerializeField]
    private AudioSource[] _audioSources = null!;
    private SongPart[] _songParts = null!;

    protected override void Init()
    {
        _songParts = LoadSongParts(MUSIC_DIR);
    }

    protected override IEnumerable<IDisposable> SubscribeEvents()
    {
        yield return Events.Subscribe<RocketInPositionToStartEvt>(StartGameplayMusic);
        yield return Events.Subscribe<GameOverEvt>(StopGameplayMusic);
    }

    private const string MUSIC_DIR = "Audio/Music";
}

public readonly struct SongPart
{
    public int Index { get; }
    public bool CanLoop { get; }
    public AudioClip Clip { get; }

    public SongPart(int index, bool canLoop, AudioClip clip)
    {
        Index = index;
        CanLoop = canLoop;
        Clip = clip;
    }

    public override string ToString()
    {
        return $"{Index} - {(CanLoop ? "LOOP" : "ONCE")}";
    }
}
