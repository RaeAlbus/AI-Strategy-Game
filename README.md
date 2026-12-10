# AI Strategy Game

A Unity (C#) strategy simulation where AI agents explore a procedurally generated world, navigate with occupancy-map pathfinding, and make shared strategic decisions based on territory control.

> Built for Game AI at Northeastern University, Spring 2025, as a 4-person team project.

---

## Overview

Agents operate on a procedurally generated map and decide where to move, expand, and defend based on a shared picture of the world. Terrain is generated with Perlin noise, agents plan routes with A* over an occupancy map, a flood-fill Dijkstra pass scores territory for strategic decisions, and a shared blackboard gives the whole team collective ("hive-mind") perception of what's happening.

## Key Systems

| System | What it does | Techniques |
|---|---|---|
| Procedural terrain | Generates a different landscape each run | Perlin noise |
| Occupancy map | Represents which parts of the map are walkable, blocked, or controlled | Grid-based occupancy map |
| Pathfinding | Agents plan routes around obstacles | A* |
| Strategic decision-making | Evaluates territory and picks objectives | Flood-fill Dijkstra |
| Shared perception | Agents share what they see and know | Shared blackboard |

## My Contributions

- **Procedural terrain:** Developed Perlin-noise terrain generation to produce dynamic landscapes
- **AI navigation:** Built the occupancy-map navigation and behavior systems, implementing A* and flood-fill Dijkstra for pathfinding and strategic decisions
- **Shared blackboard:** Implemented the shared blackboard that enables hive-mind perception and decisions based on territorial control and real-time environmental changes


## Branches

- `main`: final project
- `PCG`: procedural content generation work
- `grid`: grid and occupancy map work
- `behavior-tree`: agent behavior experiments

## Running the Project

1. Install Unity [version] (via Unity Hub).
2. Clone this repo and open the folder as a project in Unity Hub.
3. Open the scene `[Assets/Scenes/YourScene.unity]` and press Play.