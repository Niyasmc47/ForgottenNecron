# Phase 6 • Circuit

## A • Routes

The dungeon selector defaults to winding routes. Classic keeps the eastbound route. Five mandatory halls connect to treasure, an optional fight and a secret. The chest branch loops back to the first bridge. About a third of maps add a healing spring. Four compass directions, clipped corners and larger boss arenas use shared collision and map data.

72 EditMode and two PlayMode cases passed. ThousandPlans checks 1,000 seeded layouts across five floors and difficulties, pairwise overlap, spawn inclusion, side trips, gate transitions and exit traversal with simulated combat results. It caught an early westward exit trigger. Original code and procedural geometry only.

## B • Patrols

Winding routes budget enemies by threat and area. The pool allows eight actors, 36 shots and one shared attack-start delay. Smaller halls cap groups at six. The third hall can hide reserves for six seconds. Cantors call one early on a healing chant. Clearing the active wave immediately brings up a replacement with a short recovery. The optional challenge adds a delayed hound. Classic packs stay intact.

73 EditMode and two PlayMode cases passed, including a peak of eight active enemies and no premature settlement. Art and sounds reuse the original project pool. Hardware profiling follows in H.
