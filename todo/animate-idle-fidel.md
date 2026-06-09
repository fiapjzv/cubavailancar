No. That `@keyframes` / `animation-name` approach is CSS, not supported USS for your runtime case.

UI Toolkit USS supports **transitions**, not general looping CSS keyframe animations. Unity’s USS transitions animate
when a style value changes, such as when you add/remove a class, hover, or set a style from C#. They do not give you a
native infinite `@keyframes` idle dance loop in USS. Unity documents USS transitions as value changes over a duration,
triggered by style changes. ([Unity Documentation][1])

So for a looping idle dance, you still need a tiny scheduler in C#. Keep it simple and separate from the talking jitter.

Add a new idle scheduled item:

```csharp
private IVisualElementScheduledItem _fidelIdleDanceAnim = null!;
private bool _fidelIdleDanceToggle;
```

In `SetupFidel()`:

```csharp
_fidelIdleDanceAnim = _fidelTorsoEl.schedule.Execute(FidelIdleDance).Every(FIDEL_IDLE_DANCE_FRAME_MS);
```

Then make idle dance only affect the whole portrait while not talking:

```csharp
private void FidelIdleDance()
{
    if (_fidelIsTalking)
    {
        return;
    }

    _fidelIdleDanceToggle = !_fidelIdleDanceToggle;

    var y = _fidelIdleDanceToggle ? -2f : 0f;
    var rotate = _fidelIdleDanceToggle ? -1.5f : 1.5f;

    _fidelTorsoEl.style.translate = new Translate(0f, y);
    _fidelChinEl.style.translate = new Translate(0f, y);
    _fidelHeadEl.style.translate = new Translate(0f, y);

    _fidelTorsoEl.style.rotate = new Rotate(new Angle(rotate));
    _fidelChinEl.style.rotate = new Rotate(new Angle(rotate));
    _fidelHeadEl.style.rotate = new Rotate(new Angle(rotate));
}
```

Add the const:

```csharp
private const long FIDEL_IDLE_DANCE_FRAME_MS = 260;
```

Then in `StartFidelPartsAnimation`, pause idle before talking starts:

```csharp
_fidelIdleDanceAnim.Pause();
```

And in `PauseFidelPartsAnimation`, resume idle after resetting the talking pose:

```csharp
_fidelIdleDanceAnim.Resume();
```

One correction: do not use `_fidelTorsoEl.schedule.Execute(...)` if you want the idle dance to keep running while only
the torso is hidden/changed later. It is fine now, but semantically better to schedule it from the root:

```csharp
_fidelIdleDanceAnim = _uiDocument.rootVisualElement.schedule.Execute(FidelIdleDance).Every(FIDEL_IDLE_DANCE_FRAME_MS);
```

Keep USS responsible for scale transitions:

```css
.portrait {
  scale: 0.58 0.58;
  transform-origin: bottom right;

  transition-property: scale;
  transition-duration: 90ms;
  transition-timing-function: ease-out;
}

.portrait.talking {
  scale: 1 1;
}
```

Use C# for the repeating dance. That is the correct split in UI Toolkit: USS for state transitions, scheduler for loops.

[1]: https://docs.unity3d.com/6000.3/Documentation/Manual/UIE-Transitions.html?utm_source=chatgpt.com "USS transition"
