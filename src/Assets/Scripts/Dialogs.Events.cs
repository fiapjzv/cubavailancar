public readonly struct PlayGameplayAudioBarkEvt
{
    public DialogLine Dialog { get; }
    public float Duration { get; }

    public PlayGameplayAudioBarkEvt(DialogLine dialog, float duration)
    {
        Dialog = dialog;
        Duration = duration;
    }
}
