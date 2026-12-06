# Optional / Missing Art For New Troll Enemies

The new enemy behaviours are implemented with the existing sprite sheets, so the game
builds and runs without any new files. One optional art asset makes the Bowser
jumpscare much better, and a second optional asset can replace the stretched piranha
plant art.

## 1. Bowser jumpscare (recommended)

Add a **huge** Bowser image here:

```
Content/Sprites/BowserJumpscare.png
```

Then add it to `Content/Content.mgcb` (the MGCB editor normally does this when the file is
added) and rebuild the content. It is loaded as:

```csharp
Content.Load<Texture2D>("Sprites/BowserJumpscare")
```

Suggested dimensions: 1920x1080 or larger, transparent PNG, Bowser centred so the
image reads as a full-screen scare. If the file is absent, `GameRenderer` falls back to
stretching the normal 32x32 Bowser frame from `enemiesSprites.png` across the screen, so
the feature still works.

## 2. Extra-long piranha plant (optional)

The extra-long piranha plant currently reuses the existing piranha plant frames and
stretches them vertically (2x) in `EnemyFactory.CreateLongEnemyIdSprite()`.

If you want dedicated tall art, add:

```
Content/Sprites/PiranhaPlantLong.png
```

and switch `EnemyFactory.CreateLongEnemyIdSprite()` to load it as
`Content.Load<Texture2D>("Sprites/PiranhaPlantLong")`, or extend
`PiranhaSpriteFactory` to read frames from that sheet. No missing-asset fallback is
needed because the existing art is stretched.

## 3. Optional jumpscare sound (optional)

The jumpscare itself is currently silent. The machine-gun Bowser reuses the existing
`Audio/SoundEffects/fire` effect, so no new audio is required. To add a dedicated scare
sting, add:

```
Content/Audio/SoundEffects/bowserjumpscare.wav
```

and play it with `SoundPlayer.Play("Audio/SoundEffects/bowserjumpscare")` from
`Level.UpdateEnemies` when `BowserJumpscare.Trigger()` fires.
