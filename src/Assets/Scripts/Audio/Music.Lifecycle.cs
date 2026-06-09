public partial class Music
{
    private void StartGameplayMusic(RocketInPositionToStartEvt _)
    {
        _fadeVolumeFactor = 1.0f;
        PlayMusic();
    }

    private void StopGameplayMusic(GameOverEvt _)
    {
        FadeOutMusic();
    }
}
