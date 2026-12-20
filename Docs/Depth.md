# Phase 5 · Dungeon expansion

Starting point 1487603. The runtime uses the existing BellVault scene and uGUI Expand scaler. Number shortcuts, arrows, Enter and clicks address the same campaign actions.

A · The Base separates the resource strip, navigation, class portrait and XP, attributes, equipment, ability and dungeon entry. Records displays all six class XP values, skill ranks and total runs and wins. The character art and icons share an original atlas. Editor review covered Records, a fresh Ranger and an unarmed Ranger. 59 EditMode and two PlayMode tests.

A verified at 669626c. B uses a pooled sheet of panels, text, controls and original icons for class selection, equipment, forging, settings, run powers and end screens. The inventory buttons above the grid filter by class or sort by rarity. A mint underline marks the selected item. Select the next node in a path or press 1 or 2 to spend a point. The HUD shows current gear, skill readiness, power ranks and defensive cooldowns. Editor review used a disposable session for menu captures. The six-class PlayMode route checks Records and filtered weapon compatibility.

B verified at 6fdb466 with 59 EditMode and two PlayMode passes. C removes the 1280 px player limit and adds fullscreen, loading progress and focus handling. Tools/QA/sizes.cjs exercised the template with the prior Web runtime in Chrome. The canvas measured 1280 × 720, 1920 × 1080, 1365.33 × 767.98 at 1366 × 768, and 1440 × 810 at 1440 × 900. Fullscreen entry and exit passed. Repeat against the new release after integration.

C verified at 707763d. D uses a separate seeded random stream to vary hall sizes, offsets, corridor lengths, branch directions, side-room sizes and spur lengths. Higher tiers offset the connecting doorways. Main encounters retain an eastward order, with treasure, challenge and secret branches on halls one through three. Meshes, floor checks, spawns and map use one plan. The 250-seed test checks more than 240 distinct layouts, room separation, bridge endpoints, all side-room centers and exit reachability with pillar exclusions. The first pass exposed short bridges and a north-only test assumption. The corrected generator maintains a five-unit minimum gap. 60 EditMode and two PlayMode passes. Local Plans.txt records sampled walkable floors at seeds 2050–2054.

D verified at 8a8c5c8. E adds five floor choices in ascending order. Bell Vault has warm stone and brass arches. Night Vault uses blue floating rings and sniper lanes. Spore Court has stepped caps and ranged packs. Ember Foundry has layered furnace vents and targeting circles. Prism Keep has clustered spires and armored patrols. The last three tiers offset east doorways vertically. Look for the gold-trimmed bridge. Clear a floor to open the next. Level and weapon recommendations are advisory. Extra gold, ore and experience scale by floor. Migration to ledger 6 preserves existing victories as access to Night Vault. Editor captures used isolated unlocked sessions. 61 edit and two play passes, including a v5 round-trip through the new unlocks.

E verified at e56d556. F adds Normal, Hard, Expert, Nightmare and Abyss with budgets 0, 2, 4, 7 and 10 plus the zero-based floor index. Press 7 before selecting a floor to cycle unlocked modes. Each new clear tier unlocks another mode through floor four. Each mode step adds seven coins and six XP per main hall plus a loot-roll adjustment. Swift speeds pursuit, Armored reduces damage outside vulnerable windows, and Chilling slows movement briefly on a hit. Gold enemies are elite. The normal fourth hall now includes one. Windups have a 540 ms floor and attack starts are separated by 640 ms.

New enemies are the Bulwark (shield drops during a tell or recovery), Charger (advances along the warned lane), Cantor (heals its ally) and Reaper (rapid pursuit and repeat slams). Engineer F places a six-second single-use frost trap toward the target alongside the device. 63 edit and two play tests passed, including the original six-class routes, trap trigger and scaling checks.

F verified at b8ce86b. G introduces boss equipment. Each victory awards the matching relic plus one shard (three for Endless). Secret and challenge rooms grant a shard. Elites roll 25% plus 10 percentage points per mode. Equip one relic across all classes through Boss relics, or trade three shards for 75 coins and six ore.

| Floor | Boss | Response | Relic | Weapon drop |
|---|---|---|---|---|
| Bell Vault | Hour Regent | Move from circles, guard slams, sidestep the second phase fan | Hourglass, faster dash recharge | Sun edge |
| Night Vault | Veil Moth | Track its sideways blink after lanes and dodge angled bolts | Veil pin, attack speed | North wind |
| Spore Court | Spore Matron | Leave lingering poison fields, which last longer in phase two | Root heart, critical healing | Last page |
| Ember Foundry | Cinder Smith | Sidestep the charge, then guard the widening slam | Cinder seal, power at a health cost | Kiln |
| Prism Keep | Glass Oracle | Weave through four then six angled bolts between targeted circles | Glass eye, skill power | Starfall |

The bosses reuse the original rig with different head pieces, weapons, silhouettes, ability effects and pitched cues. Existing weapon drops convert to ore. Endless opens after Prism Keep, rotates the last four floors, saves one depth per completed run and adds pressure through 30 depth increments. Depth is a local cumulative record. Defeat costs the unfinished attempt. Choose mode with 7 and Endless with 8.

71 EditMode and two PlayMode tests passed. WalkTier uses an upgraded level 15 Ranger with +8 Willow, a speed rune, rank 5 skill, a completed branch and armor. It completes each tier paired with the corresponding mode and a separate Endless attempt. BossPatternsSurvivePhaseChange uses a high-health test target to observe attack sequences. Local boss captures use an isolated equipped campaign. These fixtures do not establish balance for every build.
