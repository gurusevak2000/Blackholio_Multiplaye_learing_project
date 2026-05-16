# Bug log — Unity MMO

Log every bug here as it happens — not after. Even one line helps.
The goal: never spend 3 hours rediscovering a fix you already found.

---

## Template (copy this for each new bug)

```
## Bug: [Short description]
**Date:** YYYY-MM-DD
**Status:** [ ] open / [x] fixed

**What happened:** [Exact behavior you saw]
**Expected:** [What should have happened]
**What I tried:** [Things you attempted before fixing]
**Root cause:** [What actually caused it]
**Fix:** [Exactly what you changed]
```

---

## Known SpacetimeDB gotchas (learn from others)

### Reducer name casing mismatch
**Symptom:** Calling a reducer from C# does nothing. No error, no server log.  
**Cause:** Rust reducers are `snake_case` (e.g. `attack_player`). The generated C# bindings wrap them differently. Always open the auto-generated `Reducer.g.cs` file and use the exact method name shown there — don't guess from the Rust name.

### Client not receiving table updates
**Symptom:** Table data changes on server but Unity UI doesn't update.  
**Cause:** Forgot to subscribe to the table. You must call `SubscribeToTable()` explicitly for each table you want to listen to. Subscribing to one table does not auto-subscribe to related ones.

### SpacetimeDB server not found on Play
**Symptom:** Unity console shows connection error on pressing Play.  
**Cause 1:** Forgot to run `spacetime start` before opening Unity.  
**Cause 2:** Module not published. Run `spacetime publish --server local mmo-game` after any Rust module change.  
**Fix:** Always start server first, then Unity.

### Player spawns at wrong position after reconnect
**Symptom:** Player appears at 0,0,0 instead of last position.  
**Cause:** Position is stored in a separate table from identity. On reconnect, position row may not exist yet when the client reads it.  
**Fix:** Add a null check on position lookup. If null, default to spawn point and create the row.

---

## Your bugs

*(Log your own bugs below as you hit them)*

---
