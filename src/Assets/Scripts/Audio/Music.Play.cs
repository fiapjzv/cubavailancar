using System.Collections;
using UnityEngine;

public partial class Music
{
    private Coroutine? _scheduleNextPartCoroutine;
    private static readonly WaitForSeconds _scheduleNextPartWait = new(MUSIC_PART_SCHEDULE_FRAME_WAIT_IN_SECS);

    private float _fadeVolumeFactor = 1f;
    private Coroutine? _fadeOutCoroutine;

    private int _currSongPart;
    private int _nextAudioSource;
    private int _nextSongPart;
    private double _scheduledUntil;

    private void PlayMusic()
    {
        if (_scheduleNextPartCoroutine is not null)
        {
            StopCoroutine(_scheduleNextPartCoroutine);
            Logger.Error?.Log("Should not start music when another music coroutine is already running.");
        }

        _scheduledUntil = AudioSettings.dspTime + MUSIC_SCHEDULE_LOOK_AHEAD_SECS;
        if (_songParts.Length == 0)
        {
            throw Guard.Panic("Cannot play music: no song parts were loaded.");
        }

        _scheduleNextPartCoroutine = StartCoroutine(ScheduleMusicParts());
    }

    private IEnumerator ScheduleMusicParts()
    {
        Logger.Debug?.Log("Starting music playback.");

        while (PlayerPreferences.MusicOn)
        {
            var weHaveTimeUntilNextPart = AudioSettings.dspTime + MUSIC_SCHEDULE_LOOK_AHEAD_SECS < _scheduledUntil;
            if (weHaveTimeUntilNextPart)
            {
                yield return _scheduleNextPartWait;
                continue;
            }

            ScheduleNextMusicPart();
            yield return _scheduleNextPartWait;
        }
    }

    private void ScheduleNextMusicPart()
    {
        var nextAudioSource = _audioSources[_nextAudioSource];
        var nextPart = _songParts[_nextSongPart];
        var nextPartStartTime = _scheduledUntil;

        var partLength = nextPart.Clip.length;
        var loopCount = nextPart.CanLoop ? Random.Range(MUSIC_MIN_LOOP_COUNT, MUSIC_MAX_LOOP_COUNT) : 1;
        var nextPartEndTime = nextPartStartTime + loopCount * partLength;

        ScheduleMusicPart(nextAudioSource, nextPart, nextPartStartTime, nextPartEndTime, loopCount);

        _scheduledUntil = nextPartEndTime;
        _nextSongPart = Next(_nextSongPart, _songParts);
        _nextAudioSource = Next(_nextAudioSource, _audioSources);
    }

    private void ScheduleMusicPart(AudioSource source, SongPart part, double startTime, double endTime, int loopCout)
    {
        Logger.Debug?.Log($"Scheduling music part ({part})x{loopCout} from {startTime} to {endTime} @ {source}");

        source.volume = _fadeVolumeFactor;
        source.Stop();
        source.clip = part.Clip;
        source.loop = part.CanLoop;
        source.PlayScheduled(startTime);
        source.SetScheduledEndTime(endTime);
    }

    private void FadeOutMusic()
    {
        if (_fadeOutCoroutine is not null)
        {
            StopCoroutine(_fadeOutCoroutine);
            Logger.Error?.Log("Fade out music starting over another!");
        }

        _fadeOutCoroutine = StartCoroutine(FadeOutMusicCoroutine());
    }

    private IEnumerator FadeOutMusicCoroutine()
    {
        var elapsed = 0f;

        while (elapsed < MUSIC_FADE_OUT_SECS)
        {
            elapsed += Time.unscaledDeltaTime;
            var t = Mathf.Clamp01(elapsed / MUSIC_FADE_OUT_SECS);
            _fadeVolumeFactor = 1f - t;

            for (var i = 0; i < _audioSources.Length; i++)
            {
                _audioSources[i].volume = _fadeVolumeFactor;
            }
            yield return null;
        }

        foreach (var source in _audioSources)
        {
            source.volume = 0f;
            source.Stop();
        }

        _fadeOutCoroutine = null;
    }

    private static int Next<T>(int currIdx, T[] array) => (currIdx + 1) % array.Length;

    private const int MUSIC_MIN_LOOP_COUNT = 2;
    private const int MUSIC_MAX_LOOP_COUNT = 6;

    private const double MUSIC_SCHEDULE_LOOK_AHEAD_SECS = 5.0;
    private const float MUSIC_PART_SCHEDULE_FRAME_WAIT_IN_SECS = (float)MUSIC_SCHEDULE_LOOK_AHEAD_SECS / 2;

    private const float MUSIC_FADE_OUT_SECS = 1.5f;
}
