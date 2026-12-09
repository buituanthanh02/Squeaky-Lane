<div align="center">
  <img src="Assets/_Project/Art/AppIcon/app_icon.png" alt="Squeaky Lane Icon" width="120" />
  <h1>Squeaky Lane</h1>
  <p><strong>3D Portrait Mobile Casual Puzzle Game built with Unity &amp; C#</strong></p>
  <p>
    <a href="https://drive.google.com/file/d/1I1IDerL6dYbZTfNzrb8Jh-fexI5w1R2f/view?usp=sharing">
      <img src="https://img.shields.io/badge/%E2%AC%87_Download_Android_APK-Google_Drive-34A853?style=for-the-badge&logo=android&logoColor=white" alt="Download Android APK" />
    </a>
    <a href="https://www.canva.com/design/DAHdEeYsRlk/RmG49goX_kkdJ-t9N-QwLw/view">
      <img src="https://img.shields.io/badge/%E2%96%B6_Gameplay_Demo_%26_Slides-Canva-00C4CC?style=for-the-badge&logo=canva&logoColor=white" alt="Watch Gameplay Demo & Presentation on Canva" />
    </a>
  </p>
  <p>
    <img src="https://img.shields.io/badge/Unity-2022.3.62f2_LTS-000000?logo=unity" alt="Unity 2022.3.62f2" />
    <img src="https://img.shields.io/badge/Language-C%23-239120?logo=csharp" alt="C#" />
    <img src="https://img.shields.io/badge/Platform-Android_(IL2CPP_%7C_ARM64)-3DDC84?logo=android" alt="Android" />
    <img src="https://img.shields.io/badge/Architecture-3--Layer_asmdef-0A66C2" alt="3-Layer Architecture" />
  </p>
</div>

---

## Play &amp; Gameplay Demo

<div align="center">
  <a href="https://www.canva.com/design/DAHdEeYsRlk/RmG49goX_kkdJ-t9N-QwLw/view">
    <img src="Assets/_Project/Art/UI/Menu/menu_wash_exit.png" alt="Click to Watch Squeaky Lane Gameplay Demo on Canva" width="260" />
  </a>
  <p>
    <em>Click the preview banner or button above to view the <strong>Gameplay Video &amp; Project Presentation on Canva</strong>, or <a href="https://drive.google.com/file/d/1I1IDerL6dYbZTfNzrb8Jh-fexI5w1R2f/view?usp=sharing"><strong>download the playable Android APK here</strong></a>.</em>
  </p>
</div>

---

## Overview

**Squeaky Lane** is a one-handed 3D portrait puzzle game for Android where players route expressive toy cars out of a grid-based parking lot through matching color brush gates. Unlike standard single-direction block-escape puzzles, cars move bidirectionally along their body axis and must solve **two-phase washing objectives**—muddy cars cannot exit their color gate until they first pass through a water wash tunnel, scrub clean, and reverse back onto the board.

Every level in the campaign is validated by an integrated **Breadth-First Search (BFS) puzzle solver** to guarantee 100% solvability and meaningful mechanic interactions.

---

## Key Gameplay Features

- **Expressive 3D Toy Cars & One-Way Town Loop:** Distinct vehicle silhouettes with animated windshield eyes, procedural body motion (squish, pitch, bounce, collision wobble), and post-exit traffic routing around a 3D town perimeter.
- **Interlocking Puzzle Mechanics:**
  - **Color Brush Gates:** Allow exit only when a car matches the gate color and is free of mud.
  - **Mud & Water Wash Tunnels:** Mud splatters block exit gates; water tunnels scrub cars with foam and reverse them back into the lot.
  - **2×2 Turntables:** Rotate cars 90° clockwise to switch movement axes when valid space is available.
  - **Alternating Traffic Lights:** Toggle red/green phases after every player move.
  - **3-Cell Push Trucks:** Push an entire row/column of blocking cars forward by one cell.
  - **Wall Portals:** Teleport cars across paired perimeter walls with preserved momentum and reoriented exit direction.
- **Smart Boosters with Preview Confirmation:**
  - **Undo (3D Hologram Rewind):** Displays a 3D hologram of the previous car state before rewinding.
  - **Time Freeze:** Freezes the countdown timer for 10 seconds with animated frost overlays.
  - **3D Crane (`CraneScan`):** Pre-scans remaining board states via the BFS solver so players can only crane out cars that leave the puzzle solvable.
  - **Auto-Solve:** Computes the shortest winning path from the current state and executes the next 3 optimal moves.
- **One-Handed Mobile Controls:** Supports both half-car tap selection and directional swipes under a `58°` angled orthographic camera, plus two-finger pinch-to-zoom and pan on large boards.

---

## Software Architecture

The codebase enforces strict one-way dependencies across Unity **Assembly Definitions (`.asmdef`)**, keeping core puzzle rules completely independent of `UnityEngine`:

```mermaid
graph TD
    Editor["SqueakyLane.Editor<br/>(Custom LevelEditorWindow & Asset Tools)"] --> Presentation
    Editor --> Game
    Editor --> Core
    Tests["EditMode Tests<br/>(Rule Unit Tests & Solver Validation)"] --> Core
    Tests --> Game
    Tests --> Presentation
    Presentation["SqueakyLane.Presentation<br/>(Single-Scene Flow, 3D Views, Input, Shaders, VFX, Audio, uGUI)"] --> Game
    Presentation --> Core
    Game["SqueakyLane.Game<br/>(GameSession, Undo History, JSON Loader, Timer, StuckDetector, Configs)"] --> Core
    Core["SqueakyLane.Core (Pure C# — noEngineReferences: true)<br/>(Immutable GameState, Deterministic MoveResolver, BFS Solver)"]
```

### Engineering Highlights

1. **Pure-C# Immutable Core (`SqueakyLane.Core`):**
   - `GameState` is immutable; `MoveResolver` produces a new state snapshot plus a deterministic sequence of `MoveEvent` records (`step`, `mud`, `water`, `rotate`, `push`, `tele`, `exit`, `stop`).
   - Multi-step **Undo** in `GameSession` simply restores prior `GameState` snapshots without risk of visual or state desynchronization.
   - Presentation components purely replay `MoveEvent` streams rather than re-evaluating gameplay rules.
2. **In-Engine BFS Solver & Dead-End Detection (`Core/Solver` & `Game/SearchServices`):**
   - Compact byte-key state encoding (`StateKey`) allows the BFS solver and budgeted `StepSearch` to evaluate thousands of board states in milliseconds without touching `GameObject` or `Transform` instances.
   - Powers offline level validation, runtime dead-end detection (`StuckDetector`), **Auto-Solve**, and safe target filtering for the **Crane** booster (`CraneScan`).
3. **Data-Driven Level Pipeline & Custom Editor Tooling:**
   - Levels are stored as lightweight JSON assets (`Resources/Levels/level_*.json`) and mapped to 3D prefabs, materials, and feel curves via `ScriptableObject` catalogs (`CarCatalog`, `MechanicCatalog`, `GameConfig`, `FeelConfig`, `CameraConfig`).
   - Includes a custom Unity `EditorWindow` (**`Tools -> Squeaky Lane -> Level Editor`**) for grid-based level authoring, 3D previewing, JSON serialization, and solver verification outside Play Mode.
4. **3D Perspective-Safe Touch Projection (`Presentation/InputController`):**
   - Under a `58°` tilted camera, screen-space top/bottom splits cause misclicks. `InputController` raycasts onto car colliders and projects the 3D hit offset onto the car's board-space forward axis (dot product) to distinguish front vs. rear taps reliably, with immediate swipe triggering and `9 mm` DPI-aware turntable hit targets.
5. **Single-Scene Mobile Performance & Visual Polish:**
   - Runs entirely within `Play.unity` for instant transitions between the 3-page swipeable main menu and levels without scene-reload hitches.
   - Uses custom shaders (planar shadows without shadow-map overhead, smooth-normal stencil car outlines, 3D scanline undo holograms, car shine sweeps), dynamic mesh/sprite batching (`WashSpriteBatch`, `WinBurst`, `CityMesh`), GPU instancing, and pooled particle budgets.

---

## Project Structure

```text
Assets/_Project/
├── Config/                  # ScriptableObject configs & catalogs (Game, Feel, Camera, Cars, Mechanics, SFX)
├── LevelDesign/             # Design-time JSON level workspace managed by the custom Level Editor
├── Prefabs/                 # GameRoot, 3D car variants, toy mechanics, UI elements, VFX
├── Resources/Levels/        # Runtime JSON campaign levels & level_order.json
├── Scenes/
│   └── Play.unity           # Single-scene entry point (Camera, GameRoot, SafeArea Canvas)
├── Scripts/
│   ├── Core/                # Pure C# puzzle domain (Model, Rules, BFS Solver)
│   ├── Game/                # Session management, JSON loader, timer, StuckDetector, configs
│   ├── Presentation/        # BoardView, CarView, ActionAnimator, InputController, UI, Audio, VFX
│   └── Editor/              # Custom LevelEditorWindow & asset generation utilities
└── Tests/EditMode/          # Automated EditMode unit tests & level solvability suites
```

---

## Getting Started

### Prerequisites
- **Unity `2022.3.62f2` LTS** (3D Built-in Render Pipeline)
- **Android Build Support** module (for building IL2CPP ARMv7/ARM64 APKs)

### Running in Unity Editor
1. Clone the repository:
   ```bash
   git clone https://github.com/buituanthanh02/Squeaky-Lane.git
   ```
2. Open the project folder in **Unity Hub** using Unity `2022.3.62f2`.
3. Open `Assets/_Project/Scenes/Play.unity` and press **Play** (recommended Game View aspect: Portrait `1080×1920` or `9:19.5` in Device Simulator).

### Level Editor & Automated Tests
- **Custom Level Editor:** Open **`Tools -> Squeaky Lane -> Level Editor`** in the Unity menu bar to inspect, edit, preview, and validate JSON levels.
- **Unit & Solvability Tests:** Open **`Window -> General -> Test Runner`**, select the **EditMode** tab, and click **Run All** to verify core puzzle rules, golden traces, and campaign level solvability.

---

## Notes

Developed as a Unity Developer internship capstone and portfolio project. Not intended for commercial distribution.
