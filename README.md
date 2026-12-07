# GravityGun — Gameplay Scripts

<!-- TODO: add a short gameplay GIF (e.g. a "media" folder in this repo) -->
![GravityGun gameplay](media/gravity-gun.gif)

**You are the gun.** Every shot propels you, and you bounce around the arena with ball physics while enemies close in.

This repository contains the **C# gameplay scripts** I wrote for GravityGun, a 2D arcade game made in Unity.

▶ **Play it on itch.io:** https://aliencrimelord.itch.io/gravity-gun
🌐 **Portfolio:** https://jossazuy.github.io

---

## What I built

### Recoil-based physics movement
The player has no walk or jump: the only way to move is to shoot.

- Each shot applies a recoil impulse in the opposite direction of the aim.
- The gun behaves like a ball: it keeps its momentum and bounces off platforms.
- <!-- TODO: add 1–2 details about how you tuned it (e.g. physics material bounciness, max speed clamp, drag, cooldown between shots) -->

### 2D enemy navigation
Unity's built-in AI navigation is designed for 3D, so I adapted it to work in a 2D game.

- Enemies path around the platforms to reach the player instead of moving in a straight line.
- <!-- TODO: explain briefly how you adapted it (e.g. NavMesh baked on a rotated plane, agent position mapped to 2D, a package you used) -->

### Game loop
- <!-- TODO: optional — score, multiplier, lives, high score, waves, etc. Remove this section if you prefer -->

---

## Repository structure

<!-- TODO: replace with your real folders and scripts -->
```
Scripts/
├── Player/
│   └── GunController.cs        # Aiming, shooting and recoil impulse
├── Enemies/
│   └── EnemyNavigation2D.cs    # Pathfinding around platforms
└── Game/
    └── ScoreManager.cs         # Score, multiplier and high score
```

---

## Notes

- **This is not the full Unity project.** Art, audio, shaders and third-party assets are not included because they are under commercial licenses. The scripts are shared to show the code; they won't run on their own.
- The game's retro CRT look was built with third-party shader plugins.

## Tech

Unity · C# · 2D Physics · AI Navigation

## Author

**José Cruz** — Gameplay Programmer
[Portfolio](https://jossazuy.github.io) · [itch.io](https://aliencrimelord.itch.io/) · [GitHub](https://github.com/jossAzuy)
