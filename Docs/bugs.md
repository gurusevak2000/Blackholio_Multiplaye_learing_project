# Bug log — Blackholio

Log every bug here as it happens. Even one line helps.
Goal: never spend 3 hours rediscovering a fix you already found.

---

## ✅ Bug: SpacetimeDB Unity package failed to install

**Date:** 16/05/2026
**Status:** Fixed

**What happened:** Pasted the GitHub URL into Package Manager → nothing installed or threw an error.
**Expected:** Package installs successfully.
**Root cause:** Unity's Package Manager requires Git URLs to end with `.git`.
**Fix:** Used this exact URL:
`https://github.com/clockworklabs/com.clockworklabs.spacetimedbsdk.git`

---

## Known SpacetimeDB gotchas — learn these before hitting them

### Reducer name mismatch
**Symptom:** Calling a reducer from C# does nothing. No error, no server log.
**Cause:** The auto-generated bindings in `Assets/autogen/Reducer.g.cs` wrap reducer names
in a specific way. Always look up the exact method name there — don't guess from your C# server code.

### Client not receiving table updates
**Symptom:** Table changes on server but Unity UI doesn't update.
**Cause:** You must explicitly subscribe to each table you want to listen to.
Subscribing to one table does NOT auto-subscribe related ones.
**Fix:** Call the subscribe method for every table you need in `Game_Manager.cs` on connect.

### SpacetimeDB server not found when pressing Play
**Symptom:** Unity console shows a connection error immediately on Play.
**Cause 1:** Forgot to run `spacetime start` before opening Unity.
**Cause 2:** Module not published after a code change. Must re-run:
```bash
spacetime publish --server local blackholio
```
**Rule:** Always: start server → publish module → then press Play in Unity.

### Client bindings are stale after changing server tables
**Symptom:** Unity compiler errors in `autogen/` after adding a new table or reducer.
**Cause:** Bindings were not regenerated after the server module changed.
**Fix:** Re-run generate command every time you change `Lib.cs`:
```bash
spacetime generate --lang=csharp --out-dir ../Client-Unity/Assets/autogen
```

---


## ✅ Bug: Failed to find database `server-csharp-m2yo6`

**Date:** 21/05/2026
**Status:** Fixed

**What happened:** Ran `spacetime call blackholio Debug` and got error: `Error: failed to find database 'server-csharp-m2yo6'`.
**Expected:** Command should connect to the `blackholio` database and call the Debug reducer.
**Root cause:** The `spacetime.local.json` file had an outdated database name (`server-csharp-m2yo6`) instead of the actual database name (`blackholio`). The CLI reads this config file to determine which database to connect to.
**Fix:** Updated `spacetime.local.json` to:
```json
{
  "database": "blackholio"
}
```

---

## ✅ Bug: HTTP 404 error - No such database on maincloud

**Date:** 21/05/2026
**Status:** Fixed

**What happened:** After fixing the database name, ran `spacetime call blackholio Debug` and got: `Error: No such database. HTTP status client error (404 Not Found) for url (https://maincloud.spacetimedb.com/...)`.
**Expected:** Command should connect to the local database and call the Debug reducer.
**Root cause:** `spacetime.json` had `"server": "maincloud"` which made the CLI try to reach the cloud server (https://maincloud.spacetimedb.com) instead of the local server. The database was published to local (`--server local`) but the CLI was configured to hit the cloud.
**Fix:** Added `--server local` flag to the command:
```bash
spacetime call --server local blackholio Debug
```
Alternative: Update `spacetime.json` to `"server": "local"` for local development.

---

## ✅ Bug: No such reducer `Debug` - case sensitivity issue

**Date:** 21/05/2026
**Status:** Fixed

**What happened:** Ran `spacetime call --server local blackholio Debug` and got: `Error: No such reducer OR procedure 'Debug' for database 'blackholio'. A reducer with a similar name exists: 'debug'`.
**Expected:** The Debug reducer should be called successfully.
**Root cause:** Reducer names in `Lib.cs` are defined with capital letters (e.g., `Debug`), but SpacetimeDB CLI automatically converts reducer names to lowercase when registering them. The command was using the wrong case.
**Fix:** Called the reducer with lowercase name:
```bash
spacetime call --server local blackholio debug
```

--- 