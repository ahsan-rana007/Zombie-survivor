# Zombie Survivor (Zombie Survival Shooter)

▶️ **[Play the WebGL demo](https://ahsan-rana007.github.io/Zombie-survivor/)**

A first-person zombie survival shooter built in Unity (product name "Zombie Survival Shooter"). Players fight through zombie-infested city levels and missions, managing weapons, ammunition and health while waves of zombies attack.

## Gameplay / Features

- FPS gameplay with multiple weapons, ammunition pickups and iron-sight aiming
- Zombie enemy AI with spawners and wave management (`AI_For_Zombie`, `NPCSpawner`, `WaveManager`)
- Mission/level structure with level selection, main menu and multiple zombie-city levels
- Health, food/drink and extra-item pickups, minimap and HUD (health/ammo displays)
- Maze-generated areas, terrain/city environments and particle/fire effects
- AdMob and Unity Ads integration plus in-app purchase hooks

## Tech Stack

- Unity 2021.3.12f1
- C#
- Google Mobile Ads (AdMob) and Unity Ads
- TextMesh Pro / uGUI, Visual Scripting

## Project Structure

- `Assets/` — gameplay, enemy AI, weapons, missions and UI scripts across project folders
- Zombie-city and level scenes under `Assets/Quantum Theory/UCP/Scenes/` and related folders
- `Assets/Melty Zombie/`, `Assets/zmobie_dogs/`, environment and VFX folders — characters and levels
- `Packages/manifest.json` — package dependencies

## Getting Started

1. Clone this repository.
2. Open the project folder in Unity Hub using the Unity version listed above (or a compatible newer 2021/2022 LTS release).
3. Let Unity import the assets and resolve packages from `Packages/manifest.json`.
4. Open the main scene listed in the project structure and press Play in the Editor.
5. For a device build, switch the platform in Build Settings (Android is the primary target for these mobile projects) and build as usual.

## Notes

- AdMob / Unity Ads / Google API identifiers in this repository were replaced with placeholders (for example `YOUR_ADMOB_APP_ID`); add your own IDs before publishing a build.
- A signing keystore from the original archive was intentionally not included in this repository; use your own keystore for release builds.
