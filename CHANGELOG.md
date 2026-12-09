# Changelog

All notable changes to **Mod Settings Search** will be documented in this file.

## [Unreleased]

### Added

- The search now finds individual settings too, in every mod, not just mod names. Type `weight` and you get the mods that have a matching setting, listed by setting with the mod's name beside it. Picking one switches to that mod's page, highlights the setting and scrolls it into view.
- Setting searches match the setting's name, its description, and the section it sits under. Spaces and punctuation are ignored, and every word you type has to match somewhere, so `food weight` finds SCALE FOOD WEIGHT.
- Two new toggles on the MOD SETTINGS SEARCH page: **SEARCH SETTINGS** (default on) and **SEARCH DESCRIPTIONS** (default on). Turn SEARCH SETTINGS off to get the old mod-names-only search back.

### Changed

- Your settings now live in `Mods/ModSettingsSearch/ModSettingsSearch.json`, next to the DLL. If you still have an older `Mods/ModSettingsSearch.json`, it's moved into the folder automatically.

## [1.0.1] - 29-Nov-26

### Added

- SHIFT+BACKSPACE clears the search box while it's focused, the same as clicking the **X**. The list goes back to unfiltered, and the box stays focused so you can keep typing.
- A ModSettings page at OPTIONS > MOD SETTINGS > MOD SETTINGS SEARCH, with two toggles that apply without a restart:
  - **CTRL+F OPENS SEARCH BOX** (default on): CTRL+F takes you to OPTIONS > MOD SETTINGS and opens the search popup. Turn this off if you only want CTRL+F to open MOD SETTINGS, without the popup. The SEARCH button and Enter on the mod picker row still work either way.
  - **AUTO-FOCUS SEARCH BOX** (default off, matching the current list-first behavior): when the search popup opens, the search box is focused so you can type right away.

### Changed

- Opening OPTIONS > MOD SETTINGS is lighter. Only the SEARCH button is added there now; the popup itself is built the first time it's opened, a frame before it shows.
- The list rows share one click and one hover handler instead of one each, the input box template is remembered between scenes, and clipped mod names are cached, so building, scrolling and typing do less work.

## [1.0.0] - 27-Nov-26

### Added

- **SEARCH** button next to the mod picker on OPTIONS > MOD SETTINGS. It opens a popup with a search box and a scrollable list of every mod that has a settings page.
- The list uses the same order as the mod picker. It opens with the list active (arrow keys and Enter work straight away); press Tab or click the search box to type.
- The list narrows as you type. Names that start with what you typed come first, and spaces are ignored, so `itemweight` finds "Item Weight Tweaker".
- Clicking a name, or choosing it with Up/Down and pressing Enter, switches straight to that mod's page through the normal mod picker.
- The page you're on is shown in gold, and the list starts on it.
- Also opens with Enter / controller A while the mod picker row is selected, or with Ctrl+F from the main menu, the pause menu or any OPTIONS tab (it switches to MOD SETTINGS first).
- The scroll bar can be dragged, and clicking above or below it pages the list.
- Game and mod hotkeys (InputManager.GetKeyDown and Input.GetKey/GetKeyDown/GetKeyUp) are blocked while the popup is open, so typing doesn't trigger other mods' keybinds. Esc (or controller B) closes only the popup, not the options menu.
- Built from the game's own NGUI widgets and fonts, with a solid, opaque popup.
- Ships as a MelonLoader subfolder mod (`Mods\ModSettingsSearch\ModSettingsSearch.dll` plus `manifest.json`).
