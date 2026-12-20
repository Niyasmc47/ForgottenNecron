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

G verified at 06ee6b6. H moves the map to the left during fights because the original position obscured enemies on entry. Use Settings to switch between standard and compact size. Early development builds had a missing menu method while splitting the interface and a type error in the new enemy resistance table. Both were fixed before release compilation. The first passive boss test never initiated combat. The corrected test supplies an attack to start the encounter.

The prior Play Mode exception occurred after hot recompilation removed nonserialized session state. The Editor now emits one explicit error and disables the affected controller if the match is missing. Exit and restart Play Mode to restore settled rewards. The guard prevents repeated frame exceptions and cannot reconstruct the lost run. Live reload recovery remains incomplete.

The difficulty loot adjustment rolls twice and takes the higher roll with a probability of five percent per budget point capped at 80 percent. This preserves low-tier outcomes without making the highest rarity automatic. Campaign save keys and origin remain unchanged.

## Integration results

Pipeline build build_98ae28deee53 used only BellVault. Web release output in Builds/DepthWeb measured 12,762,207 bytes in 191.29 seconds with zero reported warnings or errors. Chrome repeated the four viewport checks and fullscreen test on that release. All four Base captures were inspected. The 16:10 screen kept 45 px letterboxing above and below a 1440 × 810 canvas. No UI clipping was seen.

The browser migration harness copied a Phase 4 QA origin database into an isolated Chrome profile. Level 3 Ranger, 260 XP, eight mastery kills, one victory, 65 coins, four ore, Rime jack, Willow +1, Volley +1, two learned nodes, Brass guard, shock infusion, speed rune, audio levels and reduced effects carried forward. Forging Rime jack +1 changed power from 42 to 47 exactly as previewed. Chrome reloaded with 41 coins, three ore, the new weapon rank, compact map and Hard mode. The unlocked Night Vault first fight reached the draft. Save data is local to the browser and origin and carries no authority for competitive play.

Linux target restoration reproduced the SRP Core LightmapIndirectIntegration MainRayGenShader buffer-limit error on OpenGLCore. Checked the installed path tracing includes and the two expanded output buffers. The Editor reported 16 compute inputs and zero lightmaps. No package shaders were patched. Indirect baking remains unverified. All 71 EditMode and two PlayMode tests passed again on Linux with no additional errors. Restored six generated settings files after matching pre-build snapshots to Git. Verified 157 unique asset GUIDs.

A synthetic CPU stress check ran 1,000 fights in the third Prism Keep room on Expert, alternating Engineer and Necromancer with all four fusions applied simultaneously. The timer covered battle construction, stepping and counting. All cleared in 320.17 ms total. Of 220,955 simulation steps, 219,955 had companions, 203,455 projectiles, 109,291 armed traps and 160,955 poison pools. This exceeds the power budget of ordinary runs and excludes rendering.

## Web test procedure

Use the local server from [Handover](Handover.md), desktop Chrome and an already installed Playwright. Run one browser session at a time in the foreground. All QA storage is isolated under ignored Builds/Depth. Configure PLAYWRIGHT_PATH and CHROME_PATH for your workstation as needed.

- `node Tools/QA/sizes.cjs` checks fullscreen and captures the Base at four sizes.
- `QA_FIXTURE=profile-EXAMPLE node Tools/QA/depth.cjs --migrate` copies only the origin database from a prior QA fixture in Builds/Explore. Never point it at personal data.
- `node Tools/QA/depth.cjs --record` records Ranger gameplay with game audio. The harness reads the minimap between fights to navigate. The first recording attempt missed the turn because the driver expected a green tile before discovery. The corrected driver reads the red tile.
- `ROLE=5 node Tools/QA/depth.cjs` and `ROLE=6 node Tools/QA/depth.cjs` alternate timed combat and travel segments. The ten samples exclude screenshot and memory reads. They include draft screen time and can include the end screen. Review the PNGs to verify the rooms reached. The driver relies on timing, which varies with the machine and power choices.

The final Ranger recording lasts 77.9 seconds and shows a treasure detour, backtracking, a Chilling Sentinel, the Hour Regent and a five-hall exit at 205 coins, 14 ore, one shard and 260 XP. The 11.2 second interface clip shows the migrated Ranger using the new menus. Both MP4s have H.264 picture and AAC game audio.

## Measurement boundaries

Chrome at 1280 × 720 reported ANGLE on the NVIDIA GeForce RTX 2050. The timing probe counts animation callback intervals with WebGL draws. The rate divides their count by total sampled time. The p95 range gives the lowest and highest segment percentiles. These are CPU submissions, so presented 60 FPS remains unverified. Memory readings sum VmRSS for the isolated Chrome renderer processes at screenshots, including shared pages, and separately query V8 heap usage through CDP. They exclude the GPU process and can miss transient peaks. The menu and recording sessions sampled V8 peaks of 13.75 and 13.60 MiB. The first combined profiling command stopped during the Engineer segment. It did not produce an Engineer sample.

| Run | Intervals | Time | Rate | p95 range | Max | Over 50 ms | Renderer RSS | V8 used peak |
|---|---:|---:|---:|---:|---:|---:|---:|---:|
| Necromancer | 8,044 | 62.613 s | 128.47 Hz | 7.1–18.9 ms | 34.6 ms | 0 | 552.2–594.1 MiB | 16.21 MiB |
| Engineer | 4,262 | 67.054 s | 63.56 Hz | 7.1–22.7 ms | 52.4 ms | 1 | 553.3–591.4 MiB | 14.79 MiB |

Both fresh profiles reached Dungeon cleared. The Engineer had a single long interval during the first transition. The Necromancer run had short 7 ms median intervals in every segment. Scheduling varied substantially between sessions. The input driver logged no browser exceptions or console errors in the completed runs. Launch to the settled title in the fresh recorded and profiled sessions took 4.05–4.30 seconds including browser launch and an intentional 2.3 second settle.

## Fixed-loadout challenge check

An Editor simulation tested the Glass Oracle with its Reaper across 30 seeds per mode (2050–2079) and two policies at a 10 ms step. Both used a Ranger with Willow, 39 weapon power, 162 HP, seven defense, 90 skill power and the nine-arrow specialization. Both approached to eight metres and held attack. The active policy also cast when available, guarded slams and dashed laterally in the last 150 ms of the focused enemy’s windup.

| Mode | Attack and approach wins | Active wins |
|---|---:|---:|
| Normal | 30 | 30 |
| Hard | 30 | 30 |
| Expert | 27 | 30 |
| Nightmare | 0 | 30 |
| Abyss | 0 | 28 |

The comparison shows a benefit from active skills and defense on the upper modes with this one loadout. It does not isolate individual actions or measure human reaction time. Review the Nightmare jump and overlapping telegraphs in player trials. Chrome coverage includes three full Normal Bell Vault runs and the opening of Hard Night Vault. Higher floors and modes were tested with Unity simulation. Native builds were outside this pass.

H verified at 07dff59. The final review gallery at Builds/Depth/index.html passed a Chrome check of 32 images, five generated plans and both recordings. Raw profiles, measurements, player builds, PNGs and MP4s remain local. The QA server was stopped. The Editor returned to Linux with Play Mode stopped, auto tick off and no unsaved scene changes.

## Phase 6 handover

Read [Handover](Handover.md) for control bindings, equipment, combat and follow-up priorities. Generation still uses five eastbound halls and three side branches. There are no branching main objectives, rotating camera or procedurally generated story quests. Endless rotates existing bosses and scales to a bounded budget. Armor remains stat based. Phase 7 retains the comprehensive presentation pass.
