# Testing Checklist

Run through this before every release build.

## Smoke (every commit)

- [ ] Project opens in Unity 2022.3 LTS without compile errors.
- [ ] MainMenu scene loads.
- [ ] Pressing *Campaign* opens LevelSelect; *Survival* loads the Survival
      scene.

## Player controls

- [ ] Joystick moves player in all 8 directions.
- [ ] Movement is relative to camera (pushing up always moves away from camera).
- [ ] Look area rotates camera smoothly; does not "jump" when a second finger
      touches the screen.
- [ ] Fire button holds → auto weapons fire continuously; semi weapons fire
      once per tap.
- [ ] Reload plays animation, refills magazine from reserve.
- [ ] Weapon switch cycles through unlocked weapons only.
- [ ] Jump works only when grounded.
- [ ] Dodge respects cooldown.

## Combat

- [ ] Bullets register hits on enemies (hit VFX + damage).
- [ ] Headshot hitbox deals bonus damage (see `HeadshotMarker`).
- [ ] Shotgun fires `pelletsPerShot` pellets with spread.
- [ ] Grenade launcher projectile arcs, explodes on impact, damages in radius.
- [ ] Reserve ammo drops correctly; empty-click plays `emptyClip`.

## Enemies

- [ ] Enemies spawn at spawn points without floating.
- [ ] Enemies path around obstacles (NavMesh baked).
- [ ] Melee enemies attack when in range; ranged enemies fire projectiles.
- [ ] Enemies die cleanly and drop coins.
- [ ] Wave counter advances after all enemies die.

## Economy & persistence

- [ ] Coins persist across scene loads.
- [ ] Weapons stay unlocked after app restart.
- [ ] Upgrades (damage/magazine) apply in the next level.
- [ ] Best survival wave updates correctly.

## UI

- [ ] Health bar updates on damage and fills on respawn.
- [ ] Ammo UI shows correct mag/reserve on equip and on fire.
- [ ] Coin counter updates with animated increment.
- [ ] Pause menu freezes gameplay (`Time.timeScale = 0`).
- [ ] Game Over screen shows on death with Retry + Main Menu buttons.
- [ ] Victory screen appears after campaign level completion.

## Performance targets

- [ ] 60 FPS on mid-range Android (Snapdragon 7-series / Pixel 6a and up).
- [ ] ≥ 30 FPS on low-end (Snapdragon 4-series).
- [ ] No GC spikes > 2 ms in typical play (use Unity Profiler).
- [ ] Draw calls < 300 on mobile; batches enabled.
- [ ] Main thread < 16 ms / frame during peak combat.

## Audio

- [ ] Weapon fire SFX play at correct pitch with variance.
- [ ] Reload SFX plays once per reload.
- [ ] Background music plays in MainMenu and Gameplay.
- [ ] Settings volume sliders persist and actually attenuate output.

## Save system

- [ ] First launch creates a fresh save.
- [ ] Settings toggles write to `save.json` (check
      `Application.persistentDataPath`).
- [ ] `SaveSystem.ResetToDefaults` wipes progress.

## Android build

- [ ] APK signs and installs on a real device.
- [ ] No black screen at launch.
- [ ] Touch input works on 18:9+ aspect ratios.
- [ ] Safe-area padding works on notched devices.
- [ ] App backgrounds/foregrounds without crashing.
- [ ] Hardware back button opens pause menu.

## Monetization

- [ ] Rewarded ad button is hidden when no ad is loaded.
- [ ] Rewarded ad grants coins only on completion (not on user cancel).
- [ ] IAP products list populates from `IAPManager.Catalogue`.
- [ ] Stub IAP purchases grant coins in development builds.
