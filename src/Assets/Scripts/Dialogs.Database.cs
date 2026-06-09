using System;
using System.Linq;
using UnityEngine;

public partial class Dialogs
{
    private DialogLine[] LoadBarks(string resourcesPath)
    {
        var clips = Resources.LoadAll<AudioClip>(resourcesPath);
        Logger.Info?.Log($"Loading {clips.Length} gameplay barks from {resourcesPath}");

        return clips.Select(clip => LoadBark(resourcesPath, clip)).ToArray();
    }

    private void LoadEventsBarks(string resourcesPath)
    {
        var gameOverClips = new[] { Guard.NotNull(Resources.Load<AudioClip>($"{resourcesPath}/game-over-1"), Logger) };
        Logger.Info?.Log($"Loading {gameOverClips.Length} game over barks from {resourcesPath}");

        _gameOverBarks = gameOverClips.Select(clip => LoadBark(resourcesPath, clip)).ToArray();
    }

    private DialogLine LoadBark(string resourcesPath, AudioClip clip)
    {
        var id = clip.name;
        var metadata = LoadBarkMetadata(resourcesPath, id);

        var dialog = new DialogLine(id, clip, metadata);
        Logger.Debug?.Log($"Dialog line loaded {dialog}");
        return dialog;
    }

    private static DialogMetadata LoadBarkMetadata(string resourcesPath, string id)
    {
        var metadataPath = $"{resourcesPath}/{id}";
        var json = Resources.Load<TextAsset>(metadataPath);

        if (json is null)
        {
            throw Guard.Panic($"Missing bark metadata sidecar at Resources/{metadataPath}.json");
        }

        try
        {
            return JsonUtility.FromJson<DialogMetadata>(json.text);
        }
        catch (Exception e)
        {
            throw Guard.Panic($"Error parsing dialog metadata on {metadataPath}: {e}");
        }
    }

    public class DialogMetadata
    {
        // NOTE: Unity JSON utilities only deserialize fields without case conversion
        // ReSharper disable once InconsistentNaming
        public DialogInterruptPolicy interruptPolicy;
        // ReSharper disable once InconsistentNaming
    }
}
