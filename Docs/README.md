# Unity MMO — SpacetimeDB

A real-time multiplayer online game built with Unity and SpacetimeDB.
Players connect to a shared persistent world, move around, interact, and (eventually) fight enemies and level up.

Built as a learning project during MCA Semester 1, University of Mumbai.

---

## Tech stack

| Layer | Technology |
|---|---|
| Game engine | Unity 2022 (URP) |
| Multiplayer backend | SpacetimeDB (local) |
| Server module language | Rust |
| Client language | C# |
| Version control | Git |

---

## How to run locally

> No paid hosting needed. Everything runs on your machine.

### Prerequisites
- Unity 2022.x installed
- SpacetimeDB CLI installed (`spacetime` command available)
- Rust toolchain installed (for server module)

### Steps

1. **Start the SpacetimeDB server**
   ```bash
   cd Server
   spacetime start
   spacetime publish --server local mmo-game
   ```

2. **Open the Unity project**
   - Open Unity Hub
   - Add project from `Unity/` folder
   - Open the `MainScene`

3. **Press Play in Unity**
   - The client connects to `localhost:3000` automatically
   - Open a second Unity instance or build to test multiplayer

---

## Project structure

```
Blackholio/
├── Client-unity/          # Unity project (scenes, scripts, assets)
├── Server-csharp/         # SpacetimeDB Rust module (tables, reducers)
├── Docs/           # This documentation
│   ├── README.md
│   ├── devlog.md
│   ├── features.md
│   └── bugs.md
└── Assets-Raw/     # Raw sprites, audio before Unity import
```

---

## Current status

- [x] Project setup
- [x] Player spawning and movement (from tutorial)
- [x] Real-time position sync via SpacetimeDB
- [ ] Combat system
- [ ] XP and leveling
- [ ] Enemy AI
- [ ] Inventory

---

## What I learned building this

*(Fill this in as you go — great for interviews and viva)*

---

## Author

**Gur** — MCA Semester 1, University of Mumbai  
Built: 2025 | Stack: Unity + SpacetimeDB + C#
