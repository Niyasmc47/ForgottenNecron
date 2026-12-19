# The Crown of Hours • Phase 3

A · Approved combat baseline e0ac64650520b5141dada84a74e589bdbf1da4bb. Both environments remain replaceable.

B · Route is a five-node chain after preparation. Each Chamber owns its backdrop, entry, collision posts and enemy wave. A seed mirrors placements. Combat seals the exit. A clear is consumed once and opens an offering before crossing. Failure and the final clear are terminal. The route is independent of rendering. The presentation binds these rules in F.

B · f75ad8e47e21c209f42edc312bf129283ddb9850 • 20 edit and one play test passed.

C · Calling and Weapon tables define roles and stable style IDs. Kit supplies combat stats. Duel retains input and movement and delegates releases, casts and 36 bounded missile slots to Skirmish. The nearest living foe guides J. A mouse aim overrides it. Posts block walking and allow shots overhead. The hound closes quickly and slams, the seer shoots delayed bolts, the sentinel is an elite Husk. Warning starts are spaced by 510 ms and damage grants 470 ms grace. Assets and menus bind in F.

C · ca2633487d4de89cba6a341b6de945ebb72d4844 • 26 edit and one play test passed.

D · Four drafts offer three distinct blessings below their rank cap each. Ranks add up to two per blessing. A new route clears every rank. Echo adds a half-strength missile per rank or extends a melee arc. Ember doubles against slow from Rime Jack or White sun. Well heals and accelerates recharge. These effects apply to a fresh kit each room. The Hour Regent marks the player's last position, locks a piercing lane and pursues for a guardable smash. Below half life its recovery shortens and the lane also emits two angled bolts.

D · 0afbfed4616e8228dd5838e538ddf81ba67f9d9c • 28 edit and one play test passed.

E · Ledger keeps one copy per style, one equipped weapon per role, skill ranks, class XP and shared currency. Every 10 kills grant 4% base damage up to 20%. Weapon ranks add 13% each. Class level adds base bonuses before temporary powers. Slots accept only discovered compatible styles. Append new IDs without reordering. Future armor, sockets and evolutions should add versioned slot and modifier records.

Expedition settles once per terminal encounter. Each kill gives 6 coins, 10 XP and one mastery. Clearing adds 12 coins, one ore and 20 XP. Rooms 2–4 unlock Ash twins, Rime jack and Vesper bell, with one ore for repeats. The final clear adds 65 coins, five ore, 80 XP and a win. Failure keeps settled rewards and any kills in the failed room. Abandoning forfeits unsettled kills. Crossing heals 28 up to the new life cap.

Journal alternates two checksummed PlayerPrefs records and loads the highest valid revision. Schema 1 migrates with zero mastery. If both existing pages fail validation the session stays read-only. Local storage can be cleared or edited, browser writes can lag, and parallel tabs are unsupported. No active dungeon is resumed.

33 edit and one play test passed. The migration test caught Unity deserializing missing mastery as an empty array. Both null and empty are handled. All three roles cleared the route in simulation.

E · 1f4ece4ce6d2aadd0290f08682522dc136b1d767

F · Vault.StartRoom binds the encounter to the existing BellVault scene. Campaign routes menu actions and saves. Folio uses the existing scaled uGUI canvas, a fixed pool of cards and direct Input System hit testing. EncounterView reuses two actors, warning sets, four posts and 36 shot markers. Figure binds the weapon and handles ranged postures. New development meshes and nine synthesized cues use the same project-local workflow. VaultBuilder.Attach binds these additions to a clean scene. Run the relic export before rebuilding the full scene.

The PlayMode test drives menu actions, equipment, five rooms, both upgrades and repeat entry with each class using an in-memory ledger. The original timing test now bounds the first windup to two seconds including hit-stop. Earlier checks assumed a fixed simulation time even when the third cut staggered the Husk.

F · 8d152f6eabc2bc353423a73341a85d7a7ee0f336 • 33 edit and two play tests passed.

## Reproduction

Run the test and target-switch commands in [Phase 2 QA](Phase2.md), with Builds/CrownWeb as the output path and the same explicit BellVault scene. Keep build output and browser profiles local. Restore the prior platform and inspect settings serialization after the build. In a terminal at the repository root run the following.

```sh
python3 Tools/QA/serve.py --run
```

Use the installed Playwright module via PLAYWRIGHT_PATH and a sandboxed desktop Chrome via CHROME_PATH if it is outside the default location. Run each command separately from a second terminal. The automation uses a fresh local profile per command. The record option captures the game canvas and Web Audio output. It never requests the microphone.

```sh
node Tools/QA/crown.cjs
node Tools/QA/crown.cjs --record
node Tools/QA/crown.cjs --pace
```

Inspect the actual images in Builds/Run and Builds/Run/Sample. Timing varies by hardware and random drafts. Confirm each header, each room, two boss phases, clear count, balance after each purchase, item ranks, settings after reopening and the defeat screen. The pace pass should end in the sanctuary with 550 XP and 330 coins from five three-room descents. A script returning successfully does not assert visual contents.

## Final Web validation

- Build eb2edd13b73d succeeded in 189.564 seconds. Unity reported 12,453,731 bytes, zero errors and zero warnings in the release BuildReport. Build output is local at Builds/CrownWeb. Neither captures nor profiles ship in Git.
- 34 EditMode tests and two PlayMode tests passed. The added defeat regression verifies that an unfinished room cannot pay clear rewards. Skill ranks now extend Bastion and White sun by 0.2 m per rank. Volley adds two arrows at ranks 2 and 4. The HUD shows depth and pause lists blessings. The second capture pass used wider boss framing and arrow-shaped missiles.
- Desktop Chrome completed the Ranger route with mouse and keyboard automation. Starting unequipped, re-equipping, drafting four blessings, confronting both phases, buying Willow +1 and Volley +1, equipping Rime jack and starting again were exercised. After closing and reopening Chrome, the same local profile showed level 3, 260 XP, one clear, 125 coins and 8 ore. The victory had awarded 173 coins and 10 ore. The two purchases cost 48 coins and two ore. Mastery showed 8 kills. Master gain 66% and reduced FX were restored. Vanguard and Arcanist were selected and tested in room one in Chrome. All three full routes were exercised in Unity PlayMode. An Arcanist loss paid zero, and return retained the banked balance.
- A separate five-descent run ended at 550 XP and 330 coins. Chrome ANGLE on RTX 2050 at 1280 × 720 submitted 4,117 draw-bearing callback intervals over 70.67 seconds. Median 16.8 ms, p95 18.0 ms, p99 18.2 ms, maximum 34.7 ms, zero over 50 ms, mean 58.26 Hz. This includes menus, drafts, retreats and saves. The separate Prism Walk sample including Volley, mixed enemies and the transition to draft covered 256 intervals in 4.398 seconds, median 17.3 ms, p95 17.9 ms and maximum 20.2 ms. Both samples excluded recording. Neither measures GPU completion or proves sustained 60 displayed frames per second.
- Auto-sync for browser persistent files resolved the first build's deprecated manual sync warning. Final Chrome runs reported no page errors or warnings. The static catalog lifecycle diagnostics were resolved by explicitly retaining immutable definitions. Detailed build logs still contain unused URP terrain/deferred stripping, Emscripten JSPI, JavaScript symbol and Firefox WebGPU notices. Firefox and native player builds were not tested.
- Linux target restoration completed. The GLCore MainRayGenShader error recurred in the SRP Core LightmapIndirectIntegration kernel. Unity reported 16 compute inputs and zero active lightmaps. The shader includes path tracing and lightmap helpers plus two output buffers. No package code or diagnostics changed. Indirect baking remains unverified. Test an alternate backend separately before adopting baked lighting.
- 143 unique asset GUIDs, no missing metadata, 29 mono PCM source clips, peak absolute sample 26,255 of 32,768. Human listening, overall balance and final art acceptance are open. The route uses two shared environments with different post layouts and waves. Doors are logical transitions at draft selection. Enemy variants share the articulated Husk base. Reduced FX suppresses hit splinters. Future work includes bespoke rigs, more varied navigation and telegraphs, independent character silhouettes, broader graphics presets and longer cross-browser profiling.
- A separate in-tab reload and profile reopen both restored the same Ranger data. The local Builds/Run/index.html review page decoded all 19 stills and played the 41.7-second MP4. Game audio is present. The recorded mix peaked at −6.0 dBFS. This is a level check only.

G · Verified Phase 3 implementation d81b9b68391eecc27fc1ea400425e43f7e944ade. See [the handover](Handover.md) for controls and the next priorities.
