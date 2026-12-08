# FermGame

Cozy offline farming game for Android. Unity 6, URP, local save.

## Status

Playable offline vertical slice with a first art pass. Low-poly Blender assets for crops, animals, production buildings, farmhouse, barn, and props. Crop loop, animals, production, orders, selling, seed buying, tutorial state machine, tutorial pointer, procedural audio, local notifications, settings, local save, Android build. Tested on Android emulator API 37.

Next: Blender animation clips, music, balance.

## Requirements

- Unity `6000.6.11f1` or newer Unity 6 LTS
- Android Build Support module
- Git

## Open

1. Open this folder as a Unity project.
2. Open `Assets/_Project/Scenes/Prototype.unity`.
3. Press Play.

If the scene is missing, run menu `FermGame > Setup > Create Prototype Scene`.

## Build

Menu `FermGame > Setup > Configure All` once. It sets Android player settings, SDK/NDK/JDK paths, shader inclusion, and creates the scene.

Then menu `FermGame > Build > Android APK`.

CLI:

```powershell
$env:JAVA_HOME="D:\tools\jdk17\jdk-17.0.21.1+2"
$env:ANDROID_HOME="D:\tools\SDK"
$env:ANDROID_NDK_ROOT="D:\tools\SDK\ndk\27.2.12479018"
Unity.exe -projectPath . -quit -batchmode -executeMethod FermGame.Editor.BuildTools.BuildAndroid -logFile Logs/build.log
```

Emulator build (adds x86_64):

```powershell
Unity.exe -projectPath . -quit -batchmode -executeMethod FermGame.Editor.BuildTools.BuildAndroidEmulator -logFile Logs/build-emulator.log
```

## Tests

```powershell
Unity.exe -projectPath . -quit -batchmode -runTests -testPlatform EditMode -testResults test-results.xml -logFile Logs/tests.log
```

## Layout

```
Assets/_Project/
  Scenes/        Prototype scene
  Scripts/       Runtime code
  Editor/        Editor setup and build tools
  Tests/         EditMode tests
docs/            Design, roadmap, assets, MCP notes
```

## Docs

- `docs/GDD.md` — game design and balance
- `docs/ROADMAP.md` — 16-week plan
- `docs/ASSETS.md` — asset sources and licenses
- `docs/MCP.md` — Blender and Unity MCP setup
- `docs/ASSET_STORE.md` - free Unity Asset Store candidates
- `docs/MODELS.md` - textured Blender model set

## License

Proprietary. All third-party assets keep their own licenses. See `docs/ASSETS.md`.
