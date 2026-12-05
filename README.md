# TTVM Space Program - game 1 starter kit

Unity C# starter scaffold for game 1: Trailmakers-style block building + a space program, 3D, part-by-part damage. Works with Unity 2022.3 LTS.

## What is in here

| Script | Does |
|---|---|
| BlockDefinition | ScriptableObject per part: mass, fuel, thrust, gimbal, unlock cost |
| BlockBuilder | Build mode: ghost preview, 1 m grid snap, R rotate, LMB place, RMB delete |
| SnapBlock | One placed block; wires up tank / engine / damage |
| CraftAssembly | Aggregates mass, center of mass, total thrust |
| FuelSystem | Bottom-up tank drain order (crossfeed later) |
| StagingController | Decouplers open stages; Space fires bottom-up |
| DecouplerBlock | Drops the spent stage as debris (starter version) |
| EngineBlock / FuelTank | Ignition, burn rate, per-tank fuel |
| PartDamage | Per-part health, Plebs-style: hit breaks a block, you keep flying |
| GravityWell | Inverse-square gravity source (one per planet) |
| OrbitPredictor | Integrates state forward, draws the map-view orbit line |
| CraftFlight | Throttle Shift/Ctrl, staging Space, gimbal steering, quicksave stub |

## Setup (Unity 2022.3 LTS)

1. New 3D project (URP or built-in both fine).
2. Copy Assets/TtvmSpace into your project's Assets folder.
3. For each part: create a BlockDefinition asset (right-click > Create > TTVM Space > Block Definition), assign the prefab, set mass/thrust/fuel.
4. Add the components: GravityWell on the planet; CraftFlight + CraftAssembly + StagingController + FuelSystem + OrbitPredictor + a LineRenderer on the craft root.
5. Press play in build mode, place blocks on the pad, hit Launch.

## Units

Mass in tonnes, thrust in kN, so kN/tonne = m/s^2. Tune GravityWell.GM until the launch feels right.

## Milestone plan (matches the feature-kit page)

1. **First playable:** pad-to-orbit. Snap blocks, launch, stage, reach orbit, see the line on the map view. (this kit)
2. **The game in it:** part shop + unlock payouts, damage polish (hit points by block size), fuel crossfeed, quicksave/load, races.
3. **The world:** moon + other planets, docking, crew pod + EVA, reentry glow (the KSP 2 look).

## Own-IP guardrails

Names, skins, music and art stay original. Mechanics are fine to borrow; Trailmakers/KSP names and assets are not.

## Standing label

Page gets "Made for PC / not for mobile" per the game-pages rule (game 1 is flexible if touch ends up working).

## Mobile + GitHub Pages (added Dec 5)

- `MobileControls.cs` adds touch controls: tap to place blocks, ROT button, left-side joystick for steering, right-edge throttle slider, STAGE button. The UI builds itself at runtime; nothing to wire in a scene.
- The site deploys from `docs/` automatically: every push to main publishes `docs/` to GitHub Pages via `.github/workflows/deploy-pages.yml`. Right now that is the placeholder page.
- When milestone 1 is playable: build for WebGL in Unity (File > Build Settings > WebGL), drop the build files (index.html, Build/, StreamingAssets/) into `docs/`, push, and the playable game goes live at the Pages URL. Touch controls come along automatically.
- Later, if you want CI to build it for you, that needs Unity license secrets (UNITY_EMAIL / UNITY_PASSWORD / UNITY_SERIAL via game-ci); local builds skip that entirely.
