# Dev log — Blackholio

Weekly notes: what I built, what broke, what I learned.
Written for viva, portfolio, and my future confused self.

**Structure:** All work done in a single week goes under that week's section, even if it spans multiple days. This keeps related progress together and makes weekly reviews easier.

---

## Week 1 — Project setup

**Date:** 16/05/2026

### What I built
- Created Unity project (`Client-Unity`) using URP template
- Installed SpacetimeDB Unity package via Package Manager (URL method)
- Created `Game_Manager` GameObject in scene
- Added `Game_Manager.cs` script and SpacetimeDB NetworkManager component to it
- Installed SpacetimeDB CLI from official website
- Initialized C# server module using `spacetime init --lang=csharp` inside `blackholio/`
- Set up `Docs/` folder with four documentation files
- Initialized Git for the whole project

### What was hard
- Installing the Unity package via URL — easy to miss that `.git` must be at the end of the URL.
  Wrong: `https://github.com/clockworklabs/com.clockworklabs.spacetimedbsdk`
  Right: `https://github.com/clockworklabs/com.clockworklabs.spacetimedbsdk.git`

### What I learned
- SpacetimeDB has two separate parts: the **server module** (C# code in `server-csharp/`) 
  and the **client bindings** (auto-generated C# dropped into Unity's Assets folder).
  You write server logic once, then `spacetime generate` creates the client side for you.
- The `spacetimedb/Lib.cs` file is where all tables and reducers are defined on the server.
- `bin/` and `obj/` folders in `server-csharp/` are build artifacts — don't manually edit them.

### What's next
- Initialize Git (`git init` in `blackholio/`, then first commit)
- Watch tutorial section on defining first table in `Lib.cs`
- Define a `PlayerComponent` table and `CreatePlayer` reducer
- Run `spacetime generate` and verify bindings appear in Unity

---

## Week 2 — SpacetimeDB configuration & CLI debugging

**Dates:** 21/05/2026

### What I built
- Defined table structures in `Lib.cs`: Config, Entity, Circle, Food, Player, DbVector2
- Created a Debug reducer to test server connectivity
- Debugged and fixed SpacetimeDB CLI configuration issues

### What was hard
- **Database configuration mismatch:** The `spacetime.local.json` had an outdated database name (`server-csharp-m2yo6`) instead of `blackholio`. This caused the CLI to fail when trying to call reducers.
- **Server vs. client mismatch:** After publishing to `--server local`, the CLI still tried to reach `maincloud` because `spacetime.json` was set to `"server": "maincloud"`. Required adding `--server local` flag to commands or updating config.
- **Reducer name case sensitivity:** SpacetimeDB auto-converts reducer names to lowercase during registration. Defined `Debug` in code but had to call it as `debug` via CLI.

### What I learned
- Configuration files hierarchy: `spacetime.json` (base) + `spacetime.local.json` (local overrides)
- Always verify which server the CLI is pointing to before debugging connection errors
- Reducer names follow kebab-case/lowercase conventions on the server side, regardless of C# naming
- The CLI workflow requires: start server → publish module → then call reducers

### What's next
- Define `PlayerComponent` table in `Lib.cs` (with identity and username fields)
- Write `CreatePlayer` reducer to handle player registration
- Run `spacetime generate` to create C# bindings in Unity
- Test player creation via CLI and verify table subscription in client
- Build player movement and synchronization

---



*(Copy the block above every Friday. Takes 10 minutes.)*