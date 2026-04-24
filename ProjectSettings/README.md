# ProjectSettings

Unity generates the full set of files in this folder (`ProjectVersion.txt`,
`ProjectSettings.asset`, `QualitySettings.asset`, `InputManager.asset`,
`TagManager.asset`, `PhysicsManager.asset`, etc.) automatically the first time
you open this repo as a Unity project.

The one file we explicitly pin is `ProjectVersion.txt` (see below) so everyone
on the team opens the project with the same Unity version.

See [`docs/ANDROID_BUILD.md`](../docs/ANDROID_BUILD.md) for the required
Player Settings values (bundle id, min SDK, target SDK, scripting backend,
orientation, etc.) to apply after opening the project.
