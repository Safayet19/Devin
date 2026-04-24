# Android Build Settings

## Prerequisites

- Unity Hub + Unity 2022.3 LTS with the **Android Build Support** module
  (OpenJDK + Android SDK + Android NDK).
- A physical Android device (Android 8.0 Oreo / API 26 or newer recommended)
  OR an emulator.
- USB debugging enabled on the device.

## Switch platform

`File > Build Settings > Android > Switch Platform`.

## Player Settings (`Edit > Project Settings > Player > Android`)

### Company / product

| Field | Value |
| --- | --- |
| Company Name | YourStudio |
| Product Name | Cyber Strike |
| Version | 1.0.0 |
| Bundle Version Code | 1 |

### Resolution and presentation

| Field | Value |
| --- | --- |
| Default Orientation | Landscape Left (or Portrait if you prefer) |
| Auto Rotation | Landscape Left + Landscape Right only |
| Aspect Ratio | Native |
| Render outside safe area | ON |

### Splash image

- Disable **Show Splash Screen** in Pro, or set a custom logo.
- Splash background color: `#10121a`.

### Other settings

| Field | Value |
| --- | --- |
| Package Name | `com.yourstudio.cyberstrike` |
| Minimum API Level | **Android 7.0 (API 24)** |
| Target API Level | **Automatic (highest installed)** |
| Scripting Backend | **IL2CPP** |
| Target Architectures | **ARMv7 + ARM64** (ARM64 required for Play Store) |
| Internet Access | Require (for Ads/IAP) |
| Write Permission | Internal |
| Multithreaded Rendering | ON |
| Managed Stripping Level | Medium |
| Graphics API | Auto (Vulkan, OpenGLES3 fallback) |
| Optimize Frame Pacing | ON |

### Publishing settings

- Create a keystore: Keystore Manager → *Create New* → pick a secure path
  **outside the repo** (do NOT commit your `.keystore` file). Fill in alias,
  password, name, and country.
- After the first build, enable **Custom Main Manifest** only if you need to
  modify `AndroidManifest.xml` (e.g., to add extra permissions).

## Quality settings (`Project Settings > Quality`)

Create two tiers for Android:
- **Mobile_Low** — Pixel Light Count 0, Shadows Disable, Texture Quality Half,
  Anti-Aliasing Disabled, V Sync Every V Blank off, target 60 FPS.
- **Mobile_High** — Pixel Light Count 1, Hard Shadows, Texture Quality Full,
  Anti-Aliasing 2×, target 60 FPS.

Set **Mobile_Low** as the default for Android.

## Graphics settings

- Install the **Universal Render Pipeline** package (already in
  `Packages/manifest.json`).
- Create a URP-Mobile asset, assign it under
  `Project Settings > Graphics > Scriptable Render Pipeline Settings`.
- Disable HDR and Post-Processing in the URP asset for low-end devices; keep
  only Bloom + Color Grading for high-end.

## Build

1. `File > Build Settings > Build` → produce an APK for device testing.
2. `File > Build Settings > Build App Bundle (Google Play)` for Play Store.
3. Sign with your release keystore.
4. Upload the AAB to Google Play Console.

## Common pitfalls

- **Black screen on launch** — usually means a missing `Main Camera` in the
  first scene. Check `Main Camera` is tagged MainCamera.
- **Touches not registering** — make sure the Canvas has a `GraphicRaycaster`
  and there is an `EventSystem` in the scene (Unity auto-adds one with any UI
  object).
- **NavMesh not found** — bake each gameplay scene's NavMesh via
  `Window > AI > Navigation > Bake`.
- **Large APK size** — enable texture compression ASTC, strip unused models.

## Ads + IAP providers

- **Unity Ads (`com.unity.ads`)**: included in the manifest. Configure your
  Game ID in `Project Settings > Services > Ads`. Implement `IRewardedAd` in a
  new `UnityAdsRewardedAd` class and call `AdsManager.Instance.SetProvider`.
- **Unity IAP (`com.unity.purchasing`)**: already in the manifest. Create
  products in Play Console and wire them into the `IAPManager` stub.
- Alternative SDKs (AdMob, AppLovin MAX, IronSource): install their Unity
  package; implement `IRewardedAd`; call `SetProvider`.
