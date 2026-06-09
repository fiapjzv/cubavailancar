using UnityEngine.UIElements;

public partial class MainMenuScreen
{
    private void BindQuitButton(VisualElement root)
    {
        var quitButton = Guard.ElementIsPresent<Button>(root, "quit-btn", Logger);
        quitButton.RegisterCallback<ClickEvent>(PressQuitButton);
    }

    private void PressQuitButton(ClickEvent clickEvt)
    {
        Logger.Debug?.Log($"{QUIT_REASON} - {clickEvt}");
        // TODO: confirm modal
        Events.Publish(new QuitEvent(QUIT_REASON));
    }

    const string QUIT_REASON = "Main menu quit button clicked";
}
