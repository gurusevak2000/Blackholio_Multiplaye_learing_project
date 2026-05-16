# Feature tracker — Unity MMO

One entry per feature. Write the plan before coding. Tick tasks as you go.

---

## ✅ Core tutorial (complete)

**Status:** Done  
**What it includes:** Player spawning, real-time movement sync, basic name display  
**SpacetimeDB tables:** `PlayerComponent`, `Transform`  
**SpacetimeDB reducers:** `CreatePlayer`, `UpdatePlayerPosition`

---

## 🔲 Combat system

**Status:** Planned  
**Goal:** Players can attack each other and lose health. Game has actual conflict.  
**Approach:** Server-side reducer validates hits. Client sends intent only.  
**Done when:** Two Unity instances can reduce each other's HP to 0.

### Tasks
- [ ] Add `HealthComponent` table column to player entity in Rust module
- [ ] Write `AttackPlayerReducer` in Rust — validates range, applies damage
- [ ] Add attack input (Space key) on Unity client
- [ ] Call reducer from `PlayerCombat.cs` on keypress
- [ ] Subscribe to health changes on client side
- [ ] Update health bar UI when value changes
- [ ] Test with two Unity instances on localhost

### Notes
- Remember: reducer names in Rust are `snake_case`, check generated C# bindings for exact call name
- Hitbox: start with a simple distance check (e.g. within 2 units), no physics needed yet

---

## 🔲 Persistent XP and leveling

**Status:** Planned  
**Goal:** Character data survives disconnect/reconnect. Player has a reason to keep playing.  
**Approach:** Add `PlayerCharacter` table in server module. Level-up logic in reducer.  
**Done when:** Logging out and back in shows same XP and level.

### Tasks
- [ ] Add `PlayerCharacter` table (identity, xp, level, stats)
- [ ] Write `GainXpReducer` — adds XP, triggers level-up if threshold crossed
- [ ] Subscribe client to own row using identity filter
- [ ] Display XP bar and level in Unity HUD
- [ ] Test: earn XP, disconnect, reconnect, verify data persists

### Notes
- Use `Identity` type as the primary key so each player owns their own row
- Level curve formula: `xp_needed = level * level * 100` (simple quadratic, adjust later)

---

## 🔲 Inventory and loot drops

**Status:** Planned  
**Goal:** Defeating enemies drops items. Players collect and hold items.  
**Approach:** Items as ScriptableObjects client-side. `InventoryTable` server-side.  
**Done when:** Picking up a dropped item adds it to the player's inventory grid.

### Tasks
- [ ] Create `ItemDefinition` ScriptableObject (id, name, icon, stats)
- [ ] Build `ItemDatabase` — list of all item SOs, looked up by id
- [ ] Add `InventoryTable` in server module (identity, item_id, quantity)
- [ ] Write `PickupItemReducer`
- [ ] Build inventory grid UI (Unity UI Toolkit or uGUI)
- [ ] Test: item appears in world, player walks over it, appears in inventory

---

## 🔲 Enemy AI (server-simulated)

**Status:** Planned  
**Goal:** World has hostile NPCs. Gives combat a target beyond other players.  
**Approach:** Enemy state stored in SpacetimeDB. Server ticks move/attack logic. Client interpolates visuals.  
**Done when:** Enemies spawn, patrol, chase players within range, and deal damage.

### Tasks
- [ ] Add `EnemyTable` (id, position, health, state, target)
- [ ] Write `EnemyTickReducer` — runs on a scheduled interval server-side
- [ ] Implement FSM states: Idle → Patrol → Chase → Attack
- [ ] Subscribe client to `EnemyTable`, spawn prefabs and interpolate positions
- [ ] Wire enemy attacks to player `HealthComponent`
- [ ] Test: enemy chases and damages player

---

## 🔲 Networked health bars and nameplates

**Status:** Planned  
**Goal:** Every player has a visible name and HP bar above their character.  
**Approach:** World-space Canvas per character. Bound to SpacetimeDB subscription.  
**Done when:** Damage dealt to any player is visually reflected on their nameplate in real time.

### Tasks
- [ ] Create `PlayerNameplate` prefab (World Space Canvas, name text, HP slider)
- [ ] Attach to player prefab, set to face camera (billboard script)
- [ ] Bind HP slider value to player's `HealthComponent` subscription update
- [ ] Test with two clients: damage one, verify the other sees the bar drop

---

## 🔲 Hit feedback (VFX and screen shake)

**Status:** Planned  
**Goal:** Attacks feel impactful. "Game feel" polish.  
**Approach:** Object-pooled damage numbers, Cinemachine impulse on hit, particle prefab.  
**Done when:** Getting hit shows a floating damage number, a particle burst, and a small camera shake.

### Tasks
- [ ] Create `DamageNumber` prefab (TextMeshPro, animates up and fades)
- [ ] Build `DamageNumberPool` using Unity's object pooling system
- [ ] Add `CinemachineImpulseSource` to player, trigger on damage received
- [ ] Create hit particle prefab, spawn via `VFXManager` singleton
- [ ] Test: all three effects trigger on hit

---

*(Add new features here as you plan them)*
