# Phase 4 • The Bell Vault

A · Starting from db6f4f2. Depths owns the walkable plan. Masonry builds static meshes in hall and corridor chunks. The simulation uses shared world coordinates and tests the hero footprint on the same plan. Each draft opens a gate in place. Move east with D to cross the bridge, retreat through cleared rooms, or reach the exit beyond the boss. Combat locks to the current hall. Projectiles stop at its boundary and disband with the encounter. The camera follows the player and looks toward nearby threats. The Vault shader cuts foreground geometry near characters. Original procedural geometry uses existing project shaders and Blender attachments.

A · e47dd2b • 34 edit and two play tests passed including three complete walks to the exit.

B · The map shows cleared rooms in green, new paths in gold, and a white position marker. T marks treasure north of the first hall, ! marks a challenge south of the second and B marks the revealed boss. A narrow passage leads north from the third room. Its marker appears only on discovery. Reach the chest to collect it. Clearing the optional fight or taking treasure pays once per run. Knight, Mage, Base and Powers are display names. Legacy role values remain in their original order.

B · 60c5ea1 • 35 edit, two play tests. Side passages and retained room state exercised.

C · Six roles use distinct stats and skills. Knight counters heal. Ranger gains precision and fires a fan. Mage freezes groups. Assassin dashes for critical hits and leaps up to six metres. Necromancer kills charge a mobile soul hunter. Engineer hits accelerate a stationary turret's cooldown. Companions expire with their encounter. Their models reuse original hood and beacon meshes. The first migration extends the three original role records and six weapon records in place. Existing role and item IDs stay unchanged. 38 edit and two play tests passed including complete simulated and integrated routes for all six roles.

C · bde8a4f. D extends the catalog to 18 IDs. Weapon details and behaviors are in Arsenal and Skirmish. The inventory cycles through three pages. The four armor slots are class-specific. Each item has a shared permanent rank. Equip the same piece again to remove it. Only one item per slot contributes to attributes. Head, chest, feet and accessory each have two options. Original mesh families are shared, with scale, handling and effects varied by weapon. The equipment screen shows armor as text and rarity color. Full wearable meshes remain future art work.

D · 78d025a • 51 edit, two play tests. All 18 weapons cleared the mixed wave.

E · Each class gains one point per level after the first. Choose one branch, then its skill evolution and finally its cooldown improvement. Free reset returns the points, with no currency refund for separately purchased skill levels. Upgrades persist by weapon ID. Refinement adds three base damage per tier after the first regular upgrade. One replaceable speed or critical healing rune and one elemental infusion each cost 30 coins and two ore. Ice slows, fire adds damage and splash, lightning rewards slow, poison ticks and shadow executes low-health targets. Resistance reduces matching damage by 25%. Rank caps vary by rarity. Skill and equipment records extend the existing save without reordering legacy IDs.

E · e237d58 • 52 edit, two play tests. Path prerequisites and crafting transaction rejection verified.

F · Run powers pair automatically. Ember + Gale spreads fire, Spark + Rain arcs damage, Ice + Oak provides crystal defense and Shade + Venom leaves a damaging pool. Secondary damage has no proc callbacks. Ice and Venom cap at one rank and the other powers at two. Each successful main room after the first and each bonus room rolls a tier. In ascending grade order normal weights are 35/28/20/12/4/1 percent. Boss, secret and challenge weights are 0/0/10/45/32/13. A uniform missing item from that tier drops, with one ore instead when exhausted. First clears also grant the legacy drops and bosses guarantee the next missing advanced class weapon. Per-run claims prevent duplicate payouts.

F · 164f909 • 54 edit and two play tests. All four combinations and 100 reward rolls with save reloads tested.

G · The Base has nine actions including Settings and dungeon selection. Clear the standard vault to unlock the Night Vault variant. It uses the same floor plan with a Warden targeting the player's position and Snipers firing long lanes. Class mastery is the sum of that class's weapon kills. Every 12 kills give two HP, capped at 20 bonus HP. Version 5 loads v1 through v4 records with bounded validation and empty new slots. Original weapon ownership, gear ranks, class skills, local audio settings and balances carry over. Save keys and origin must stay the same. The Chrome QA profile remains ignored.

The Editor tests passed 59 edit and two play cases. All six classes walked the route, selected powers, defeated the boss, exited, upgraded and entered the unlocked variant. Dedicated tests check companion lifetime, mobile and stationary targeting, and existing Phase 3 ledger contents.

The challenge and secret test walks from the entrance through two cleared gates, wins the side fight, re-enters the room, skirts a pillar to find the narrow passage and revisits the secret chest. A second visit grants no extra gold. A separate test checks the treasure wing, return trip and reload. The integrated PlayMode route checks that the camera moves less than 0.75 world units on each encounter handoff at a 33 ms step.

## Reproducing browser checks

Build BellVault as described in [Handover](Handover.md) and run the local server. Use an installed Playwright with desktop Chrome. Set PLAYWRIGHT_PATH and CHROME_PATH if needed. The harness isolates QA profiles under Builds/Explore. Run each case separately in the foreground.

- `node Tools/QA/explore.cjs --record` captures the Ranger route and game audio. Inspect Movie/Dungeon.webm and the PNGs at each gate.
- `ROLE=5 node Tools/QA/explore.cjs` samples the Necromancer. Repeat with ROLE=6 for the Engineer. The ten timing entries alternate combat and movement. Each segment includes the time that the corresponding input script spends waiting. Screenshots occur outside measured segments. Check each Room and Clear image before interpreting timings.
- `QA_FIXTURE=profile-EXAMPLE node Tools/QA/explore.cjs --migrate` uses a disposable Phase 3 test profile previously created in Builds/Run. Only the game's origin database is copied. Do not use a personal profile.

The tests drive ordinary keyboard and mouse inputs. Room seeds, loot, power choices and host scheduling vary. Review the actual result screen. A successful script exit alone does not demonstrate a victory. Browser saves are local, editable and tied to their origin. The journal checks for damage and keeps two revisions. It cannot establish trust for online play.

## Release verification

Unity Pipeline produced WebGL release build `build_2c7a993e8f32` from BellVault in Builds/ExploreWeb, 12,440,948 bytes in 189.2 s. The build report listed zero warnings and errors. The separate Linux Editor diagnostic is tracked below.

Desktop Chrome loaded an isolated copy of the Phase 3 QA origin database. The Ranger retained level 3, 260 XP, eight kills, 125 coins, eight ore, one victory, equipped Rime jack, Willow +1 and Volley +1. Master audio was 66% with reduced effects enabled. After taking the first two Ranger path nodes, wearing Brass guard, infusing lightning and socketing the speed rune, a reload retained the choices and showed the expected 65 coins and four ore. Night Vault opened with the Warden and Sniper variants available in the route. No personal browser data was used.

The final Chrome Ranger recording lasts 77.2 seconds. The Ranger collected the north chest, returned, crossed the bridges, beat the Hour Regent and walked out with 193 coins, 13 ore and 260 XP. The local gallery check decoded 16 stills and played the video. The MP4 contains H.264 video and AAC game audio with a measured peak of −4.8 dB. No browser errors were logged during the migration or recording sessions.

The original StandaloneLinux64 target was restored, generated settings changes reverted to the pre-build snapshots, and 148 unique asset GUIDs checked with no missing or orphan metadata. The Linux-target regression repeated all 59 EditMode and two PlayMode passes with no new console errors.

## Editor diagnostics

The session log captured an earlier local variable naming conflict in Folio, corrected before the build, and a failed test caused by campaign state leaking between test roles, fixed by resetting the transient run when replacing the test session. A script recompile during Play Mode also produced repeated null references at Vault.Update when the runtime match was missing after assembly reload. Live script reload during a run remains unsupported. Stop Play Mode before editing scripts and restart it after a reload. Normal starts and the subsequent full test passes did not reproduce the exception.

Switching back to Linux reproduced the GLCore MainRayGenShader buffer-limit error. The installed SRP Core LightmapIndirectIntegration.urtshader and its project package cache copy matched byte for byte. The Editor reported OpenGLCore, 16 compute buffer inputs and zero active lightmaps. Indirect baking on this backend remains unresolved. Bell Vault uses its own lighting. The Web report and the Editor shader diagnostic cover different operations. No package or graphics backend override was applied.
