using UnityEngine;
using UnityEngine.Audio;

public class AudioMixerVolume : GameBehavior
{
    [SerializeField]
    private AudioMixer _mixer = null!;

    protected override void Init()
    {
        Guard.NotNull(_mixer, Logger);

        ApplyVolumes();
    }

    public void ApplyVolumes()
    {
        var masterVolume = PlayerPreferences.AudioOn ? PlayerPreferences.MasterVolume : 0f;
        _mixer.SetFloat(MASTER_VOLUME_PARAM, LinearToDecibels(masterVolume));

        var musicVolume = PlayerPreferences.MusicOn ? PlayerPreferences.MusicVolume : 0f;
        _mixer.SetFloat(MUSIC_VOLUME_PARAM, LinearToDecibels(musicVolume));

        var dialogVolume = PlayerPreferences.DialogOn ? PlayerPreferences.DialogVolume : 0f;
        _mixer.SetFloat(DIALOG_VOLUME_PARAM, LinearToDecibels(dialogVolume));

        var sfxVolume = PlayerPreferences.SFXOn ? PlayerPreferences.SFXVolume : 0f;
        _mixer.SetFloat(SFX_VOLUME_PARAM, LinearToDecibels(sfxVolume));
    }

    private static float LinearToDecibels(float volume)
    {
        if (volume <= 0f)
        {
            return MIN_VOLUME_DECIBELS;
        }

        return Mathf.Log10(Mathf.Clamp01(volume)) * DECIBELS_MULTIPLIER;
    }

    private const string MASTER_VOLUME_PARAM = "MASTER_VOLUME";
    private const string MUSIC_VOLUME_PARAM = "MUSIC_VOLUME";
    private const string DIALOG_VOLUME_PARAM = "DIALOG_VOLUME";
    private const string SFX_VOLUME_PARAM = "SFX_VOLUME";

    private const float MIN_VOLUME_DECIBELS = -80f;
    private const float DECIBELS_MULTIPLIER = 20f;
}
