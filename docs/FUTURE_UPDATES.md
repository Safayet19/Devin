# Roadmap / Future Updates

Ideas for post-MVP releases.

## Content

- **More enemy archetypes**: flying drone, shield bearer, sniper robot,
  kamikaze bot, mini-boss per 5 waves.
- **Boss fights** at the end of each campaign chapter.
- **New arenas**: rooftops, cargo yard, neon alley, space station — lean into
  the cyberpunk/sci-fi theme.
- **Secondary weapons**: SMG, DMR, minigun, railgun, plasma rifle.
- **Weapon attachments**: scopes, extended mags, muzzle brakes, laser sights
  (each as a ScriptableObject mod applied at `WeaponData` load time).
- **Daily mission rotation** with bonus coin rewards.

## Gameplay systems

- **Character classes / heroes** with unique passives (extra HP, faster
  reload, bigger mag).
- **Perk tree** spent with a new currency ("cores") earned from boss kills.
- **Power-ups** in survival: double damage, infinite ammo, shield, slow-time.
- **Pickups** on the ground: health pack, armor, grenades.
- **Armor system** layered over HP.
- **Minimap / radar** on the HUD.
- **Co-op multiplayer** via Unity Netcode for GameObjects or Photon.

## Polish

- **Procedural animation**: IK on weapons, foot planting with
  `AnimationRigging`.
- **Juicier hit feedback**: hitmarker sound, camera shake per weapon,
  slow-mo on final enemy kill.
- **Kill streak voice-overs**: "Double kill", "Triple kill", etc.
- **Damage numbers** floating from enemies.
- **Dynamic weather + time-of-day** per arena.

## Economy

- **Battle pass** with free + premium tracks.
- **Weapon skins** with rarity tiers (Common → Legendary).
- **Daily login bonus**.

## Tech

- Migrate to the **new Input System** package (`com.unity.inputsystem`) with
  action maps for Gamepad + Touch + Keyboard (controller support for emulators
  and Android consoles).
- Switch to **Addressables** for scene and asset streaming.
- **Analytics**: Unity Analytics / Firebase / GameAnalytics for funnel tracking.
- **Remote config** to tune weapon balance without shipping an update.
- **Crashlytics / Sentry** integration.
- **Cloud save** via Unity Cloud Save or Google Play Games Services.

## Live ops

- Push notifications for daily missions and new events.
- Seasonal events (e.g. holiday-themed arenas).
- Community leaderboards (Google Play Games Services).

## Accessibility

- Colorblind-friendly HUD palette.
- Button re-binding in Settings.
- Left-handed mode (swap joystick and look zones).
- Adjustable HUD scale.
- Subtitles for enemy callouts.
