using System;
using System.Collections.Generic;
using UnityEngine;

public partial class Dialogs : GameBehavior
{
    [SerializeField]
    private AudioSource _audioSource = null!;

    private DialogLine[] _gameplayBarks = null!;

    protected override void Init()
    {
        _gameplayBarks = LoadBarks(BASE_DIALOGS_DIR + BARKS_DIR);
        LoadEventsBarks(BASE_DIALOGS_DIR + EVENT_BARKS_DIR);
    }

    protected override IEnumerable<IDisposable> SubscribeEvents()
    {
        // yield return Events.Subscribe<RocketInPositionToStartEvt>(StartTutorialScene);
        yield return Events.Subscribe<RocketInPositionToStartEvt>(SetGameStarted);
        yield return Events.Subscribe<RocketInPositionToStartEvt>(StartRandomBarks);
        yield return Events.Subscribe<GameOverEvt>(StopRandomBarks);
        yield return Events.Subscribe<GameOverEvt>(PlayGameOverBark);
        yield return Events.Subscribe<PlayGameplayAudioBarkEvt>(PlayGameplayAudioBark);
    }

    private const string BASE_DIALOGS_DIR = "Audio/Dialogs/";
    private const string BARKS_DIR = "gameplay-barks";
    private const string EVENT_BARKS_DIR = "event-barks";
}

public readonly struct DialogLine
{
    public string Id { get; }
    public AudioClip Clip { get; }
    public DialogInterruptPolicy InterruptPolicy { get; }
    public DialogCharacter Character { get; }

    public DialogLine(string id, AudioClip clip, Dialogs.DialogMetadata metadata)
    {
        Id = id;
        Clip = clip;
        InterruptPolicy = metadata.interruptPolicy;
        Character = DialogCharacter.FIDEL;
    }

    public override string ToString()
    {
        return $"{Id} - {InterruptPolicy}";
    }
}

public enum DialogInterruptPolicy
{
    // NOTE: this will be deserialized by Unity.JsonUtility that is very limited
    //       DO NOT REORDER THIS ENUM (only append items)
    NEVER,
    ALWAYS,
}

public enum DialogCharacter
{
    // TODO: add Juanito lines
    // NOTE: this will be deserialized by Unity.JsonUtility that is very limited
    //       DO NOT REORDER THIS ENUM (only append items)
    FIDEL,
}
