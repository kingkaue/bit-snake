# Bit Snake

A 2D snake survivors-like built solo in **Unity (C#)** as a class project (April 2026). You steer a growing snake whose turret auto-fires at "virus" bit snakes, collect XP from the ones you destroy, and pick an upgrade each time you level up while the game ramps up the pressure.

**Case study:** [kingkaue.github.io/bitsnake.html](https://kingkaue.github.io/bitsnake.html)

This repository contains the gameplay scripts only. The full Unity project (scenes, art, fonts) is kept private because some of its assets are third-party.

## Systems

| System | What it does | Where |
|---|---|---|
| Predictive auto-turret | Leads moving targets by solving the projectile-intercept equation, and re-targets once per snake step instead of every frame. | [`Turret.cs`](Scripts/Turret.cs) |
| Object pooling | Enemy snakes, body segments, XP orbs and projectiles all come from Unity `IObjectPool`s, with guards against double-release when several colliders hit at once. | [`EnemySpawner.cs`](Scripts/Game%20Management/EnemySpawner.cs), [`Projectile.cs`](Scripts/Projectile.cs), [`Exp.cs`](Scripts/Exp.cs) |
| Step movement | An abstract `BaseSnakeMovement` runs grid-step movement and the tail chain; player and enemy subclasses only decide the next direction. The player's input is queued so quick presses between steps aren't lost. | [`BaseSnakeMovement.cs`](Scripts/Snake/BaseSnakeMovement.cs), [`PlayerSnakeMovement.cs`](Scripts/Snake/Player/PlayerSnakeMovement.cs), [`EnemySnakeMovement.cs`](Scripts/Snake/Enemy/EnemySnakeMovement.cs) |
| Stats and upgrades | ScriptableObject stats with flat and percentage upgrades. The player's stats asset is cloned at runtime so upgrades don't persist between sessions, per-stat events refresh the systems that care, and level-ups offer three random upgrades (Fisher-Yates shuffle). | [`Stats/`](Scripts/Stats), [`PlayerStatManager.cs`](Scripts/Stats/Player/PlayerStatManager.cs), [`UpgradeSelection.cs`](Scripts/Game%20Management/UpgradeSelection.cs) |
| Difficulty scaling | Enemy spawn rate and size ramp up over time, up to a cap. | [`EnemySpawner.cs`](Scripts/Game%20Management/EnemySpawner.cs) |

## Folder layout

```
Scripts/
  Game Management/   board, spawning, input, score, timer, upgrade selection
  Snake/             shared base classes plus Player/ and Enemy/ snakes
  Stats/             stats, upgrades, player level and stat managers
  Turret.cs, Projectile.cs, Exp.cs, GlobalHelper.cs, MainMenu.cs
```

---
Kaue King, Gameplay Programmer. [Portfolio](https://kingkaue.github.io) · [LinkedIn](https://www.linkedin.com/in/kaue-king-13a681304)
