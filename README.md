# 🛣️ Unity Car Driving Prototype 

This project is an experimentation prototype for building a car driving simulator using Unity Engine v6.7. At this point in time, it covers basic collision, movement and apparent infinte generation (of roads). I am gradually working on improving it as I learn various concepts in Unity and generally in game development.

---

## 🧠 Infinite Road Generation

Instead of spawning and destroying road segments infinitely - which causes Garbage Collection (GC) stutter and floating-point jitter at large world coordinates, this prototype uses a **4-Chunk World-Origin Treadmill** approach:

1. **Initial Setup (`RoadGenerator`):** Four modular road chunk prefabs are arranged sequentially along the forward axis (`+Z`).
2. **Mid-Track Visibility Culling (Chunk 3):** Each road chunk contains an invisible trigger collider (`Is Trigger = true`). When the player vehicle crosses the **3rd chunk's trigger**, `RoadGenerator` toggles the **1st chunk** off (`SetActive(false)` behind the camera.
3. **Origin Reset (Chunk 4):** When the player reaches the **4th (final) chunk's trigger**, `RoadGenerator` re-enables the **1st chunk** (`SetActive(true)`) and resets the vehicle's position back onto the 1st chunk. At the moment, it might be visually apparent that the Vehicle has been teleported back to the start.

---

## 🛠️ Tech Stack & Concepts Explored

* **Engine:** Unity v6.7
* **Language:** C# (`MonoBehaviour`)
* **Input:** Unity Input System (`Vector2` movement mapping for forward/reverse and steering)
* **Physics & Sensors:** `Rigidbody`, `BoxCollider` triggers (`OnTriggerEnter`), and tag-based player detection (`CompareTag("Player")`)
* **Architecture:** Decoupled Prefab hierarchy (`Root Empty` $\rightarrow$ `Model` + `SpawnTrigger`)

---

## 📂 Project Structure

```text
Assets/
├── Prefabs/
│   └── Road.prefab      # Modular road segment with mesh, solid collider, and trigger wall
├── Scripts/
│   ├── RoadGenerator.cs        # Central singleton managing chunk visibility and player position reset
│   ├── RoadSpawnTrigger.cs   # Lightweight trigger sensor notifying RoadGenerator on player entry
│   ├── PlayerController.cs   # Vehicle movement & steering via Unity Input System
│   └── FollowPlayer.cs       # Camera tracking script with offset
└── Scenes/
    └── MainScene.unity       # Test sandbox scene
```

---

## 🚀 Getting Started

If you are cloning this repository to inspect or experiment with the prototype:

### Prerequisites
* **Unity Hub** with **Unity 6.7** installed.
* A C# IDE such as **Visual Studio 2022** or **VS Code**.

### Setup Instructions
1. **Clone the repository:**
   ```bash
   git clone https://github.com/Fleskine/Car-Driving-Prototype.git
   ```
2. **Open in Unity:**
   * Open **Unity Hub**, click **Add > Add project from disk**, and select the cloned folder.
3. **Verify Scene Wiring (If Testing Custom Prefabs):**
   * Ensure the Player vehicle has the **`Player`** tag assigned in the Inspector.
   * Ensure the Player vehicle has a **`Rigidbody`** attached (`Is Kinematic` checked if using transform-based movement) so `OnTriggerEnter` events fire reliably.
   * Confirm the 4 road chunks are referenced in order inside the **`RoadGenerator`** component in the Hierarchy.
4. **Press Play:** Drive forward (`W` / `Up Arrow`) through the chunks and observe the Hierarchy/Scene view as Chunk 1 toggles off at Chunk 3 and seamlessly loops back at Chunk 4.

---

## 🗺️ Roadmap & Next Steps

This repository is an active learning sandbox. Planned experiments include:
- [ ] **Smooth Acceleration & Braking:** Replace constant speed with `Mathf.MoveTowards` momentum and inertia curves.
- [ ] **Prop & Scenery Randomization:** Swap roadside trees, streetlights, and barriers on Chunk 1 & 2 before the loop resets so every lap feels distinct.
- [ ] **AI Traffic Splines:** Add lightweight spline-following vehicles with forward `BoxCast` obstacle sensors.
- [ ] **Curved Roads:** Experiment with `com.unity.splines` for hills and highway bends.

---
