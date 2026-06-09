using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public partial class HUD : GameBehavior
{
    [SerializeField]
    private Bladder _bladder = null!;

    [SerializeField]
    private UIDocument _uiDocument = null!;

    protected override void Init()
    {
        Guard.NotNull(_uiDocument, Logger);
        Guard.NotNull(_bladder, Logger);

        var root = _uiDocument.rootVisualElement;

        SetupPortraitChromaticAberration();
        SetupBoy(root);
        SetupPeeFill(root);
        SetupFidel(root);
        SetupDialogBox(root);
    }

    public void Start()
    {
        StartPeeBoyShake();
    }

    protected override IEnumerable<IDisposable> SubscribeEvents()
    {
        yield return Events.Subscribe<BlatterFilledEvt>(IncreasePeeBar);
        yield return Events.Subscribe<GameOverEvt>(StopPeeBoyShake);
        yield return Events.Subscribe<PlayGameplayAudioBarkEvt>(StartFidelAnimationOnBark);
        yield return Events.Subscribe<PlayGameplayAudioBarkEvt>(DisplayDialogBoxLabel);
    }

    private const string PEE_FILL_EL = "pee-fill";
    private const string PEE_BOY_EL = "pee-boy";

    private const string DIALOG_BOX_EL = "dialog-box";
    private const string DIALOG_BOX_LABEL_EL = "dialog-box-label";

    private const string FIDEL_HEAD_EL = "portrait-head";
    private const string FIDEL_CHIN_EL = "portrait-chin";
    private const string FIDEL_TORSO_EL = "portrait-torso";
}
