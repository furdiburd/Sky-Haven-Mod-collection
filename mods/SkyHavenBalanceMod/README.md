# SkyHavenBalanceMod

Raises the **on-ground (landed) operational limit** — the maximum number of airplanes the
player can have sitting on the ground.

## What it does

The game limits how many aircraft can be on the ground at once. This limit is **not a
fixed number** — it is recalculated over time as the time-of-day zone changes and as you
unlock ATC/radar facilities (each adds a bonus). This mod applies a **multiplier** to
whatever the current limit would be.

The default multiplier is `4` (quadruple). Examples with vanilla base values:

| Time zone | Vanilla | ×4 |
|---|---|---|
| Night | 5 | 20 |
| Morning | 10 | 40 |
| Day | 20 | 80 |
| Evening | 10 | 40 |

(Facility bonuses push these even higher as you progress — e.g. a well-developed late-game
day limit of 50 becomes 200 on the default ×4.)

It does this by patching `OperationalManager.GetBaseOps` so the returned `maxLanded`
value is scaled. The underlying game config is never modified.

## Configure the multiplier

The multiplier is a normal BepInEx config setting. On first launch the mod creates:

```
<game folder>/BepInEx/config/net.skyhaven.balancemod.cfg
```

Open it in any text editor, change `LandedLimitMultiplier` to any value you like
(`1` = vanilla, `2` = double, `4` = quadruple), then restart the game.

Because it is a multiplier on the live value, the result changes over time with your
facilities and the time of day — it always scales the current limit rather than fixing a
single number.

## Install

1. Install the **Sky Haven Mod Loader** (see the collection README).
2. Copy `SkyHavenBalanceMod.dll` into:
   ```
   <game folder>/BepInEx/plugins/
   ```
3. Launch the game.

## Uninstall

Delete `BepInEx/plugins/SkyHavenBalanceMod.dll` (and optionally the `.cfg`).

## Build from source

Requires the BepInEx 5 plugin SDK (`BepInEx.dll`, `0Harmony.dll`) and the game's
`Assembly-CSharp.dll` / `UnityEngine.dll` / `UnityEngine.CoreModule.dll` from
`SkyHaven_Data/Managed/`.

```
dotnet build -c Release
```

The compiled plugin is `bin/Release/net472/SkyHavenBalanceMod.dll`.
