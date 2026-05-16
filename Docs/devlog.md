# Dev log — Unity MMO (SpacetimeDB)

Weekly notes on what I built, what broke, and what I learned.
Written for my future self and for portfolio/viva purposes.

---

## Week 1 — Project setup and tutorial completion

**Date:** [fill in your start date]

### What I built
Completed the SpacetimeDB Unity MMO tutorial by Clockwork Labs.
Players can connect to a local server, spawn in the world, and see each other move in real time.

### What was hard
Understanding the client/server split. In a normal Unity game, everything runs locally.
Here, the server (Rust module) owns the truth — the client just sends requests and listens to changes.
This mental model took a while to click.

### What I learned
- SpacetimeDB tables are like a live database every client subscribes to
- Reducers are server-side functions — the client calls them but cannot fake their result
- `spacetime start` runs everything locally at zero cost — no hosting needed

### What's next
- Set up folder structure and Git
- Write all four doc files
- Plan first feature addition: combat system

---

## Week 2 — [Title]

**Date:**

### What I built


### What was hard


### What I learned


### What's next


---

## Week 3 — [Title]

**Date:**

### What I built


### What was hard


### What I learned


### What's next


---

*(Copy the block above each Friday and fill it in. Takes 10 minutes.)*
