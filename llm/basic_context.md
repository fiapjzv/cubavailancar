# Project Context

- Unity 6 (using URP) - WebGL build
- Genre: Endless Runner / Rail Shooter
- Visual Style: Craftivism / Russian Constructivism
- Tone: Silly, politically sarcastic
- Lore: Cuban kid on a dream with its toy rocket flying to the moon
- Gameplay: Rocket dodges asteroids
- Architecture:
  - Events based system.
  - Publish event example:

  ```
    Events.Publish(new RocketCollidedWithAsteroidEvt(this, rocket));
  ```

  - Subscribe event example:

  ```
    protected override IEnumerable<IDisposable> SubscribeEvents()
    {
        yield return Events.Subscribe<MoveRocketIntentionEvt>(SteerRocket);
        yield return Events.Subscribe<RocketInPositionToStart>(StartGamePlay);
    }
  ```

- Code style:
  - private fields with leading \_ (underscore)
  - enum and const with CAPITAL_LETTERS
  - prefer var keyword over type prefixes
