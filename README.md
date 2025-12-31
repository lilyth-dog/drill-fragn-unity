# 🚀 Drill Fragn: Void Genesis

> *A dark, atmospheric colony simulation set on a hostile alien world. Dig deep. Build smart. Survive.*

![Unity](https://img.shields.io/badge/Unity-2022.3+-blue?logo=unity)
![License](https://img.shields.io/badge/License-MIT-green)
![Status](https://img.shields.io/badge/Status-In%20Development-orange)

---

## 🌑 Overview

**Drill Fragn** is a 2D grid-based colony simulation game where you manage a team of stranded colonists and autonomous drones on a mysterious alien planet. Mine resources, uncover ancient artifacts, research forbidden technologies, and unravel the secrets of a cosmic cult — all while battling environmental hazards like gas pockets, lava flows, and system overloads.

### Core Gameplay Loop:
1.  **Drill** - Command drones to dig through procedurally generated terrain.
2.  **Collect** - Gather **Ore**, **Crystal**, and **Void Essence**.
3.  **Build** - Construct life-support systems, power grids, and logistics networks.
4.  **Survive** - Manage oxygen, food, temperature, and the psychological stress of your colonists.
5.  **Escape** - Activate the **Void Gate** to evacuate survivors... if any remain.

---

## 🛠️ Technology Stack

| Category | Technology |
| :--- | :--- |
| **Engine** | Unity 2022.3 LTS |
| **Language** | C# |
| **Rendering** | Unity 2D (Tilemap, SpriteRenderer) |
| **UI** | Unity UI (Canvas, Text, Buttons) |
| **AI Integration** | [Unity MCP](https://github.com/CoderGamester/mcp-unity) (Model Context Protocol) |

---

## 📁 Project Structure

```
drill fragn unity/
├── Assets/
│   └── Scripts/
│       ├── Agents/        # Human, Drone, Agent (AI & Needs)
│       ├── Core/          # GameManager, AudioManager, InputManager
│       ├── Systems/       # Pathfinding, Power, Fluids, Drill
│       ├── UI/            # MainMenuManager, GameHUD
│       └── World/         # MapManager, TileData
├── Packages/
│   └── manifest.json      # Package dependencies (inc. MCP)
└── ProjectSettings/
    └── ProjectVersion.txt # Unity version info
```

---

## 🚀 Getting Started

### Prerequisites
*   **Unity Hub** with **Unity 2022.3 LTS** or newer installed.
*   (Optional) **Node.js 18+** if you want to run the MCP server bridge.

### Installation
1.  **Clone** this repository:
    ```bash
    git clone https://github.com/YourUsername/drill-fragn-unity.git
    ```
2.  **Open Unity Hub** and click **Add**.
3.  Navigate to the cloned `drill fragn unity` folder and select it.
4.  **Open the project**. Unity will import assets and resolve dependencies.

### First Run
1.  Open `Scenes/MainMenu` (or create one and add `MainMenuManager`).
2.  Press **Play** ▶️ in the Editor.

---

## 🔌 Unity MCP Integration

This project includes a pre-configured dependency for the **Unity MCP Server**. Once activated, you can control Unity from external AI clients (e.g., Claude, Cursor).

### Activating MCP
1.  Open the project in Unity.
2.  Go to **MCP → Start Server** in the top menu bar.
3.  In your AI client, configure the MCP server URI (default: `ws://localhost:8080`).

### Example AI Prompts
> "Create a new Empty GameObject named 'GameManager' and attach the `GameManager.cs` script."

> "Find all Drones in the scene and set their `battery` to 100."

---

## 🎮 Game Systems

### World Generation (`MapManager`)
*   Uses **Perlin Noise** to create natural underground formations.
*   Generates resource clusters (**Ore**, **Crystal**).

### Agents (`Human`, `Drone`)
*   **Humans** have needs: Hunger, Oxygen, Stress, Faith.
*   **Drones** are powered by batteries and can specialize (Excavator, Hauler).

### Power Grid (`PowerManager`)
*   Buildings register as **Producers** or **Consumers**.
*   Power is distributed based on supply/demand ratio.

### Fluids (`FluidManager`)
*   Simple **Cellular Automata** for gas diffusion.
*   Gases rise; liquids (planned) fall.

---

## 📜 License

This project is licensed under the **MIT License**. See `LICENSE` for details.

---

## 🙏 Acknowledgments

*   **Unity Technologies** for the game engine.
*   **[CoderGamester's mcp-unity](https://github.com/CoderGamester/mcp-unity)** for the MCP integration.
*   Inspired by **Oxygen Not Included**, **Factorio**, and **RimWorld**.

---

## 🐱 Contributing

Contributions are welcome! Please open an issue or submit a pull request.

---

*May the Void guide you.* 🟣
