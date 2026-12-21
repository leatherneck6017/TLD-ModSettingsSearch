# Mod Settings Search

[![Total Downloads](https://img.shields.io/github/downloads/leatherneck6017/TLD-ModSettingsSearch/total.svg?label=total%20downloads)](https://github.com/leatherneck6017/TLD-ModSettingsSearch/releases)
[![Latest Downloads](https://img.shields.io/github/downloads/leatherneck6017/TLD-ModSettingsSearch/latest/total.svg?label=latest%20downloads)](https://github.com/leatherneck6017/TLD-ModSettingsSearch/releases/latest)

Got so many mods that finding one in MOD SETTINGS takes a dozen arrow clicks? Mod Settings Search is here to help!

Mod Settings Search is a mod for The Long Dark that adds a search to the MOD SETTINGS screen. Click **SEARCH** next to the mod picker, type a few letters, and pick a mod, or a single setting, from the list to jump straight to it.

![Mod Settings Search popup](imgs/ModSettingsSearchPopup.jpg)

## Features

- A **SEARCH** button next to the mod picker on OPTIONS > MOD SETTINGS, plus a Ctrl+F shortcut that works from the main menu, the pause menu and any OPTIONS tab. You can also press Tab while on the MOD SETTINGS screen to open the search popup.
- A popup with a search box and a scrollable list of every mod that has a settings page (mods whose settings are all hidden are left out, the same as in the picker).
- The list is in the same order as the mod picker and opens with the list active, so arrow keys and Enter work straight away. Press Tab or click the search box to type.
- The list narrows as you type. Names that start with your text come first, and spaces are ignored, so `itemweight` finds "Item Weight Tweaker".
- It finds individual settings too. Type `weight` and every setting with "weight" in its name or description shows up, with the mod it belongs to beside it. Pick one and you land on that mod's page with the setting highlighted and scrolled into view.
- Setting searches ignore spaces and punctuation, and every word you type has to match somewhere, so `food weight` finds SCALE FOOD WEIGHT. Names that start with your text come first, then names that contain it, then descriptions.
- The page you are on is shown in gold, and the list starts on it.
- Choosing a mod switches pages through the normal mod picker, so ModSettings behaves exactly as if you had clicked the arrows.
- Game and mod hotkeys are switched off while the popup is open, so typing a letter won't also trigger another mod's keybind.
- Esc (or controller B) closes only the popup, not the options menu. Clicking outside the popup also closes it.
- Uses the game's own fonts with a solid, opaque popup that fits the menu.

## Controls

| Action | Keyboard / mouse | Controller |
| --- | --- | --- |
| Open the search | Click **SEARCH**, press Tab on the MOD SETTINGS screen, press Enter on the mod picker row, or press CTRL+F (also works from the main menu, the pause menu and any OPTIONS tab, and takes you straight to MOD SETTINGS). Turn off CTRL+F OPENS SEARCH BOX if you only want CTRL+F to open MOD SETTINGS, without the popup | Press A on the mod picker row |
| Filter the list | Press Tab or click the search box, then type (the popup opens with the list active, not the box, unless you turn on AUTO-FOCUS SEARCH BOX) | - |
| Move through the list | Up/Down, Page Up/Page Down, mouse wheel, drag the scroll bar or click above/below it | D-pad / left stick |
| Open the highlighted mod or setting | Enter, or click a row | A |
| Switch between the search box and the list | Tab | - |
| Clear the search | Click the **X** in the search box, or press SHIFT+BACKSPACE while the box is focused | - |
| Close the popup | Esc, or click outside it | B |

## Settings

In-game, open OPTIONS > MOD SETTINGS > MOD SETTINGS SEARCH:

- **CTRL+F OPENS SEARCH BOX** (default on): CTRL+F takes you to OPTIONS > MOD SETTINGS and opens the search popup. Turn this off if you only want CTRL+F to open MOD SETTINGS, without the popup. The SEARCH button and Enter on the mod picker row still work either way.
- **AUTO-FOCUS SEARCH BOX** (default off): when the search popup opens, the search box is focused so you can type right away. Leave this off if you want the list active first, and press Tab or click the box to type.
- **SEARCH SETTINGS** (default on): the search also finds individual settings in every mod, not just mod names. Turn this off if you only want to search by mod name.
- **SEARCH DESCRIPTIONS** (default on): setting searches look at each setting's description as well as its name. This only matters while SEARCH SETTINGS is on.

These are saved by ModSettings in `Mods/ModSettingsSearch.json`. A change applies the next time you press CTRL+F or open the search popup, with no restart.

## Requirements

- The Long Dark (tested on v2.61)
- MelonLoader v0.7.2
- ModSettings

## Installation

<details><summary>Instructions</summary>

1. Install MelonLoader v0.7.2 for The Long Dark if you have not already.
2. Install ModSettings if you have not already.
3. Put `ModSettingsSearch.dll` directly into your game's `Mods` folder (for example, `E:\SteamLibrary\steamapps\common\TheLongDark\Mods`). It doesn't need a subfolder or a `manifest.json`. The mod saves its settings to `Mods/ModSettingsSearch.json` the first time it runs, so it looks like this:

   ```
   TheLongDark
   └── Mods
       ├── ModSettingsSearch.dll
       └── ModSettingsSearch.json
   ```

4. Launch the game.

**Upgrading from an older version?** Earlier versions kept the mod in a `Mods/ModSettingsSearch/` folder. Put the new `ModSettingsSearch.dll` directly in `Mods` and leave the old folder where it is. The mod moves your settings to `Mods/ModSettingsSearch.json` and removes the old folder automatically, usually over the next one or two launches, because Windows keeps the old DLL locked while the game is running. Deleting the old `Mods/ModSettingsSearch/` folder yourself is recommended, but not required.

</details>

## Credits

- Hinterland Studio for creating this amazing game
- DigitalzombieTLD for [ModSettings](https://github.com/DigitalzombieTLD/ModSettings), which this mod adds to
- The TLD Modding Discord for feedback and guidance

## Building from Source

<details><summary>Instructions</summary>

1. Clone or open the project in Visual Studio / .NET SDK targeting `net6.0`.
2. Update `TLDPath` in `src/ModSettingsSearch/ModSettingsSearch.csproj` to point to your The Long Dark installation directory (currently set to `E:\SteamLibrary\steamapps\common\TheLongDark`).
3. Build the project so references from `$(TLDPath)\MelonLoader\net6\*.dll` and `$(TLDPath)\MelonLoader\Il2CppAssemblies\*.dll` resolve, along with `$(TLDPath)\Mods\ModSettings.dll`.
4. On a successful build, `BuildActions.targets` copies `ModSettingsSearch.dll` directly into `Mods\` automatically.

</details>

## Issues

If you encounter any, please report them on the [GitHub Issues](https://github.com/leatherneck6017/TLD-ModSettingsSearch/issues) page or contact me directly on the [TLD Modding Discord](https://discord.gg/tldmodding) (@leatherneck6017).

## AI Disclaimer

AI tools were used during development for research and troubleshooting. All code was reviewed and tested in-game.

## License

This project is open source and available under the [MIT License](LICENSE.txt).
