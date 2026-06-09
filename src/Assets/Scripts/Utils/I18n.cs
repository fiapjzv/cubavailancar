using System.Collections.Generic;

/// <summary>Text internationalization service.</summary>
public interface I18N
{
    /// <summary>Current game language.</summary>
    Lang Lang { get; }

    /// <summary>
    /// Contacts the server to fetch a group of keys and translations <see cref="I18nSection" />.
    /// </summary>
    Result<I18nSection> ForSection(string sectionKey);
}

/// <summary>
/// Contacts the server or a local file cache to load translations in the player's language.
/// </summary>
public partial class I18NImpl : I18N
{
    /// <inheritdoc/>
    public Lang Lang { get; private set; }

    private readonly IGameLogger _logger;
    private readonly Dictionary<string, I18nSection> _loadedSections = new();

    public I18NImpl(IEvents events, IGameLogger? logger = null)
    {
        // TODO: get player locale
        Lang = Lang.PT_BR;
        _logger = logger ?? NullLogger.Instance;
    }

    // TODO: change locale with event
    // /// <inheritdoc/>
    // public void ChangeLocale(string locale)
    // {
    //      // TODO: reset local cache
    //      var error = $"Implement {nameof(I18nImpl)}.{nameof(ChangeLocale)}!";
    //      _logger.Error?.Log(error);
    //      throw new NotImplementedException(error);
    // }
}
