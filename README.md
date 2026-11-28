# Damage Multiplier

A lightweight **Bloons TD 6** mod that lets you increase the damage dealt to Bloons using an in-game multiplier.

## Features

- **Quick access:** press `Right Ctrl` during a game to open the multiplier popup.
- **Wide range:** set a multiplier from `x1` to `x999,999`.
- **Live damage modification:** the mod multiplies positive Bloon damage values through a BTD Mod Helper damage hook.
- **Automatic reset:** the multiplier returns to `x1` when the game's objects are reset.

## Installation

### Requirements

- Bloons TD 6
- [MelonLoader](https://github.com/LavaGang/MelonLoader)
- [BTD Mod Helper](https://github.com/gurrenm3/BTD-Mod-Helper), including its required dependencies

### Install the mod

1. Download **DamageMultiplier.dll** from the [latest release](https://github.com/Kamil2371/DamageMultiplier/releases/latest).
2. Open your Bloons TD 6 installation folder.
3. Put `DamageMultiplier.dll` into the `Mods` folder.
4. Launch the game.

## How to use

1. Start a game in Bloons TD 6.
2. Press **Right Ctrl**.
3. Enter the damage multiplier you want.
4. Confirm the value in the popup.

The chosen value is held for the current game session. It resets to **x1** when game objects are reset.

## Source code

The C# project is included in the `Source/` directory.

The project targets **.NET 6.0** and imports `btd6.targets` from the parent directory. That build target and the BTD6/BTD Mod Helper development dependencies are not bundled in this repository, so a configured BTD Mod Helper development environment is required to build the project.

## Disclaimer

This is an unofficial fan-made mod. It is not affiliated with, endorsed by, or supported by Ninja Kiwi.
