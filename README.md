# Endless Runner – Unity Project

This project is a **3D Endless Runner game prototype**. The game implements a capsule-shaped player that runs automatically while avoiding obstacles by jumping, sliding, and moving between lanes.

##  Features

* **Player Controller**

  * Smooth movement with `CharacterController`.
  * Jumping and sliding mechanics with proper collider adjustments.
  * Slide functionality includes capsule rotation for realistic obstacle avoidance.

* **Environment System**

  * Dynamically spawned environment segments for an endless track.
  * Reusable prefabs for optimized performance.
  * Clean pooling/spawning logic for continuous gameplay.

* **Obstacles & Gameplay**

  * Different obstacle prefabs integrated into the environment.
  * Collision-based game-over conditions.

* **Code Highlights**

  * Coroutine-based sliding system (`DoSlide()`) with rotation and collider resizing.
  * Modular, commented, and professional C# scripts.
  * Prevents overlapping inputs (e.g., double-slide prevention).

## Tools & Assets

* **Engine:** Unity 2022 (LTS or later).
* **Scripting Language:** C#
* **Assets:** Free environment prefabs (Environment Segments) sourced online, used for testing and level design.

##  How to Run

1. Open the project in **Unity 2022 or later**.
2. Load the main scene (`MainScene` or equivalent).
3. Press **Play** to start the endless runner prototype.

##  Project Structure

* `Assets/Scripts` → All C# gameplay scripts (Player, Spawner, Obstacle handling).
* `Assets/Prefabs` → Player, Environment Segments, Obstacles.
* `Assets/Scenes` → Main Game Scene.

## Notes

* This project is a prototype showcasing **core mechanics** (movement, sliding, jumping, environment spawning).
* Assets were used **only for development/testing purposes** and can be replaced with original art assets.
