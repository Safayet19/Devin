# Cyber Strike — Setup Guide

This guide takes you from a freshly-cloned repo to a runnable game inside the
Unity Editor.

## 1. Install Unity

- Install [Unity Hub](https://unity.com/download).
- Install **Unity 2022.3 LTS** (recommended: 2022.3.40f1 to match
  `ProjectSettings/ProjectVersion.txt`). Add the **Android Build Support**
  module, which bundles OpenJDK, Android SDK, and Android NDK.
- Optional but recommended: **Visual Studio 2022 Community** or **JetBrains
  Rider** for C# IntelliSense.

## 2. Open the project

1. Open Unity Hub → *Add project from disk* → select this repo's root folder
   (the folder containing `Assets/`, `Packages/`, `ProjectSettings/`).
2. Let Unity import everything. The first import can take 5–15 minutes as it
   resolves packages from `Packages/manifest.json`, generates `.meta` files,
   and compiles all scripts.

If you see compile errors, make sure:
- You are on Unity 2022.3 LTS (not 2021 or 2023).
- TextMeshPro Essential Resources are imported (Unity will prompt the first
  time you open a scene that uses TMP — click *Import TMP Essentials*).

## 3. Project tags & layers

Open `Edit > Project Settings > Tags and Layers` and add:

**Tags**
- `Player`
- `Enemy`
- `Pickup`

**Layers**
- `Player` (used for collision ignores / enemy line-of-sight)
- `Enemy`
- `Ground`
- `Weapon`
- `Projectile`

Set up a Physics Layer Collision Matrix so `Projectile` does not collide with
`Projectile`, and `Enemy` bullets don't collide with `Enemy`.

## 4. Import art & audio

This repo doesn't ship with 3D models, textures, or audio. Recommended free
sources:

- Player + enemy humanoid rigs and animations: <https://www.mixamo.com>
- Weapons / low-poly props: <https://kenney.nl/assets>
- Sound effects + music: <https://freesound.org> or Unity Asset Store
  ("Sci-fi Weapon Sounds", "Cyberpunk Music Pack", etc.)

Drop them into:
- Models → `Assets/Art/`
- Textures/materials → `Assets/Materials/`
- Audio clips → `Assets/Audio/`
- Animator controllers + clips → `Assets/Animations/`

## 5. ScriptableObject data

Create weapon assets via `Assets > Create > CyberStrike > Weapon Data`:

| File | weaponId | category | damage | fireRate | mag | unlockCost |
| --- | --- | --- | --- | --- | --- | --- |
| `Pistol.asset` | `pistol` | Pistol | 18 | 4 | 12 | 0 (default) |
| `Rifle.asset` | `rifle` | Rifle | 16 | 10 | 30 | 500 |
| `Shotgun.asset` | `shotgun` | Shotgun | 9 (×6 pellets) | 1.2 | 6 | 1000 |
| `Sniper.asset` | `sniper` | Sniper | 85 | 0.8 | 5 | 1500 |
| `GrenadeLauncher.asset` | `grenadeLauncher` | GrenadeLauncher | 0 (uses explosion 120) | 0.7 | 3 | 3000 |

Place them in `Assets/Resources/WeaponData/`.

Create enemy assets via `Assets > Create > CyberStrike > Enemy Data`:

| File | enemyId | archetype | health | speed | damage | coin |
| --- | --- | --- | --- | --- | --- | --- |
| `MeleeRobot.asset` | `melee_robot` | Melee | 60 | 3.5 | 10 | 5 |
| `RangedRobot.asset` | `ranged_robot` | Ranged | 45 | 2.8 | 8 | 8 |
| `HeavyRobot.asset` | `heavy_robot` | Heavy | 200 | 1.6 | 22 | 20 |

Place them in `Assets/Resources/EnemyData/`.

## 6. Player prefab

1. In an empty scene, create a root `GameObject` named `Player`.
2. Add these components to the root:
   - `CharacterController` (height 1.8, radius 0.35, center Y = 0.9).
   - `Rigidbody` is NOT required (CharacterController is sufficient).
   - `PlayerController` (CyberStrike.Player.PlayerController).
   - `PlayerHealth` with Max HP 100.
   - `PlayerInput` (CyberStrike.Player.PlayerInput).
   - `PlayerInventory`.
   - `PlayerDeathHandler`.
   - Tag it **Player**, layer **Player**.
3. Add a child `Model` with your imported humanoid rig and `Animator`.
   Add `PlayerAnimator` to the model.
4. Add a child `WeaponRig` at shoulder height. Under it, add one empty for each
   weapon (Pistol, Rifle, Shotgun, Sniper, GrenadeLauncher).
   - On each weapon child, add either `HitscanWeapon` (pistol/rifle/shotgun/
     sniper) or `ProjectileWeapon` (grenade launcher).
   - Assign the matching `WeaponData` ScriptableObject.
   - Assign the `Muzzle` transform (empty at the end of the barrel).
5. Add `WeaponSwitcher` to `WeaponRig` and drag all weapon components into
   its `slots` list in the order you want them cycled.
6. Save the `Player` object as a prefab in `Assets/Prefabs/`.

## 7. Camera rig

1. Create an empty `CameraRig` in the scene. Set its position to the
   player's shoulder.
2. Parent `Main Camera` to `CameraRig`.
3. Add `ThirdPersonCamera` to `Main Camera`. Assign `target = Player`'s
   shoulder transform, and the `PlayerInput` component.
4. Add `CameraShake` to `Main Camera`.

## 8. UI canvas (mobile)

Create a `Canvas` with:
- Render Mode: Screen Space - Overlay
- UI Scale Mode: Scale With Screen Size (reference 1080×1920, portrait or landscape as desired).

Children:

- `MoveJoystickBackground` (bottom-left). Add `Joystick`; assign its
  `background` and `handle` children.
- `LookArea` (right half of screen, transparent image so it receives touches).
  Add `TouchLookArea`.
- `FireButton`, `ReloadButton`, `WeaponSwitchButton`, `JumpButton`,
  `DodgeButton`. On their `Button` / `EventTrigger`, call
  `PlayerInput.SetFireHeld(true/false)`, `PlayerInput.QueueReload()`,
  `PlayerInput.QueueWeaponSwitch()`, `PlayerInput.QueueJump()`,
  `PlayerInput.QueueDodge()` respectively.
- `HealthBar` (Image Filled), hooked to `HealthBarUI`.
- `Ammo` text group, hooked to `AmmoUI`.
- `Coin` text, hooked to `CoinUI`.
- `Weapon` label, hooked to `WeaponUI`.
- `PausePanel`, `GameOverPanel`, `VictoryPanel` (inactive by default).
- `HUDController` on the Canvas, wiring `hudRoot`, `pauseRoot`,
  `gameOverRoot`, `victoryRoot`.

See [`UI_SETUP.md`](UI_SETUP.md) for a detailed hierarchy.

## 9. Managers scene

Create a `_Managers` scene (or a persistent root in your MainMenu scene) with:

- `GameManager`
- `SceneLoader`
- `AudioManager` (assign a Sound Library ScriptableObject)
- `PoolManager`
- `AdsManager`
- `IAPManager`
- `ScoreManager`

These are all `Singleton<T>` and survive scene transitions.

## 10. Build scenes

Open `File > Build Settings` and add, in order:

1. `Assets/Scenes/MainMenu.unity`
2. `Assets/Scenes/LevelSelect.unity`
3. `Assets/Scenes/Gameplay.unity`
4. `Assets/Scenes/Survival.unity`

## 11. NavMesh for AI

Open each gameplay scene. Mark static level geometry as *Navigation Static*
(`Window > AI > Navigation`). Bake the NavMesh so `EnemyAI`'s NavMeshAgent
can path to the player.

## 12. Hit the Play button

Press Play in the Editor. Use the joystick + fire button on the Game view (or
connect a device via Unity Remote for real touch input).

Continue to [`ANDROID_BUILD.md`](ANDROID_BUILD.md) to produce an APK/AAB.
