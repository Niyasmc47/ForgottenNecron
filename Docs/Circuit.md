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
