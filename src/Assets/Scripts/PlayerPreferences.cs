public class PlayerPreferences
{
    public bool AudioOn { get; set; } = true;
    public float MasterVolume { get; set; } = 1f;

    public bool MusicOn { get; set; } = true;
    public float MusicVolume { get; set; } = 1f;

    public bool SFXOn { get; set; } = true;
    public float SFXVolume { get; set; } = 0.6f;

    public bool DialogOn { get; set; } = true;
    public float DialogVolume { get; set; } = 1f;
}
