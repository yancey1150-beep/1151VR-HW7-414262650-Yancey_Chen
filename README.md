# 1151VR-HW7 — 3D Coin Catcher

A 3D coin-catcher game built with **Unity 6000.6.2f1** (URP 3D and the new Input System). Move the character left and right to catch falling Gold, Silver, and Copper coins before the 60-second timer runs out. The HUD is sized for **iPhone 18 Pro in landscape (`2622 × 1206 px`, `874 × 402 pt` at `@3x`)** with runtime safe-area fitting.

## Requirements

- **Unity:** `6000.6.2f1`
- **Core packages** (installed automatically via `Packages/manifest.json`):
  - Universal Render Pipeline (`com.unity.render-pipelines.universal` `17.6.0`)
  - Input System (`com.unity.inputsystem` `1.20.0`, active input handling set to Input System Package)
  - Unity UI (`com.unity.ugui` `2.6.0`)

`Packages/manifest.json` also includes `com.coplaydev.unity-mcp` as an optional Editor utility; it isn't required to run or build the scene.

## Getting Started

1. Open the `1151VR-HW7` folder in **Unity Hub** using Unity **6000.6.2f1**.
2. Wait for packages to resolve and scripts to compile.
3. Open `Assets/Scenes/SampleScene.unity`.
4. *(Optional)* Switch the **Game** view to `2622 × 1206` (landscape), or use Unity's Device Simulator to preview the mobile HUD framing.
5. Press **Play**.

## Controls

| Action | Input |
| --- | --- |
| Move Left | `A`, `Left Arrow`, or Gamepad Left Stick (left) |
| Move Right | `D`, `Right Arrow`, or Gamepad Left Stick (right) |
| Restart (on Game Over) | `R` or click/tap **Play Again (R)** |

Gamepad left-stick input applies a `0.1` deadzone.

## Features

- **3D Player Character:** Built with a catching basket, kinematic `Rigidbody`, `BoxCollider`, tilt smoothing while moving, and horizontal clamping between `x = -6.8` and `x = 6.8`.
- **Falling Coins:** Three two-tone metallic `URP/Lit` coin prefabs with trigger `SphereCollider`s (`radius = 0.55`). Each coin falls downward, spins around the world Y axis, destroys itself once `y <= -4.2`, and triggers both `OnCoinCollected` (`Action<FallingCoin>`) and `onCollected` (`UnityEvent<int>`) when caught.
- **Weighted Spawner (`CoinFactory`):** Spawns coins at random X positions across the lane using Inspector-tunable interval, speed, and spawn-weight settings. Draws a yellow spawn-line gizmo when selected in the Scene view.
- **Session Loop (`GameDirector`):** Tracks collected money (`Money: $0`), runs a 60-second countdown (switching to soft red at `10` seconds or less), disables player movement, stops spawning, freezes active coins, shows the Game Over overlay, optionally sets `Time.timeScale = 0`, and restarts the active scene.
- **iPhone 18 Pro Landscape HUD (`SafeAreaFitter`):** Scales from a `2622 × 1206` reference canvas and adjusts `SafeAreaRoot` anchors to `Screen.safeArea` so edge overlays stay clear of the Dynamic Island, rounded corners, and home indicator.
- **Editor Rebuild Tools:** Menu commands regenerate either the full scene and assets or just the HUD canvas.

## Coin Types

| Prefab | Value | Scale | Standalone Fall Speed | Factory Speed Multiplier | Default Spawn Weight |
| --- | --- | --- | --- | --- | --- |
| `GoldCoin` | $1,000 | 0.88 | 6.2 | 1.35x | 15 |
| `SilverCoin` | $100 | 0.96 | 5.4 | 1.15x | 35 |
| `CopperCoin` | $10 | 1.04 | 4.6 | 1.00x | 50 |

- When spawned by `CoinFactory`, each coin's fall speed overrides the prefab value using `max(0.5, (fallSpeed + Random(-speedVariance, speedVariance)) * speedMultiplier)`.
- Spawn weights are normalized automatically at runtime (`15 / 35 / 50` gives 15% / 35% / 50%).
- All three prefabs default to `rotateSpeed = 150` deg/s (`140` in `FallingCoin.cs`), `destroyY = -4.2`, and `randomizeXOnStart = true` (used only when placing a coin manually; ignored for factory-spawned coins).

## Project Structure

```text
1151VR-HW7/
├── Assets/
│   ├── Editor/
│   │   └── CoinCatcherSceneSetup.cs
│   ├── Materials/                     # 13 URP/Lit materials for coins, player, and lane
│   ├── Prefabs/
│   │   ├── GoldCoin.prefab
│   │   ├── SilverCoin.prefab
│   │   └── CopperCoin.prefab
│   ├── Scenes/
│   │   └── SampleScene.unity
│   ├── Scripts/
│   │   ├── CoinFactory.cs
│   │   ├── FallingCoin.cs
│   │   ├── GameDirector.cs
│   │   ├── PlayerController.cs
│   │   └── SafeAreaFitter.cs
│   ├── InputSystem_Actions.inputactions
│   ├── Settings/
│   └── TutorialInfo/
├── Packages/
│   └── manifest.json
└── ProjectSettings/
```

## Inspector Configuration

### `PlayerController` (on `Player`)
- `moveSpeed` (`10`): Horizontal movement speed in units/sec.
- `moveLimitX` (`6.8`): Clamps movement to `[-moveLimitX, moveLimitX]`.
- `tiltAngle` (`10`) / `tiltSmoothSpeed` (`12`): Sideways lean applied to `visualRoot` while moving.
- `visualRoot`, `gameDirector`: Scene references (falls back to finding `GameDirector` in `Awake` if unassigned).

### `CoinFactory` (on `CoinFactory`)
- `goldCoinPrefab`, `silverCoinPrefab`, `copperCoinPrefab`: Prefab references.
- **Interval:** `spawnInterval` (`0.9` s), `initialSpawnDelay` (`0.25` s).
- **Speed:** `fallSpeed` (`4.8`), `speedVariance` (`0.8`), `goldSpeedMultiplier` (`1.35`), `silverSpeedMultiplier` (`1.15`), `copperSpeedMultiplier` (`1.0`).
- **Rate:** `goldSpawnRate` (`15`), `silverSpawnRate` (`35`), `copperSpawnRate` (`50`).
- **Spawn range:** `spawnMinX` (`-6.8`), `spawnMaxX` (`6.8`), `spawnY` (`10.2`), `spawnZ` (`0`), `spawnOnStart` (`true`).
- Exposes runtime properties (`SpawnInterval`, `FallSpeed`, `GoldSpawnRate`, `SilverSpawnRate`, `CopperSpawnRate`) and methods (`StartSpawning()`, `StopSpawning()`, `SpawnCoin()`, `FreezeSpawnedCoins()`, `ClearSpawnedCoins()`).

### `FallingCoin` (on coin prefabs)
- `coinName`, `value`: Display name and score amount.
- `fallSpeed` (`4.8` script default), `rotateSpeed` (`140` script default; `150` on prefabs), `destroyY` (`-4.2`).
- `randomizeXOnStart` (`false` script default; `true` on prefabs), `spawnMinX` (`-6.8`), `spawnMaxX` (`6.8`).
- `onCollected` (`UnityEvent<int>`): Invoked with `value` when caught.

### `GameDirector` (on `GameDirector`)
- `gameDuration` (`60` s), `lowTimeThreshold` (`10` s), `pauseTimeScaleOnGameOver` (`true`).
- `player`, `coinFactory`: Gameplay component references.
- `moneyText`, `timerText`, `gameOverPanel`, `finalMoneyText`: HUD references.
- `normalTimerColor` (white), `lowTimerColor` (`RGBA(1, 0.42, 0.42, 1)`).

### `SafeAreaFitter` (on `HUDCanvas/SafeAreaRoot`)
- `simulateLandscapeInsetsInEditor` (`true`): Editor-only preview fallback that applies landscape insets when `Screen.safeArea` fills 100% of a wide Game view (`width > height`, aspect ratio `>= 2.0`). Real devices and Device Simulator always use `Screen.safeArea`.
- `fallbackReferencePoints` (`874, 402`), `fallbackHorizontalInsetPt` (`62`), `fallbackTopInsetPt` (`0`), `fallbackBottomInsetPt` (`21`).

## iPhone 18 Pro Landscape UI Setup

- `HUDCanvas` renders in `ScreenSpaceOverlay` (`sortingOrder = 10`) using `LegacyRuntime.ttf` and a `CanvasScaler` set to **Scale With Screen Size**, `2622 × 1206`, `MatchWidthOrHeight = 0.5`.
- `SafeAreaRoot` holds `MoneyPanel` (`580 × 124`), `TimerPanel` (`470 × 124`), and `ControlsHint` (`1460 × 78`).
- `GameOverPanel` stretches full-bleed behind the display cutouts and centers `DialogCard` (`920 × 540`) with `RestartButton` (`460 × 140`, ~46.7 pt tall at `@3x`).
- `ProjectSettings/ProjectSettings.asset` is configured for **Auto Rotation** (`defaultScreenOrientation: 4`) allowing only **Landscape Left** and **Landscape Right** (portrait orientations disabled), with the minimum iOS target set to **15.0**.

## Editor Menu Utilities

Defined in `Assets/Editor/CoinCatcherSceneSetup.cs`:

- `Tools > HW7 > Setup Coin Catcher Scene`: Rebuilds the 13 `URP/Lit` materials, 3 coin prefabs, camera and directional light settings, environment geometry, `Player`, `CoinFactory`, `GameDirector`, `HUDCanvas`, and `EventSystem`, then saves `SampleScene.unity`. Also runs automatically once when loading the project if `Assets/Prefabs/GoldCoin.prefab` is missing.
- `Tools > HW7 > Apply iPhone 18 Pro Landscape UI`: Rebuilds only `HUDCanvas`, re-wires `GameDirector` UI fields, sets landscape-only autorotation, and saves `SampleScene.unity` without touching 3D scene objects.

## Notes

- **Touch input:** `PlayerController` currently reads keyboard and gamepad inputs only. If you deploy to an iPhone, add touch/drag input before testing on-device gameplay.
- **Re-running full setup:** `Tools > HW7 > Setup Coin Catcher Scene` removes and recreates the root objects (`Environment`, `Player`, `CoinFactory`, `GameDirector`, `HUDCanvas`, and `EventSystem`), so save any manual scene edits separately beforehand.
- **Repository root:** If your GitHub repo root is the parent folder containing `1151VR-HW7/`, put `README.md` at that parent level so GitHub displays it on the repository home page.
