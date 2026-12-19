# Bell Vault • Phase 2.5 development baseline

**Approved for Phase 3.** See [study and test guide](Study.md). Gilded Weir is provisional. V also previews Starfall Choir. Final art direction remains open.

Open Assets/Necron/Scenes/BellVault.unity and press Play. The original build list still launches SampleScene. Use the build override in [the review guide](Study.md). Serve an existing local release with `python3 Tools/QA/serve.py --studies`, then open http://127.0.0.1:18474/ and choose Enter the vault.

| Control | Action |
|---|---|
| WASD or arrows | Move |
| Hold left click | Swing toward the pointer |
| Hold J | Face and cut toward the Husk |
| Q | Toggle proximity attacks, then move or strike to begin |
| Space or left Shift | Dash along movement or facing |
| E or right mouse | Raise the ward for 390 ms |
| Escape or P | Pause and resume |
| M / R | Mute / restart |
| Up and Down during pause | Choose master, music, crypt or effects |
| Left and Right during pause | Change the selected gain |

Watch the expanding line. Guard a late circular slam for 18 counter damage. The next pink lane pierces the ward. Step sideways or dash through the impact. The gold bar shows dash recharge and blue shows guard. Each enemy hit costs 50 HP. A complete three-cut chain deals 72 of 150 HP. Mute, gain and auto mode persist through retry in this session.

## Project map

[Design](Design.md) · [Architecture and decisions](Architecture.md) · [Art workflow](Art.md) · [Audio review](Audio.md) · [Provenance](Provenance.md) · [Gate definitions](Acceptance.md) · [Phase 2 QA](Phase2.md)

## Next decisions

- Obtain player feedback on movement, timing, attack readability, silhouettes and mix. Profile the release build on the target laptop. Investigate the GLCore path-tracing limit before adopting baked lighting.
- Phase 3 after acceptance — add a second weapon, a Ranger contrast, a short route with a shrine or elite choice, temporary powers, a boss and banked progression.
- Phase 4 — equipment instances, mastery, upgrade economy and balance simulation.
- Phase 5 — seeded room graph, biome kits, advanced enemies and bosses.
- Phase 6 — finish accessibility, save recovery, audio and UI. Competitive work requires separate authorization.
- Phase 7 — balance, browser and native QA, licensing, title clearance and release approval.

The owner authorized verified milestone pushes to main. Keep cloud linkage empty and personal or automation settings out of Git. No external services or gameplay telemetry are enabled by this work.

## Checkpoint • 2026-12-19

The tested Phase 2 implementation is commit `ab8eed6d5e664c3600e2b814598f7eae9d95e616`. The following documentation commit records that hash. Review Docs/Phase2.md for the 15 automated checks, release build, 81 measured browser rounds, the unresolved GLCore lightmapper diagnostic and human review items.
