# Hyrule Companion

A native Windows companion for **The Legend of Zelda: Tears of the Kingdom PC recomp**, with a Zelda-inspired navy, gold and turquoise interface.

![Item browser](docs/screenshots/items.png)

## Download and run

[**Download Hyrule Companion v0.6.7 for Windows**](https://github.com/Guizmo12/totk_recomp_Cheats/raw/refs/heads/main/downloads/HyruleCompanion-v0.6.7.zip)

1. Extract the ZIP into a writable folder. Keep the `assets` folder beside `HyruleCompanion.exe`.
2. Install the [.NET 8 Desktop Runtime for Windows](https://dotnet.microsoft.com/en-us/download/dotnet/8.0) if it is not already installed.
3. Open `HyruleCompanion.exe`. Choose your `totk.exe` in **Settings → Browse** if the saved/default path is different.
4. Start the game, load your save, then click **Connect to game**. Every cheat starts off.

The supported game is **TOTK 1.2.1, recomp releases 0.1.1+701bd62, 0.3.11+0ae47a5, 0.4.0+7a37fc3c, 0.4.1+6151ac4f, and 0.5.0+afae80c9**. Native item spawning and travel validate the exact executable before attaching. The game, ROM, keys and saves are not included. The ZIP's SHA-256 is in [downloads/SHA256SUMS.txt](downloads/SHA256SUMS.txt).



## 0.2.1 — spawn browser corrections
Armor, all prepared Food entries (meals and elixirs), and Crystallized Charge are excluded from the item browser and blocked by the spawn action. The original catalog and saved favorite IDs remain intact. Raw ingredients and arrow bundles remain available. There are 568 browser entries after these exclusions. Pagination was replaced with a continuous, row-virtualized scrolling grid; wheel input over the cards scrolls the results. Verification: 22 logic tests, full-list/end-of-list selection, exclusion checks, favorites, filters, and layout checks on all four tabs. No game-memory writes were required for these checks.

## Interactive Travel 0.4.1

![Interactive Travel](docs/screenshots/travel.png)

Pan and zoom the map; select or double-click a point to teleport, or enable **Teleport on single map click**. Landmarks supply their published position and altitude. Custom points need an altitude. The coordinate selector accepts engine or in-game HUD values. The old distance cap is removed. Read [TRAVEL.md](TRAVEL.md) for coordinate conventions, verification evidence and terrain limitations. A real ~2.8 km teleport and Undo were verified in the running game.

## Four working tabs

- **Item browser:** 568 eligible browser entries with pictures; name/actor-ID search; category/type filters; favorites; recent selections; continuous scrolling; editable quantity and spawn distance.
- **Cheats:** health, stamina, battery, equipped durability, arrows, rupees, movement speed and experimental high jump; individual switches and an exploration preset.
- **Travel:** offline interactive Surface/Sky/Depths map, 49 main category filters, a separate optional compendium, zoom-dependent markers, click-to-teleport, arbitrary coordinates in engine or HUD format, saved destinations, and Undo.
- **Settings:** game path, customizable shortcuts, always-on-top, return-to-game behavior, reduced interface animations and connection reports.

Spawning accepts **1–25 pickups** at **1–10 meters** in front of Link. **Arrows ×5** and **Arrows ×10** are separate entries; quantity counts bundles. Inventory-only entries without a world actor remain searchable with spawning unavailable. A save backup is created before the first native spawn/travel action.

### Default shortcuts

| Action | Shortcut |
| --- | --- |
| Health / stamina / battery | Ctrl + Alt + 1 / 2 / 3 |
| Durability / arrows / rupees | Ctrl + Alt + 4 / 5 / 6 |
| Movement speed / high jump | Ctrl + Alt + 7 / 8 |
| Spawn selected item | Ctrl + Alt + S |
| Disable every cheat | Ctrl + Alt + F12 |
| Search items in the companion | Ctrl + F |

Cheat/spawn shortcuts apply while the game is focused. The emergency disable shortcut also works globally. Personal preferences are saved locally in `user-settings.json`; backups remain in the application's `backups` folder.

## Build from source

Requirements: Windows, the **.NET 8 SDK or newer**, and the .NET 8 Desktop Runtime.

```powershell
.\build.ps1
```

Run `artifacts/HyruleCompanion/HyruleCompanion.exe`. The build script copies the item catalog and its images into the output folder. An optional output path can be passed with `-OutputDirectory`.

Run the existing logic/native-callback checks:

```powershell
dotnet run --project Tests/Tests.csproj -c Release
```

The 26 checks cover filtering, shortcut parsing, pointer validation, refusal of invalid writes, speed restoration, jump scaling, arrow aliases/bundles and preservation of guest CPU state. Test-process/fake-memory checks do not substitute for live gameplay testing.

### Project layout

```text
App/                     Existing WPF application and game integration
  Themes/                Shared visual tokens, control styles and ornaments
  Presentation/          Vector frames, image cache and responsive layout
  Resources/             Embedded illustration and SVG resources
Tests/                   Logic and native-callback checks
assets/                  Complete item catalog and referenced images
docs/screenshots/        Captures of the four actual screens
downloads/               Ready-to-run application ZIP and checksum
```

`--connect` connects read-only at startup. `--visual-review --connect` checks the interface and exports captures without activating cheats. `--live-check` briefly changes speed and position in the running game; see [verification details](VERIFICATION.md) before using it.

## Verification and current limits

The visual edition was built and checked across all four screens at 1440×920, 1600×900, 1920×1080 and 1120×720, with additional WPF rendering at 125%. See [the redesign report](REFONTE.md) and [earlier gameplay verification](VERIFICATION.md).

**No fall damage is unavailable on this game build. High jump and actor spawning remain experimental.** The graphic redesign preserves the existing game integration; it does not claim every item or gameplay interaction has been tested. The repository excludes personal settings, backups and local process reports.

<details>
<summary>More screenshots</summary>

### Cheats
![Cheats](docs/screenshots/cheats.png)

### Travel
![Travel](docs/screenshots/travel.png)

### Settings
![Settings](docs/screenshots/settings.png)

</details>

## Credits

Independent companion for the [TOTK PC recomp](https://github.com/valentderah/totk-pc-recomp). Item catalog and icon credits, game research references and graphic-resource attribution are listed in [SOURCES.md](SOURCES.md). The included catalog components retain their [MIT license notice](CATALOG-LICENSE.txt). Original game artwork belongs to Nintendo. This project is not affiliated with Nintendo or Wand.


## Map filters 0.4.1
The main filter panel follows Zelda Dungeon’s 49 categories and seven groups: Travel Gates, Quests, Collectibles, Locations, Services, Other and Bosses. Individual resources are in a separate optional Compendium section. All/None and grouped checkboxes control visibility; finer markers appear as you zoom in. Existing custom-coordinate travel, saved places and Undo remain available. Release build, 32 checks and the native four-screen review passed. See TRAVEL.md.


## Recomp 0.3.11 and original-build support — 0.5.0
Automatic compatibility profiles support the original 0.1.1 and installed 0.3.11 Windows builds with TOTK game update 1.2.1. Spawning and travel select the correct native addresses; cheat data checks and preferences are preserved. The connection badge shows the detected recomp version. Release build, 36 checks, a live speed write/restore, one collectible apple and a short teleport/return passed on v0.3.11. See [COMPATIBILITY.md](COMPATIBILITY.md) for exact executable profiles and verification limits.

## Recomp 0.4.0 support — 0.5.1

All 37 automated checks passed. In live gameplay on recomp 0.4.0 with TOTK 1.2.1, the app read all eight supported cheat values. Movement speed changed and restored exactly. A short teleport moved Link and returned him to his starting position. One apple spawned with a Take prompt. The app reconnected after closing, verified all three restored native function signatures, and left every cheat off. The four-tab interface checks passed. The older profiles passed regression checks and their gameplay verification is historical. See [COMPATIBILITY.md](COMPATIBILITY.md) for the exact Windows executable profiles.

## Free Autobuild

On the supported Windows v3 recomp 0.4.1 and 0.5.0 builds with TOTK 1.2.1, open **Cheats → Inventory** and switch on **Free Autobuild**. Restart the game after either change. The switch installs or removes a local mod in the default mods folder. It generates a replacement actor table from your game files and sets only the Autobuild replacement cost to zero. Keep the mod enabled in the recomp mod menu. The companion checks for conflicting actor tables before installing. All 15,369 generated rows were compared with the original. In-game spending still needs a gameplay check.

## Key item amounts

Close TOTK and open **Cheats → Key item amounts**. Choose **Crystallized Charge**, **Korok Seeds**, or **Lights of Blessing**, select a TOTK 1.2.1 slot’s `progress.sav`, and enter a whole number from 0 to 999. Click **Apply amount**, then load that same slot in TOTK. A copy of the original goes into `backups/inventory` beside the app. The Korok Seeds editor changes the spendable inventory count.

## Weapon modifiers

Close TOTK and expand **Weapon modifiers** in Cheats, or select a weapon in the Item browser and click **Edit inventory modifiers**. Open the slot’s `progress.sav`, select the weapon, choose a modifier and click **Apply modifier**. Attack and durability bonuses accept +1 to +999. Load that slot in TOTK after editing. The app backs up the save in `backups/inventory`.

## Spawn a weapon with a modifier

In **Item browser → Weapons**, select a supported sword, two-handed weapon or spear. Choose **Spawn modifier**, enter an amount from 1 to 999 and click **Spawn item**. Attack Up, Attack Up+, Durability Up and Durability Up+ are available. The Master Sword keeps its regular spawn controls. On TOTK 1.2.1 with recomp 0.5.0, Attack Up +17 and Durability Up both appeared in the inventory after pickup.
