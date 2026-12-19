# The Crown of Hours • Phase 3

A · Approved combat baseline e0ac64650520b5141dada84a74e589bdbf1da4bb. Both environments remain replaceable.

B · Route is a five-node chain after preparation. Each Chamber owns its backdrop, entry, collision posts and enemy wave. A seed mirrors placements. Combat seals the exit. A clear is consumed once and opens an offering before crossing. Failure and the final clear are terminal. The route is independent of rendering. The presentation will bind these rules in F.

B · f75ad8e47e21c209f42edc312bf129283ddb9850 • 20 edit and one play test passed.

C · Calling and Weapon tables define roles and stable style IDs. Kit supplies combat stats. Duel retains input and movement and delegates releases, casts and 36 bounded missile slots to Skirmish. The nearest living foe guides J. A mouse aim overrides it. Posts block walking and allow shots overhead. The hound closes quickly and slams, the seer shoots delayed bolts, the sentinel is an elite Husk. Warning starts are spaced by 510 ms and damage grants 470 ms grace. Assets and menus bind in F.

C · ca2633487d4de89cba6a341b6de945ebb72d4844 • 26 edit and one play test passed.

D · Four drafts offer three distinct uncapped blessings each. Ranks add up to two per blessing. A new route clears every rank. Echo adds a half-strength missile per rank or extends a melee arc. Ember doubles against slow from Rime Jack or White sun. Well heals and accelerates recharge. These effects apply to a fresh kit each room. The Hour Regent marks the player's last position, locks a piercing lane and pursues for a guardable smash. Below half life its recovery shortens and the lane also emits two angled bolts.

D · 0afbfed4616e8228dd5838e538ddf81ba67f9d9c • 28 edit and one play test passed.

E · Ledger keeps one copy per style, one equipped weapon per role, skill ranks, class XP and shared currency. Every 10 kills grant 4% base damage up to 20%. Weapon ranks add 13% each. Class level adds base bonuses before temporary powers. Slots accept only discovered compatible styles. Append new IDs without reordering. Future armor, sockets and evolutions should add versioned slot and modifier records.

Expedition settles once per terminal encounter. Each kill gives 6 coins, 10 XP and one mastery. Clearing adds 12 coins, one ore and 20 XP. Rooms 2–4 unlock Ash twins, Rime jack and Vesper bell, with one ore for repeats. The final clear adds 65 coins, five ore, 80 XP and a win. Failure keeps settled rewards and any kills in the failed room. Abandoning forfeits unsettled kills. Crossing heals 28 up to the new life cap.

Journal alternates two checksummed PlayerPrefs records and loads the highest valid revision. Schema 1 migrates with zero mastery. If both existing pages fail validation the session stays read-only. Local storage can be cleared or edited, browser writes can lag, and parallel tabs are unsupported. No active dungeon is resumed.

33 edit and one play test passed. The migration test caught Unity deserializing missing mastery as an empty array. Both null and empty are handled. All three roles cleared the route in simulation.

E · 1f4ece4ce6d2aadd0290f08682522dc136b1d767

F · Vault.StartRoom binds the encounter to the existing BellVault scene. Campaign routes menu actions and saves. Folio uses the existing scaled uGUI canvas, a fixed pool of cards and direct Input System hit testing. EncounterView reuses two actors, warning sets, four posts and 36 shot markers. Figure binds the weapon and handles ranged postures. New development meshes and nine synthesized cues use the same project-local workflow. VaultBuilder.Attach binds these additions to a clean scene. Run the relic export before rebuilding the full scene.

The PlayMode test drives menu actions, equipment, five rooms, both upgrades and repeat entry with each class using an in-memory ledger. The original timing test now bounds the first windup to two seconds including hit-stop. Earlier checks assumed a fixed simulation time even when the third cut staggered the Husk.
