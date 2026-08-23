# Sky Haven Mod Collection

Official mods for the abandoned Unity game **Sky Haven**.

This repository is the **mod collection** — a list of all mods. Each mod has its own
folder containing the built `*.dll` and a `README.md` describing what it does.

> This repo is mirrored as a backup on both **GitHub** and **Codeberg**. If one hosting
> service goes down, the other still serves the same files.

| Service | Mod Collection | Mod Loader |
|---|---|---|
| GitHub | https://github.com/furdiburd/Sky-Haven-Mod-collection | https://github.com/furdiburd/Sky-Haven-Mod-loader |
| Codeberg | https://codeberg.org/dadolphins/Sky-Haven-Mod-collection | https://codeberg.org/dadolphins/Sky-Haven-Mod-loader |

## The Mod Loader (required)

All mods here require the **Sky Haven Mod Loader** to be installed first. Get it from:

- **GitHub**: https://github.com/furdiburd/Sky-Haven-Mod-loader
- **Codeberg**: https://codeberg.org/dadolphins/Sky-Haven-Mod-loader

## Install & use

1. **Install the Mod Loader** (one time):
   - Copy the loader contents into the Sky Haven game folder so that `winhttp.dll`,
     `doorstop_config.ini`, `.doorstop_version`, and the `BepInEx/` folder sit directly
     inside the folder that contains `SkyHaven.exe`.
   - Launch the game once. BepInEx creates `BepInEx/config/` and `BepInEx/LogOutput.log`.

2. **Install mods**: drop each mod's `*.dll` into:
   ```
   <game folder>/BepInEx/plugins/
   ```
   One file per mod. Removing a `.dll` removes that mod.

3. **Launch the game.** Mods load at startup.

## Linux / Steam Proton users — IMPORTANT

Under Proton the game may load Wine's builtin `winhttp.dll` instead of the BepInEx proxy
`winhttp.dll` in the game folder, so nothing loads. Make the game use the local file:

- **Simplest**: add this to the game's Steam Launch Options:
  ```
  WINEDLLOVERRIDES=winhttp=n,b %command%
  ```
- **Or** (Proton-CachyOS / GE-Proton): add a `protonfixes` rule
  `…/compatibilitytools.d/<proton>/protonfixes/gamefixes-steam/674090.py`:
  ```python
  """Sky Haven (BepInEx mod support)"""
  from protonfixes import util

  def main() -> None:
      util.winedll_override('winhttp', util.OverrideOrder.NATIVE_BUILTIN)
  ```

## Uninstall / revert to vanilla

1. Quit the game.
2. Delete from the game folder: `BepInEx/`, `winhttp.dll`, `doorstop_config.ini`,
   `.doorstop_version`, `changelog.txt`.
3. (Linux/Proton) optionally remove the `winhttp` override / protonfixes rule.

## Mods

| Mod | What it does |
|---|---|
| [SkyHavenMotionBlurFix](mods/SkyHavenMotionBlurFix/) | Disables the motion blur the game forces on |
| [SkyHavenBalanceMod](mods/SkyHavenBalanceMod/) | Doubles the on-ground (landed) operational limit |
