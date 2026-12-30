# CureRework — Cure Mode Rework for Plague Inc: Evolved

A BepInEx plugin that reworks **Cure Mode**: 25 fully reworked advisors, 14 global events, a new resource, new rules, and a couple of small UI additions. Available in **English and Simplified Chinese**, following the game language setting.

> Plague Inc: Evolved · PC (Steam) · BepInEx 5.4.x x64 · single-player

![advisors](screenshots/01-advisors.webp)

## Download

- **Recommended (first time):** [CureRework-v0.10.1-bundle.zip](releases/CureRework-v0.10.1-bundle.zip) — includes BepInEx 5.4.23.6 x64 + the plugin.
- **Already using BepInEx?** [CureRework-v0.10.1-plugin-only.zip](releases/CureRework-v0.10.1-plugin-only.zip) — just `BepInEx/plugins/CureRework/CureRework.dll`.
- Or grab the latest from the [Releases page](../../releases/latest).

Chinese instructions: see [README.zh-CN.md](README.zh-CN.md). · 中文说明见 [README.zh-CN.md](README.zh-CN.md)。

## Steam community

- Steam Guide (English): https://steamcommunity.com/sharedfiles/filedetails/?id=3866420507
- Steam Guide (简体中文): https://steamcommunity.com/sharedfiles/filedetails/?id=3866391486
- Steam discussion (English): https://steamcommunity.com/app/246620/discussions/0/694282118369383702/
- Steam discussion (中文): https://steamcommunity.com/app/246620/discussions/0/694282118369383814/

---

## What it changes

### 25 reworked advisors (5 categories × 5)

Every Cure Mode advisor is replaced — same slot / unlock order / icon, brand-new name and effect. Highlights:

- **Vanguard** — +3 deployable field investigation teams (4 in total)
- **Commander** — Targeted Quarantine also quarantines the most infected neighbouring country (free)
- **Logistics Department** — daily resource income +20%; Targeted Economic Aid compliance recovery +25%
- **WHO** — global infection rate −5%, poor countries an extra −5%
- **AI Border Tracing** — contact tracing +25%, air/sea/land screening chance +10% each
- **International Aid** — new *International Aid Points* resource (cap +2, gain speed +50%, start +1)
- **Cost Cutting** — all initiative project costs −10%
- **Border Army** — quarantine measures never end automatically
- **Safety Inspector** — start with +15 authority; Bypass Safety Measures permanently locked
- **Genetic Analyst** — analysis speed +10%; cure requirement −10%
- …plus 15 more (see the game's advisor list).

### International Aid Points & the International Aid Event

- New resource: **International Aid Points**. Base: +1 every 5 days (cap 5, start 0).
- Every 10 days (from day 20), if you have ≥1 point and are not in the release stage, an **International Aid Event** spends 1 point and grants a random free technology.
- On the **Response** tab (left side) there is a small **International Aid → Focus** panel: choose **Quarantine / Operation / Response** and the next International Aid Event will pick its free technology from that branch (click again to go back to “Any”).

![aid focus panel](screenshots/04-aid-focus-panel.webp)

### The 14 global events

| Event | Trigger | Effect |
|---|---|---|
| Overtime | Development stage, every 20 days, 25% | cure research speed +15% for 7 days |
| AI Research | Development stage, every 25 days, 20% | cure research speed +20% for 7 days |
| Online Games | every 15 days, 25% (needs a lockdown) | compliance +10% now; lockdown unrest growth −20% for 10 days |
| Regional Climate | every 20 days, 30% | random infected country: infection rate ±20% for 10 days |
| Long-Term Preparation | from day 15, every 20 days, 25% | infected country: compliance +10%, unrest growth −30% for 10 days. If it hits China: compliance +20%, local infection rate −10% for 10 days |
| HQ Pressure | from day 20, every 25 days, 25% | 2 non-HQ countries: compliance +15%, unrest growth −20% for 10 days |
| Party Members | from day 20, every 25 days, 20% | all: compliance +5%, unrest growth −15% for 10 days |
| China Medical Supplies | from day 15, every 20 days, 30% | top 3 countries by infection: fatality −20% for 10 days |
| Trial Drug | from day 15, every 25 days, 30% | top 2 countries by infection: infection rate −20% for 10 days |
| China Speed | from day 20, every 30 days, 20% | International Aid Event interval 10 → 5 days for 15 days |
| Corrupt Officials | from day 15, every 25 days, 20% | resources +5, authority +5% |
| Debunk Rumors | from day 15, every 20 days, 25% | all: compliance +10%, unrest growth −20% for 10 days |
| Iron Fist | from day 20, every 25 days, 20% | authority +8%; all: compliance +10% |
| International Aid Event | see above | random free technology for 1 International Aid Point |

### Extra rules

- When research succeeds (Development → Manufacture): **authority +15%** and **authority stops falling** from that point on (previously this only happened after manufacturing completed).
- Research success also starts **cure distribution immediately** — production and distribution happen in parallel; when manufacturing completes, distribution is done.
- When a country fully recovers (infection reaches 0 for the first time): authority +3%.
- When cured people outnumber infected people: cure research speed +20%.

### UI / localization

- **International Aid Focus panel** on the Response tab: choose which branch future International Aid Events draw from.
- HUD counter: *International Aid Points* (top-left).
- Every added name, description, popup, news line and UI label exists in **English** and **Simplified Chinese**, chosen from the game's language setting (other languages fall back to English).

## Installation

### Bundle (includes BepInEx 5.4.23.6 x64)

1. Close the game.
2. Extract the **contents** of `CureRework-v0.10.1-bundle.zip` directly into the game folder — the one containing `PlagueIncEvolved.exe` (usually `...\Steam\steamapps\common\PlagueInc\`).
   - You should end up with `BepInEx\core\...`, `winhttp.dll`, `doorstop_config.ini`, `.doorstop_version`, `changelog.txt` and `BepInEx\plugins\CureRework\CureRework.dll` next to `PlagueIncEvolved.exe`.
3. Start the game → **Cure Mode**.
4. Verify: open `BepInEx\LogOutput.log`. It should contain:

```
[Info   :Cure Mode Rework] CureRework 0.10.1 loading ...
[Info   :Cure Mode Rework] Harmony PatchAll OK
```

### Already using BepInEx?

Copy `BepInEx/plugins/CureRework/CureRework.dll` from the plugin-only zip into `BepInEx\plugins\CureRework\`. Requires BepInEx 5.4.x x64.

### Uninstall

- Mod only: delete `BepInEx\plugins\CureRework\`.
- Remove everything: delete `BepInEx\`, `winhttp.dll`, `doorstop_config.ini`, `.doorstop_version`, `changelog.txt` from the game folder.

## Notes / known limitations

- Single-player only; not tested in multiplayer.
- If the game updates, Harmony patches may stop matching — wait for a new release or reinstall after the update.
- The mod changes game code at runtime via BepInEx; it does not modify any original game files.
- The mod state (event timers, aid points, focus choice) is kept in memory for the current game and is not written to the save file.

## Screenshots

| | |
|---|---|
| ![advisors](screenshots/01-advisors.webp) | ![international aid event](screenshots/02-international-aid-event.jpg) |
| ![aid points HUD](screenshots/03-aid-points-hud.jpg) | ![aid focus panel](screenshots/04-aid-focus-panel.webp) |

## Building from source

Requirements: .NET SDK 8, Plague Inc: Evolved (Steam), BepInEx 5.4.x x64 installed in the game folder.

```
cd src/CureRework
dotnet build -c Release -p:GameDir="D:\SteamLibrary\steamapps\common\PlagueInc"
```

The output `CureRework.dll` goes to `bin/Release/netstandard2.1/`.
`GameDir` defaults to `C:\Program Files (x86)\Steam\steamapps\common\PlagueInc`. The project references `BepInEx\core\BepInEx.dll`, `BepInEx\core\0Harmony.dll` and the game's `PlagueIncEvolved_Data\Managed` assemblies.

## Changelog

See [CHANGELOG.md](CHANGELOG.md). Latest: **v0.10.1** — language alignment (English + Simplified Chinese), localised country names.

## Credits

- [BepInEx](https://github.com/BepInEx/BepInEx) and [Harmony](https://github.com/pardeike/Harmony) — modding framework used by this mod.
- Plague Inc: Evolved © Ndemic Creations.

This is an unofficial fan mod, not affiliated with Ndemic Creations.
