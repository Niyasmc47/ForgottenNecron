# Architecture and decisions

> See [Phase 4](Explore.md) for current runtime rules and [Handover](Handover.md) for controls. See [Phase 2.5](Study.md) for the approved development baseline. The original design and technical notes below are historical.

## Current boundaries

- **Necron.Runtime** holds the duel. DuelRules is the authored balance asset. Duel owns positions, health, cooldowns, combat events and outcomes. Step consumes movement, aim and commands in XZ. It reads Unity math types and settings, with no scene searches or frame clock. Feed explicit time to tests.
- Vault adapts keyboard and pointer input. It caps long frame deltas and subdivides to at most 1/90 s per step. Press edges are consumed once. It drives the camera, sound and reusable effect objects. Figure animates rigid parts. VaultHud updates labels when values change. No runtime geometry generation.
- VaultBuilder in the Editor folder imports the intermediate mesh data and serializes scene references. The runtime has no dependency on Blender, JSON files or editor APIs. Necron.EditMode and Necron.PlayMode isolate tests.
- Intentional limits include one circular room, analytic boundaries, one opponent with two attack patterns, hardwired keys, procedural animation and an ordinary local clock. The current simulation does not promise deterministic replay. No packages or online services were added.

## Extension plan

1. Extract commands and targeting when adding the second weapon. Store stable IDs and immutable class, weapon, ability, encounter and status definitions separately from mutable actor state. Resolve attack phase, contact, armor and resistance, damage, status and presentation events in order. Keep invulnerability explicit. Give each attack a hit ledger.
2. Introduce pooled projectiles, effects and capped reaction queues when counts require them. Key fusion rules by ordered tags and trigger type. Limit depth, repetitions and lifetime. Track source and cast IDs. No reflective runtime discovery.
3. Generate a seeded room graph from port-compatible handcrafted modules. Split random streams for layout, combat and drops. Validate graph reachability and walkable spawn clearance before activation. Use a bounded retry count and a proven fallback layout.
4. Split profile, run and user preferences. Serialize versioned records with revision, integrity check and migration chain. Write a new slot, flush, read back and only then advance the active revision. Retain the previous good record. Test missing, corrupt, older, interrupted and quota-denied writes. Show a session-only warning when storage is unavailable. Verify browser persistence after reload before promising durability. Keep cloud sync and authentication separate.
5. Budget camera motion, particles, voices, memory and downloads from measured full encounters. Scale shadows, resolution and decoration independently of collision, attack counts and warning timing. Expose shake with zero as a valid value.

## Decision record • 2026-12-19

| Decision | Reason | Revisit |
|---|---|---|
| Separate BellVault scene and explicit build scene list | Preserve the template and existing build configuration | When the main menu owns startup |
| Elevated orthographic camera with slight follow | Keep attack radii consistent and see the rim | Compare at narrow aspect ratios and with crowds |
| Vertex colors and analytic torch light in URP | Avoid extra textures, dynamic lights and dependence on the GL lightmapper | Profile Web overdraw and evaluate richer materials |
| First weapon and enemy only | Validate defense and feedback before content expansion | After player review |
| Clear disabled Unity cloud linkage locally | Owner requested removal. No service settings or remote projects changed | Before connecting any future services |

## Phase 2 decisions

Duel snapshots direction at sword windup and evaluates the arc at contact. Dash and guard cancel a pending swing. Dash wins simultaneous inputs. Smash uses a radius. Toll projects onto a locked axis and transverse width. Both signals use the exact geometry from the rules asset. The animation clock pauses on impact except for a new defensive command. The authored movement speed and cooldowns are editable in Duel.asset.

The Web quality profile uses URP Forward and ColorHigh cookie precision. The startup page defers instantiation until an explicit gesture. Browser-local audio gains use a bounded voice pool. Tools/QA contains the loopback server and a Playwright sampling function. Neither is part of the player. No remote data collection.
