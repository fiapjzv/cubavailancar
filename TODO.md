# FINAL TASKS FOR RELEASE

## MANDATORY

- [ ] Start screen
- [ ] Victory screen
  - [ ] FUN: victory animation
- [ ] Game over screen
  - [x] stop music
  - [x] stop barks
  - [x] game over shout
  - [x] game over sfx
  - [x] fade out
  - [x] stop controls
  - [ ] rocket fells out of screen
  - [ ] fade in with game over image overlay
  - [ ] play again button
- [ ] credits page

- [ ] index.html (hosting page: (Title, description, thumbnail)
- [ ] web build

- [x] BUG: bizarre transparency on
- [x] BUG: Allow control only after start animation is over
- [ ] BUG: refactor asteroid mesh randomization
- [ ] BUG: Simplify flyby distance logic

- [x] Fidel hide / show
- [x] chat box
  - [x] display

- [ ] FUN: Star speed on level

- [ ] SFX:
  - [ ] asteroid impact with rocket
  - [ ] asteroid impact with other
  - [ ] random beeps
  - [ ] take note of C0 license (also dialogs)

- [ ] PERF: For tiny barks, enable preload. (see more bellow)
- [ ] mute
- AUDIO
  - [ ] remove silence from "enfrenar audio"

- [ ] FUN: DIALOG LETTERS
- [ ] Release: Upload index.html and WebGL build data

## NICE TO HAVE

- [ ] FUN: Speed lines
- [ ] FUN: Skybox hue on level
- [ ] PERF: star particle as 2D billboards
- [ ] PERF: disable unnecessary cast shadows on objects
- [ ] PERF: strip unneeded alpha channels from textures
- [ ] PERF: Run Performance Test Report (see more bellow)

- [ ] bundle optimization
- [ ] AUDIO: mix for real (remove hardcoded constant multipliers from volume - commit 0d62429)

- [ ] BUG: disable asteroid collision after game grid Z

- [ ] GAME: story mode (10min)
- [ ] GAME: endless

## IF THERE IS ANY TIME LEFT (probably won't)

- [ ] FUN: animate idle fidel
- [ ] FUN: Add eventual twirls
- [ ] FUN: barks based on events
  - [ ] FUN: Collect and display statistics on victory
- [ ] GAME: Visual alert if asteroid is next
- [ ] HUD: Apply pee texture and pee top
- [ ] AUDIO: Mix audio properly (remove hardcoded multipliers)
- [ ] UI: Settings page
- [ ] AUDIO: Add space ambience / replace music with silence
  - [ ] restrict max text size to 180 characters
- [ ] RENDER: Apply color correction for yellow explosion frames

## ONLY ON THE NEXT BUILD (won't do today)

- [ ] cutscenes
  - [ ] game over cutscene
  - [ ] victory cutscene
- [ ] tutorial
- [ ] FIDEL: chromatic aberration
- [ ] FIDEL: distortion
- [ ] FUN: moments of silence
- [ ] FUN: barks based on level
- [ ] FUN: Calculate pee bar incline based on grid position
- [ ] game over audio not compressed like the others

# OLD TODO

- [x] fix depth sensation
  - [x] try ortographic camera
  - [x] widen the FOV
  - [x] cone of light from rocket tip + spotlight
  - [x] camera movement
- [x] space fog:
      https://es.vecteezy.com/arte-vectorial/19522010-astronauta-de-dibujos-animados-en-el-espacio-ultraterrestre-paisaje-galactico
- [x] ensure UV on the start
- [x] fix multiple input controls
- [ ] asteroids
  - [x] basic spawn (one at a time)
  - [x] basic material
  - [x] basic movement
  - [x] basic rotation
  - [x] accell after rocket plane
  - [x] asteroid collision
  - [x] collision with rocket
  - [x] multiple speeds
  - [x] interesting material
  - [x] material
  - [x] more white in newspaper asteroids
- [x] wobble per damage
  - [x] regular wobble => vibrancy
- [ ] Fidel's commentary UI
- [ ] star particle as 2D billboards
- [ ] star model with rounded corners (for stars hanging from the ceiling)
- [x] flat shading on all polygons
- [ ] alert if asteroid is next
- [ ] validation
  - [ ] camera should be pointing into positive z, from negative z without any angle

- [ ] render
  - [x] headlight fade
  - [x] ignore materials coming from blender (see on your raw .fbx (Inspector panel) => Materials tab => Material
        Creation Mode to None)
  - [x] fix: particles under outline
  - [ ] color correction yellow explosion frames

- [ ] gameplay
  - [x] improve spacial perception with camera position (https://www.youtube.com/shorts/ssjZ91hkEkc)
  - [ ] 3 levels

- [ ] fun factor
  - [ ] eventual twirls

- [ ] script
  - [-] gameplay walk-through lines
  - [-] end game lines

- [x] build and make sure it is light enough

- [x] visual
  - [x] PBR Map Separation: (metal tin, matte cardboard, glass window) material in Unity reflect light the exact same.
  - [x] turn wobble into vibration
  - [x] use real cuban seals on the rocket (over the current one)

- [ ] bugs
  - [x] mesh edit not working on WebGL
  - [x] outline not good enough on WebGL
  - [ ] not running on firefox
  - [ ] allow control only when start anim is over
  - [x] pool size overflow after a while (asteroids)
  - [ ] max text size => 180 chars

- [ ] perf
  - [ ] Performance Test Report
    - High Maximums (Spikes): If your Average frame time is 16ms (60 FPS), but your Max is 150ms, your game is
      stuttering. You need to find out what happened on that specific frame.
    - High Standard Deviation: This means your game's performance is highly inconsistent. A smooth game has a low
      standard deviation (every frame takes roughly the same amount of time to render).
    - High GC (Garbage Collection) Allocations
  - [ ] check for cast shadows
  - [ ] check for not needed alpha in textures

- [ ]

- [-] limitations
  - [-] do not use delay

- [-] centralize references to time in rocket

- [ ] hud
  - [x] pee bar texture
  - [x] pee bar increase
  - [x] pee meter over the liquid
  - [ ] pee texture
  - [ ] pee top
  - [ ] pee bar incline based on grid pos

- [ ] collect statistics to show on victory
- [x] review asteroid mesh randomization

```

```

- [] audio
  - [ ] For tiny barks, enable preload. In the clip importer, enable “Preload Audio Data”. For WebGL and short barks,
        that is the safer default.
  - [ ] mix for real (remove hardcoded constant multipliers from volume - commit 0d62429)
  - [ ] replace music with silence for a while and add space sound
