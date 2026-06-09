using UnityEngine.UIElements;

public partial class MainMenuScreen : GameBehavior
{
    protected override void Init()
    {
        var uiDocument = Guard.NotNull(GetComponent<UIDocument>(), Logger);
        var root = uiDocument.rootVisualElement;

        // BindStartButton(root);
        // BindSettingsButton(root);
        BindQuitButton(root);
    }
}
