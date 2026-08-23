# SkyHavenMotionBlurFix

**Disables the motion blur** that the game forces on.

## What it does

Sky Haven enables a heavy motion blur effect in its post-processing setup that cannot be
switched off in-game. This mod patches the game's post-processing volume and forces the
`MotionBlur` effect off, giving a crisp image with no smearing/ghosting when moving the
camera.

It changes **only** this one effect. Nothing else is modified.

## Install

1. Install the **Sky Haven Mod Loader** (see the collection README).
2. Copy `SkyHavenMotionBlurFix.dll` into:
   ```
   <game folder>/BepInEx/plugins/
   ```
3. Launch the game.

## Verify

- Check `BepInEx/LogOutput.log` for `SkyHaven Motion Blur Fix loaded.`
- Pan the camera — motion blur should be gone.

## Uninstall

Delete `BepInEx/plugins/SkyHavenMotionBlurFix.dll`.

## Build from source

Requires the BepInEx 5 plugin SDK (`BepInEx.dll`, `0Harmony.dll`) and the game's
`Assembly-CSharp.dll` / `UnityEngine.dll` / `UnityEngine.CoreModule.dll` /
`Unity.Postprocessing.Runtime.dll` from `SkyHaven_Data/Managed/`.

```
dotnet build -c Release
```

The compiled plugin is `bin/Release/net472/SkyHavenMotionBlurFix.dll`.
