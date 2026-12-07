# GravityGun — Gameplay Scripts

<!-- TODO: add a short gameplay GIF (e.g. a "media" folder in this repo) -->
![GravityGun gameplay](media/gravity-gun.gif)

**You are the gun.** Every shot propels you, and you bounce around the arena with ball physics while enemies close in.

This repository contains the **C# gameplay scripts** I wrote for GravityGun, a 2D arcade game made in Unity.

▶ **Play it on itch.io:** https://aliencrimelord.itch.io/gravity-gun
🌐 **Portfolio:** https://jossazuy.github.io

---

## What I built

### Recoil-based physics movement — [`PlayerGun.cs`](Scripts/Player/PlayerGun.cs)
The player has no walk or jump: the only way to move is to shoot.

- The gun aims at the mouse and each shot applies a recoil impulse in the opposite direction.
- The recoil scales with the current speed, so chaining shots builds momentum.
- Gravity is stronger while falling than while rising, for a snappier arc.
- The gun keeps its momentum and bounces off platforms like a ball.
- Piercing shot: it travels to its full range and destroys every enemy along the line.
- 4-shot magazine with an auto-reload bar, plus an instant reload when touching specific objects.

### 2D enemy navigation — [`Enemy.cs`](Scripts/Enemies/Enemy.cs)
Unity's built-in NavMesh is designed for 3D, so I set up 2D navigation for this game.

- The 2D NavMesh is baked with [NavMeshPlus](https://github.com/h8man/NavMeshPlus), following [this tutorial](https://www.youtube.com/watch?v=MIEU-Bm0Us0).
- My `Enemy` script drives a `NavMeshAgent` with rotation and the up-axis disabled, so enemies move on the 2D plane and path around platforms to reach the player.
- When hit, they stop, play a dissolve shader effect and give points.

### Enemy spawning — [`EnemySpawner.cs`](Scripts/Enemies/EnemySpawner.cs)
- Enemies spawn on a timer at random points, always preceded by a pulsing warning sign.
- On game over, the spawner cancels pending spawns and clears every enemy it created.

### Special platforms — [`Platforms/`](Scripts/Platforms)
- **TeleportPlatform:** linked portals that place the player right next to the destination (never inside it) and keep the velocity it had *before* the collision, so momentum carries through.
- **DestructiblePlatform:** blinks and shakes when stepped on, then breaks and can respawn.

### Game loop and UI
- Lives with invulnerability frames, a flip-clock score animation and camera shake on every shot.
- Local top-10 leaderboard saved with PlayerPrefs, with name entry when the score makes the top.
- Pause menu, custom crosshair that can click UI buttons, and restart on key.

---

## Repository structure

```
Scripts/
├── Player/
│   ├── PlayerGun.cs                # Aiming, piercing shot, recoil movement, ammo and reload
│   ├── PlayerHealth.cs             # Lives, invulnerability and game-over flow
│   └── PlayerScore.cs              # Score with flip-clock animation
├── Enemies/
│   ├── Enemy.cs                    # NavMesh chase adapted to 2D + dissolve on death
│   ├── EnemySpawner.cs             # Timed spawns with warning signs
│   └── WarningSignalColorLerp.cs   # Pulsing warning sign
├── Platforms/
│   ├── TeleportPlatform.cs         # Linked portals that keep the player's momentum
│   └── DestructiblePlatform.cs     # Breakable (and respawnable) platforms
├── Managers/
│   ├── AudioManager.cs             # Sound effects
│   ├── GameMenuManager.cs          # Start menu
│   ├── GamePauseManager.cs         # Pause / resume
│   ├── LeaderboardManager.cs       # Local top-10 leaderboard (PlayerPrefs + JSON)
│   ├── RestartOnKey.cs             # Restart after game over
│   └── SceneSwitcher.cs            # Scene loading for UI buttons
├── UI/
│   ├── LeaderboardUI.cs            # Leaderboard rows
│   ├── HighScoreUI.cs              # Best score on the HUD
│   ├── NameEntryUI.cs              # Name input after a top score
│   ├── LimitedMouseCrosshair.cs    # Custom crosshair clamped to the screen
│   └── ActivateButtonAfterDelay.cs # Delayed button activation
└── Effects/
    ├── CameraShake.cs              # Shake on every shot
    └── ObjectRotator.cs            # Continuous rotation for props
```

Every script starts with a short comment explaining what it does and how to set it up.

---

## Notes

- **This is not the full Unity project.** Art, audio, shaders and third-party assets are not included because they are under commercial licenses. The scripts are shared to show the code; they won't run on their own.
- 2D navigation relies on [NavMeshPlus](https://github.com/h8man/NavMeshPlus) (not included in this repo).
- `EnemySpawner` uses the [Feel](https://feel.moremountains.com/) plugin (`MMF_Player`) for the warning feedback.
- The game's retro CRT look was built with third-party shader plugins.

## Tech

Unity · C# · 2D Physics · AI Navigation (NavMesh)

## Author

**José Cruz** — Gameplay Programmer
[Portfolio](https://jossazuy.github.io) · [itch.io](https://aliencrimelord.itch.io/) · [GitHub](https://github.com/jossAzuy)
