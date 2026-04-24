# UI Setup Guide

Exact hierarchy + wiring for each canvas. Use this as a checklist.

## Main Menu scene canvas

```
MainCanvas (Canvas, CanvasScaler=ScaleWithScreen 1080x1920)
 ├─ TitleImage                 (Image)
 ├─ ButtonColumn (VerticalLayoutGroup)
 │   ├─ CampaignButton          (Button) → MainMenuUI.OnCampaignButton
 │   ├─ SurvivalButton          (Button) → MainMenuUI.OnSurvivalButton
 │   ├─ ShopButton              (Button) → opens WeaponShopPanel
 │   ├─ SettingsButton          (Button) → opens SettingsPanel
 │   └─ QuitButton              (Button) → MainMenuUI.OnQuitButton
 ├─ WeaponShopPanel (inactive)
 │   └─ WeaponShopUI component wired to a rowPrefab + listRoot
 └─ SettingsPanel   (inactive)
     └─ SettingsUI component wired to 3x Slider + 1x Toggle
```

## Level Select scene canvas

```
MainCanvas
 ├─ ScrollView
 │   └─ Content (GridLayoutGroup, tag=ListRoot)
 │       └─ (runtime-populated level buttons)
 ├─ BackButton → LevelSelectUI.OnBackButton
 └─ LevelSelectUI (component on root)
```

## Gameplay HUD canvas

```
MainCanvas
 ├─ HUDRoot
 │   ├─ MoveJoystickBg (Image)            → Joystick
 │   │    └─ Handle (Image)
 │   ├─ LookArea (Image alpha=0)          → TouchLookArea
 │   ├─ FireButton (Button + EventTrigger PointerDown/Up) → PlayerInput.SetFireHeld
 │   ├─ ReloadButton (Button) → PlayerInput.QueueReload
 │   ├─ WeaponSwitchButton (Button) → PlayerInput.QueueWeaponSwitch
 │   ├─ JumpButton (Button) → PlayerInput.QueueJump
 │   ├─ DodgeButton (Button) → PlayerInput.QueueDodge
 │   ├─ PauseButton (Button) → GameManager.Pause
 │   ├─ HealthGroup
 │   │   └─ Fill (Image Filled)           → HealthBarUI.fillImage
 │   ├─ AmmoGroup
 │   │   ├─ MagText (TMP_Text)            → AmmoUI.magText
 │   │   ├─ ReserveText (TMP_Text)        → AmmoUI.reserveText
 │   │   └─ WeaponText (TMP_Text)         → AmmoUI.weaponText
 │   └─ CoinGroup
 │       └─ CoinText (TMP_Text)           → CoinUI.coinText
 │
 ├─ PausePanel (inactive) → PauseMenuUI
 ├─ GameOverPanel (inactive) → GameOverUI
 └─ VictoryPanel (inactive) → VictoryUI
```

Attach `HUDController` to the Canvas and fill in the four panel references.

## FireButton (hold-to-fire)

Use an **EventTrigger** instead of the normal Button `onClick`:

| Event | Callback |
| --- | --- |
| PointerDown | `PlayerInput.SetFireHeld(true)` |
| PointerUp   | `PlayerInput.SetFireHeld(false)` |
| PointerExit | `PlayerInput.SetFireHeld(false)` |

## Suggested touch zones (portrait 1080×1920)

- **Movement joystick**: bottom-left, 220×220 px center ~(280, 320)
- **Look area**: entire right half of the screen (covers the HUD, transparent)
- **Fire button**: 180×180 px at (880, 320)
- **Reload / Weapon / Jump / Dodge**: 110×110 px vertical stack above the fire
  button

## HealthBar gradient

Set `HealthBarUI.colorByFraction` to a Gradient going Red(0.0) → Yellow(0.4)
→ Green(1.0).
