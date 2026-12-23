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
