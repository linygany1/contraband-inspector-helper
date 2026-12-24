# Contraband Police: Inspector Helper

**English** | [Русский](README.ru.md)

A BepInEx mod for the single-player game Contraband Police (Steam, Windows). It marks hidden contraband, lists what is wrong with the papers, fills in the inspection report and shows enemies through walls.

This is a cheat: it shows things the game hides from you. The overlay is in English by default; press **F9** for Russian.

## Features

| Key | What it does |
|---|---|
| **F6** | Inspection helper: markers on stashes (what, how much, where) and a panel with document mistakes, broken daily restrictions and faulty parts |
| **F7** | ESP: box, health and distance for enemies, plus weapons, ammo and grenades near you |
| **F8** | Fills in the inspection report for the current vehicle. Take the driver's documents first |
| **F9** | Switches between English and Russian |
| **F10** | Diagnostic line, useful for bug reports |

You still decide whether to let the vehicle pass. F8 also corrects marks you made yourself, and the game does not count it as comparing documents by hand.

## Installation

1. Download `InspectorHelper-<version>.zip` from [Releases](../../releases/latest).
2. Close the game and unpack the archive **into the game folder**, next to `ContrabandPolice.exe` (Steam: right-click the game → Manage → Browse local files).
3. Start the game. The first start takes longer and needs internet: BepInEx downloads Unity libraries and prepares its files.

The archive already contains BepInEx 6. If you have BepInEx 6 (IL2CPP) installed, just put `InspectorHelper.dll` into `BepInEx\plugins`.

Back up your saves first: `%USERPROFILE%\AppData\LocalLow\CrazyRocks\ContrabandPolice\saves`.

## Updates

On start the mod asks GitHub for the latest release. If there is a newer one, it downloads `InspectorHelper.dll`, verifies its SHA-256 checksum and installs it; the new version works from the next start. Nothing about you or your game is sent. To turn this off, set `AutoUpdate = false`.

## Settings

`BepInEx\config\local.contrabandpolice.inspectorhelper.cfg` appears after the first start: language, keys, ESP range, text size, police and civilians in ESP. Restart the game after editing.

## Troubleshooting

- **Nothing appears.** Make sure `winhttp.dll` and the `BepInEx` folder are next to `ContrabandPolice.exe`, then look at `BepInEx\LogOutput.log`.
- **It broke after a game update.** Wait for a new version, or rename `winhttp.dll` to play without mods.
- **Reporting a bug.** Open an [issue](../../issues) with a screenshot taken with F10 on and attach `BepInEx\LogOutput.log`. The log contains the path to your game folder.
- Tested on Windows 10 only. Linux and Steam Deck have not been tested.

## Uninstall

Delete `BepInEx\plugins\InspectorHelper.dll`. To remove BepInEx as well, delete `winhttp.dll`, `doorstop_config.ini`, `.doorstop_version`, `changelog.txt` and the `BepInEx` and `dotnet` folders from the game folder.

## Building

You need .NET SDK 6 or newer and the game with BepInEx 6, started at least once.

```
dotnet build -c Release -p:GameDir="C:\Program Files (x86)\Steam\steamapps\common\Contraband Police"
```

## License

The mod is under [MIT](LICENSE). The release archive includes unmodified [BepInEx](https://github.com/BepInEx/BepInEx) 6.0.0-be.794 (LGPL-2.1) and the .NET runtime that ships with it (MIT). Not affiliated with Crazy Rocks.
