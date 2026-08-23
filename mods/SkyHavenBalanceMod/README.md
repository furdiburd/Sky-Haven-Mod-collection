# SkyHavenBalanceMod

**Doubles the on-ground (landed) operational limit** — the maximum number of airplanes
the player can have sitting on the ground.

## What it does

The game limits how many aircraft can be on the ground at once. This mod doubles that
limit for every time-of-day zone:

| Time zone | Vanilla | With mod |
|---|---|---|
| Night | 5 | 10 |
| Morning | 10 | 20 |
| Day | 20 | 40 |
| Evening | 10 | 20 |

It does this by patching `OperationalManager.GetBaseOps` so the returned `maxLanded`
value is doubled. The underlying game config is never modified.

The multiplier is `2.0` and can be changed by editing `LandedLimitMultiplier` in
`Plugin.cs` and rebuilding.

## Install

1. Install the **Sky Haven Mod Loader** (see the collection README).
2. Copy `SkyHavenBalanceMod.dll` into:
   ```
   <game folder>/BepInEx/plugins/
   ```
3. Launch the game.

## Verify

Load a game and check your operational/landed limit in-game — it should be double the
vanilla value.

## Uninstall

Delete `BepInEx/plugins/SkyHavenBalanceMod.dll`.

## Build from source

Requires the BepInEx 5 plugin SDK (`BepInEx.dll`, `0Harmony.dll`) and the game's
`Assembly-CSharp.dll` / `UnityEngine.dll` / `UnityEngine.CoreModule.dll` from
`SkyHaven_Data/Managed/`.

```
dotnet build -c Release
```

The compiled plugin is `bin/Release/net472/SkyHavenBalanceMod.dll`.
