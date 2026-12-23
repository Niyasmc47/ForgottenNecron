# Phase 6 • Circuit

## A • Routes

The dungeon selector defaults to winding routes. Classic keeps the eastbound route. Five mandatory halls connect to treasure, an optional fight and a secret. The chest branch loops back to the first bridge. About a third of maps add a healing spring. Four compass directions, clipped corners and larger boss arenas use shared collision and map data.

72 EditMode and two PlayMode cases passed. ThousandPlans checks 1,000 seeded layouts across five floors and difficulties, pairwise overlap, spawn inclusion, side trips, gate transitions and exit traversal with simulated combat results. It caught an early westward exit trigger. Original code and procedural geometry only.

## B • Patrols

Winding routes budget enemies by threat and area. The pool allows eight actors, 36 shots and one shared attack-start delay. Smaller halls cap groups at six. The third hall can hide reserves for six seconds. Cantors call one early on a healing chant. Clearing the active wave immediately brings up a replacement with a short recovery. The optional challenge adds a delayed hound. Classic packs stay intact.

73 EditMode and two PlayMode cases passed, including a peak of eight active enemies and no premature settlement. Art and sounds reuse the original project pool. Hardware profiling follows in H.

## C • Personal trials

Base → Daily & records → Daily challenge. The local UTC date determines a shared Normal Bell Vault seed, with half inter-hall recovery on even dates. Starter mode rebuilds class stats from a fresh ledger every fight. Personal gear has a separate daily best. Both still grant normal rewards. Local active timers include traversal, hit stop and combat through boss settlement, exclude menus and post-victory wandering. Regular records use class, difficulty and floor across both layouts. Daily slots hold the latest completed day per class and kit. IResults is a submission boundary. The client clock and scores are untrusted. No network services.

Save v7 upgrades v6 after older migrations. 74 EditMode and two PlayMode tests passed including starter parity, seed equality, time selection, depth and day rollover. Secondary damage now skips hidden reserves and counts toward the run total. Original code and existing atlas only.

## D • Field guide

From Daily & records, choose Field guide. Forty achievement progress bars derive from permanent milestones, 31 equipment and relic slots, 12 powers, four fusion recipes and 15 bestiary entries. Encounter totals count deployed units when fights settle, including losses. Legacy trophies reveal their boss, with counts starting in v8. Historical times, defensive plays and classes used for old clears cannot be reconstructed. Save migration preserves prior inventory. 75 EditMode and two PlayMode tests passed.

Art source is Tools/Foundry/insignia.py. Fifteen original line masks and 40 ribbon medals extend the in-house atlas in Git LFS. No external assets or license changes.

## E • Endless and balance

Endless cycles Swift, Armored, Chilling and double currency halls, with elite bosses, five extra shard reward steps and four rotating biomes. Depth credit saturates at 1,000,000. The threat input is five plus completed stages. The first ten points accrue linearly, then one per five through input 60. Including floor and difficulty, 34 points means at most 2.666× base HP and 3.858× base hit power. Attack tempo, speed, group size and warning delay have independent bounds. Sustained deep clears still need human balance testing.

BuildMatrix runs the fourth hall with four seeds, all 18 weapons, levels 1/12/30 and ranks 0/4/8 on Normal, Expert and Abyss with late Endless modifiers. It presses skills on cooldown, reacts to the focused tell and uses all four fusions across mid and late builds. 215/216 clears both before and after tuning. Arc loom led late clears at 2.65 s mean, now 2.88 s after reducing damage, rate and chain fraction. Right-branch Arcanist gained 10 HP. Mid Starfall still lost once against mixed pressure. Early melee averaged about six seconds for Vanguard. Tactics, telegraphs and incoming hits warrant playtesting before further changes. See BuildMatrix.cs for the reproducible local CSV. The simulations exercise mechanics, without measuring displayed frames.

77 EditMode and two PlayMode tests passed. Original code only.

## F • Camp

Loadout & training saves one weapon and four wearables per class, validated together. Runes, forge and class progress remain live. Start training enables prompts that follow movement, attacks, dashes, guards, skills and drafts. Training can be skipped or restarted. The inventory accepts English letter and space searches. Enter applies and Escape clears while editing. Stars sort first within the selection. Shard exchanges require confirmation. Save v9, 78 EditMode and two PlayMode tests passed. Original code and project icons only.

## G • Controls and accessibility

Settings → Display & controls cycles interface sound, shake (default off), reduced motion, damage numbers, combat effects, UI size (85–100%) and player URP render scale (70–100%). Fullscreen depends on host permission. Change eight keys with duplicate and reserved key rejection. Mouse, arrows and Shift remain alternatives. Tab toggles minimap size. Warnings retain timed shapes and text. No controller claim. Save v10 preserves earlier preferences. 79 EditMode and two PlayMode tests passed. Original code uses the installed URP runtime.

## H • Migration, diagnostics and stress tests

Chrome received a copy of a disposable Phase 5 IndexedDB at the same localhost origin. The v6 Ranger opened at level 4 with 316 XP, Rime jack +1, Volley +1, Brass guard, 84 coins, 5 ore and Hard unlocked. The saved set and K attack key survived reload and a closed/reopened browser. Existing two-slot validation still rejects broken payloads and newer malformed fields. No manual import/export or cloud backup. Keep a separate browser-profile backup.

79 EditMode and three PlayMode tests passed. LivePatrol drove Vault.Advance with real views, Abyss Endless depth nine, Spark, Rain and Echo. The first Editor pass sampled 55 Necromancer and 108 Engineer steps. Median/p95 elapsed CPU-side call time in ms was 0.026/1.789 and 0.037/0.139 respectively. Active peaks were three and eight, shots four and eleven. Unscaled Editor intervals peaked at 243 and 62 ms including setup. GC.GetAllocatedBytesForCurrentThread returned zero deltas within this narrow call on Mono. That excludes logging, engine allocations and other frame work. No whole-frame zero allocation claim.

A Pipeline ObjectDisposedException refers to HttpListenerResponse during a listener shutdown. The server recovered after assembly reload. The old gameplay domain-reload safeguard remains. Stop Play before recompilation. The scene uses shared two-bone mantle rigs and procedurally animated pieces. Rig replacement is tracked in the [quality plan](Quality.md).

## I • Platform acceptance • 23 December 2026

The playable scene is Assets/Necron/Scenes/BellVault.unity. The [content inventory](Handover.md), [art ledger](Provenance.md) and [Phase 7 plan](Quality.md) accompany this report. This is a development checkpoint. Public release remains gated on owner review, the audiovisual overhaul, balance and release acceptance.

All three Unity 6000.7.1f1 Pipeline builds succeeded, each with zero reported warnings and errors. Build totals below come from the build reports. Initial Web and Windows requests during target recompilation were rejected before queuing. Both succeeded after the Editor became ready.

| Target | Ignored artifact | Report bytes | Build seconds | Runtime scope |
|---|---|---:|---:|---|
| Web | Builds/CircuitWeb/index.html | 12,814,730 | 291.2 | Two complete Chrome routes and Firefox opening combat |
| Linux x64 | Builds/CircuitLinux/ForgottenNecron.x86_64 | 121,228,282 | 66.3 | Windowed 1280 × 720 title render and clean shutdown, RTX 2050, isolated preferences |
| Windows x64 | Builds/CircuitWin/ForgottenNecron.exe | 116,084,631 | 76.1 | PE32+ x86-64 inspected on Fedora. No Windows runtime test |

Chrome ran with its sandbox enabled on the loopback origin. A migrated Ranger followed east, north, east, north and exited east on Hard, clearing Bell Vault in 48.657 active seconds. The fourth hall had four opponents. The results showed 1,744 damage dealt and 153 taken. A copy of the closed profile displayed the same local time and cleared Hard Night Vault's opening encounter. The fresh standard Ranger daily followed east, south, west, south and exited east in 48.864 active seconds. The daily time appeared in its own slot. Six medals and the observed bestiary entries appeared. These are automation results with menus excluded. No fabricated competitors or authoritative scoring.

Chrome checks covered 1280 × 720, 1366 × 768, 1920 × 1080, fullscreen, canvas focus, pointer selection, remapping, search, menu audio, game audio, reload and reopen. The two local recordings contain H.264 video and AAC audio with measured peaks of −6.2 and −18.6 dB. The drivers logged no Chrome player exceptions. Firefox 162 needed a pointer click after the automated Enter attempt stayed on the gate. Browser viewport capture omitted the WebGL layer. Current Firefox QA reads the canvas during rendering and confirmed the title, Engineer turret combat and pause. Firefox warned about deprecated WebGL renderer info and WebAssembly exception instructions in Unity's loader. Firefox audio, persistence and full completion remain unverified.

### Performance evidence

On Chrome at 1280 × 720 with ANGLE on RTX 2050, launch through the settled title took 4.402 s for the fresh daily, 5.388 s for menus and 8.146 s for the recorded migration run. This includes browser startup and a deliberate 2.3 s wait. Other machine activity and recording differed between sessions.

- Daily sampling excluded screenshot reads. Ten segments spanning fights, transitions, drafts and traversal produced 4,340 browser intervals in 73.646 s. Segment medians were 16.7–19.4 ms and p95 values 17.9–22.7 ms. One interval exceeded 50 ms, reaching 55.6 ms. WebGL draw-bearing and callback samples matched. Display scan-out and sustained 60 FPS remain unverified.
- Hard Night opening plus draft sampled 352 intervals in 6.236 s with 19.2 ms p95 and 20.9 ms maximum. Forty sparse GPU timer queries on individual indexed draws ranged from 0 to 0.14336 ms with a median near 0.001 ms. Timer resolution limits the smallest readings. These do not measure full GPU frames.
- Peak sampled renderer RSS across the disposable Chrome context was 595 MiB for the daily, 711 MiB for the recorded Hard route and 822 MiB across menu and resolution checks. Peak V8 used heap was 15.2, 18.0 and 13.4 MiB respectively. These samples cannot isolate WASM, VRAM or transient allocations. See H for CPU and allocation probe limits.

### Reproduction and known gaps

Serve with `python3 Tools/QA/serve.py --circuit`. Use the installed Playwright module or set PLAYWRIGHT_PATH. Run `node Tools/QA/circuit.cjs --daily` for the current day. For migration set QA_FIXTURE to an isolated Phase 5 QA profile directory name under Builds/Depth and use `--migrate --record`, adding `--menu` for menus. This fixture used a compact map, Hard mode and the Ranger. The driver assumes those inputs and reads visible pixels. Different saves or slower rendering can require timing changes. Use the resulting Hard test profile name under Builds/Circuit for pressure.cjs. firefox.cjs uses a fresh system Firefox profile and loopback BiDi. Inspect the captures before accepting results.

Local Builds/Circuit/index.html and Evidence.zip contain an annotated gallery, Traversal.mp4, Menus.mp4 and measurements. Raw logs, browser profiles, builds and evidence stay outside Git. The QA server was stopped after verification.

- The GLCore LightmapIndirectIntegration diagnostic from Phase 5 did not recur in this pass. Editor.log shows package import and the installed shader includes glcore. Gameplay uses no indirect bake. Preserve package diagnostics, avoid relying on unverified indirect baking, and retest baking on a supported graphics backend. No upstream fix claimed.
- The final Linux-target rerun passed 79 EditMode and three PlayMode cases. CLI and MCP reported no Console errors or warnings. The Editor is stopped in Linux target with background and auto-tick off. Seven generated settings files matched pre-run snapshots after restoration. The asset audit found 165 unique metadata GUIDs.
- Five combat halls remain mandatory. Optional wings and springs vary total rooms. Patrol counts scale with area and threat, with a conservative fixed eight-actor ceiling across hardware. Reduced effects lower visual cost. There is no automatic hardware-based actor throttling. The 1,000-plan check exercises geometry with scripted settlements, not 1,000 full fights.
- Further testing is needed for deep Endless on real browsers, full routes above Hard, long-session GC and graphics budgets, live Editor reload recovery, controllers, Windows execution and low-end devices. Training covers combat actions interactively and explains equipment and progression in Camp. Search and starring apply to weapons. Manual save import/export is deferred pending an isolated restore preview and rollback design. Shared rigs and procedural movement remain development quality.

### Verified history

The Phase 5 parent is 0cd91cd. Phase 6 checkpoints on main are A ce7cf65, B d7cabd0, C b289e31, D 50f835f, E 8f242b1, F ab60670, G 19c4ba5 and H d93c63d. The commit adding this section is I. Each checkpoint preserves the preceding history.
