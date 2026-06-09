using UnityEngine;
using UnityEngine.UIElements;

public class I18NLabels : GameBehavior
{
    private I18N _i18N = null!;
    private VisualElement _root = null!;

    [SerializeField]
    private string _i18NSection = null!;
    private bool _alreadyTranslated;

    protected override void Init()
    {
        Guard.NotNull(_i18NSection, Logger);
        _i18N = Guard.NotNull(Service.Get<I18N>(), Logger);
        _root = Guard.NotNull(GetComponent<UIDocument>(), Logger).rootVisualElement;
    }

    protected override void WhenEnabled()
    {
        if (_alreadyTranslated)
        {
            return;
        }

        LoadI18NSection();
        _alreadyTranslated = true;
    }

    private void LoadI18NSection()
    {
        var findSection = _i18N.ForSection(_i18NSection);
        if (!findSection.IsOk(out var section, out var error))
        {
            throw Guard.Panic($"Could not find i18n section {_i18NSection}: {error}");
        }

        foreach (var label in _root.Query<TextElement>().ToList())
        {
            var text = label.text;

            // NOTE: text might be empty for nested elements (ex. a Button with a Label inside)
            if (string.IsNullOrEmpty(text))
            {
                continue;
            }

            var result = section.Label(text);
            if (result.IsOk(out var translated, out error))
            {
                Logger.Debug?.Log($"Got translation for {text}: {translated}");
                label.text = translated;
            }
            else
            {
                label.text = $"[{text}]";
                Logger.Error?.Log(error);
            }
        }
    }
}
