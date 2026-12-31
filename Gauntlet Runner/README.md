# Gauntlet Runner

A 3D endless obstacle-dodging runner built with **Unity**. Players strafe left and right along a track, trigger a **Phase** ability to pass straight through obstacles, and collect time pickups to survive as long as possible.

## Technical Overview

- **Engine:** Unity `6000.6.4f1`
- **Render Pipeline:** Universal Render Pipeline (`com.unity.render-pipelines.universal` `17.6.0`)
- **Key Packages:**
  - `com.unity.inputsystem` (`1.20.0`)
  - `com.unity.ai.navigation` (`2.0.14`)
  - `com.unity.timeline` (`6.6.0`)
  - `com.unity.ugui` (`2.6.0`)
  - `com.unity.visualscripting` (`1.9.12`)

## Gameplay & Controls

| Action | Controls | Description |
| --- | --- | --- |
| Strafe Left / Right | `A` / `D` or Left / Right Arrow Keys (`Horizontal`) | Move horizontally within track bounds (`bounds = 3`, `strafeSpeed = 4`) |
| Phase (Pass Through) | `Space` (`Jump`) | Switches to the `PhasedOut` material and disables collision for `phaseCooldown = 2s` to phase through obstacles |

### Core Mechanics
- **Countdown & Game State (`GameManager.cs`):** Starts with `gameTime = 10s`, counting down continuously while tracking `totalTimeElapsed`. Uses Unity `OnGUI()` to display `Time Remaining` and the `Game Over` screen with `Total Time` (pausing gameplay via `Time.timeScale = 0`).
- **Obstacle & Powerup Spawner (`Spawner.cs` & `Collidable.cs`):** Alternates spawning `Powerup` and `Obstacle` prefabs every `spawnCycle = 0.5s` at random X positions in `[-3, 3]`, moving toward the player at `moveSpeed = 20`:
  - `Powerup`: Adds bonus time (`timeAmount = +1.5s`).
  - `Obstacle`: Deducts time (`timeAmount = -0.5s`) and slows down world speed (`Time.timeScale = 0.5f`) for `1s`.
- **Scrolling Ground (`TextureScroller.cs`):** Continuously scrolls the ground material's `mainTextureOffset` (`speed = 0.5`) to create forward motion.
- **Cleanup Trigger (`TriggerZone.cs`):** Destroys passed objects behind the player to keep the scene lightweight.

## Project Structure

```text
Gauntlet Runner/
├── Assets/
│   ├── Animations/      # Running animation & Animator Controller (Player.controller, Runs.fbx)
│   ├── Materials/       # Sky, ground, wall, obstacle, and powerup materials
│   ├── Models/          # 3D character model (Player.fbx), Hologram shader, and PhasedOut material
│   ├── Prefabs/         # Obstacle and Powerup prefabs
│   ├── Scenes/          # Main scene (Main.unity) and SampleScene.unity
│   ├── Scripts/         # C# scripts (GameManager, Player, Spawner, Collidable, TextureScroller, TriggerZone)
│   ├── Settings/        # URP (PC/Mobile Renderer & RPAsset) and Volume Profile configuration
│   └── Textures/        # Ground and laser-gate textures
├── Packages/
└── ProjectSettings/
```

## Getting Started

1. Open **Unity Hub** and install **Unity `6000.6.4f1`**.
2. Click **Add → Add project from disk** and select the `Gauntlet Runner/` folder.
3. Open `Assets/Scenes/Main.unity` and press **Play** to start playing.
