using System;
using UnityEngine;

public partial class Music
{
    private SongPart[] LoadSongParts(string resourcesPath)
    {
        var clips = Resources.LoadAll<AudioClip>(resourcesPath);
        Logger.Info?.Log($"Loading {clips.Length} music clips from {resourcesPath}");
        var asSongParts = new SongPart[clips.Length];
        for (var i = 0; i < clips.Length; i++)
        {
            var songPart = LoadSongPart(clips[i]);
            asSongParts[i] = songPart;
        }

        Array.Sort(asSongParts, (s1, s2) => s1.Index.CompareTo(s2.Index));
        return asSongParts;
    }

    private SongPart LoadSongPart(AudioClip clip)
    {
        var clipName = clip.name;
        var canLoop = clipName.EndsWith(LOOP_SUFFIX);
        var indexText = canLoop ? clipName[..^LOOP_SUFFIX.Length] : clipName;

        if (!int.TryParse(indexText, out var index))
        {
            throw Guard.Panic($"Invalid music clip name {clipName}. Expected format: 10.wav or 11_LOOP.wav");
        }

        var part = new SongPart(index, canLoop, clip);
        Logger.Debug?.Log($"Song part loaded {part}");
        return part;
    }

    private const string LOOP_SUFFIX = "_LOOP";
}
